using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using System;

namespace LP.WSC.Micro.Tygo.API.V1
{
    /// <summary>
    /// Result of recurring customer scenario handling
    /// </summary>
    public class RecurringCustomerScenarioResult
    {
        public enum ScenarioType
        {
            None,           // New customer, no recurring scenario
            Scenario1,      // Same device-id, different email
            Scenario2,      // Same device-id, same email
            Scenario3       // Different device-id, previous email (blocked)
        }

        public ScenarioType Scenario { get; set; }
        public bool IsBlocked { get; set; }
        public bool ChildAccountCreated { get; set; }
        public string ChildAccountNo { get; set; }
        public bool ShouldLinkToExistingRegistration { get; set; }
        public Registration LinkedRegistration { get; set; }
        public bool ShouldCreateNewRegistration { get; set; }
        public string ParentCustomerID { get; set; }
        public ResponseCode? ErrorResponseCode { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Helper class for handling recurring customer scenarios in Tygo PlaceOrder flow
    /// </summary>
    public static class RecurringCustomerScenarioHelper
    {
        private static bool IdsEqual(string id1, string id2)
            => !string.IsNullOrEmpty(id1) && !string.IsNullOrEmpty(id2) &&
               id1.Equals(id2, StringComparison.OrdinalIgnoreCase);

        private static RecurringCustomerScenarioResult Blocked(string msg, ResponseCode code,
            RecurringCustomerScenarioResult.ScenarioType scenario, string email,
            Registration existing, Registration current)
        {
            var result = new RecurringCustomerScenarioResult
            {
                Scenario = scenario,
                IsBlocked = true,
                ErrorResponseCode = code,
                ErrorMessage = msg
            };

            if (scenario == RecurringCustomerScenarioResult.ScenarioType.Scenario3)
            {
                string securityWarning = $"Security validation failed - Different device-id attempting to use existing email: " +
                    $"Email='{email}', " +
                    $"ExistingDeviceId='{existing?.DeviceId}', " +
                    $"CurrentDeviceId='{current?.DeviceId}', " +
                    $"ExistingRegId={existing?.ID}, " +
                    $"CurrentRegId={current?.ID}";
                LP.WSC.Core.Logs.Logs.Information(securityWarning, "PlaceOrder", null);
            }
            else
            {
                LP.WSC.Core.Logs.Logs.Information(
                    $"Blocked linking - CustomerID mismatch (Scenario 2): " +
                    $"Email='{email}', " +
                    $"ExistingRegId={existing?.ID}, " +
                    $"ExistingCustomerID='{existing?.CustomerID}', " +
                    $"CurrentRegId={current?.ID}, " +
                    $"CurrentCustomerID='{current?.CustomerID}'",
                    "PlaceOrder", null);
            }
            return result;
        }

        private sealed class CrmAccountResult
        {
            public bool Success { get; set; }
            public string AccountNo { get; set; }
            public string ErrorMessage { get; set; }
        }

        private static CrmAccountResult TryCreateCrmAccount(
            string email, int contactId, string integrationErrorContext, string exceptionLogContext,
            string errorMessageOnFailure, string fullErrorDetailsPrefix = null, Registration regForLog = null)
        {
            try
            {
                var addAccountsResponse = CRMWrapper.AddAccounts(new AddAccountsRequest
                {
                    EmailAddress = email,
                    ContactID = contactId
                });

                if (addAccountsResponse.StatusCode == (int)CRMEnums.CRM_Response.Success &&
                    addAccountsResponse.Data != null &&
                    !string.IsNullOrEmpty(addAccountsResponse.Data.AccountNo))
                    return new CrmAccountResult { Success = true, AccountNo = addAccountsResponse.Data.AccountNo };

                string errorDetails = !string.IsNullOrEmpty(fullErrorDetailsPrefix)
                    ? fullErrorDetailsPrefix +
                      $"Email='{email}', " +
                      $"StatusCode={addAccountsResponse.StatusCode}, " +
                      $"CRMResponseCode={addAccountsResponse.CRMResponseCode}, " +
                      $"Status='{addAccountsResponse.Status}', " +
                      $"Message='{addAccountsResponse.Message}', " +
                      $"RegId={regForLog?.ID}"
                    : $"Email='{email}', StatusCode={addAccountsResponse?.StatusCode}, ExistingRegId={regForLog?.ID}";

                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccounts in PlaceOrder",
                    integrationErrorContext,
                    errorDetails);
                return new CrmAccountResult { Success = false, ErrorMessage = errorMessageOnFailure };
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, exceptionLogContext);
                return new CrmAccountResult { Success = false, ErrorMessage = errorMessageOnFailure };
            }
        }

        private static RecurringCustomerScenarioResult LinkToExisting(string email,
            Registration existing, Booked_Numbers bookedNumber, string integrationErrorContext,
            string exceptionLogContext, Func<string, string> successLogBuilder)
        {
            var result = new RecurringCustomerScenarioResult
            {
                Scenario = RecurringCustomerScenarioResult.ScenarioType.Scenario2,
                ShouldLinkToExistingRegistration = true,
                LinkedRegistration = existing
            };

            if (string.IsNullOrEmpty(existing.CustomerID))
            {
                LP.WSC.Core.Logs.Logs.Information(
                    $"Recurring customer detected. Linking booking to existing Registration (no CustomerID for AddAccounts): " +
                    $"Email='{email}', ExistingRegId={existing.ID}, BookedNumberID={bookedNumber.ID}",
                    "PlaceOrder", null);
                return result;
            }

            if (!int.TryParse(existing.CustomerID, out int contactId))
            {
                result.ErrorResponseCode = ResponseCode.DataValiationError;
                result.ErrorMessage = "Unable to create account for this number. Please try again or contact support.";
                return result;
            }

            var crm = TryCreateCrmAccount(email, contactId, integrationErrorContext, exceptionLogContext,
                "Unable to create account for this number. Please try again or contact support.",
                fullErrorDetailsPrefix: null, regForLog: existing);

            if (!crm.Success)
            {
                result.ErrorResponseCode = ResponseCode.DataValiationError;
                result.ErrorMessage = crm.ErrorMessage;
                return result;
            }

            bookedNumber.CRMAccountID = crm.AccountNo;
            LP.WSC.Core.Logs.Logs.Information(successLogBuilder(crm.AccountNo), "PlaceOrder", null);
            return result;
        }

        private static RecurringCustomerScenarioResult CreateChildAccount(string email, string customerId,
            Registration baseReg, Booked_Numbers bookedNumber,
            RecurringCustomerScenarioResult.ScenarioType scenario, string scenarioLabel,
            Func<string, string> successLogBuilder)
        {
            var result = new RecurringCustomerScenarioResult
            {
                Scenario = scenario,
                ShouldCreateNewRegistration = true,
                ParentCustomerID = customerId
            };

            if (!int.TryParse(customerId, out int contactId))
            {
                result.ErrorResponseCode = ResponseCode.DataValiationError;
                result.ErrorMessage = "Unable to create account with this email address. Please use a different email address.";
                return result;
            }

            var crm = TryCreateCrmAccount(email, contactId, "Email=" + email,
                $"CRM AddAccounts exception in PlaceOrder for {scenarioLabel}: Email='{email}', RegId={baseReg?.ID}",
                "Unable to create account with this email address. Please use a different email address.",
                fullErrorDetailsPrefix: $"CRM AddAccounts failed for {scenarioLabel}: ", regForLog: baseReg);

            if (!crm.Success)
            {
                result.ErrorResponseCode = ResponseCode.DataValiationError;
                result.ErrorMessage = crm.ErrorMessage;
                return result;
            }

            result.ChildAccountCreated = true;
            result.ChildAccountNo = crm.AccountNo;
            bookedNumber.CRMAccountID = crm.AccountNo;
            LP.WSC.Core.Logs.Logs.Information(successLogBuilder(crm.AccountNo), "PlaceOrder", null);
            return result;
        }

        private static RecurringCustomerScenarioResult HandleSameRegAddAccounts(Registration registration,
            string email, Booked_Numbers bookedNumber, string scenarioLabel, Func<string, string> successLogBuilder)
        {
            var result = new RecurringCustomerScenarioResult
            {
                Scenario = RecurringCustomerScenarioResult.ScenarioType.Scenario2
            };

            var crm = TryCreateCrmAccount(email, Convert.ToInt32(registration.CustomerID),
                scenarioLabel + " failed",
                $"CRM AddAccounts exception for {scenarioLabel}: Email='{email}', RegId={registration.ID}",
                "Unable to create account for this number. Please try again or contact support.",
                fullErrorDetailsPrefix: null, regForLog: registration);

            if (!crm.Success)
            {
                result.ErrorResponseCode = ResponseCode.DataValiationError;
                result.ErrorMessage = crm.ErrorMessage;
                return result;
            }

            bookedNumber.CRMAccountID = crm.AccountNo;
            LP.WSC.Core.Logs.Logs.Information(successLogBuilder(crm.AccountNo), "PlaceOrder", null);
            return result;
        }

        /// <summary>
        /// Identifies recurring customer scenario and handles child account creation
        /// </summary>
        /// <param name="deviceId">Current device-id</param>
        /// <param name="email">Customer email address</param>
        /// <param name="registration">Current registration record (from bookedNumber.RegId)</param>
        /// <param name="existingRegistrationByEmail">Registration found by email (if exists)</param>
        /// <param name="bookedNumber">Booked_Numbers record to update</param>
        /// <returns>RecurringCustomerScenarioResult with scenario details and actions taken</returns>
        public static RecurringCustomerScenarioResult HandleRecurringCustomerScenario(
            string deviceId,
            string email,
            Registration registration,
            Registration existingRegistrationByEmail,
            Booked_Numbers bookedNumber)
        {
            var result = new RecurringCustomerScenarioResult
            {
                Scenario = RecurringCustomerScenarioResult.ScenarioType.None,
                IsBlocked = false,
                ChildAccountCreated = false,
                ChildAccountNo = null,
                ShouldLinkToExistingRegistration = false,
                LinkedRegistration = null,
                ShouldCreateNewRegistration = false,
                ParentCustomerID = null
            };

            bool isRecurringCustomer = existingRegistrationByEmail != null;
            bool isSameDevice = !string.IsNullOrEmpty(existingRegistrationByEmail?.DeviceId) &&
                                !string.IsNullOrEmpty(registration?.DeviceId) &&
                                existingRegistrationByEmail.DeviceId.Equals(registration.DeviceId, StringComparison.OrdinalIgnoreCase);
            bool isDifferentDevice = existingRegistrationByEmail != null &&
                                     registration != null &&
                                     existingRegistrationByEmail.ID != registration.ID &&
                                     !string.IsNullOrEmpty(existingRegistrationByEmail.DeviceId) &&
                                     !string.IsNullOrEmpty(registration.DeviceId) &&
                                     !existingRegistrationByEmail.DeviceId.Equals(registration.DeviceId, StringComparison.OrdinalIgnoreCase);

            // Scenario 3: Different device-id, previous email - BLOCK
            if (isDifferentDevice)
                return Blocked(
                    "Security validation failed: This email address is associated with a different device. Please use the original device or contact support.",
                    ResponseCode.AccessDenied,
                    RecurringCustomerScenarioResult.ScenarioType.Scenario3,
                    email, existingRegistrationByEmail, registration);

            // Scenario 2: Same device-id, same email in different registration
            // Reuse existing registration when CustomerID matches (per family onboarding convention)
            if (isRecurringCustomer && existingRegistrationByEmail.ID != registration.ID &&
                (isSameDevice || (string.IsNullOrEmpty(existingRegistrationByEmail.DeviceId) || string.IsNullOrEmpty(registration.DeviceId))) &&
                !string.IsNullOrEmpty(existingRegistrationByEmail.CustomerID) &&
                !string.IsNullOrEmpty(registration.CustomerID) &&
                IdsEqual(existingRegistrationByEmail.CustomerID, registration.CustomerID))
            {
                return LinkToExisting(email, existingRegistrationByEmail, bookedNumber,
                    "Link path (CustomerID match) failed",
                    $"CRM AddAccounts exception for link path (CustomerID match): Email='{email}', ExistingRegId={existingRegistrationByEmail.ID}",
                    accountNo => $"Reusing existing Registration for same family - new CRM account via AddAccounts: " +
                        $"Email='{email}', ExistingRegId={existingRegistrationByEmail.ID}, CRMAccountID='{accountNo}', BookedNumberID={bookedNumber.ID}");
            }

            // Scenario 2: Create new child account when email exists in different reg with full CRM data
            // (existingRegistrationByEmail has different CustomerID or registration has no CustomerID)
            if (isRecurringCustomer && existingRegistrationByEmail.ID != registration.ID &&
                (isSameDevice || (string.IsNullOrEmpty(existingRegistrationByEmail.DeviceId) || string.IsNullOrEmpty(registration.DeviceId))) &&
                !string.IsNullOrEmpty(existingRegistrationByEmail.CustomerID) &&
                !string.IsNullOrEmpty(existingRegistrationByEmail.AccountNumber))
            {
                return CreateChildAccount(email, existingRegistrationByEmail.CustomerID,
                    existingRegistrationByEmail, bookedNumber,
                    RecurringCustomerScenarioResult.ScenarioType.Scenario2,
                    "recurring customer (Scenario 2)",
                    accountNo => $"Child account created successfully for recurring customer (Scenario 2): " +
                        $"Email='{email}', AccountNo='{accountNo}', CustomerID='{existingRegistrationByEmail.CustomerID}', " +
                        $"ParentAccountNo='{existingRegistrationByEmail.AccountNumber}', ParentRegId={existingRegistrationByEmail.ID}, Will create new Registration record");
            }

            // Scenario 1: Same device-id, different email - Create child account and new registration
            if (!isRecurringCustomer && !string.IsNullOrEmpty(registration.CustomerID))
            {
                return CreateChildAccount(email, registration.CustomerID, registration, bookedNumber,
                    RecurringCustomerScenarioResult.ScenarioType.Scenario1,
                    "same device-id with different email (Scenario 1)",
                    accountNo => $"Child account created successfully for same device-id with different email (Scenario 1): " +
                        $"Email='{email}', AccountNo='{accountNo}', CustomerID='{registration.CustomerID}', ParentRegId={registration.ID}, Will create new Registration record");
            }

            // Scenario 2 variant: Same registration, parent second order
            if (isRecurringCustomer && existingRegistrationByEmail.ID == registration.ID &&
                !string.IsNullOrEmpty(registration.AccountNumber) &&
                !string.IsNullOrEmpty(registration.CustomerID))
            {
                return HandleSameRegAddAccounts(registration, email, bookedNumber,
                    "Parent second order",
                    accountNo => $"Parent second order - new CRM account via AddAccounts: Email='{email}', RegId={registration.ID}, CRMAccountID='{accountNo}'");
            }

            // Scenario 2 variant: Same registration, child second order
            if (isRecurringCustomer && existingRegistrationByEmail.ID == registration.ID &&
                string.IsNullOrEmpty(registration.AccountNumber) &&
                !string.IsNullOrEmpty(registration.CustomerID))
            {
                return HandleSameRegAddAccounts(registration, email, bookedNumber,
                    "Child second order",
                    accountNo => $"Child second order - CRMAccountID set via AddAccounts: Email='{email}', RegId={registration.ID}, CRMAccountID='{accountNo}'");
            }

            // Scenario 2: Same device-id, same email but no existing CRM data - link to existing registration
            if (isRecurringCustomer && existingRegistrationByEmail.ID != registration.ID)
            {
                if (!string.IsNullOrEmpty(existingRegistrationByEmail.CustomerID) &&
                    !string.IsNullOrEmpty(registration.CustomerID) &&
                    !existingRegistrationByEmail.CustomerID.Equals(registration.CustomerID, StringComparison.OrdinalIgnoreCase))
                {
                    return Blocked(
                        "This email address is associated with a different account. Please use a different email address.",
                        ResponseCode.DataValiationError,
                        RecurringCustomerScenarioResult.ScenarioType.Scenario2,
                        email, existingRegistrationByEmail, registration);
                }

                return LinkToExisting(email, existingRegistrationByEmail, bookedNumber,
                    "Link path (fallthrough) failed",
                    $"CRM AddAccounts exception for link path (fallthrough): Email='{email}', ExistingRegId={existingRegistrationByEmail.ID}",
                    accountNo => $"Recurring customer linking - new CRM account via AddAccounts: Email='{email}', ExistingRegId={existingRegistrationByEmail.ID}, CRMAccountID='{accountNo}', BookedNumberID={bookedNumber.ID}");
            }

            return result;
        }
    }
}