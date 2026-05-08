using LP.WSC.Core.CASIntegration;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SematiIntegration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.V1;
using LP.WSC.Micro.Tygo.API.V1.ActivationService;
using LP.WSC.Micro.Tygo.API.V1.Enums;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoOrderOperation : IDisposable
    {
        private string ActivationOTPType = ConfigurationManager.AppSettings.Get("ActivationOTPType");
        private string ActivationCallerName = ConfigurationManager.AppSettings.Get("ActivationCallerName");

        #region CheckEligibility

        /// <summary>
        /// Checks customer eligibility for Tygo services using CRM integration
        /// </summary>
        /// <param name="request">Eligibility check request</param>
        /// <returns>Eligibility response</returns>
        public CheckEligibilityResponse CheckEligibility(string IDNumber, string IDType, string NationalityID, string CityId, string deviceId)
        {
            CheckEligibilityResponse Result = new CheckEligibilityResponse();
            String subscriptionType = "PREPAID";

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    // Find Registration record using deviceId. Allow recurring customer to proceed as well if active
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.DeviceId == deviceId &&
                        (x.AccountStatus == (int)DataContracts.StatusCode.RegisteredInWSC || x.IsActive));

                    if (UserRegistration == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.DeviceIdNotRegistered].Result;
                        return Result;
                    }

                    // Find the most recent active booking for this Registration (supports multiple bookings)
                    // Eligibility is checked per booking to support different ID cards (family members)
                    Booked_Numbers activeBooking = db.Booked_Numbers
                        .Where(x => x.RegId == UserRegistration.ID && 
                            (x.ReservationStatus == (int)ReservationType.initial || 
                             x.ReservationStatus == (int)ReservationType.commit) &&
                            x.BookingExpiryDate > DateTime.Now)
                        .OrderByDescending(x => x.ReservationTime)
                        .FirstOrDefault();

                    // Check eligibility with external service
                    // CAS expects letter codes ("I", "S") - convert numeric ("1", "2") before calling
                    string idTypeForCas = ConvertTygoIdTypeToStringCode(IDType);
                    var casResponse = CASWrapper.CheckEligibilityWithExternalService(CityId, IDNumber, idTypeForCas, NationalityID, subscriptionType);

                    // Map isEligible from CAS response
                    bool isEligible = casResponse != null && casResponse.isEligible;

                    // Store eligibility in the active booking (per booking basis)
                    if (activeBooking != null)
                    {
                        activeBooking.IDNumber = IDNumber;
                        // Removed IDType and Nationality assignment to avoid FK constraint violations
                        // These values will be stored in TygoOrder during PlaceOrder instead
                        // activeBooking.IDType = int.Parse(IDType);
                        // activeBooking.Nationality = int.Parse(NationalityID);
                        // Note: Eligibility result will be stored when PlaceOrder is called
                    }

                    // Also maintain Registration-level eligibility for backward compatibility
                    // But allow different ID cards per booking (don't overwrite if different)
                    if (UserRegistration.CustomerEligibililty == null)
                    {
                        UserRegistration.CustomerEligibililty = new CustomerEligibililty()
                        {
                            IDNumber = IDNumber,
                            IDType = idTypeForCas, // Store letter code ("I" or "S")
                            NationalityID = NationalityID,
                            CityID = CityId,
                            IsEligibile = isEligible
                        };
                    }
                    else
                    {
                        // Always update CustomerEligibility to reflect what was actually checked with CAS
                        // This ensures DB reflects the exact values used for eligibility check, regardless of IDNumber match
                        // The eligibility result (IsEligibile) is specific to the ID card checked in this request
                        UserRegistration.CustomerEligibililty.IDNumber = IDNumber;
                        UserRegistration.CustomerEligibililty.IDType = idTypeForCas; // Store letter code ("I" or "S")
                        UserRegistration.CustomerEligibililty.NationalityID = NationalityID;
                        UserRegistration.CustomerEligibililty.CityID = CityId;
                        UserRegistration.CustomerEligibililty.IsEligibile = isEligible;
                        // Note: Eligibility is also stored per booking (line 74) to support multiple ID cards per Registration
                    }

                    Result.IsEligible = isEligible;
                    db.SaveChanges();
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Result;
                }
            }
        }

        /// <summary>
        /// Converts Tygo IDType integer string to letter code format
        /// "1" -> "S" (Saudi), "2" -> "I" (Iqama)
        /// Other values are returned as-is for backward compatibility
        /// </summary>
        /// <param name="idType">IDType string value ("1", "2", or other codes)</param>
        /// <returns>Converted letter code or original value</returns>
        private string ConvertTygoIdTypeToStringCode(string idType)
        {
            if (string.IsNullOrWhiteSpace(idType))
                return idType;
            
            string trimmedIdType = idType.Trim();
            switch (trimmedIdType)
            {
                case "1":
                    return "S"; // Saudi
                case "2":
                    return "I"; // Iqama
                default:
                    // Return as-is for non-Tygo ID types (K, P, G, B, etc.)
                    // This maintains backward compatibility
                    return idType;
            }
        }

        /// <summary>
        /// Validation result for national ID matching
        /// </summary>
        private class NationalIdValidationResult
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; }
        }

        /// <summary>
        /// Validates that the national ID fields from PlaceOrder request match the values stored in CustomerEligibililty table from CheckEligibility call
        /// </summary>
        /// <param name="requestIdNumber">ID Number from PlaceOrder request (request.Nationality.Id)</param>
        /// <param name="requestIdType">ID Type from PlaceOrder request (request.Nationality.IdType) - expects "1" or "2"</param>
        /// <param name="requestCountryId">Country ID from PlaceOrder request (request.Nationality.CountryId)</param>
        /// <param name="customerEligibility">CustomerEligibililty record from database</param>
        /// <returns>Validation result with IsValid flag and ErrorMessage if validation fails</returns>
        private NationalIdValidationResult ValidateNationalIdMatch(
            string requestIdNumber,
            string requestIdType,
            int requestCountryId,
            CustomerEligibililty customerEligibility)
        {
            if (customerEligibility == null)
            {
                return new NationalIdValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Customer eligibility record not found"
                };
            }

            // Validate IDNumber match
            if (string.IsNullOrWhiteSpace(requestIdNumber) || 
                string.IsNullOrWhiteSpace(customerEligibility.IDNumber) ||
                !requestIdNumber.Trim().Equals(customerEligibility.IDNumber.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return new NationalIdValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "National ID number does not match the value used in eligibility check"
                };
            }

            // Validate IDType match (convert PlaceOrder format "1"/"2" to CustomerEligibility format "I"/"S")
            string convertedRequestIdType = ConvertTygoIdTypeToStringCode(requestIdType);
            if (string.IsNullOrWhiteSpace(convertedRequestIdType) ||
                string.IsNullOrWhiteSpace(customerEligibility.IDType) ||
                !convertedRequestIdType.Trim().Equals(customerEligibility.IDType.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return new NationalIdValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "National ID type does not match the value used in eligibility check"
                };
            }

            // Validate CountryId/NationalityID match
            string requestCountryIdString = requestCountryId.ToString();
            if (string.IsNullOrWhiteSpace(requestCountryIdString) ||
                string.IsNullOrWhiteSpace(customerEligibility.NationalityID) ||
                !requestCountryIdString.Trim().Equals(customerEligibility.NationalityID.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return new NationalIdValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Nationality/Country ID does not match the value used in eligibility check"
                };
            }

            return new NationalIdValidationResult
            {
                IsValid = true,
                ErrorMessage = string.Empty
            };
        }

        #endregion

        #region GetOrderById

        public async Task<GetOrderByIdResponse> GetOrderById(string virginOrderId, string deviceId)
        {
            GetOrderByIdResponse response = new GetOrderByIdResponse();

            if (string.IsNullOrEmpty(virginOrderId))
            {
                string errorDetails = $"GetOrderById validation failed - Missing required objects: " +
                    $"VirginOrderId={virginOrderId != null}";
                Core.Logs.Logs.Information(errorDetails, nameof(GetOrderById), null);
                response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                return response;
            }

            // Validate device-id and find Registration
            if (string.IsNullOrEmpty(deviceId))
            {
                response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return response;
            }

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    // Find Registration by device-id
                    Registration requestingRegistration = db.Registration.FirstOrDefault(x => 
                        x.DeviceId == deviceId && 
                        (x.AccountStatus == (int)DataContracts.StatusCode.RegisteredInWSC || x.IsActive));

                    if (requestingRegistration == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DeviceIdNotRegistered].Result;
                        return response;
                    }

                    var order = await db.TygoOrders
                        .Include(x=>x.ESimDetails)
                        .Include(x=>x.Booked_Numbers)
                        .Where(x=>x.VirginOrderId == virginOrderId)
                        .FirstOrDefaultAsync();

                    if (order == null)
                    {
                        string errorDetails = $"Order not found: " +
                           $"VirginOrderId= {virginOrderId != null}";
                        Core.Logs.Logs.Information(errorDetails, null);
                        response.Response = (new ValidationMsg())[ResponseCode.OrderNotFound].Result;
                        return response;
                    }

                    // Validate order ownership - device-id must belong to the Registration that created the order,
                    // OR the requesting registration must have Access to the order's booked number (family parent accessing child's order)
                    bool isDirectOwner = order.RegID == requestingRegistration.ID;
                    bool hasAccessViaFamily = db.Access.Any(a =>
                        a.RegID == requestingRegistration.ID &&
                        a.BookedNumberID == order.BookedNumberID &&
                        a.AccessTypeID == 1);

                    if (!isDirectOwner && !hasAccessViaFamily)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.AccessDenied].Result;
                        response.Response.ErrorMessage = "You do not have permission to access this order";
                        return response;
                    }
                    
                    // Fetch SMDP URL dynamically from CAS if order is activated
                    string smdpUrl = string.Empty;
                    if (order.OrderStatus == OrderStatus.Activated && order.ESimDetails != null && order.Booked_Numbers != null)
                    {
                        try
                        {
                            // Get MSISDN and ensure it's in 966 format
                            string msisdn = order.Booked_Numbers.BookedNumber;
                            if (!string.IsNullOrEmpty(msisdn))
                            {
                                // Normalize MSISDN to ensure 966 prefix format
                                msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
                                
                                // Call CAS to retrieve SMDP URL
                                RetrieveEsimQRResponse casResponse = CASWrapper.RetrieveEsimQR(msisdn);
                                
                                if (casResponse != null && casResponse.success)
                                {
                                    smdpUrl = casResponse.smdb ?? string.Empty;
                                }
                                else
                                {
                                    // Log error but don't fail the entire request
                                    Core.Logs.Logs.IntegrationError("GetOrderById-RetrieveEsimQR",
                                        $"Failed to retrieve SMDP URL for MSISDN: {msisdn}, VirginOrderId: {virginOrderId}");
                                    smdpUrl = string.Empty;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log error but don't fail the entire request
                            Core.Logs.Logs.Error(new Exception(
                                $"GetOrderById - Exception retrieving SMDP URL for VirginOrderId: {virginOrderId}, " +
                                $"MSISDN: {order.Booked_Numbers?.BookedNumber ?? "null"}, " +
                                $"Exception: {ex.Message}", ex), null);
                            smdpUrl = string.Empty;
                        }
                    }
                    
                    response.ReturnData = new TygoOrderModel()
                    {
                        OrderId = order.VirginOrderId,
                        OrderStatus = OrderStatus.GetStatusString(order.OrderStatus),
                        SimType = SimType.GetSimTypeString(order.SimTypeId),
                        CheckoutId = order.TygoCheckoutId,
                        Number = new TygoNumber
                        {
                            ReservationId = order.Booked_Numbers.NumberBookingCode,
                            ExpiresAt = order.Booked_Numbers.BookingExpiryDate.Value,
                            Identifier = order.Booked_Numbers.BookedNumber,
                            Vanity = new Vanity
                            {
                                Id = order.Booked_Numbers.VanityLevelId.Value
                            }
                        },
                        ESim = order.ESimDetails == null? null : new ESim
                        {
                            Smdp = smdpUrl
                        },
                        CreatedAt = order.CreatedAt,
                    };

                    if( order.OrderStatus != OrderStatus.Activated )
                    {
                        response.Message = "Order found but ESIM is not Activated";
                    }

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                catch (Exception ex)
                {
                    string errorDetails = $"GetOrderById operation failed: " +
                           $"VirginOrderId={virginOrderId != null}" +
                           $"Exception={ex.Message}, " +
                           $"StackTrace={ex.StackTrace}";
                    Core.Logs.Logs.Error(new Exception(errorDetails, ex), null);
                    response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                }
            }

            return response;

        }

        #endregion

        #region PlaceOrder

        /// <summary>
        /// Places a new order for Tygo services
        /// </summary>
        /// <param name="request">Order placement request</param>
        /// <returns>Order placement response with OTP details</returns>
        public PlaceOrderResponse PlaceOrder(PlaceOrderRequest request)
        {
            PlaceOrderResponse response = new PlaceOrderResponse();

            using (WSCEntities db = new WSCEntities())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Validate request parameters
                        if (request == null || request.Number == null || request.Customer == null || request.Nationality == null)
                        {
                            string errorDetails = $"PlaceOrder validation failed - Missing required objects: " +
                                $"request={request != null}, " +
                                $"request.Number={request?.Number != null}, " +
                                $"request.Customer={request?.Customer != null}, " +
                                $"request.Nationality={request?.Nationality != null}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                            return response;
                        }

                        if (string.IsNullOrEmpty(request.Number.ReservationId) || string.IsNullOrEmpty(request.Number.Identifier) ||
                            string.IsNullOrEmpty(request.Customer.Email) || string.IsNullOrEmpty(request.Customer.Name) ||
                            string.IsNullOrEmpty(request.PlanId))
                        {
                            string errorDetails = $"PlaceOrder validation failed - Missing required fields: " +
                                $"ReservationId='{request.Number.ReservationId}', " +
                                $"Identifier='{request.Number.Identifier}', " +
                                $"Email='{request.Customer.Email}', " +
                                $"Name='{request.Customer.Name}', " +
                                $"PlanId='{request.PlanId}'";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                            return response;
                        }

                        // 1.5. Validate SimType - only eSIM (SimType = 2) is allowed
                        if (request.SimType != SimType.ESIM)
                        {
                            string errorDetails = $"PlaceOrder validation failed - Invalid SimType: " +
                                $"SimType={request.SimType}, " +
                                $"Only eSIM (SimType=2) is allowed";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Only eSIM is allowed (SimType = 2)";
                            return response;
                        }

                        // 1.6. Validate customer eligibility - only eligible customers can place orders
                        if (request.Nationality.Eligible != true)
                        {
                            string errorDetails = $"PlaceOrder validation failed - Customer is not eligible: " +
                                $"NationalityId={request.Nationality.CountryId}, " +
                                $"IdType={request.Nationality.IdType}, " +
                                $"Eligible={request.Nationality.Eligible}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Customer is not eligible to place an order";
                            return response;
                        }

                        // 2. Find Booked_Numbers using reservation_id (NumberBookingCode)
                        Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x =>
                            x.NumberBookingCode == request.Number.ReservationId &&
                            x.ReservationStatus == (int)ReservationType.initial &&
                            x.BookingExpiryDate > DateTime.Now);

                        if (bookedNumber == null)
                        {
                            // Check what records exist for debugging
                            var allBookedNumbers = db.Booked_Numbers.Where(x => x.NumberBookingCode == request.Number.ReservationId).ToList();
                            string debugInfo = $"No matching records found. ReservationId='{request.Number.ReservationId}', ";

                            if (allBookedNumbers.Any())
                            {
                                var record = allBookedNumbers.First();
                                debugInfo += $"Found record but criteria failed: " +
                                    $"ReservationStatus={record.ReservationStatus} (expected={(int)ReservationType.initial}), " +
                                    $"BookingExpiryDate={record.BookingExpiryDate} (now={DateTime.Now}), " +
                                    $"BookedNumber='{record.BookedNumber}', " +
                                    $"RegId={record.RegId}";
                            }
                            else
                            {
                                debugInfo += "No records found with this NumberBookingCode";
                            }

                            LP.WSC.Core.Logs.Logs.Information($"Booked_Numbers lookup failed: {debugInfo}", "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.BookedNumberLookupFailed].Result;
                            return response;
                        }

                        // 3. Validate MSISDN matches (normalize identifier to handle multiple formats)
                        string normalizedIdentifier = CommonUtilites.AddCountryCodeToMSISDN(request.Number.Identifier);
                        if (bookedNumber.BookedNumber != normalizedIdentifier)
                        {
                            string errorDetails = $"MSISDN mismatch: " +
                                $"Expected='{bookedNumber.BookedNumber}', " +
                                $"Received='{request.Number.Identifier}' (normalized='{normalizedIdentifier}'), " +
                                $"ReservationId='{request.Number.ReservationId}'";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return response;
                        }

                        // 4. Check for duplicate order
                        var existingOrder = db.TygoOrders.FirstOrDefault(x =>
                            x.BookedNumberID == bookedNumber.ID &&
                            x.OrderStatus == 1); // Pending

                        if (existingOrder != null)
                        {
                            string errorDetails = $"Duplicate order found: " +
                                $"ExistingOrderId='{existingOrder.VirginOrderId}', " +
                                $"BookedNumberID={bookedNumber.ID}, " +
                                $"ReservationId='{request.Number.ReservationId}', " +
                                $"OrderStatus={existingOrder.OrderStatus}, " +
                                $"CreatedAt={existingOrder.CreatedAt}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DuplicateOrder].Result;
                            return response;
                        }

                        // 4.5. Check if email already exists in Registration table (recurring customer)
                        // If email exists, we'll skip eligibility check and CRM call, and link to existing Registration
                        Registration existingRegistrationByEmail = db.Registration.FirstOrDefault(x => 
                            !string.IsNullOrEmpty(x.Email) && 
                            x.Email.Equals(request.Customer.Email, StringComparison.OrdinalIgnoreCase));
                        
                        bool isRecurringCustomer = existingRegistrationByEmail != null;

                        // 5. Get Registration record
                        Registration registration = db.Registration.FirstOrDefault(x => x.ID == bookedNumber.RegId);
                        if (registration == null)
                        {
                            string errorDetails = $"Registration record not found: " +
                                $"RegId={bookedNumber.RegId}, " +
                                $"BookedNumberID={bookedNumber.ID}, " +
                                $"ReservationId='{request.Number.ReservationId}'";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                            return response;
                        }

                        int parentRegId = registration.ID;  // Device holder / parent - used for Access and CustomerAgeRange

                        // 1.7. Validate customer eligibility from database (defense in depth)
                        if (registration != null)
                        {
                            // Check if eligibility record exists
                            if (registration.CustomerEligibililty == null)
                            {
                                string errorDetails = $"PlaceOrder validation failed - Customer eligibility not checked. Please call CheckEligibility first";
                                LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                response.Response.ErrorMessage = "Customer eligibility check required. Please call CheckEligibility first.";
                                return response;
                            }
                            
                            // Check if customer is eligible
                            if (registration.CustomerEligibililty.IsEligibile != true)
                            {
                                string errorDetails = $"PlaceOrder validation failed - Customer eligibility check failed. Please call customer eligibility again: " +
                                    $"IsEligibile={registration.CustomerEligibililty.IsEligibile}";
                                LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                response.Response.ErrorMessage = "Customer eligibility check failed. Please call CheckEligibility first.";
                                return response;
                            }

                            // Validate that national ID fields match the values used in CheckEligibility
                            var validationResult = ValidateNationalIdMatch(
                                request.Nationality.Id,
                                request.Nationality.IdType,
                                request.Nationality.CountryId,
                                registration.CustomerEligibililty);

                            if (!validationResult.IsValid)
                            {
                                // Log detailed error for internal debugging (includes sensitive data for troubleshooting)
                                string errorDetails = $"PlaceOrder validation failed - National ID mismatch: {validationResult.ErrorMessage}. " +
                                    $"Request values - IDNumber: '{request.Nationality.Id}', IDType: '{request.Nationality.IdType}', CountryId: '{request.Nationality.CountryId}'. " +
                                    $"Stored values - IDNumber: '{registration.CustomerEligibililty.IDNumber}', IDType: '{registration.CustomerEligibililty.IDType}', NationalityID: '{registration.CustomerEligibililty.NationalityID}'";
                                LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                                
                                // Return generic error message without sensitive data
                                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                response.Response.ErrorMessage = "National ID validation failed. Please use the same national ID values that were used in the eligibility check.";
                                return response;
                            }
                        }

                        // 6. Handle recurring customer scenarios using helper function
                        string deviceId = registration.DeviceId;
                        var scenarioResult = RecurringCustomerScenarioHelper.HandleRecurringCustomerScenario(
                            deviceId,
                            request.Customer.Email,
                            registration,
                            existingRegistrationByEmail,
                            bookedNumber);

                        // log the scenerio result for debugging
                        string scenarioLogDetails = $"RecurringCustomerScenarioHelper result: " +
                            $"DeviceId='{deviceId}', " +
                            $"Email='{request.Customer.Email}', " +
                            $"RegId={registration.ID}, " +
                            $"ExistingRegistrationByEmailId={(existingRegistrationByEmail != null ? existingRegistrationByEmail.ID.ToString() : "null")}, " +
                            $"ChildAccountCreated={scenarioResult.ChildAccountCreated}, " +
                            $"ShouldLinkToExistingRegistration={scenarioResult.ShouldLinkToExistingRegistration}, " +
                            $"LinkedRegistrationId={(scenarioResult.LinkedRegistration != null ? scenarioResult.LinkedRegistration.ID.ToString() : "null")}, " +
                            $"IsBlocked={scenarioResult.IsBlocked}, " +
                            $"ErrorResponseCode={scenarioResult.ErrorResponseCode}";
                        LP.WSC.Core.Logs.Logs.Information(scenarioLogDetails, "PlaceOrder", null);

                        // Handle blocked scenario (Scenario 3)
                        if (scenarioResult.IsBlocked)
                        {
                            response.Response = (new ValidationMsg())[scenarioResult.ErrorResponseCode.Value].Result;
                            response.Response.ErrorMessage = scenarioResult.ErrorMessage;
                            return response;
                        }

                        // Handle error from child account creation
                        if (scenarioResult.ErrorResponseCode.HasValue)
                        {
                            response.Response = (new ValidationMsg())[scenarioResult.ErrorResponseCode.Value].Result;
                            response.Response.ErrorMessage = scenarioResult.ErrorMessage;
                            return response;
                        }

                        // Scenario 1 and 2: Create new Registration record (without device-id) for child account
                        if ((scenarioResult.Scenario == RecurringCustomerScenarioResult.ScenarioType.Scenario1 || 
                             scenarioResult.Scenario == RecurringCustomerScenarioResult.ScenarioType.Scenario2) &&
                            scenarioResult.ChildAccountCreated)
                        {
                            // Create new Registration record for child account (no device-id, linked via CustomerID)
                            Registration newChildRegistration = new Registration()
                            {
                                DateTime = DateTime.Now,
                                AccountStatus = (int)DataContracts.StatusCode.RegisteredInWSC,
                                IsActive = true,
                                DeviceId = null, // No device-id for child accounts
                                ProductCode = "1",
                                IsLoggedin = false,
                                IsEmailValidated = request.Customer.EmailVerified,
                                IsEmailVerified = request.Customer.EmailVerified,
                                WeightDeliveryQueue = 0,
                                IsDealerReg = false,
                                Email = request.Customer.Email,
                                IDNumber = request.Nationality.Id,
                                IDType = int.Parse(request.Nationality.IdType),
                                PrimaryMSISDN = request.Customer.ContactNumber,
                                ChannelID = "TYGO",
                                CustomerID = scenarioResult.ParentCustomerID ?? registration.CustomerID, // Same CustomerID as parent
                                AccountNumber = null // NULL for child registrations (per CSV pattern)
                            };

                            db.Registration.Add(newChildRegistration);
                            db.SaveChanges();

                            // Link bookedNumber to the new child registration
                            bookedNumber.RegId = newChildRegistration.ID;
                            // Ensure CRMAccountID is set (it was set in helper, but ensure it's persisted)
                            if (!string.IsNullOrEmpty(scenarioResult.ChildAccountNo))
                            {
                                bookedNumber.CRMAccountID = scenarioResult.ChildAccountNo;
                            }
                            registration = newChildRegistration;

                            // Create Access record so parent can see/manage child number (family convention)
                            var access = new Access
                            {
                                RegID = parentRegId,
                                BookedNumberID = bookedNumber.ID,
                                AccessTypeID = 1,
                                TagName = "child-diffEmail"
                            };
                            db.Access.Add(access);

                            var customerAgeRange = new CustomerAgeRange
                            {
                                MainRegId = parentRegId,
                                SubRegId = newChildRegistration.ID,
                                BookedNumberId = bookedNumber.ID,
                                AgeRangeId = 2,
                                TagName = "child-diffEmail",
                                CreationDate = DateTime.Now
                            };
                            db.CustomerAgeRange.Add(customerAgeRange);

                            LP.WSC.Core.Logs.Logs.Information(
                                $"Created new Registration record for child account ({scenarioResult.Scenario}): " +
                                $"Email='{request.Customer.Email}', " +
                                $"NewRegId={newChildRegistration.ID}, " +
                                $"CustomerID='{scenarioResult.ParentCustomerID ?? registration.CustomerID}', " +
                                $"AccountNumber=NULL (child registration), " +
                                $"CRMAccountID='{bookedNumber.CRMAccountID}', " +
                                $"BookedNumberID={bookedNumber.ID}",
                                "PlaceOrder", null);
                        }
                        // Link to existing registration if needed (for other scenarios)
                        else if (scenarioResult.ShouldLinkToExistingRegistration && scenarioResult.LinkedRegistration != null)
                        {
                            bookedNumber.RegId = scenarioResult.LinkedRegistration.ID;
                            registration = scenarioResult.LinkedRegistration;

                            // Create Access record - parent can see/manage child number
                            var access = new Access
                            {
                                RegID = parentRegId,
                                BookedNumberID = bookedNumber.ID,
                                AccessTypeID = 1,
                                TagName = "child-diffEmail"
                            };
                            db.Access.Add(access);

                            var customerAgeRange = new CustomerAgeRange
                            {
                                MainRegId = parentRegId,
                                SubRegId = scenarioResult.LinkedRegistration.ID,
                                BookedNumberId = bookedNumber.ID,
                                AgeRangeId = 2,
                                TagName = "child-diffEmail",
                                CreationDate = DateTime.Now
                            };
                            db.CustomerAgeRange.Add(customerAgeRange);
                        }
                        // Same registration, second order (parent or child adding another number) - Create CustomerAgeRange only
                        // Do NOT create for Scenario None (first-time parent) - avoids cyclic self-reference
                        else if (bookedNumber.RegId == parentRegId &&
                                 !scenarioResult.ChildAccountCreated &&
                                 !scenarioResult.ShouldLinkToExistingRegistration &&
                                 scenarioResult.Scenario == RecurringCustomerScenarioResult.ScenarioType.Scenario2)
                        {
                            var customerAgeRange = new CustomerAgeRange
                            {
                                MainRegId = parentRegId,
                                SubRegId = parentRegId,
                                BookedNumberId = bookedNumber.ID,
                                AgeRangeId = 2,
                                TagName = "child-sameEmail",
                                CreationDate = DateTime.Now
                            };
                            db.CustomerAgeRange.Add(customerAgeRange);
                        }

                        // 6.5. Update Registration with customer data (skip for recurring customers and newly created child registrations)
                        isRecurringCustomer = existingRegistrationByEmail != null;
                        // Skip registration updates for newly created child registrations (Scenario 1 and 2)
                        bool isNewChildRegistration = scenarioResult.ShouldCreateNewRegistration || 
                            (scenarioResult.Scenario == RecurringCustomerScenarioResult.ScenarioType.Scenario1 && 
                             scenarioResult.ChildAccountCreated) ||
                            (scenarioResult.Scenario == RecurringCustomerScenarioResult.ScenarioType.Scenario2 && 
                             scenarioResult.ChildAccountCreated);
                        
                        if (!isRecurringCustomer && !isNewChildRegistration)
                        {
                            registration.Email = request.Customer.Email;
                            registration.IDNumber = request.Nationality.Id;
                            registration.IDType = int.Parse(request.Nationality.IdType);
                            registration.PrimaryMSISDN = request.Customer.ContactNumber;
                            registration.IsEmailValidated = request.Customer.EmailVerified;
                            registration.IsEmailVerified = request.Customer.EmailVerified;
                            registration.ChannelID = "TYGO";
                            registration.IsActive = true;
                            registration.AccountStatus = (int)DataContracts.StatusCode.RegisteredInWSC; // Value 2
                        }

                        // Track if we have existing CRM data (for skipping AddCustomer call)
                        bool hasExistingCrmData = scenarioResult.ChildAccountCreated || 
                            (isRecurringCustomer && !string.IsNullOrEmpty(registration.CustomerID) && 
                             !string.IsNullOrEmpty(registration.AccountNumber));
                        

                        // 7. Create CRM Account if needed (skip for recurring customers with existing CRM data)
                        if (!isRecurringCustomer && string.IsNullOrEmpty(registration.CustomerID))
                        {
                            try
                            {
                                AddCustomerResponse crmResponse = CRMWrapper.AddCusomer(new AddCustomerRequest
                                {
                                    emailaddress = request.Customer.Email
                                });

                                // Handle CRMResponseCode = 1 (customer already exists)
                                if (crmResponse.CRMResponseCode == 1)
                                {
                                    // Customer exists in CRM - try to create child account if ContactId is available
                                    if (crmResponse.Data != null && !string.IsNullOrEmpty(crmResponse.Data.ContactId))
                                    {
                                        try
                                        {
                                            AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() 
                                            { 
                                                EmailAddress = request.Customer.Email, 
                                                ContactID = Convert.ToInt32(crmResponse.Data.ContactId) 
                                            });
                                            
                                            if (AddAccounts.StatusCode == (int)CRMEnums.CRM_Response.Success && 
                                                AddAccounts.Data != null && 
                                                !string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                                            {
                                                registration.CustomerID = crmResponse.Data.ContactId;
                                                registration.AccountNumber = crmResponse.Data.AccountNo;
                                                bookedNumber.CRMAccountID = AddAccounts.Data.AccountNo;
                                                LP.WSC.Core.Logs.Logs.Information(
                                                    $"Customer exists in CRM, child account created: " +
                                                    $"Email='{request.Customer.Email}', " +
                                                    $"ChildAccountNo='{AddAccounts.Data.AccountNo}', " +
                                                    $"CustomerID='{crmResponse.Data.ContactId}', " +
                                                    $"RegId={registration.ID}",
                                                    "PlaceOrder", null);
                                            }
                                            else
                                            {
                                                // AddAccounts failed - email cannot be used
                                                string errorDetails = $"CRM AddAccounts failed after AddCustomer returned existing customer: " +
                                                    $"Email='{request.Customer.Email}', " +
                                                    $"StatusCode={AddAccounts.StatusCode}, " +
                                                    $"CRMResponseCode={AddAccounts.CRMResponseCode}, " +
                                                    $"Status='{AddAccounts.Status}', " +
                                                    $"Message='{AddAccounts.Message}', " +
                                                    $"RegId={registration.ID}";
                                                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccounts in PlaceOrder",
                                                    "Email=" + request.Customer.Email,
                                                    errorDetails);
                                                
                                                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                                response.Response.ErrorMessage = "Unable to create account with this email address. Please use a different email address.";
                                                return response;
                                            }
                                        }
                                        catch (Exception addAccountsEx)
                                        {
                                            LP.WSC.Core.Logs.Logs.Error(addAccountsEx, 
                                                $"CRM AddAccounts exception after AddCustomer returned existing customer: " +
                                                $"Email='{request.Customer.Email}', " +
                                                $"RegId={registration.ID}");
                                            
                                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                            response.Response.ErrorMessage = "Unable to create account with this email address. Please use a different email address.";
                                            return response;
                                        }
                                    }
                                    else
                                    {
                                        // Customer exists but no ContactId available - cannot proceed
                                        LP.WSC.Core.Logs.Logs.Information(
                                            $"Customer already exists in CRM but ContactId not available: " +
                                            $"Email='{request.Customer.Email}', " +
                                            $"StatusCode={crmResponse.StatusCode}, " +
                                            $"CRMResponseCode={crmResponse.CRMResponseCode}, " +
                                            $"RegId={registration.ID}",
                                            "PlaceOrder", null);
                                        
                                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                        response.Response.ErrorMessage = "Unable to create account with this email address. Please use a different email address.";
                                        return response;
                                    }
                                }
                                else if (crmResponse.StatusCode == (int)CRMEnums.CRM_Response.Success &&
                                    crmResponse.Data != null &&
                                    !string.IsNullOrEmpty(crmResponse.Data.ContactId) &&
                                    !string.IsNullOrEmpty(crmResponse.Data.AccountNo))
                                {
                                    // Success - update Registration with CRM data
                                    registration.CustomerID = crmResponse.Data.ContactId;
                                    registration.AccountNumber = crmResponse.Data.AccountNo;
                                    // Update bookedNumber.CRMAccountID for new customers
                                    bookedNumber.CRMAccountID = crmResponse.Data.AccountNo;
                                    
                                    LP.WSC.Core.Logs.Logs.Information(
                                        $"New customer CRM account created successfully: " +
                                        $"Email='{request.Customer.Email}', " +
                                        $"AccountNo='{crmResponse.Data.AccountNo}', " +
                                        $"CustomerID='{crmResponse.Data.ContactId}', " +
                                        $"RegId={registration.ID}, " +
                                        $"CRMAccountID set in bookedNumber",
                                        "PlaceOrder", null);
                                }
                                else
                                {
                                    // Other CRM errors - log but don't fail the order
                                    string errorDetails = $"CRM AddCustomer returned unexpected response: " +
                                        $"Email='{request.Customer.Email}', " +
                                        $"StatusCode={crmResponse.StatusCode}, " +
                                        $"CRMResponseCode={crmResponse.CRMResponseCode}, " +
                                        $"Status='{crmResponse.Status}', " +
                                        $"HasData={crmResponse.Data != null}, " +
                                        $"ContactId='{crmResponse.Data?.ContactId}', " +
                                        $"AccountNo='{crmResponse.Data?.AccountNo}', " +
                                        $"RegId={registration.ID}";
                                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCustomer in PlaceOrder",
                                        "Email=" + request.Customer.Email,
                                        errorDetails);
                                    // Continue without CRM integration for now
                                }
                            }
                            catch (Exception crmEx)
                            {
                                // Log CRM exception but continue - order should not fail due to CRM issues
                                LP.WSC.Core.Logs.Logs.Error(crmEx, 
                                    $"CRM AddCustomer exception in PlaceOrder: " +
                                    $"Email='{request.Customer.Email}', " +
                                    $"RegId={registration.ID}");
                                // Continue without CRM integration
                            }
                        }

                        // 8. Update Booked_Numbers with customer data
                        bookedNumber.Name = request.Customer.Name;
                        bookedNumber.Email = request.Customer.Email;
                        bookedNumber.CurrentMSISDN = request.Customer.ContactNumber;
                        bookedNumber.IDNumber = request.Nationality.Id;
                        // Removed IDType and Nationality assignment to avoid FK constraint violations
                        // These values will be stored in TygoOrder instead (see step 15)
                        // bookedNumber.IDType = int.Parse(request.Nationality.IdType);
                        // bookedNumber.Nationality = request.Nationality.CountryId;

                        // 8.5. Extend number reservation before creating order
                        // This ensures both BookingExpiryDate and TygoOrder.ExpiresAt are set to the extended value
                        try
                        {
                            string extendReservationType = string.Empty;
                            DateTime extendedExpiryDate;

                            // Determine which reservation period to use based on account status
                            // After account creation (has email and password)
                            if (!string.IsNullOrEmpty(registration.Email) && !string.IsNullOrEmpty(registration.Password))
                            {
                                extendReservationType = GetTygoConfiguration("ReservationPeriodAfterAccountCreation", db);
                            }
                            // Before account creation
                            else
                            {
                                extendReservationType = GetTygoConfiguration("ReservationPeriodBeforeAccountCreation", db);
                            }

                            if (!string.IsNullOrEmpty(extendReservationType))
                            {
                                extendedExpiryDate = CalculateReservationExpiry(extendReservationType);
                                bookedNumber.BookingExpiryDate = extendedExpiryDate;
                            }
                            else
                            {
                                // If configuration is missing, log warning but continue with existing expiry
                                LP.WSC.Core.Logs.Logs.Information(
                                    $"TygoConfiguration for reservation period not found. Using existing BookingExpiryDate.",
                                    "PlaceOrder",
                                    null);
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log error but continue - order creation should not fail if extension fails
                            LP.WSC.Core.Logs.Logs.Error(new Exception($"Failed to extend reservation in PlaceOrder: {ex.Message}", ex), null);
                        }

                        // 9. Get Plan Pricing
                        // Use GetPredefinedPlans with ChannelID and Promotion (same pattern as GetPlans API)
                        string productCode = "1";
                        int planId = int.Parse(request.PlanId);

                        PredefinedPlan planDetails = null;
                        ResultCode resultCode;

                        // Get PromotionID from config (same as TygoPlans.cs)
                        int promotionId = Convert.ToInt32(ConfigurationManager.AppSettings["PromotionID"]);

                        // Use GetPredefinedPlans with ServiceRequest (reusing pattern from TygoPlans.cs)
                        using (POPlanServices planService = new POPlanServices())
                        {
                            PromotionRequest promotionRequest = new PromotionRequest();
                            promotionRequest.PromotionId = promotionId;

                            ServiceRequest serviceRequest = new ServiceRequest
                            {
                                ProductCode = int.Parse(productCode),
                                ChannelID = 5, // Channel -> Tygo (same as GetPlans)
                                Promotion = promotionRequest
                            };

                            // Log ServiceRequest being sent to SRE for debugging
                            string serviceRequestJson = JsonConvert.SerializeObject(serviceRequest, Formatting.Indented);
                            string sreRequestDetails = $"SRE ServiceRequest Details:\n" +
                                $"PlanId='{request.PlanId}', " +
                                $"ProductCode='{productCode}', " +
                                $"ChannelID=5, " +
                                $"PromotionId={promotionId}, " +
                                $"RegId={registration.ID}\n" +
                                $"ServiceRequest JSON:\n{serviceRequestJson}";
                            LP.WSC.Core.Logs.Logs.Information(sreRequestDetails, "PlaceOrder", null);

                            List<PredefinedPlan> plans = planService.GetPredefinedPlans(serviceRequest, out resultCode);

                            // Find the specific plan by ID
                            if (plans != null && resultCode.ErrorCode == "000")
                            {
                                planDetails = plans.FirstOrDefault(p => p.Id == planId);
                            }
                        }

                        if (planDetails == null || resultCode.ErrorCode != "000")
                        {
                            string errorDetails = $"POPlanServices.GetPredefinedPlans failed: " +
                                $"PlanId='{request.PlanId}', " +
                                $"ProductCode='{productCode}', " +
                                $"Id={planId}, " +
                                $"ErrorCode='{resultCode?.ErrorCode}', " +
                                $"Message='{resultCode?.Message}', " +
                                $"PlanDetails={planDetails != null}, " +
                                $"PlanFound={planDetails != null}, " +
                                $"RegId={registration.ID}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "PlaceOrder", null);
                            response.Response = (new ValidationMsg())[ResponseCode.UnableToCallInternalService].Result;
                            return response;
                        }

                        // 10. Calculate fees
                        var fees = CalculateOrderFees(planDetails, bookedNumber.VanityLevelId ?? 0, db);
                        decimal totalAmount = fees.First(f => f.Id == 5).Value;

                        // 11. Create NEW UserSelectedPlan record (1-to-many relationship)
                        // Always create new record for each order, even for recurring customers
                        string serviceIds = string.Join(",", planDetails.ServiceList.Select(s => s.Id));

                        UserSelectedPlan userSelectedPlan = new UserSelectedPlan
                        {
                            RegId = registration.ID,
                            BookedNumberId = bookedNumber.ID,
                            SubscriptionTypeIDs = serviceIds,
                            ProductCode = productCode,
                            CreationDate = DateTime.Now
                        };
                        db.UserSelectedPlan.Add(userSelectedPlan);
                        db.SaveChanges(); // Save to get userSelectedPlan.ID for TygoOrder linking

                        // 12. Create ESimDetails Record
                        // Removed eSIM invalidation logic - each order creates its own eSIM record
                        // Existing eSIM records remain valid for other connections (family account support)

                        // Create new ESimDetails
                        ESimDetails eSimDetails = new ESimDetails
                        {
                            RegID = registration.ID,
                            BookedNumberID = bookedNumber.ID,
                            IsESIM = true,
                            IsValid = true
                        };
                        db.ESimDetails.Add(eSimDetails);
                        db.SaveChanges(); // Save to get ESimDetails.ID

                        // 13. Generate OTP using CAS SendOTP
                        // Normalize contact number to ensure it has country code
                        string normalizedContactNumber = CommonUtilites.AddCountryCodeToMSISDN(request.Customer.ContactNumber);
                        string otpReferenceNo = null;

                        try
                        {
                            using (ActivationServiceClient client = new ActivationServiceClient())
                            {
                                OTPRequest oOTPRequest = new OTPRequest();
                                oOTPRequest.MSISDN = normalizedContactNumber;
                                oOTPRequest.idNumber = request.Nationality.Id;
                                oOTPRequest.DealerCode = "tygo";
                                oOTPRequest.IsPortInActivation = false;
                                oOTPRequest.IsPortInActivationSpecified = true;  // ADD THIS
                                oOTPRequest.Topup = "0";
                                oOTPRequest.SubscriptionTypeId = 55;
                                oOTPRequest.SubscriptionTypeIdSpecified = true;  // ADD THIS
                                oOTPRequest.BrandId = 2;
                                oOTPRequest.BrandIdSpecified = true;  // ADD THIS
                                oOTPRequest.OTPType = 1;
                                oOTPRequest.OTPTypeSpecified = true;  // ADD THIS

                                var oRequest = client.SendOTP(oOTPRequest);
                                if (oRequest.isValid && !string.IsNullOrEmpty(oRequest.ReferenceNo))
                                {
                                    otpReferenceNo = oRequest.ReferenceNo;
                                }
                                else
                                {
                                    string responseDetails = $"CAS SendOTP returned invalid response - " +
                                        $"isValid={oRequest?.isValid}, " +
                                        $"ReferenceNo={(string.IsNullOrEmpty(oRequest?.ReferenceNo) ? "empty" : oRequest.ReferenceNo)}, " +
                                        $"responseMessage={oRequest?.responseMessage ?? "N/A"}";
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Tygo-PlaceOrder-SendOTP", responseDetails, null);
                                    throw new Exception("CAS SendOTP returned invalid response or empty ReferenceNo");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string errorDetails = $"CAS SendOTP failed - " +
                                $"MSISDN={normalizedContactNumber}, " +
                                $"idNumber={request?.Nationality?.Id ?? "N/A"}, " +
                                $"DealerCode=tygo, " +
                                $"BrandId=2, " +
                                $"SubscriptionTypeId=55, " +
                                $"OTPType=1, " +
                                $"ErrorMessage={ex.Message}, " +
                                $"InnerException={ex.InnerException?.Message ?? "N/A"}";
                            LP.WSC.Core.Logs.Logs.IntegrationError("Tygo-PlaceOrder-SendOTP", errorDetails, ex);
                            throw new Exception($"Failed to send OTP via CAS: {ex.Message}", ex);
                        }

                        // 14. Generate Order IDs
                        var orderIds = TygoOrderIdGenerator.GenerateAllOrderIds();

                        // 15. Create TygoOrders Record
                        TygoOrders tygoOrder = new TygoOrders
                        {
                            VirginOrderId = orderIds.VirginOrderId,
                            VirginCheckoutId = orderIds.VirginCheckoutId,
                            RegID = registration.ID,
                            BookedNumberID = bookedNumber.ID,
                            ESimDetailsID = eSimDetails.ID,
                            OtpID = null, // No longer using OTP table
                            UserSelectedPlanID = userSelectedPlan.ID, // Link to specific plan record
                            OrderStatus = 1, // Pending
                            PlanID = request.PlanId,
                            SimTypeId = request.SimType,
                            ExpiresAt = bookedNumber.BookingExpiryDate.Value,
                            FeesJson = JsonConvert.SerializeObject(fees),
                            TotalAmount = totalAmount,
                            IDType = !string.IsNullOrEmpty(request.Nationality.IdType) ? int.Parse(request.Nationality.IdType) : (int?)null,
                            Nationality = request.Nationality.CountryId > 0 ? (int?)request.Nationality.CountryId : null,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                            IsOtpVerified = false, // OTP not yet verified
                            OtpReferenceNo = otpReferenceNo, // Store CAS ReferenceNo for lookup
                            OtpResendCount = 0, // Initialize resend counter (initial OTP doesn't count as resend)
                            OtpValidationAttempts = 0 // Initialize validation attempts counter
                        };
                        db.TygoOrders.Add(tygoOrder);

                        // 16. Save all changes
                        db.SaveChanges();
                        transaction.Commit();

                        // 17. Build Response
                        response.VirginOrderId = orderIds.VirginOrderId;
                        response.VirginCheckoutId = orderIds.VirginCheckoutId;
                        response.CurrentState = "PENDING";
                        response.SimTypeId = request.SimType;
                        response.ExpiresAt = bookedNumber.BookingExpiryDate.Value;
                        response.Fees = fees;
                        response.Otp = new TygoOtp
                        {
                            Id = otpReferenceNo, // Return ReferenceNo from CAS
                            OtpFor = normalizedContactNumber
                        };
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                        // Note: Reservation extension is now done before creating TygoOrder (step 8.5)
                        // This ensures both BookingExpiryDate and TygoOrder.ExpiresAt are set to the extended value
                        // Note: CAS handles SMS sending, no need to call SendOtpSmsNotification
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        string errorDetails = $"PlaceOrder operation failed: " +
                            $"ReservationId='{request?.Number?.ReservationId}', " +
                            $"Identifier='{request?.Number?.Identifier}', " +
                            $"Email='{request?.Customer?.Email}', " +
                            $"PlanId='{request?.PlanId}', " +
                            $"Exception={ex.Message}, " +
                            $"StackTrace={ex.StackTrace}";
                        LP.WSC.Core.Logs.Logs.Error(new Exception(errorDetails, ex), null);
                        response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    }
                }
            }

            return response;
        }

        #endregion

        #region VerifyOrderOtp

        /// <summary>
        /// Verifies OTP code for order confirmation
        /// </summary>
        /// <param name="request">OTP verification request</param>
        /// <returns>OTP verification response</returns>
        public VerifyOrderOtpResponse VerifyOrderOtp(VerifyOrderOtpRequest request)
        {
            VerifyOrderOtpResponse response = new VerifyOrderOtpResponse();
            
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        // 1. Validate request parameters
                        if (request == null || request.Code == null || string.IsNullOrEmpty(request.OtpId))
                        {
                            string errorDetails = $"VerifyOrderOtp validation failed - Missing required objects: " +
                                $"request={request != null}, " +
                                $"request.Code={request?.Code != null}, " +
                                $"request.OtpId={request?.OtpId != null}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                            return response;
                        }
                        // 2. Find order by ReferenceNo stored in OtpReferenceNo field
                        // Note: OtpReferenceNo field needs to be added to TygoOrders table via database migration
                        var tygoOrder = db.TygoOrders.Where(x => x.OtpReferenceNo == request.OtpId)
                            .FirstOrDefault();

                        if (tygoOrder == null)
                        {
                            string errorDetails = $"No matching order found for ReferenceNo: " +
                                $"OtpId={request?.OtpId}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                            response.Response.ErrorMessage = "Order not found for the provided OTP reference";
                            return response;
                        }

                        // 3. Check if reservation has expired
                        // Expired reservations cannot verify OTP against the order
                        // This prevents customers from proceeding with expired bookings
                        if (tygoOrder.ExpiresAt < DateTime.Now)
                        {
                            string errorDetails = $"Cannot verify OTP. Reservation has expired. " +
                                        $"OtpId={request?.OtpId}, " +
                                        $"VirginOrderId={tygoOrder.VirginOrderId}, " +
                                        $"ExpiresAt={tygoOrder.ExpiresAt}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Cannot verify OTP. Reservation has expired.";
                            return response;
                        }

                        //4. Check if order has been cancelled due to OTP limits
                        if (tygoOrder.OrderStatus == OrderStatus.Cancelled)
                        {
                            string errorDetails = $"Cannot verify OTP. Order has been cancelled. " +
                                        $"VirginOrderId={tygoOrder.VirginOrderId}, " +
                                        $"OrderStatus={tygoOrder.OrderStatus}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Maximum OTP retry limit reached. Please start a new order.";
                            return response;
                        }

                        //4.1. Check if OTP was already verified
                        // Prevent resend after verification to maintain security and prevent unnecessary OTP generation
                        if (tygoOrder.IsOtpVerified == true)
                        {
                            string errorDetails = $"Cannot verify OTP. OTP has already been verified. " +
                                        $"VirginOrderId={tygoOrder.VirginOrderId}, " +
                                        $"IsOtpVerified={tygoOrder.IsOtpVerified}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidOperationType].Result;
                            response.Response.ErrorMessage = "OTP has already been verified.";
                            return response;
                        }

                        //4.2. Check if validation attempt limit has been reached
                        // Only block validation if BOTH resend limit AND validation attempts are exhausted
                        if (tygoOrder.OtpValidationAttempts >= 3)
                        {
                            // Check if resends are still available
                            if (tygoOrder.OtpResendCount < 3)
                            {
                                string errorDetails = $"Maximum OTP validation attempts reached. Resends available. " +
                                            $"VirginOrderId={tygoOrder.VirginOrderId}, " +
                                            $"OtpValidationAttempts={tygoOrder.OtpValidationAttempts}, " +
                                            $"OtpResendCount={tygoOrder.OtpResendCount}";
                                LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                response.Response.ErrorMessage = "Maximum OTP validation attempts reached. Please request a new OTP.";
                                return response;
                            }
                            else
                            {
                                // Both resends and validation attempts exhausted, cancel the order
                                string errorDetails = $"Maximum OTP retry limit reached. Cancelling order. " +
                                            $"VirginOrderId={tygoOrder.VirginOrderId}, " +
                                            $"OtpValidationAttempts={tygoOrder.OtpValidationAttempts}, " +
                                            $"OtpResendCount={tygoOrder.OtpResendCount}";
                                LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                                
                                try
                                {
                                    CancelOrderDueToOtpLimitExceeded(tygoOrder, db);
                                }
                                catch (Exception cancelEx)
                                {
                                    LP.WSC.Core.Logs.Logs.Error(cancelEx, $"Failed to cancel order after OTP limit exceeded");
                                }
                                
                                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                response.Response.ErrorMessage = "Maximum OTP retry limit reached. Please start a new order.";
                                return response;
                            }
                        }

                        // 5. Increment validation attempt counter before validation
                        tygoOrder.OtpValidationAttempts += 1;
                        // Save the increment immediately to ensure it's persisted even if validation fails
                        db.SaveChanges();

                        // 6. If all steps have passed call CAS, Validate OTP using CAS ValidateOTP
                        bool isValid = false;
                        try
                        {
                            using (ActivationServiceClient client = new ActivationServiceClient())
                            {
                                var validateResponse = client.ValidateOTP(request.Code, request.OtpId, 1);
                                isValid = validateResponse.isValid;
                                
                                if (!isValid)
                                {
                                    string errorDetails = $"CAS ValidateOTP returned invalid: " +
                                        $"OtpId={request?.OtpId}, " +
                                        $"Code={request?.Code != null}, " +
                                        $"OTPType=1, " +
                                        $"OtpValidationAttempts={tygoOrder.OtpValidationAttempts}, " +
                                        $"OtpResendCount={tygoOrder.OtpResendCount}, " +
                                        $"responseMessage={validateResponse?.responseMessage ?? "N/A"}";
                                    LP.WSC.Core.Logs.Logs.Information(errorDetails, "VerifyOrderOtp", null);
                                    
                                    // Check if validation attempt limit has been reached after this failed attempt
                                    if (tygoOrder.OtpValidationAttempts >= 3)
                                    {
                                        // Check if resends are still available
                                        if (tygoOrder.OtpResendCount < 3)
                                        {
                                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                            response.Response.ErrorMessage = "Maximum OTP validation attempts reached. Please request a new OTP.";
                                            return response;
                                        }
                                        else
                                        {
                                            // All resends exhausted, cancel the order
                                            try
                                            {
                                                CancelOrderDueToOtpLimitExceeded(tygoOrder, db);
                                            }
                                            catch (Exception cancelEx)
                                            {
                                                LP.WSC.Core.Logs.Logs.Error(cancelEx, $"Failed to cancel order after OTP limit exceeded");
                                            }
                                            
                                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                            response.Response.ErrorMessage = "Maximum OTP retry limit reached. Please start a new order.";
                                            return response;
                                        }
                                    }
                                    else
                                    {
                                        // Still have attempts remaining, return invalid OTP error
                                        response.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                                        response.Response.ErrorMessage = "Invalid OTP code";
                                        return response;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string errorDetails = $"CAS ValidateOTP failed - " +
                                $"OtpId={request?.OtpId ?? "N/A"}, " +
                                $"Code={request?.Code != null}, " +
                                $"OTPType=1, " +
                                $"ErrorMessage={ex.Message}, " +
                                $"InnerException={ex.InnerException?.Message ?? "N/A"}";
                            LP.WSC.Core.Logs.Logs.IntegrationError("Tygo-VerifyOrderOtp-ValidateOTP", errorDetails, ex);
                            response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            response.Response.ErrorMessage = "Failed to validate OTP";
                            return response;
                        }

                        

                        // 7. Update IsOtpVerified based on CAS validation result (validation succeeded)
                        tygoOrder.IsOtpVerified = isValid;
                        db.SaveChanges(); // Save validation attempt count and verification status

                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    catch (Exception ex)
                    {
                        string errorDetails = $"VerifyOrderOtp operation failed: " +
                            $"VirginOrderId='{request?.OtpId}', " +
                            $"Code='{request?.Code}', " +
                            $"Exception={ex.Message}, " +
                            $"StackTrace={ex.StackTrace}";
                        LP.WSC.Core.Logs.Logs.Error(new Exception(errorDetails, ex), null);
                        response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
            }
            
            return response;
        }
        
        #endregion

        #region ResendOrderOtp
        
        /// <summary>
        /// Resends OTP code for order verification
        /// </summary>
        /// <param name="request">OTP resend request</param>
        /// <returns>OTP resend response with new OTP details</returns>
        public ResendOrderOtpResponse ResendOrderOtp(ResendOrderOtpRequest request)
        {
            ResendOrderOtpResponse response = new ResendOrderOtpResponse();
            
            try
            {
                //1. Endpoint accepts valid request payload
                if (request == null|| string.IsNullOrEmpty(request.VirginOrderId))
                {
                    string errorDetails = $"ResendOtp validation failed - Missing required objects: " +
                        $"request={request != null}, " +
                        $"request.VirginOrderId={request?.VirginOrderId != null}, ";
                    LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                    response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                    return response;
                }

                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        //2. Validates VirginOrderId exists and order allows OTP resend
                        if (!db.TygoOrders.Any(x => x.VirginOrderId == request.VirginOrderId))
                        {
                            string errorDetails = $"Invalid VirginOrderId" +
                                        $"request={request != null}, " +
                                        $"request.VirginOrderId={request?.VirginOrderId != null}, ";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                            return response;
                        }

                        //3. Prevents resend for completed / cancelled orders
                        var order = db.TygoOrders.Where(x => x.VirginOrderId == request.VirginOrderId)
                            .FirstOrDefault();
                        
                        //3.1. Check if order was cancelled due to OTP limits (before generic cancelled check)
                        if (order.OrderStatus == OrderStatus.Cancelled && order.OtpResendCount >= 3 && order.OtpValidationAttempts >= 3)
                        {
                            string errorDetails = $"Cannot resend OTP. Maximum OTP retry limit reached. " +
                                        $"VirginOrderId={request?.VirginOrderId}, " +
                                        $"OtpResendCount={order.OtpResendCount}, " +
                                        $"OtpValidationAttempts={order.OtpValidationAttempts}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Maximum OTP retry limit reached. Please start a new order.";
                            return response;
                        }
                        
                        if(order.OrderStatus == OrderStatus.Cancelled || order.OrderStatus == OrderStatus.Failed || order.OrderStatus == OrderStatus.PaymentConfirmed)
                        {
                            string errorDetails = $"Cannot resend OTP. Order status is completed or cancelled. " +
                                        $"request={request != null}, " +
                                        $"request.VirginOrderId={request?.VirginOrderId != null}, ";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidOperationType].Result;
                            response.Response.ErrorMessage = "Cannot resend OTP. Order status is completed or cancelled.";
                            return response;
                        }

                        //3.5. Check if order expiry date has passed
                        if (order.ExpiresAt < DateTime.Now)
                        {
                            string errorDetails = $"Cannot resend OTP. Order has expired. " +
                                        $"VirginOrderId={request?.VirginOrderId}, " +
                                        $"ExpiresAt={order.ExpiresAt}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Cannot resend OTP. Booking has expired.";
                            return response;
                        }

                        //3.6. Check if OTP was already verified
                        // Prevent resend after verification to maintain security and prevent unnecessary OTP generation
                        if (order.IsOtpVerified == true)
                        {
                            string errorDetails = $"Cannot resend OTP. OTP has already been verified. " +
                                        $"VirginOrderId={request?.VirginOrderId}, " +
                                        $"IsOtpVerified={order.IsOtpVerified}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.InvalidOperationType].Result;
                            response.Response.ErrorMessage = "OTP has already been verified. Cannot resend.";
                            return response;
                        }

                        //3.7. Check OTP resend limit (maximum 3 resends after place-order)
                        if (order.OtpResendCount >= 3)
                        {
                            string errorDetails = $"Maximum OTP resend limit reached. " +
                                        $"VirginOrderId={request?.VirginOrderId}, " +
                                        $"OtpResendCount={order.OtpResendCount}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Maximum OTP resend limit reached. Please start a new order.";
                            return response;
                        }

                        //4. Load Booked_Numbers navigation property if not already loaded
                        if (order.Booked_Numbers == null)
                        {
                            db.Entry(order).Reference(x => x.Booked_Numbers).Load();
                        }

                        if (order.Booked_Numbers == null || string.IsNullOrEmpty(order.Booked_Numbers.CurrentMSISDN))
                        {
                            string errorDetails = $"Booked_Numbers or CurrentMSISDN not found for order: " +
                                        $"VirginOrderId={request?.VirginOrderId}, " +
                                        $"BookedNumberID={order.BookedNumberID}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ResendOrderOtp", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            return response;
                        }

                        //5. Get MSISDN from Booked_Numbers.CurrentMSISDN (only source, no fallback)
                        // Normalize contact number from Booked_Numbers.CurrentMSISDN (ensures country code is present)
                        string contactNumber = CommonUtilites.AddCountryCodeToMSISDN(order.Booked_Numbers.CurrentMSISDN);
                        string email = order.Booked_Numbers.Email;

                        //6. Generate new OTP using CAS SendOTP
                        string newOtpReferenceNo = null;
                        try
                        {
                            using (ActivationServiceClient client = new ActivationServiceClient())
                            {
                                OTPRequest oOTPRequest = new OTPRequest();
                                oOTPRequest.MSISDN = contactNumber;
                                oOTPRequest.idNumber = order.Booked_Numbers.IDNumber;
                                oOTPRequest.DealerCode = "tygo";
                                oOTPRequest.IsPortInActivation = false;
                                oOTPRequest.IsPortInActivationSpecified = true;  // ADD THIS
                                oOTPRequest.Topup = "0";
                                oOTPRequest.SubscriptionTypeId = 55;
                                oOTPRequest.SubscriptionTypeIdSpecified = true;  // ADD THIS
                                oOTPRequest.BrandId = 2;
                                oOTPRequest.BrandIdSpecified = true;  // ADD THIS
                                oOTPRequest.OTPType = 1;
                                oOTPRequest.OTPTypeSpecified = true;  // ADD THIS

                                var oRequest = client.SendOTP(oOTPRequest);
                                if (oRequest.isValid && !string.IsNullOrEmpty(oRequest.ReferenceNo))
                                {
                                    newOtpReferenceNo = oRequest.ReferenceNo;
                                }
                                else
                                {
                                    string responseDetails = $"CAS SendOTP returned invalid response - " +
                                        $"isValid={oRequest?.isValid}, " +
                                        $"ReferenceNo={(string.IsNullOrEmpty(oRequest?.ReferenceNo) ? "empty" : oRequest.ReferenceNo)}, " +
                                        $"responseMessage={oRequest?.responseMessage ?? "N/A"}";
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Tygo-ResendOrderOtp-SendOTP", responseDetails, null);
                                    throw new Exception("CAS SendOTP returned invalid response or empty ReferenceNo");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string errorDetails = $"CAS SendOTP failed - " +
                                $"MSISDN={contactNumber}, " +
                                $"idNumber={order?.Booked_Numbers?.IDNumber ?? "N/A"}, " +
                                $"DealerCode=tygo, " +
                                $"BrandId=2, " +
                                $"SubscriptionTypeId=55, " +
                                $"OTPType=1, " +
                                $"ErrorMessage={ex.Message}, " +
                                $"InnerException={ex.InnerException?.Message ?? "N/A"}";
                            LP.WSC.Core.Logs.Logs.IntegrationError("Tygo-ResendOrderOtp-SendOTP", errorDetails, ex);
                            response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            response.Response.ErrorMessage = "Failed to resend OTP";
                            return response;
                        }

                        //7. Update TygoOrders with new ReferenceNo and reset verification status
                        order.OtpReferenceNo = newOtpReferenceNo;
                        order.IsOtpVerified = false; // Reset verification status when resending
                        order.OtpID = null; // No longer using OTP table
                        order.OtpResendCount += 1; // Increment resend counter
                        order.OtpValidationAttempts = 0; // Reset validation attempts for new OTP

                        db.SaveChanges();

                        //8. Returns new OTP details in response
                        response.Otp = new TygoOtp
                        {
                            Id = newOtpReferenceNo, // Return ReferenceNo from CAS
                            OtpFor = contactNumber
                        };
                        response.Message = "OTP resent successfully";
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                        //12. Logs resend attempts for security monitoring
                        Core.Logs.Logs.Information($"OTP Resend attempted. " +
                            $"VirginOrderId={request?.VirginOrderId}, "
                            , "ResendOrderOtp");
                    }
                    catch (Exception ex)
                    {
                        string errorDetails = $"ResendOtp operation failed: " +
                            $"VirginOrderId='{request?.VirginOrderId}', " +
                            $"Exception={ex.Message}, " +
                            $"StackTrace={ex.StackTrace}";
                        LP.WSC.Core.Logs.Logs.Error(new Exception(errorDetails, ex), null);
                        response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
            }
            
            return response;
        }
        
        #endregion

        #region ConfirmOrderPayment
        
        /// <summary>
        /// Confirms order payment and updates order status
        /// </summary>
        /// <param name="request">Payment confirmation request</param>
        /// <returns>Payment confirmation response</returns>
        public ConfirmOrderPaymentResponse ConfirmOrderPayment(ConfirmOrderPaymentRequest request)
        {
            ConfirmOrderPaymentResponse response = new ConfirmOrderPaymentResponse();
            
            using (WSCEntities db = new WSCEntities())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // 1. Validate request parameters
                        if (request == null)
                        {
                            string errorDetails = "ConfirmOrderPayment validation failed - Request is null";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                            response.Response.ErrorMessage = "Request cannot be null.";
                            return response;
                        }

                        if (string.IsNullOrEmpty(request.VirginOrderId))
                        {
                            string errorDetails = "ConfirmOrderPayment validation failed - VirginOrderId is null or empty";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                            response.Response.ErrorMessage = "VirginOrderId is required.";
                            return response;
                        }

                        // Validate PaymentStatus must be true
                        if (!request.PaymentStatus)
                        {
                            string errorDetails = $"ConfirmOrderPayment - PaymentStatus is false: VirginOrderId={request.VirginOrderId}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Payment confirmation requires PaymentStatus to be true.";
                            return response;
                        }

                        // 2. Find TygoOrders record by VirginOrderId
                        var tygoOrder = db.TygoOrders
                            .FirstOrDefault(x => x.VirginOrderId == request.VirginOrderId);

                        if (tygoOrder == null)
                        {
                            string errorDetails = $"ConfirmOrderPayment - Order not found: VirginOrderId={request.VirginOrderId}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                            response.Response.ErrorMessage = $"Order with VirginOrderId '{request.VirginOrderId}' not found.";
                            return response;
                        }

                        // 4. Validate order is in pending state
                        if (tygoOrder.OrderStatus != OrderStatus.Pending)
                        {
                            string errorDetails = $"ConfirmOrderPayment - Order not in pending state: " +
                                $"VirginOrderId={request.VirginOrderId}, " +
                                $"CurrentOrderStatus={tygoOrder.OrderStatus}, " +
                                $"ExpectedOrderStatus={OrderStatus.Pending}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            
                            string statusDescription = tygoOrder.OrderStatus == OrderStatus.PaymentConfirmed ? "already confirmed" :
                                                       tygoOrder.OrderStatus == OrderStatus.Cancelled ? "cancelled" :
                                                       tygoOrder.OrderStatus == OrderStatus.Activated ? "activated" :
                                                       tygoOrder.OrderStatus == OrderStatus.Failed ? "failed" : "in an invalid state";
                            
                            response.Response.ErrorMessage = $"Order is {statusDescription}. Only orders in pending state can be confirmed for payment.";
                            return response;
                        }

                        // 5. Validate OTP has been verified (check before amount validation)
                        if (!tygoOrder.IsOtpVerified.HasValue || !tygoOrder.IsOtpVerified.Value)
                        {
                            string errorDetails = $"ConfirmOrderPayment - OTP not verified: " +
                                $"VirginOrderId={request.VirginOrderId}, " +
                                $"IsOtpVerified={tygoOrder.IsOtpVerified}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "OTP must be verified before payment confirmation.";
                            return response;
                        }

                        // 7. Check for duplicate payment confirmation
                        if (tygoOrder.ServicePaymentID.HasValue)
                        {
                            string errorDetails = $"ConfirmOrderPayment - Duplicate payment confirmation attempt: " +
                                $"VirginOrderId={request.VirginOrderId}, " +
                                $"ExistingServicePaymentID={tygoOrder.ServicePaymentID}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DuplicateOrder].Result;
                            response.Response.ErrorMessage = "Payment has already been confirmed for this order.";
                            return response;
                        }

                        // 8. Verify payment amount matches order total (with tolerance for decimal comparison)
                        if (tygoOrder.TotalAmount.HasValue)
                        {
                            decimal amountDifference = Math.Abs(tygoOrder.TotalAmount.Value - request.Amount);
                            if (amountDifference > 0.01m) // Allow 0.01 tolerance for decimal precision
                            {
                                string errorDetails = $"ConfirmOrderPayment - Payment amount mismatch: " +
                                    $"VirginOrderId={request.VirginOrderId}, " +
                                    $"OrderTotalAmount={tygoOrder.TotalAmount.Value}, " +
                                    $"PaymentAmount={request.Amount}, " +
                                    $"Difference={amountDifference}";
                                LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                response.Response.ErrorMessage = $"Payment amount ({request.Amount}) does not match order total.";
                                return response;
                            }
                        }

                        // 9. Get MSISDN from Booked_Numbers
                        if (tygoOrder.Booked_Numbers == null)
                        {
                            db.Entry(tygoOrder).Reference(x => x.Booked_Numbers).Load();
                        }

                        if (tygoOrder.Booked_Numbers == null)
                        {
                            string errorDetails = $"ConfirmOrderPayment - Booked_Numbers not found: " +
                                $"VirginOrderId={request.VirginOrderId}, " +
                                $"BookedNumberID={tygoOrder.BookedNumberID}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Booked number information not found for this order.";
                            return response;
                        }

                        string msisdn = tygoOrder.Booked_Numbers.BookedNumber;
                        if (string.IsNullOrEmpty(msisdn))
                        {
                            string errorDetails = $"ConfirmOrderPayment - MSISDN is empty: " +
                                $"VirginOrderId={request.VirginOrderId}, " +
                                $"BookedNumberID={tygoOrder.BookedNumberID}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "MSISDN not found for this order.";
                            return response;
                        }

                        // 9.5. Validate reservation has not expired
                        if (tygoOrder.ExpiresAt < DateTime.Now ||
                            (tygoOrder.Booked_Numbers.BookingExpiryDate.HasValue &&
                             tygoOrder.Booked_Numbers.BookingExpiryDate.Value < DateTime.Now))
                        {
                            string errorDetails = $"ConfirmOrderPayment - Reservation expired: VirginOrderId={request.VirginOrderId}, ExpiresAt={tygoOrder.ExpiresAt}";
                            LP.WSC.Core.Logs.Logs.Information(errorDetails, "ConfirmOrderPayment", null);
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.Response.ErrorMessage = "Cannot confirm payment. Reservation has expired.";
                            return response;
                        }

                        // 10. Create ServicePayment record
                        ServicePayment servicePayment = new ServicePayment
                        {
                            MSISDN = msisdn,
                            CreationDate = DateTime.Now,
                            ServiceId = (int)Core.Utilites.Services.EsimPayment,
                            IsServiceDelivered = false,
                            IsConfirmed = request.PaymentStatus,
                            Amount = request.Amount,
                            RegId = tygoOrder.RegID,
                            OrderID = request.VirginOrderId,
                            PAYID = request.TygoTransactionId ?? request.TygoCheckoutId,
                            ChannelId = request.Source ?? "Tygo",
                            PaymentStatus = request.PaymentStatus ? 
                                (int)Core.Utilites.PaymentStatus.PaymentConfirmed : 
                                (int)Core.Utilites.PaymentStatus.PaymentError,
                            Status = request.PaymentStatus ? 1 : 0 // 1 = Success, 0 = Failed
                        };

                        db.ServicePayment.Add(servicePayment);
                        db.SaveChanges(); // Save to get ServicePayment.ID

                        // 10. Update TygoOrders with payment information
                        tygoOrder.TygoCheckoutId = request.TygoCheckoutId;
                        tygoOrder.TygoTransactionId = request.TygoTransactionId;
                        tygoOrder.TygoOrderId = request.TygoOrderId;
                        tygoOrder.ServicePaymentID = servicePayment.ID;
                        tygoOrder.PaymentEntityType = request.EntityType;
                        tygoOrder.PaymentDate = request.Date;
                        tygoOrder.UpdatedAt = DateTime.Now;

                        // Update order status based on payment status
                        if (request.PaymentStatus)
                        {
                            tygoOrder.OrderStatus = OrderStatus.PaymentConfirmed;
                            
                            // 10.5. Extend reservation period after successful payment confirmation
                            try
                            {
                                string extendReservationType = GetTygoConfiguration("ReservationPeriodAfterPayment", db);
                                
                                if (!string.IsNullOrEmpty(extendReservationType))
                                {
                                    DateTime extendedExpiryDate = CalculateReservationExpiry(extendReservationType);
                                    
                                    // Update BookingExpiryDate in Booked_Numbers
                                    if (tygoOrder.Booked_Numbers != null)
                                    {
                                        tygoOrder.Booked_Numbers.BookingExpiryDate = extendedExpiryDate;
                                    }
                                    
                                    // Update ExpiresAt in TygoOrders
                                    tygoOrder.ExpiresAt = extendedExpiryDate;
                                    
                                    // Log successful extension
                                    LP.WSC.Core.Logs.Logs.Information(
                                        $"Reservation extended after payment confirmation: " +
                                        $"VirginOrderId={request.VirginOrderId}, " +
                                        $"ExtendedExpiryDate={extendedExpiryDate}, " +
                                        $"ReservationPeriod={extendReservationType}",
                                        "ConfirmOrderPayment",
                                        null);
                                }
                                else
                                {
                                    // Log warning if configuration is missing but continue
                                    LP.WSC.Core.Logs.Logs.Information(
                                        $"ReservationPeriodAfterPayment configuration not found. Reservation not extended after payment.",
                                        "ConfirmOrderPayment",
                                        null);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log error but continue - payment confirmation should not fail if extension fails
                                LP.WSC.Core.Logs.Logs.Error(
                                    new Exception($"Failed to extend reservation after payment confirmation: {ex.Message}", ex),
                                    $"VirginOrderId={request?.VirginOrderId}");
                            }
                        }
                        else
                        {
                            tygoOrder.OrderStatus = OrderStatus.Failed;
                        }

                        db.SaveChanges();
                        transaction.Commit();

                        // 11. Log payment confirmation for audit
                        string auditLog = $"Payment confirmation processed: " +
                            $"VirginOrderId={request.VirginOrderId}, " +
                            $"TygoOrderId={request.TygoOrderId}, " +
                            $"Amount={request.Amount}, " +
                            $"PaymentStatus={request.PaymentStatus}, " +
                            $"ServicePaymentID={servicePayment.ID}, " +
                            $"OrderStatus={tygoOrder.OrderStatus}";
                        LP.WSC.Core.Logs.Logs.Information(auditLog, "ConfirmOrderPayment", null);

                        // 12. Build response
                        response.VirginOrderId = request.VirginOrderId;
                        response.TygoOrderId = request.TygoOrderId ?? tygoOrder.TygoOrderId;
                        response.IsConfirm = request.PaymentStatus;
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        string errorDetails = $"ConfirmOrderPayment exception: " +
                            $"VirginOrderId={request?.VirginOrderId}, " +
                            $"Error={ex.Message}, " +
                            $"StackTrace={ex.StackTrace}";
                        LP.WSC.Core.Logs.Logs.Error(ex, errorDetails);
                        response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                        response.Response.ErrorMessage = "An error occurred while processing payment confirmation.";
                    }
                }
            }
            
            return response;
        }
        
        #endregion

        #region CancelOrder
        
        /// <summary>
        /// Cancels an existing order and releases reserved resources
        /// </summary>
        /// <param name="request">Order cancellation request</param>
        /// <returns>Order cancellation response</returns>
        public CancelOrderResponse CancelOrder(CancelOrderRequest request)
        {
            CancelOrderResponse response = new CancelOrderResponse();

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (request == null || request.TygoOrderId == null)
                    {
                        string errorDetails = $"CancelOrder validation failed - Missing required fields: " +
                            $"request={request != null}, " +
                            $"request.ProviderOrderId={request?.TygoOrderId != null}";
                        LP.WSC.Core.Logs.Logs.Information(errorDetails, "CancelOrder", null);
                        response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                        return response;
                    }

                    // Find order by TygoOrderId
                    TygoOrders existingOrder = db.TygoOrders.FirstOrDefault(x =>
                        x.TygoOrderId == request.TygoOrderId);

                    // Validate ProviderOrderId matches TygoOrderId
                    if (existingOrder == null)
                    {
                        LP.WSC.Core.Logs.Logs.Information($"TygoOrderId mismatch - ProviderOrderId: {request.TygoOrderId} does not match any TygoOrderId in the system", "CancelOrder", null);
                        response.OrderId = request.TygoOrderId;
                        response.BookedNumber = request.ReservedNumber ?? string.Empty;
                        response.IdCardNumber = request.IdCardNumber;
                        response.IsCancelled = false;
                        response.Message = "Order Not Cancelled";
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.Response.ErrorMessage = "tygo provided order id does not match in the internal system.";
                        return response;
                    }
                    // Load Booked_Numbers to get the booked number
                    db.Entry(existingOrder).Reference(x => x.Booked_Numbers).Load();

                    if (existingOrder.Booked_Numbers == null)
                    {
                        LP.WSC.Core.Logs.Logs.Information($"Booked_Numbers not found for order: {request.TygoOrderId}", "CancelOrder", null);
                        response.OrderId = request.TygoOrderId;
                        response.BookedNumber = request.ReservedNumber ?? string.Empty;
                        response.IdCardNumber = request.IdCardNumber;
                        response.IsCancelled = false;
                        response.Message = "Order Not Cancelled";
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.Response.ErrorMessage = "Booked number information not found for this order.";
                        return response;
                    }
                    string bookedNumber = existingOrder.Booked_Numbers.BookedNumber;
                    string normalizedIdentifier = CommonUtilites.AddCountryCodeToMSISDN(request.ReservedNumber);
                    // Validate ReservedNumber matches BookedNumber
                    if (!string.IsNullOrEmpty(normalizedIdentifier) &&
                        !string.IsNullOrEmpty(bookedNumber) &&
                        normalizedIdentifier != bookedNumber)
                    {
                        LP.WSC.Core.Logs.Logs.Information($"ReservedNumber mismatch - Request: {normalizedIdentifier}, Booked: {bookedNumber}", "CancelOrder", null);
                        response.OrderId = request.TygoOrderId;
                        response.BookedNumber = bookedNumber;
                        response.IdCardNumber = request.IdCardNumber;
                        response.IsCancelled = false;
                        response.Message = "Order Not Cancelled";
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.Response.ErrorMessage = "Reserved number does not match the booked number for this order.";
                        return response;
                    }
                    // Validate OrderStatus
                    // Only allow cancellation if OrderStatus = 1 (Pending) or 2 (PaymentConfirmed)
                    if (existingOrder.OrderStatus == OrderStatus.Activated)
                    {
                        // OrderStatus = 3 (Activated) - Cannot cancel activated order
                        response.OrderId = request.TygoOrderId;
                        response.BookedNumber = bookedNumber;
                        response.IdCardNumber = request.IdCardNumber;
                        response.IsCancelled = false;
                        response.Message = "Order Not Cancelled";
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.Response.ErrorMessage = "cannot cancel an activated order. Please login to Selfcare app to cancel the order.";
                        return response;
                    }
                    if (existingOrder.OrderStatus == OrderStatus.Cancelled)
                    {
                        // OrderStatus = 4 (Cancelled) - Already cancelled
                        response.OrderId = request.TygoOrderId;
                        response.BookedNumber = bookedNumber;
                        response.IdCardNumber = request.IdCardNumber;
                        response.IsCancelled = false;
                        response.Message = "Order Not Cancelled";
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.Response.ErrorMessage = "cannot cancel an already cancelled order.";
                        return response;
                    }
                    // Check ActivationStatus - reject if Completed (2)
                    if (existingOrder.ActivationStatus.HasValue && existingOrder.ActivationStatus.Value == ActivationStatus.Completed)
                    {
                        // ActivationStatus = 2 (Completed) - Treat as activated order
                        response.OrderId = request.TygoOrderId;
                        response.BookedNumber = bookedNumber;
                        response.IdCardNumber = request.IdCardNumber;
                        response.IsCancelled = false;
                        response.Message = "Order Not Cancelled";
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.Response.ErrorMessage = "cannot cancel an activated order. Please login to Selfcare app to cancel the order.";
                        return response;
                    }
                    // Validate that OrderStatus is 1 (Pending) or 2 (PaymentConfirmed)
                    if (existingOrder.OrderStatus != OrderStatus.Pending && existingOrder.OrderStatus != OrderStatus.PaymentConfirmed)
                    {
                        response.OrderId = request.TygoOrderId;
                        response.BookedNumber = bookedNumber;
                        response.IdCardNumber = request.IdCardNumber;
                        response.IsCancelled = false;
                        response.Message = "Order Not Cancelled";
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.Response.ErrorMessage = "Order cannot be cancelled in its current state.";
                        return response;
                    }

                    // Validation passed - proceed with cancellation

                    // Call Number Unreservation Service to release reserved number
                    // This should be done before updating database status
                    // Note: Nobill IS called during reservation (ReserveVanityNumber), so we need to unreserve it
                    Booked_Numbers bookedNumberRecord = existingOrder.Booked_Numbers;
                    if (bookedNumberRecord != null && !string.IsNullOrEmpty(bookedNumberRecord.BookedNumber))
                    {
                        // Only unreserve if reservation is still in "initial" status (not committed)
                        // Committed reservations might need different handling
                        bool shouldUnreserve = bookedNumberRecord.ReservationStatus == (int)ReservationType.initial ||
                                               bookedNumberRecord.ReservationStatus == (int)ReservationType.InitialToChangeNumber;
                        
                        // Also check if there are no other committed reservations for this number
                        if (shouldUnreserve)
                        {
                            bool hasCommittedReservations = db.Booked_Numbers.Any(y => 
                                y.BookedNumber == bookedNumberRecord.BookedNumber && 
                                (y.ReservationStatus == (int)ReservationType.commit || 
                                 y.ReservationStatus == (int)ReservationType.CommitedWaitingPayment));
                            
                            if (!hasCommittedReservations)
                            {
                                try
                                {
                                    // Call external service to unreserve the number in Nobill
                                    // This matches the pattern: ReserveVanityNumber during reservation -> UnReserveNumber during cancellation
                                    int unreserveResponseCode = NumberBookingAPIs.UnReserveNumber(bookedNumberRecord.BookedNumber);
                                    
                                    // If unreservation fails, log but continue with cancellation
                                    // (Some numbers might already be unreserved or in a state that prevents unreservation)
                                    if (unreserveResponseCode != 0 && unreserveResponseCode != 5)
                                    {
                                        LP.WSC.Core.Logs.Logs.Information(
                                            $"UnReserveNumber returned code {unreserveResponseCode} for number {bookedNumberRecord.BookedNumber}. Continuing with cancellation.", 
                                            "CancelOrder", null);
                                    }
                                }
                                catch (Exception unreserveEx)
                                {
                                    // Log error but continue with cancellation
                                    // The number reservation might have already been released or the service might be unavailable
                                    LP.WSC.Core.Logs.Logs.Error(unreserveEx, $"Failed to unreserve number {bookedNumberRecord.BookedNumber} during order cancellation");
                                }
                            }
                        }
                    }

                    // Update database - Entity Framework handles transaction internally for single SaveChanges call
                    // Update TygoOrders.OrderStatus to Cancelled (4)
                    existingOrder.OrderStatus = OrderStatus.Cancelled;
                    existingOrder.UpdatedAt = DateTime.Now;

                    // Update Booked_Numbers table
                    if (bookedNumberRecord != null)
                    {
                        // Update ReservationStatus to cancel (4)
                        // Note: README mentions 3, but codebase uses ReservationType.cancel which is 4
                        bookedNumberRecord.ReservationStatus = (int)ReservationType.cancel;
                        
                        // Set cancellation timestamp
                        bookedNumberRecord.CancelReservationTime = DateTime.Now;
                        
                        // Update PaymentStatus to 3 (Cancelled) as per README
                        bookedNumberRecord.PaymentStatus = 3;
                        
                        // Optional: Set cancellation user and reason
                        bookedNumberRecord.CancellationUser = "System"; // Or get from request/context
                        bookedNumberRecord.CancellationReason = "Order Cancelled";
                    }

                    // Note: Registration table typically doesn't need updates for order cancellation
                    // Only update Registration if account termination is required (not typical for order cancellation)

                    // Save changes - Entity Framework handles transaction internally
                    db.SaveChanges();

                    // Return success response
                    response.OrderId = request.TygoOrderId;
                    response.BookedNumber = bookedNumber;
                    response.IdCardNumber = request.IdCardNumber;
                    response.IsCancelled = true;
                    response.Message = "Order Cancelled";
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    response.IsCancelled = false;
                    response.Response.ErrorMessage = "Order Not Cancelled";
                }
            }
            
            return response;
        }

        #endregion

        #region CheckoutActivation

        /// <summary>
        /// Activates a Tygo order by calling CAS activation endpoint
        /// </summary>
        /// <param name="request">Activation request containing IAMToken, iccid, tygoOrderID, VirginOrderID</param>
        /// <returns>Activation response with activation details</returns>
        public CheckoutActivationResponse CheckoutActivation(CheckoutActivationRequest request)
        {
            CheckoutActivationResponse response = new CheckoutActivationResponse();

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    // 1. Validate request parameters
                    if (request == null || string.IsNullOrEmpty(request.IAMToken) || 
                        (string.IsNullOrEmpty(request.tygoOrderID) && string.IsNullOrEmpty(request.VirginOrderID)))
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                        response.isSucceeded = false;
                        response.apiStatusCode = 400;
                        response.errorMessage = "Missing required fields: IAMToken, and either tygoOrderID or VirginOrderID are required";
                        return response;
                    }

                    // 1.5. Validate IAMToken (NafathTransactionId) status via Semati and get token for CAS (unless in testing mode)
                    string iamTokenForCas = request.IAMToken;
                    string env = ConfigurationManager.AppSettings["env"]?.ToString() ?? string.Empty;
                    if (env != "testing")
                    {
                        TygoNafath tygoNafath = new TygoNafath();
                        CheckStatusResponse sematiResponse = tygoNafath.GetNafathStatusResponse(request.IAMToken);
                        
                        if (sematiResponse == null || string.IsNullOrEmpty(sematiResponse.status))
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.isSucceeded = false;
                            response.apiStatusCode = 400;
                            response.errorMessage = "Unable to retrieve Nafath status";
                            return response;
                        }
                        
                        // Compare case-insensitively - status should be COMPLETED to proceed
                        if (!sematiResponse.status.Equals("COMPLETED", StringComparison.OrdinalIgnoreCase))
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.isSucceeded = false;
                            response.apiStatusCode = 400;
                            response.errorMessage = $"Nafath status is {sematiResponse.status}";
                            return response;
                        }
                        
                        if (string.IsNullOrEmpty(sematiResponse.token))
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            response.isSucceeded = false;
                            response.apiStatusCode = 400;
                            response.errorMessage = "Semati returned COMPLETED but no IAM token";
                            return response;
                        }
                        
                        iamTokenForCas = sematiResponse.token;
                    }

                    // 2. Retrieve TygoOrders record
                    TygoOrders tygoOrder = null;
                    if (!string.IsNullOrEmpty(request.tygoOrderID))
                    {
                        tygoOrder = db.TygoOrders.FirstOrDefault(x => x.TygoOrderId == request.tygoOrderID);
                    }
                    else if (!string.IsNullOrEmpty(request.VirginOrderID))
                    {
                        tygoOrder = db.TygoOrders.FirstOrDefault(x => x.VirginOrderId == request.VirginOrderID);
                    }

                    if (tygoOrder == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.isSucceeded = false;
                        response.apiStatusCode = 404;
                        response.errorMessage = "Order not found";
                        return response;
                    }

                    // 3. Load related entities
                    db.Entry(tygoOrder).Reference(x => x.Registration).Load();
                    db.Entry(tygoOrder).Reference(x => x.Booked_Numbers).Load();
                    db.Entry(tygoOrder).Reference(x => x.ESimDetails).Load();
                    if (tygoOrder.ServicePaymentID.HasValue)
                    {
                        db.Entry(tygoOrder).Reference(x => x.ServicePayment).Load();
                    }

                    Registration registration = tygoOrder.Registration;
                    Booked_Numbers bookedNumber = tygoOrder.Booked_Numbers;
                    ESimDetails eSimDetails = tygoOrder.ESimDetails;

                    if (registration == null || bookedNumber == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.isSucceeded = false;
                        response.apiStatusCode = 404;
                        response.errorMessage = "Related order data not found";
                        return response;
                    }

                    // 4. Validate order status (should be PaymentConfirmed before activation)
                    if (tygoOrder.OrderStatus != OrderStatus.PaymentConfirmed)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.isSucceeded = false;
                        response.apiStatusCode = 400;
                        response.errorMessage = $"Order is not in PaymentConfirmed status. Current status: {tygoOrder.OrderStatus}";
                        return response;
                    }

                    // 5. Validate OTP has been verified
                    if (!tygoOrder.IsOtpVerified.HasValue || !tygoOrder.IsOtpVerified.Value)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.isSucceeded = false;
                        response.apiStatusCode = 400;
                        response.errorMessage = "OTP must be verified before activation.";
                        return response;
                    }

                    // 5.5. Validate reservation has not expired
                    if (tygoOrder.ExpiresAt < DateTime.Now ||
                        (bookedNumber.BookingExpiryDate.HasValue && bookedNumber.BookingExpiryDate.Value < DateTime.Now))
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        response.isSucceeded = false;
                        response.apiStatusCode = 400;
                        response.errorMessage = "Cannot activate. Reservation has expired.";
                        return response;
                    }

                    // 6. Get UserSelectedPlan for RatePlan/scProductCode and SavedPlan mapping
                    UserSelectedPlan userSelectedPlan = null;
                    if (tygoOrder.UserSelectedPlanID.HasValue)
                    {
                        int userSelectedPlanId = tygoOrder.UserSelectedPlanID.Value;
                        userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.ID == userSelectedPlanId);
                    }

                    if (userSelectedPlan == null)
                    {
                        userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == registration.ID);
                    }

                    string ratePlan = "Prepaid"; // Tygo is always prepaid
                    string scProductCode = userSelectedPlan?.ProductCode ?? tygoOrder.PlanID ?? "1";

                    // Determine RatePlan from ProductCode (check if postpaid)
                    string postpaidProductsConfig = ConfigurationManager.AppSettings["postpaidproducts"]?.ToString() ?? string.Empty;
                    List<string> postpaidProducts = postpaidProductsConfig.ToStringList();
                    if (postpaidProducts.Contains(scProductCode) && (scProductCode == "10" || scProductCode == "11"))
                    {
                        ratePlan = "Postpaid";
                    }

                    // 6. Get CustomerEligibililty for additional details
                    CustomerEligibililty customerEligibility = registration.CustomerEligibililty;

                    // 6.5. Determine IDTypeCode - use CustomerEligibility.IDType if available, fallback to TygoOrder.IDType
                    string idTypeCode = null;
                    if (customerEligibility != null && !string.IsNullOrEmpty(customerEligibility.IDType))
                    {
                        // Convert IDType to ensure it's in correct format ("I", "S", etc.) for CAS API
                        // This handles backward compatibility for old CustomerEligibility records that may have 
                        // IDType stored as integer strings ("1" for Saudi, "2" for Iqama) instead of letter codes.
                        // The conversion ensures CAS receives the expected format regardless of when the record was created.
                        idTypeCode = ConvertTygoIdTypeToStringCode(customerEligibility.IDType);
                    }
                    else if (tygoOrder.IDType.HasValue)
                    {
                        // Fallback to TygoOrder.IDType conversion (backward compatibility)
                        idTypeCode = tygoOrder.IDType.ToIdTypeCode();
                    }

                    // 6.6. Get parentNobillCustomerNo (nobillcontactid) from CRM for CAS activation - only for family onboarding
                    // First-time: empty string. Family: VirginOrderID -> TygoOrder -> Registration.CustomerID -> ReadCustomer -> nobillcontactid
                    bool isFamilyMember = string.IsNullOrEmpty(registration.AccountNumber) ||
                                         db.CustomerAgeRange.Any(x => x.BookedNumberId == bookedNumber.ID);
                    string parentNobillCustomerNo = string.Empty;

                    if (isFamilyMember && !string.IsNullOrEmpty(registration.CustomerID))
                    {
                        // Raw SQL used instead of EF LINQ. The transformed EF query was taking approximately 30 seconds
                        // and causing timeouts due to an inefficient join plan. This raw SQL with EXISTS completes in milliseconds.
                        const string sqlHasAnyPrimary = @"
                            SELECT CASE WHEN EXISTS (
                                SELECT 1
                                FROM Booked_Numbers bn
                                INNER JOIN Registration r ON bn.RegId = r.ID
                                WHERE r.CustomerID = @CustomerID
                                  AND bn.IsPrimary = 1
                                  AND bn.ReservationStatus = @CommitValue
                                  AND bn.BookingStatus = 1
                            ) THEN 1 ELSE 0 END";
                        int commitValueForPrimary = (int)ReservationType.commit;
                        var hasAnyPrimaryResult = db.Database.SqlQuery<int>(sqlHasAnyPrimary,
                            new SqlParameter("CustomerID", registration.CustomerID),
                            new SqlParameter("CommitValue", commitValueForPrimary)).FirstOrDefault();
                        bool hasAnyPrimary = hasAnyPrimaryResult == 1;

                        if (!hasAnyPrimary)
                        {
                            // First registration: no primary exists yet. Skip ReadCustomer (would fail—no Nobill account).
                            // Treat as first-time activation: IsFamilyMember=false, parentNobillCustomerNo=empty.
                            // Proceed to CAS—do not call ReadCustomer.
                            isFamilyMember = false;
                            parentNobillCustomerNo = string.Empty;
                        }
                        else
                        {
                            // True family onboarding: primary exists. Call ReadCustomer to get parentNobillCustomerNo.
                            try
                            {
                                ReadCustomerResponse readCustomerResponse = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = registration.CustomerID });
                                if (readCustomerResponse != null &&
                                    readCustomerResponse.StatusCode == (int)CRMEnums.CRM_Response.Success &&
                                    readCustomerResponse.Data != null &&
                                    !string.IsNullOrEmpty(readCustomerResponse.Data.nobillcontactid))
                                {
                                    parentNobillCustomerNo = readCustomerResponse.Data.nobillcontactid;
                                    LP.WSC.Core.Logs.Logs.Information(
                                        $"CheckoutActivation - parentNobillCustomerNo retrieved from CRM (family onboarding): " +
                                        $"VirginOrderID={request.VirginOrderID}, " +
                                        $"CustomerID={registration.CustomerID}, " +
                                        $"nobillcontactid={parentNobillCustomerNo}",
                                        "CheckoutActivation", null);
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReadCustomer in CheckoutActivation",
                                        $"VirginOrderID={request.VirginOrderID}",
                                        $"ReadCustomer did not return nobillcontactid: StatusCode={readCustomerResponse?.StatusCode}, HasData={readCustomerResponse?.Data != null}");
                                    response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                    response.isSucceeded = false;
                                    response.apiStatusCode = 500;
                                    response.errorMessage = "The account addition in CRM failed. Please contact support.";
                                    return response;
                                }
                            }
                            catch (Exception readCrmEx)
                            {
                                LP.WSC.Core.Logs.Logs.Error(readCrmEx,
                                    $"CheckoutActivation - ReadCustomer exception: VirginOrderID={request.VirginOrderID}, CustomerID={registration.CustomerID}");
                                response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                response.isSucceeded = false;
                                response.apiStatusCode = 500;
                                response.errorMessage = "The account addition in CRM failed. Please contact support.";
                                return response;
                            }
                        }
                    }

                    // 7. Build SavedPlan fields for CAS activation request
                    string savedPlanIds = userSelectedPlan?.SubscriptionTypeIDs ?? string.Empty;
                    int savedPlanProductCode = 0;
                    int.TryParse(scProductCode, out savedPlanProductCode);
                    string savedPlanPaymentTransactionId = tygoOrder.TygoTransactionId ?? string.Empty;

                    decimal extrasTotalCost = tygoOrder.TotalAmount ?? 0m;
                    decimal extrasCostVATex = extrasTotalCost;
                    if (!string.IsNullOrEmpty(tygoOrder.FeesJson))
                    {
                        try
                        {
                            List<TygoFee> fees = JsonConvert.DeserializeObject<List<TygoFee>>(tygoOrder.FeesJson) ?? new List<TygoFee>();
                            TygoFee totalFee = fees.FirstOrDefault(x => x.Id == 5) ??
                                               fees.FirstOrDefault(x => string.Equals(x.NameEn, "Total Amount", StringComparison.OrdinalIgnoreCase));
                            TygoFee vatFee = fees.FirstOrDefault(x => x.Id == 4) ??
                                             fees.FirstOrDefault(x => string.Equals(x.NameEn, "VAT", StringComparison.OrdinalIgnoreCase));

                            extrasTotalCost = totalFee?.Value ?? (tygoOrder.TotalAmount ?? 0m);
                            extrasCostVATex = extrasTotalCost - (vatFee?.Value ?? 0m);
                        }
                        catch (Exception feesEx)
                        {
                            LP.WSC.Core.Logs.Logs.Error(feesEx,
                                $"CheckoutActivation - Failed to parse FeesJson for TygoOrderId={tygoOrder.TygoOrderId}");
                            extrasTotalCost = tygoOrder.TotalAmount ?? 0m;
                            extrasCostVATex = extrasTotalCost;
                        }
                    }

                    // 8. Build CAS activation request
                    CasActivationRequest casRequest = new CasActivationRequest
                    {
                        AbsherToken = string.Empty, // May need to retrieve from context if available
                        Address = string.Empty,
                        AdvancedPaymentAmount = tygoOrder.TotalAmount ?? 0,
                        Brand = "NotFound",
                        CityID = 1, //This will be always passed as 1
                        CountryCode = tygoOrder.Nationality.HasValue ? tygoOrder.Nationality.Value.ToString() : string.Empty,
                        Email = registration.Email ?? bookedNumber.Email,
                        IAMToken = iamTokenForCas,
                        IDNumber = bookedNumber.IDNumber,
                        IDTypeCode = idTypeCode,
                        IMSI = eSimDetails?.IMSI ?? string.Empty,
                        IsDefaultSubscription = true,
                        IsESIMActivation = true,
                        KitID = string.Empty,                        
                        Language = "FOREIGN",
                        MSISDN = bookedNumber.BookedNumber,
                        PaymentMethod = 5,
                        PricePlanDeposit = 0,
                        Process = "NORMAL",
                        RatePlan = ratePlan,
                        ReceiptNumber = String.Empty,
                        cRMAccountID = !string.IsNullOrEmpty(bookedNumber.CRMAccountID) 
                            ? bookedNumber.CRMAccountID 
                            : registration.AccountNumber,
                        cRMContactID = registration.CustomerID,
                        deviceId = registration.DeviceId,
                        scProductCode = scProductCode,
                        simPrice = tygoOrder.TotalAmount ?? 0,
                        PromotionIds = new[] { 88 },
                        ReferenceNo = tygoOrder.OtpReferenceNo,
                        IsFamilyMember = isFamilyMember,
                        ParentNobillCustomerNo = parentNobillCustomerNo ?? string.Empty
                    };

                    // Use TotalAmount from TygoOrder which includes discounted price with VAT
                    decimal orderTotalAmount = tygoOrder.TotalAmount ?? 0;                   

                    // Map payment details if ServicePayment exists
                    if (tygoOrder.ServicePayment != null)
                    {
                        casRequest.PaymentMethod = 5; //online payment
                        casRequest.ReceiptNumber = tygoOrder.ServicePayment.PaymentTransactionId + "" ?? string.Empty;
                        // Use TotalAmount from TygoOrder (discounted price with VAT) instead of ServicePayment.Amount
                        casRequest.AdvancedPaymentAmount = orderTotalAmount;
                        casRequest.PricePlanDeposit = 0;
                        casRequest.simPrice = 0; // eSIM has no SIM price
                    }
                    else
                    {
                        casRequest.PaymentMethod = 0;
                        casRequest.ReceiptNumber = string.Empty;
                        casRequest.AdvancedPaymentAmount = orderTotalAmount;
                        casRequest.PricePlanDeposit = 0;
                        casRequest.simPrice = 0;
                    }

                    casRequest.SavedPlan = new CasSavedPlan
                    {
                        Plan = new CasSavedPlanPlan
                        {
                            Ids = savedPlanIds
                        },
                        ProductCode = savedPlanProductCode,
                        //Treating Payments as cash payment and hence sending 0 as PaymentTransactionId to CAS. This is because Tygo doesn't capture/store payment transaction ID for the order (even for successful payments) since payment is handled externally by Virgin. CAS team agreed to treat null/empty/zero PaymentTransactionId as cash payment and not fail the activation as long as AdvancePaymentAmount is provided.
                        //PaymentTransactionId = savedPlanPaymentTransactionId,
                        PaymentTransactionId = 0,
                        AdvancePayment = casRequest.AdvancedPaymentAmount,
                        ExtrasSummary = new CasExtrasSummary
                        {
                            TotalCost = extrasTotalCost,
                            CostVATex = extrasCostVATex
                        }
                    };

                    // Log CAS activation request for debugging
                    string casRequestJson = JsonConvert.SerializeObject(casRequest, Formatting.Indented);
                    string debugInfo = $"CAS Activation Request Details:\n" +
                        $"Original Request - tygoOrderID: {request.tygoOrderID}, VirginOrderID: {request.VirginOrderID}, ICCID: {request.iccid}\n" +
                        $"CAS Request Model:\n{casRequestJson}";
                    LP.WSC.Core.Logs.Logs.Information(debugInfo, "CheckoutActivation", null);

                    // 9. Call CAS activation
                    CasActivationResponse casResponse = CASWrapper.CallCasActivation(casRequest);

                    // Log CAS response summary for CheckoutActivation context
                    bool casSuccess = casResponse.isSuccess ?? false;
                    string casResponseSummary = $"CheckoutActivation - CAS Response Summary: " +
                        $"Success={casSuccess}, " +
                        $"ResponseCode={casResponse.responseCode?.ToString() ?? "null"}, " +
                        $"ResponseMessage={casResponse.responseMessage ?? "null"}, " +
                        $"IMSI={casResponse.imsi ?? "null"}, " +
                        $"SMDPUrl={casResponse.smdpUrl ?? "null"}, " +
                        $"VirginOrderID={tygoOrder.VirginOrderId}, " +
                        $"TygoOrderID={tygoOrder.TygoOrderId}";
                    LP.WSC.Core.Logs.Logs.Information(casResponseSummary, "CheckoutActivation", null);

                    // 10. Map CAS response to Tygo response format
                    bool isSuccess = casResponse.isSuccess ?? false;
                    response.isSucceeded = isSuccess;
                    
                    // Handle nullable responseCode properly
                    if (casResponse.responseCode == null || casResponse.responseCode == 0)
                    {
                        response.apiStatusCode = 200;
                    }
                    else
                    {
                        response.apiStatusCode = casResponse.responseCode.Value;
                    }
                    
                    // Handle nullable responseMessage
                    response.errorMessage = isSuccess ? string.Empty : (casResponse.responseMessage ?? "Unknown error");

                    response.returnData = new CheckoutActivationReturnData
                    {
                        isSuccess = isSuccess,
                        completed = isSuccess,
                        is_registered = isSuccess,
                        esim_profile_link = casResponse.smdpUrl ?? string.Empty,
                        qr_code_url = casResponse.smdpUrl ?? string.Empty
                    };

                    // 11. Update database if activation was successful
                    if (isSuccess)
                    {
                        // Update ESimDetails
                        if (eSimDetails != null)
                        {
                            // Do not populate IMSI for eSIM - eSIM should have IMSI = NULL (aligned with non-Tygo behavior)
                            // eSimDetails.IMSI = casResponse.imsi ?? string.Empty;  // Removed - eSIM doesn't use IMSI
                            // Do not store SMDP_URL for compliance - it will be fetched dynamically from CAS when needed
                            eSimDetails.IsValid = true;
                        }

                        // Update Booked_Numbers
                        if (bookedNumber != null)
                        {
                            bookedNumber.ReservationStatus = (int)ReservationType.commit; // Value 3
                            bookedNumber.BookingStatus = 1; // Activated
                            bookedNumber.ActivationState = 2; // Success

                            // Raw SQL used instead of EF LINQ. The transformed EF query
                            // (db.Booked_Numbers.Any(x => x.Registration.CustomerID == registration.CustomerID && x.IsPrimary && ...))
                            // was taking approximately 30 seconds and causing timeouts due to an inefficient join plan.
                            // This raw SQL with EXISTS completes in milliseconds.
                            bool hasExistingPrimaryNumber = false;
                            int commitValue = (int)ReservationType.commit;

                            if (!string.IsNullOrEmpty(registration.CustomerID))
                            {
                                const string sqlByCustomerId = @"
                                    SELECT CASE WHEN EXISTS (
                                        SELECT 1
                                        FROM Booked_Numbers bn
                                        INNER JOIN Registration r ON bn.RegId = r.ID
                                        WHERE r.CustomerID = @CustomerID
                                          AND bn.IsPrimary = 1
                                          AND bn.ReservationStatus = @CommitValue
                                          AND bn.BookingStatus = 1
                                          AND bn.ID != @BookedNumberId
                                    ) THEN 1 ELSE 0 END";
                                var result = db.Database.SqlQuery<int>(sqlByCustomerId,
                                    new SqlParameter("CustomerID", registration.CustomerID),
                                    new SqlParameter("CommitValue", commitValue),
                                    new SqlParameter("BookedNumberId", bookedNumber.ID)).FirstOrDefault();
                                hasExistingPrimaryNumber = result == 1;
                            }
                            // The else condition handles edge case where CustomerID is not set against the registration record
                            else
                            {
                                const string sqlByRegId = @"
                                    SELECT CASE WHEN EXISTS (
                                        SELECT 1
                                        FROM Booked_Numbers bn
                                        WHERE bn.RegId = @RegId
                                          AND bn.IsPrimary = 1
                                          AND bn.ReservationStatus = @CommitValue
                                          AND bn.BookingStatus = 1
                                          AND bn.ID != @BookedNumberId
                                    ) THEN 1 ELSE 0 END";
                                var result = db.Database.SqlQuery<int>(sqlByRegId,
                                    new SqlParameter("RegId", registration.ID),
                                    new SqlParameter("CommitValue", commitValue),
                                    new SqlParameter("BookedNumberId", bookedNumber.ID)).FirstOrDefault();
                                hasExistingPrimaryNumber = result == 1;
                            }

                            if (!hasExistingPrimaryNumber)
                            {
                                bookedNumber.IsPrimary = true; // First activation - select as leader
                            }
                        }

                        // Update Registration
                        if (registration != null)
                        {
                            registration.AccountStatus = (int)AccountStatus.Active; // Value 1
                            registration.AcountStatus = (int)DataContracts.StatusCode.RegisteredInWSC; // Value 2
                            registration.IsSubscribed = true; // Value 1
                        }

                        // Update TygoOrders
                        tygoOrder.ActivationStatus = ActivationStatus.Completed;
                        tygoOrder.OrderStatus = OrderStatus.Activated;
                        tygoOrder.UpdatedAt = DateTime.Now;

                        db.SaveChanges();

                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    else
                    {
                        // Update Booked_Numbers on failure
                        if (bookedNumber != null)
                        {
                            bookedNumber.ActivationState = 3; // Failure
                        }

                        // Update activation status to Failed
                        tygoOrder.ActivationStatus = ActivationStatus.Failed;
                        tygoOrder.UpdatedAt = DateTime.Now;
                        db.SaveChanges();

                        response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    }
                }
                catch (Exception ex)
                {
                    string errorDetails = $"ActivateOrder operation failed: " +
                        $"tygoOrderID='{request?.tygoOrderID}', " +
                        $"VirginOrderID='{request?.VirginOrderID}', " +
                        $"Exception={ex.Message}, " +
                        $"StackTrace={ex.StackTrace}";
                    LP.WSC.Core.Logs.Logs.Error(new Exception(errorDetails, ex), null);

                    response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    response.isSucceeded = false;
                    response.apiStatusCode = 500;
                    response.errorMessage = "Internal server error during activation";
                }
            }

            return response;
        }

        /// <summary>
        /// Generates QR code URL from SMDP URL
        /// </summary>
        /// <param name="smdpUrl">SMDP URL from CAS response</param>
        /// <returns>QR code URL</returns>
        private string GenerateQrCodeUrl(string smdpUrl)
        {
            // Generate QR code URL from SMDP URL
            // Format: LPA:1$<smdpUrl>
            if (string.IsNullOrEmpty(smdpUrl))
            {
                return string.Empty;
            }

            // QR code format for eSIM: LPA:1$<smdpUrl>
            return $"LPA:1${smdpUrl}";
        }

        #endregion
        
        #region Helper Methods
        
        /// <summary>
        /// Generates unique order identifiers
        /// </summary>
        /// <returns>Dictionary containing generated IDs</returns>
        private Dictionary<string, string> GenerateOrderIds()
        {
            // TODO: Implement order ID generation logic
            // Generate VirginOrderId, VirginCheckoutId, TygoOrderId, TygoCheckoutId
            return new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets Tygo configuration value from database
        /// </summary>
        /// <param name="key">Configuration key</param>
        /// <param name="db">Database context</param>
        /// <returns>Configuration value or null if not found</returns>
        private string GetTygoConfiguration(string key, WSCEntities db)
        {
            return db.TygoConfigurations.Where(x => x.Key == key).FirstOrDefault()?.Value;
        }

        /// <summary>
        /// Calculates expiry date from reservation period string (format: "M:D H:M")
        /// </summary>
        /// <param name="reservationPeriod">Reservation period string in format "M:D H:M"</param>
        /// <returns>Calculated expiry date</returns>
        private DateTime CalculateReservationExpiry(string reservationPeriod)
        {
            if (string.IsNullOrEmpty(reservationPeriod))
            {
                throw new ArgumentException("Reservation period cannot be null or empty", nameof(reservationPeriod));
            }

            string[] splitSpace = reservationPeriod.Split(new Char[] { ' ' });
            if (splitSpace.Length != 2)
            {
                throw new ArgumentException("Invalid reservation period format. Expected format: 'M:D H:M'", nameof(reservationPeriod));
            }

            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            if (splitColonPartOne.Length != 2)
            {
                throw new ArgumentException("Invalid reservation period format. Expected format: 'M:D H:M'", nameof(reservationPeriod));
            }

            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            if (splitColonPartTwo.Length != 2)
            {
                throw new ArgumentException("Invalid reservation period format. Expected format: 'M:D H:M'", nameof(reservationPeriod));
            }

            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime expiryReservationDate = DateTime.Now;
            expiryReservationDate = expiryReservationDate.AddMinutes(MinuteS);
            expiryReservationDate = expiryReservationDate.AddHours(HourS);
            expiryReservationDate = expiryReservationDate.AddDays(DayS);
            expiryReservationDate = expiryReservationDate.AddMonths(MonthS);

            return expiryReservationDate;
        }

        /// <summary>
        /// Calculates order fees based on plan and pricing rules
        /// </summary>
        /// <param name="planDetails">Plan details from PO service</param>
        /// <param name="vanityLevelId">Vanity level ID for number pricing</param>
        /// <param name="db">Database context</param>
        /// <returns>List of calculated fees</returns>
        private List<TygoFee> CalculateOrderFees(LP.WSC.Core.POPlanServices.PredefinedPlan planDetails, int vanityLevelId, WSCEntities db)
        {
            var fees = new List<TygoFee>();
            // VAT percentage read from web.config (value is percentage, e.g., 15 for 15%)
            // Default to 15% if not configured
            string vatPercentConfig = ConfigurationManager.AppSettings["VATPercent"];
            decimal vatPercent = !string.IsNullOrEmpty(vatPercentConfig)
                ? Convert.ToDecimal(vatPercentConfig) / 100m
                : 0.15m; // Default to 15% if not configured

            // Plan Fee calculation: NetCost is already the price AFTER discount
            // Formula: TotalPlanPrice = NetCost + VAT%
            // NetCost from SRE service is already discounted, so use it directly
            decimal planPriceAfterDiscount = (decimal)planDetails.PlanPrice.NetCost;  // Already discounted price
            decimal discountAmount = (decimal)planDetails.PlanPrice.TotalPromotionDiscountAmount;  // Discount amount
            decimal originalPrice = planPriceAfterDiscount + discountAmount;  // Original price before discount (for display)

            // Calculate VAT on discounted price
            decimal planVATAmount = Math.Round(planPriceAfterDiscount * vatPercent, 2, MidpointRounding.AwayFromZero);
            decimal planFeeWithVAT = planPriceAfterDiscount + planVATAmount;

            fees.Add(new TygoFee
            {
                Id = 1,
                Name = "رسوم الباقة",
                NameEn = "Plan Fee",
                Value = originalPrice // Show original price before discount (NetCost + TotalPromotionDiscountAmount)
            });

            // Discount Fee - always included in response, shown as negative value (0 if no discount)
            fees.Add(new TygoFee
            {
                Id = 6,  // New ID for discount
                Name = "خصم",
                NameEn = "Discount",
                Value = -discountAmount  // Negative value: -TotalPromotionDiscountAmount (will be 0 if no discount)
            });

            // Number Fee (based on vanity level)
            decimal numberFee = 0;
            if (vanityLevelId > 0)
            {
                var vanityLevel = db.VanityLevels.FirstOrDefault(v => v.Id == vanityLevelId);
                if (vanityLevel != null && vanityLevel.Price > 0)
                {
                    numberFee = vanityLevel.Price;
                    fees.Add(new TygoFee
                    {
                        Id = 2,
                        Name = "رسوم الرقم",
                        NameEn = "Number Fee",
                        Value = numberFee
                    });
                }
            }

            // Delivery Fee (0 for eSIM)
            fees.Add(new TygoFee
            {
                Id = 3,
                Name = "رسوم التوصيل",
                NameEn = "Delivery Fee",
                Value = 0 // eSIM has no delivery fee
            });

            // Calculate subtotal (VAT exclusive amounts: plan after discount + number fee)
            decimal subtotal = planPriceAfterDiscount + numberFee;

            // Calculate VAT Amount: VAT on plan (already calculated) + VAT on number fee
            decimal numberVATAmount = Math.Round(numberFee * vatPercent, 2, MidpointRounding.AwayFromZero);
            decimal totalVATAmount = planVATAmount + numberVATAmount;

            fees.Add(new TygoFee
            {
                Id = 4,
                Name = "ضريبة القيمة المضافة",
                NameEn = "VAT",
                Value = totalVATAmount
            });

            // Calculate Total Amount: (Plan after discount + Number fee) + VAT
            // This equals: (NetCost + NumberFee) + VAT%
            // NetCost is already discounted, so total = NetCost * (1 + VAT%) + NumberFee * (1 + VAT%)
            decimal totalAmount = subtotal + totalVATAmount;

            fees.Add(new TygoFee
            {
                Id = 5,
                Name = "المجموع الكلي",
                NameEn = "Total Amount",
                Value = totalAmount
            });

            return fees;
        }

        /// <summary>
        /// Cancels an order programmatically when OTP limits are exceeded
        /// </summary>
        /// <param name="tygoOrder">The TygoOrders entity to cancel</param>
        /// <param name="db">Database context</param>
        private void CancelOrderDueToOtpLimitExceeded(TygoOrders tygoOrder, WSCEntities db)
        {
            try
            {
                // Load Booked_Numbers navigation property if not already loaded
                if (tygoOrder.Booked_Numbers == null)
                {
                    db.Entry(tygoOrder).Reference(x => x.Booked_Numbers).Load();
                }

                // Attempt to unreserve number if reservation is still in "initial" status
                Booked_Numbers bookedNumberRecord = tygoOrder.Booked_Numbers;
                if (bookedNumberRecord != null && !string.IsNullOrEmpty(bookedNumberRecord.BookedNumber))
                {
                    bool shouldUnreserve = bookedNumberRecord.ReservationStatus == (int)ReservationType.initial ||
                                           bookedNumberRecord.ReservationStatus == (int)ReservationType.InitialToChangeNumber;
                    
                    if (shouldUnreserve)
                    {
                        bool hasCommittedReservations = db.Booked_Numbers.Any(y => 
                            y.BookedNumber == bookedNumberRecord.BookedNumber && 
                            (y.ReservationStatus == (int)ReservationType.commit || 
                             y.ReservationStatus == (int)ReservationType.CommitedWaitingPayment));
                        
                        if (!hasCommittedReservations)
                        {
                            try
                            {
                                int unreserveResponseCode = NumberBookingAPIs.UnReserveNumber(bookedNumberRecord.BookedNumber);
                                if (unreserveResponseCode != 0 && unreserveResponseCode != 5)
                                {
                                    LP.WSC.Core.Logs.Logs.Information(
                                        $"UnReserveNumber returned code {unreserveResponseCode} for number {bookedNumberRecord.BookedNumber}. Continuing with cancellation.", 
                                        "CancelOrderDueToOtpLimitExceeded", null);
                                }
                            }
                            catch (Exception unreserveEx)
                            {
                                LP.WSC.Core.Logs.Logs.Error(unreserveEx, $"Failed to unreserve number {bookedNumberRecord.BookedNumber} during OTP limit cancellation");
                            }
                        }
                    }
                }

                // Update TygoOrders.OrderStatus to Cancelled (4)
                tygoOrder.OrderStatus = OrderStatus.Cancelled;
                tygoOrder.UpdatedAt = DateTime.Now;

                // Update Booked_Numbers table
                if (bookedNumberRecord != null)
                {
                    bookedNumberRecord.ReservationStatus = (int)ReservationType.cancel;
                    bookedNumberRecord.CancelReservationTime = DateTime.Now;
                    bookedNumberRecord.PaymentStatus = 3; // Cancelled
                }

                db.SaveChanges();

                string logDetails = $"Order cancelled due to OTP limit exceeded. " +
                    $"VirginOrderId={tygoOrder.VirginOrderId}, " +
                    $"OtpResendCount={tygoOrder.OtpResendCount}, " +
                    $"OtpValidationAttempts={tygoOrder.OtpValidationAttempts}";
                LP.WSC.Core.Logs.Logs.Information(logDetails, "CancelOrderDueToOtpLimitExceeded", null);
            }
            catch (Exception ex)
            {
                string errorDetails = $"Failed to cancel order due to OTP limit exceeded. " +
                    $"VirginOrderId={tygoOrder?.VirginOrderId ?? "N/A"}, " +
                    $"Exception={ex.Message}";
                LP.WSC.Core.Logs.Logs.Error(new Exception(errorDetails, ex), null);
                throw;
            }
        }

        /// <summary>
        /// Sends SMS notification with OTP code using notification service
        /// </summary>
        /// <param name="otpCode">OTP code to send</param>
        /// <param name="msisdn">MSISDN to send notification to</param>
        /// <param name="email">Email address (optional, for logging)</param>

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        #endregion
    }
}