using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Micro.Family.DataContract;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.Core.POPlanServices;
using RestSharp;
using Newtonsoft.Json;
using System.Configuration;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.Family.V2
{
    public class NumberBooking_Reservation
    {
        private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string InitialReservePeriodBeforConfirm = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriodBeforConfirm"];
        private string InitialReserveUsingdeviceIdPeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReserveUsingdeviceIdPeriod"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int MaximumCountOfReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbers"]);
        private int MaximumCountOfCommitReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfCommitReservedNumbers"]);
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"];
        private string DefaultSearchPattern = System.Configuration.ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];
        private static string DeliveryFees = System.Configuration.ConfigurationManager.AppSettings["DELIVERY_FEES"];
        private static int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private static int BusinessSettingsIDforTheGoldPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheGoldPlanIDs"]);
        private static int BusinessSettingsIDforTheSilverPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheSilverPlanIDs"]);
        private static bool SavePlanFlag = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SavePlanFlag"]);
        private string NumPrefix = ConfigurationManager.AppSettings["NumPrefix"] ?? "0";

        public bool InitialReservation(string Email, string MSISDN, string lang, string process, out string _bookingCode, out string reservationDate, out int responseCode)
        {
            reservationDate = string.Empty;
            _bookingCode = string.Empty;
            int regId = -1;
            if (string.IsNullOrEmpty(MSISDN))
            {
                responseCode = 14;
                return false;
            }
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            while (MSISDN.StartsWith("0"))
            {
                MSISDN = MSISDN.Remove(0, 1);
            }
            if (string.IsNullOrEmpty(lang) || lang.ToLower() != "ar")
            {
                lang = "en";
            }

            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            //string MSISDN_returnFromNobill = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN.Remove(0, 3) : MSISDN;
            //MSISDN_returnFromNobill = "0" + MSISDN_returnFromNobill;
            using (WSCEntities db = new WSCEntities())
            {

                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                var RegidByEmail = db.Registration.FirstOrDefault(x => x.Email == Email);
                if (RegidByEmail == null)
                {
                    responseCode = 7;
                    return false;
                }
                else if (FatherRegidInt == RegidByEmail.ID)
                {
                    regId = FatherRegidInt;
                }
                else
                {
                    regId = RegidByEmail.ID;
                }
                POPlanServices POClient = new POPlanServices();
                var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                var codelst = POFamilyProdact.Select(x => Convert.ToString(x.ProductCode)).ToList();
                bool CheckForActiveNumberIfTheEmailForChild = db.Booked_Numbers.Where(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && codelst.Contains(x.ProductCode)).ToList().Count() > 0 ? true : false;
                if (CheckForActiveNumberIfTheEmailForChild == false)
                {

                    List<Booked_Numbers> CheckingNumbers = db.Booked_Numbers.Where(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)).ToList();
                    //Checking If the Customer Not The owner Have Other Number Initial or Committed in the database 

                    if ((CheckingNumbers != null && CheckingNumbers.Count >= 1) && FatherRegidInt != regId)
                    {
                        List<int> CheckingNumbersId = CheckingNumbers.Select(x => x.ID).ToList<int>();
                        List<Access> IfAccessFromAnotherFather = db.Access.Where(x => (CheckingNumbersId.Contains(x.BookedNumberID)) && x.RegID != FatherRegidInt && x.AccessTypeID == 1).ToList<Access>();
                        if (IfAccessFromAnotherFather == null || IfAccessFromAnotherFather.Count == 0)
                        {

                            foreach (Booked_Numbers _CheckingNumbers in CheckingNumbers)
                            {

                                IRestResponse response = null;
                                RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRemoveBookingURL"]);
                                RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RemoveBookingApiURL"], Method.POST);
                                request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                request.AddParameter("MSISDN", _CheckingNumbers.BookedNumber, ParameterType.QueryString);


                                response = client1.Execute(request);

                                var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                                dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());

                            }
                        }
                        else
                        {
                            responseCode = 13;
                            return false;
                        }
                    }
                }
                else
                {
                    responseCode = 14;
                    return false;
                }

                List<Booked_Numbers> CheckIfDelaerReg = db.Booked_Numbers.Where(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0 && x.IsDealerReg == true).ToList();
                List<int> CheckIfDelaerRegHaveAccessPinding = db.Access.Where(z => z.RegID == regId && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                List<Booked_Numbers> numbersWitheAcces1 = db.Booked_Numbers.Where(y => (CheckIfDelaerRegHaveAccessPinding.Contains(y.ID) && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 0 && y.IsDealerReg == true)).ToList();
                if (numbersWitheAcces1 != null && numbersWitheAcces1.Count > 0)
                {
                    CheckIfDelaerReg.AddRange(numbersWitheAcces1);
                }
                if (CheckIfDelaerReg != null && CheckIfDelaerReg.Count > 0)
                {
                    foreach (Booked_Numbers _checkIfDelaerReg in CheckIfDelaerReg)
                    {
                        //IRestResponse response = null;
                        //RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRemoveBookingURL"]);
                        //RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RemoveBookingApiURL"], Method.POST);
                        //request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        //request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                        //request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                        //request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        //request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        //request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        //request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        //request.AddParameter("MSISDN", _checkIfDelaerReg.BookedNumber, ParameterType.QueryString);


                        //response = client1.Execute(request);

                        //var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                        //dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());

                        using (ExternalApis.SCExternalApisClient client = new ExternalApis.SCExternalApisClient())
                        {
                            var check = client.CancelDelarRegistertion(_checkIfDelaerReg.BookedNumber);
                        }
                    }
                }

                Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (BookedNumber != null && (BookedNumber.ReservationStatus == (int)ReservationType.initial || BookedNumber.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                {
                    responseCode = 3;
                    return false;
                }
                else if (BookedNumber != null && BookedNumber.ReservationStatus == (int)ReservationType.commit)
                {
                    responseCode = 2;
                    return false;
                }

                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (registrationTbl != null)
                {
                    if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate > DateTime.Now).Count() >= MaximumCountOfReservedNumbers)
                    {// MAXIMUM NUMBER OF  Reservation
                        responseCode = 6;
                        return false;
                    }
                    if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit).Count() >= MaximumCountOfCommitReservedNumbers)
                    {// MAXIMUM NUMBER OF  Commit Reservation
                        responseCode = 9;
                        return false;
                    }


                    //Commented out by Adham -- will be checked later with promotions release 
                    //if (!ValidateVanityNumberWithPlans.ValidateNumberWithPaidPlan(RegId, MSISDN))
                    //{
                    //    responseCode = 11;
                    //    return false;
                    //}

                    responseCode = Reserve(MSISDN, registrationTbl, Email, process, lang, db, true, out _bookingCode, out reservationDate);

                    string CRMFamilyNumberBooking = ConfigurationManager.AppSettings["CRMFamilyNumberBooking"];
                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = RegidByEmail.CustomerID.ToString(), customerjourneystatus = CRMFamilyNumberBooking + "_" + process, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + MSISDN + " - Email: " + Email });
                    return true;
                }
                else if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                {
                    //  DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id");
                    registrationTbl = db.Registration.FirstOrDefault(x => x.ID == regId && string.IsNullOrEmpty(x.Email));
                    if (registrationTbl == null)
                    {
                        registrationTbl = new Registration
                        {
                            //DeviceId = DeviceID,
                            Email = "",
                            IsActive = true,
                        };
                        db.Registration.Add(registrationTbl);
                        db.SaveChanges();
                    }
                    if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit).Count() >= MaximumCountOfCommitReservedNumbers)
                    {
                        responseCode = 9;
                        return false;
                    }

                    responseCode = Reserve(MSISDN, registrationTbl, process, Email, lang, db, false, out _bookingCode, out reservationDate);

                    string CRMFamilyNumberBooking = ConfigurationManager.AppSettings["CRMFamilyNumberBooking"];
                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = RegidByEmail.CustomerID.ToString(), customerjourneystatus = CRMFamilyNumberBooking + "_" + process, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + MSISDN + " - Email: " + Email });
                    HttpClientContext.Add("BookingCode", _bookingCode);

                    return true;
                }
                else
                {
                    responseCode = 10;
                    return false;
                }
            }
        }

        public bool ReserveRandomForMNP(string email, string externalNumber, int operatorId, string lang, out BookedNumber bookedNumber, out int responseCode)
        {
            if (string.IsNullOrEmpty(lang) || lang.ToLower() != "ar")
            {
                lang = "en";
            }
            bookedNumber = new BookedNumber();
            bookedNumber.BookingStatus = LP.WSC.Core.Utilites.ReservationType.initial;
            int RegId = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            using (WSCEntities db = new WSCEntities())
            {
                if (externalNumber.StartsWith("0"))
                {
                    externalNumber = externalNumber.Remove(0, 1);
                }
                if (!externalNumber.StartsWith(COUNTRY_CODE))
                {
                    externalNumber = COUNTRY_CODE + externalNumber;
                }
                if (externalNumber.Length != 12)
                {
                    responseCode = 12;
                    return false;
                }
                Booked_Numbers external = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.BookedNumber == externalNumber);
                if (external != null)
                {
                    if (external.BookingExpiryDate > DateTime.Now && external.ReservationStatus == (int)ReservationType.MNPInitial)
                    {
                        if (external.RegId == RegId)
                        {
                            responseCode = 0;
                        }
                        else
                        {
                            responseCode = 11;
                            return false;
                        }
                    }
                }


                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == RegId);

                string DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id");/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/

                if (string.IsNullOrEmpty(DeviceID) && registrationTbl == null)
                {
                    responseCode = 10;
                    return false;
                }

                else if (!string.IsNullOrEmpty(DeviceID) && registrationTbl == null)
                {
                    DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
                    registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && string.IsNullOrEmpty(x.Email));
                    if (registrationTbl == null)
                    {
                        registrationTbl = new Registration
                        {
                            DeviceId = DeviceID,
                            Email = "",
                            IsActive = true,
                        };
                        db.Registration.Add(registrationTbl);
                        db.SaveChanges();
                    }
                }
                RegId = registrationTbl.ID;
                responseCode = 0;
                Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.MNPInitial && p.BookingExpiryDate > DateTime.Now);
                if (bookedNumbers != null)
                {
                    responseCode = 1;
                    return false;
                }

                // validate External Number
                DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
                string bookingCode = string.Empty;
                Booked_Numbers RandomNumbers = null;
                Booked_Numbers activeNumber = registrationTbl?.Booked_Numbers.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);
                if (activeNumber == null && registrationTbl.ChannelID != "DST")
                {
                    #region GetRandom
                    List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
                    NobillCommunicator.NumberManagementCalls.Response numberCollection = NumberBookingAPIs.GetAndReserveFreeNumber((int)VanityLevelId.Free, "Familyv2_ReserveRandomForMNP", (string)HttpClientContext.Get("APISessionId"), !string.IsNullOrEmpty(email) ? email : null);
                    if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
                    {
                        AvailableNumberList = convertToList(numberCollection.Numbers);
                    }
                    else
                    {
                        responseCode = 13;
                        return false;
                    }
                    string MSISDN = AvailableNumberList[0].phoneNumber; while (MSISDN.StartsWith("0")) MSISDN = MSISDN.Remove(0, 1); if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;

                    #endregion
                    #region ReserveRandomNumber
                    bookingCode = BookingCodeGenerator.GetBookingCode(AvailableNumberList[0].phoneNumber.Substring(AvailableNumberList[0].phoneNumber.Length - 7, 7));
                    RandomNumbers = new Booked_Numbers();
                    RandomNumbers.RegId = registrationTbl.ID;
                    RandomNumbers.BookedNumber = MSISDN;
                    RandomNumbers.ReservationTime = DateTime.Now;
                    RandomNumbers.ReservationStatus = (int)ReservationType.initial;
                    RandomNumbers.BookingStatus = 0;
                    RandomNumbers.NumberBookingCode = bookingCode;
                    RandomNumbers.BookingExpiryDate = InitialexpiryDate;
                    RandomNumbers.Email = email;
                    RandomNumbers.UserIP = HttpContext.Current.Items["UserIP"].ToString();
                    RandomNumbers.VanityLevelId = 1;
                    RandomNumbers.Language = lang;
                    RandomNumbers.OperatorId = operatorId;
                    db.Booked_Numbers.Add(RandomNumbers);
                    db.SaveChanges();
                    #endregion
                }
                else
                {
                    RandomNumbers = activeNumber;
                    bookingCode = activeNumber.NumberBookingCode;
                    MNPStaging MNPStagingobj = new MNPStaging() { CreationDate = DateTime.Now, MSISDN = externalNumber, RegId = RegId, BookedNumberId = RandomNumbers.ID, Opreator = (byte)operatorId, Status = (byte)MNPStatus.Pending };

                    MNPChangeNumberLog MNPChangeNumberLogObj = new MNPChangeNumberLog()
                    {
                        BookedNumbers = RandomNumbers.BookedNumber,
                        DataTime = DateTime.Now,
                        ExternalNumber = externalNumber,
                        Operator = operatorId,
                        RegId = RegId,
                        // SignatureId = Signature.ContentBase64,//to do call mnp system
                    };
                    db.MNPChangeNumberLog.Add(MNPChangeNumberLogObj);
                    db.MNPStaging.Add(MNPStagingobj);
                    db.SaveChanges();
                    bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted;
                }
                #region ReserveExternalNumber
                Booked_Numbers ExternalNumber = new Booked_Numbers();
                ExternalNumber.RegId = registrationTbl.ID;
                ExternalNumber.BookedNumber = externalNumber;
                ExternalNumber.ReservationTime = DateTime.Now;
                ExternalNumber.ReservationStatus = (int)ReservationType.MNPInitial;
                ExternalNumber.BookingStatus = 0;
                ExternalNumber.NumberBookingCode = bookingCode;
                ExternalNumber.BookingExpiryDate = InitialexpiryDate;
                ExternalNumber.Email = email;
                ExternalNumber.UserIP = HttpContext.Current.Items["UserIP"].ToString();
                ExternalNumber.VanityLevelId = 1;
                ExternalNumber.Language = lang;
                ExternalNumber.MNPReferenceId = RandomNumbers.ID;
                ExternalNumber.OperatorId = operatorId;
                db.Booked_Numbers.Add(ExternalNumber);
                db.SaveChanges();
                #endregion

                bookedNumber.BookingCode = RandomNumbers.NumberBookingCode;
                bookedNumber.ReservationDate = RandomNumbers.ReservationTime.ToWSCFormat();
                bookedNumber.PUKCode = ViewPUKcode(RandomNumbers.BookedNumber);
                bookedNumber.InTransferTo = externalNumber;
                bookedNumber.MSISDN = RandomNumbers.BookedNumber;
                bookedNumber.BookingStatus = LP.WSC.Core.Utilites.ReservationType.initial;
                bookedNumber.StatusDesc = LP.WSC.Core.Utilites.ReservationType.initial.ToString();
                bookedNumber.OperatorId = operatorId;
                bookedNumber.VanityLevelId = RandomNumbers.VanityLevelId == (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : (int)RandomNumbers.VanityLevelId;
                bookedNumber.MNPRecentStatus = (int)TransferStatus.noSubmitted;
                bookedNumber.ExpiryDate = Intervalfun(InitialReservePeriod).ToWSCFormat();
                bookedNumber.Status = 1;
                bookedNumber.TransferStatus = (int)MNPStatus.Pending;
                bookedNumber.NumberStatus = 1;


                List<Booked_Numbers> countOfInitialBooking = registrationTbl.Booked_Numbers.Where(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial).ToList();
                List<Booked_Numbers> countOfCommitedBooking = registrationTbl.Booked_Numbers.Where(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.commit).ToList();
                List<Booked_Numbers> MNPNumbers = registrationTbl.Booked_Numbers.Where(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.MNPInitial).ToList();
                if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                {
                    if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                    {
                        countOfCommitedBooking = countOfCommitedBooking.OrderBy(p => p.ID).Take((countOfInitialBooking.Count + countOfCommitedBooking.Count) - MaximumCountOfReservedNumbers).ToList();

                        foreach (Booked_Numbers number in countOfCommitedBooking)
                        {
                            CancelReserveExtraNumber(number.BookedNumber, registrationTbl.ID, MNPNumbers);
                        }
                    }
                    if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                    {
                        countOfInitialBooking = countOfInitialBooking.OrderBy(p => p.ID).Take((countOfInitialBooking.Count) - MaximumCountOfReservedNumbers).ToList();
                        foreach (Booked_Numbers item in countOfInitialBooking)
                        {
                            CancelReserveExtraNumber(item.BookedNumber, registrationTbl.ID, MNPNumbers);
                        }
                    }
                }
                HttpClientContext.Add("MNPExternalNumber", externalNumber);
            }
            return true;
        }

        private int Reserve(string MSISDN, Registration registration, string Email, string process, string lang, WSCEntities db, bool isUserHaveEmail, out string _bookingCode, out string ReservationDate, bool IsRandomNumber = false)
        {
            lang = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";

            int responseCode = -1;
            string ProductsCategory = null;
            _bookingCode = string.Empty;
            ReservationDate = string.Empty;
            DateTime InitialexpiryDate;
            try
            {
                lang = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
                string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
                NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(MSISDN);
                List<Core.POPlanServices.Service> AvailableService = null;
                if (IsRandomNumber)
                {
                    responseCode = 0;
                }
                else
                {
                    if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
                    {
                        responseCode = NumberBookingAPIs.ReserveVanityNumber(MSISDN, numberResponse.Number.Category);
                        if (responseCode != 0)
                        {
                            return responseCode = 2;
                        }
                    }
                    else
                    {
                        return responseCode = 2;
                    }
                }
                //-------------------Extra Check if the main Account Terminated And the user try to add IOT Device 
                if (process.ToLower() == "iot")
                {
                    if (!db.Booked_Numbers.Any(x => x.ProductCode == "1" && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == registration.ID))
                    {
                        return responseCode = 14;
                    }
                }


                string SessionidForOwner = (string)HttpClientContext.Get("APISessionId");
                //string accessRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == SessionidForOwner && x.APIKey == "RegId").APIValue;
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                if (process.ToLower() == "family")
                {
                    if (registration.ID == FatherRegidInt)
                    {
                        process = "family_same_email_onboarding";
                        ProductsCategory = System.Configuration.ConfigurationManager.AppSettings["productAttribute"];
                    }
                    else
                    {
                        process = "family_new_email_onboarding";
                        ProductsCategory = System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"];
                    }
                }
                else
                {
                    process = "iot_onboarding";
                    ProductsCategory = System.Configuration.ConfigurationManager.AppSettings["iotAttribute"];
                }

                if (!isUserHaveEmail)
                {
                    InitialexpiryDate = Intervalfun(InitialReserveUsingdeviceIdPeriod);
                    HttpClientContext.Add("InitialReservePeriod", InitialReserveUsingdeviceIdPeriod);
                    HttpClientContext.Add("ResponseCode", "9");
                }
                else
                {

                    if (IsRandomNumber && process != "iot_onboarding") InitialexpiryDate = Intervalfun(InitialReservePeriodBeforConfirm);
                    else InitialexpiryDate = Intervalfun(InitialReservePeriod);
                    HttpClientContext.Add("InitialReservePeriod", InitialReservePeriod);
                    HttpClientContext.Add("BookedNumberExpiresWithin", System.Configuration.ConfigurationManager.AppSettings["BookedNumberExpiresWithin"] ?? string.Empty);

                }
                HttpClientContext.Add("BookedNumber", MSISDN);
                POPlanServices client = new POPlanServices();
                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();

                dicSelectorConfig["OnBoardingSubflowName"] = process;
                product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });



                POPlanServices POClient = new POPlanServices();
                var POFamilyProdact = POClient.GetProductsByCategory(ProductsCategory);
                var productcodes = POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                //--------------------------------check if the number is reserve Befor for the Same Account And Had Tag name -----------------------------------------------------
                string TageName = string.Empty;
                Booked_Numbers NumberDetails = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == registration.ID && (x.ReservationStatus == (int)ReservationType.autoCancel || x.ReservationStatus == (int)ReservationType.cancel));
                if (NumberDetails != null && NumberDetails.TagName != null)
                {
                    TageName = NumberDetails.TagName;
                }
                //-----------------------------------------------------------------------------------------------------------------------------------------------------------------
                //vanity change 
                VanityLevels vanityDetails = db.VanityLevels.FirstOrDefault(x => x.VanityID == numberResponse.Number.Category && (x.Version == VanityVersion || x.Version == null));
                //--------promo code list ----------------------

                var childSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).Where(x => x.IsPlanPaid == false && x.ServicePaymentId == null && x.RegId == registration.ID).FirstOrDefault();
                string childCode = childSelectedPlan != null ? childSelectedPlan.ProductCode : null;
                //   string initialCode = productcodes != null && productcodes.Count() > 0 ? productcodes.Min() : "1";
                string initialCode = (string)HttpClientContext.Get("Virgin-Brand").ToLower() == "virgin" ? "1" : "5";

                List<PromoCode> promocods = db.PromoCode.ToList();
                //----------------------------
                Booked_Numbers booked_numbers = new Booked_Numbers();
                booked_numbers.RegId = registration.ID;
                booked_numbers.BookedNumber = MSISDN;
                booked_numbers.ReservationTime = DateTime.Now;
                booked_numbers.ReservationStatus = (int)ReservationType.initial;
                booked_numbers.BookingStatus = 0;
                booked_numbers.NumberBookingCode = bookingCode;
                booked_numbers.BookingExpiryDate = InitialexpiryDate;
                booked_numbers.Email = Email;
                booked_numbers.UserIP = (string)HttpClientContext.Get("UserIP");/*HttpContext.Current.Items["UserIP"].ToString();*/
                booked_numbers.VanityLevelId = vanityDetails == null ? 0 : vanityDetails.Id /*== (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : numberResponse.Number.Category*/;
                booked_numbers.Language = lang;
                booked_numbers.ProductCode = !string.IsNullOrEmpty(childCode) ? childCode : productcodes.FirstOrDefault();

                db.Booked_Numbers.Add(booked_numbers);

                db.SaveChanges();

                var chickIfHavePrimaryNumber = db.Booked_Numbers.Any(x => x.RegId == registration.ID && x.IsPrimary == true && (x.ReservationStatus == 3 || x.ReservationStatus == 1));
                if (chickIfHavePrimaryNumber == false)
                {

                    IRestResponse response = null;
                    RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSetPrimaryURL"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["SetPrimaryApiURL"], Method.POST);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    //request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
                    response = client1.Execute(request);
                    var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                    dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
                }


                if (FatherRegidInt != registration.ID)
                {
                    int booked_id = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.initial).ID;
                    Access acces = new Access();
                    acces.RegID = FatherRegidInt;
                    acces.BookedNumberID = booked_id;
                    acces.AccessTypeID = 1;
                    acces.TagName = TageName;
                    db.Access.Add(acces);
                    //add booked Number Id in user selected plan table 
                    UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == registration.ID);
                    if (UserPlan != null)
                    {
                        UserPlan.BookedNumberId = booked_id;
                        if (UserPlan.ProductCode != null && productcodes.Contains(UserPlan.ProductCode))
                            booked_numbers.ProductCode = UserPlan.ProductCode;
                    }
                    //add booked Number Id in CustomerAgeRange table 
                    CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.SubRegId == registration.ID);
                    if (oCustomerAgeRange != null)
                    {
                        oCustomerAgeRange.BookedNumberId = booked_id;
                        List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == registration.ID).ToList();
                        if (Customeroffer != null && Customeroffer.Count > 0)
                        {
                            Customeroffer.ForEach(x => x.BookedNumberId = booked_id);
                            //db.SaveChanges();
                        }
                    }

                    ESimDetails SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true);
                    if (SimDetails != null)
                    {
                        SimDetails.BookedNumberID = booked_id;
                    }


                    //-------------------ReAssigne Extras ----//
                    List<UserSelectedAddOns> userAddOns = db.UserSelectedAddOns.Where(x => x.RegID == registration.ID && x.BookedNumberId != null).ToList();
                    userAddOns.ForEach(x => x.BookedNumberId = booked_id);
                    //-------------------ReAssigne Extras ----//

                    PromoForLater _promoforlater = db.PromoForLater.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegID == registration.ID && x.IsReserved == true);
                    if (_promoforlater != null)
                    {
                        _promoforlater.BookedNumberID = booked_id;
                        _promoforlater.RegID = registration.ID;
                    }

                    db.SaveChanges();


                }
                else
                {
                    booked_numbers.TagName = TageName;
                    //add booked Number Id in user selected plan table 
                    int booked_id = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.initial).ID;
                    var FatherbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == registration.ID && x.BookingStatus == 1 && x.IsPrimary);
                    UserSelectedPlan UserPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == FatherRegidInt);
                    CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.SubRegId == FatherRegidInt);
                    List<CustomersOffers> Customeroffers = db.CustomersOffers.Where(x => x.RegId == FatherRegidInt).ToList();
                    if (UserPlan != null && UserPlan.BookedNumberId == null)
                    {
                        ESimDetails SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true && x.BookedNumberID == null);
                        if (SimDetails != null)
                            SimDetails.BookedNumberID = booked_id;

                        UserPlan.BookedNumberId = booked_id;
                        if (UserPlan.ProductCode != null && productcodes.Contains(UserPlan.ProductCode))
                            booked_numbers.ProductCode = UserPlan.ProductCode;
                        oCustomerAgeRange.BookedNumberId = booked_id;
                        if (Customeroffers != null)
                        {
                            List<int> LOBookedNumberID = Customeroffers.Where(y => y.BookedNumberId != null).Select(y => y.BookedNumberId ?? 0).ToList();
                            List<Booked_Numbers> CustomerofferNumberDetails = db.Booked_Numbers.Where(x => LOBookedNumberID.Contains(x.ID)).ToList();
                            foreach (var Customeroffer in Customeroffers)
                            {
                                if (Customeroffer.BookedNumberId == null)
                                {
                                    PromoCode promocode = promocods.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                    if (promocode != null)
                                    {
                                        bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == promocode.ID);
                                        if (!_redeemed)
                                        {
                                            Customeroffer.BookedNumberId = booked_id;
                                            db.SaveChanges();
                                        }
                                    }
                                    else
                                    {
                                        var oExtraPromoCode = db.ExtraPromoCode.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                        if (oExtraPromoCode != null)
                                        {
                                            bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == oExtraPromoCode.Id);
                                            if (!_redeemed)
                                            {
                                                Customeroffer.BookedNumberId = booked_id;
                                                db.SaveChanges();
                                            }
                                        }
                                    }

                                }
                                else
                                {
                                    // get Booked number detais
                                    bool isNumberValed = CustomerofferNumberDetails.Any(x => x.ID == Customeroffer.BookedNumberId && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                    if (isNumberValed)
                                    {
                                        Customeroffer.BookedNumberId = booked_id;
                                        db.SaveChanges();
                                    }
                                }
                            }
                        }
                    }
                    else if (UserPlan != null && UserPlan.BookedNumberId != null)
                    {
                        if (db.Booked_Numbers.Any(x => x.ID == UserPlan.BookedNumberId && x.BookingStatus == 0))
                        {
                            ESimDetails SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true && x.BookedNumberID == UserPlan.BookedNumberId);
                            if (SimDetails != null)
                                SimDetails.BookedNumberID = booked_id;
                            UserPlan.BookedNumberId = booked_id;
                            oCustomerAgeRange.BookedNumberId = booked_id;
                            var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == booked_id);
                            if (UserPlan.ProductCode != null)
                                BookedNumber.ProductCode = UserPlan.ProductCode;
                            if (Customeroffers != null)
                            {
                                List<int> LOBookedNumberID = Customeroffers.Where(y => y.BookedNumberId != null).Select(y => y.BookedNumberId ?? 0).ToList();
                                List<Booked_Numbers> CustomerofferNumberDetails = db.Booked_Numbers.Where(x => LOBookedNumberID.Contains(x.ID)).ToList();
                                foreach (var Customeroffer in Customeroffers)
                                {
                                    if (Customeroffer.BookedNumberId == null || Customeroffer.BookedNumberId == UserPlan.BookedNumberId)
                                    {
                                        Customeroffer.BookedNumberId = booked_id;
                                    }
                                    else
                                    {
                                        // get Booked number detais
                                        bool isNumberValed = CustomerofferNumberDetails.Any(x => x.ID == Customeroffer.BookedNumberId && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                        if (isNumberValed)
                                        {

                                            PromoCode promocode = promocods.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                            if (promocode != null)
                                            {
                                                bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == promocode.ID);
                                                if (!_redeemed)
                                                    Customeroffer.BookedNumberId = booked_id;
                                            }
                                            else
                                            {
                                                var oExtraPromoCode = db.ExtraPromoCode.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                                if (oExtraPromoCode != null)
                                                {
                                                    bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == oExtraPromoCode.Id);
                                                    if (!_redeemed)
                                                        Customeroffer.BookedNumberId = booked_id;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else if (db.Booked_Numbers.Any(x => x.RegId == registration.ID && x.ReservationStatus == (int)ReservationType.initial))
                        {
                            oCustomerAgeRange.BookedNumberId = booked_id;


                            if (UserPlan != null && db.Booked_Numbers.Any(x => x.ID == UserPlan.BookedNumberId && x.ReservationStatus != (int)ReservationType.commit && x.ReservationStatus != (int)ReservationType.Termination))
                            {
                                booked_numbers.ProductCode = UserPlan.ProductCode;
                                if (UserPlan.BookedNumberId != FatherbookedNumber.ID)
                                    UserPlan.BookedNumberId = booked_id;
                            }

                            if (Customeroffers != null)
                            {
                                List<int> LOBookedNumberID = Customeroffers.Where(y => y.BookedNumberId != null).Select(y => y.BookedNumberId ?? 0).ToList();
                                List<Booked_Numbers> CustomerofferNumberDetails = db.Booked_Numbers.Where(x => LOBookedNumberID.Contains(x.ID)).ToList();
                                foreach (var Customeroffer in Customeroffers)
                                {
                                    if (Customeroffer.BookedNumberId == null)
                                    {
                                        PromoCode promocode = promocods.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                        if (promocode != null)
                                        {
                                            bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == promocode.ID);
                                            if (!_redeemed)
                                                Customeroffer.BookedNumberId = booked_id;
                                        }
                                        else
                                        {
                                            var oExtraPromoCode = db.ExtraPromoCode.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                            if (oExtraPromoCode != null)
                                            {
                                                bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == oExtraPromoCode.Id);
                                                if (!_redeemed)
                                                    Customeroffer.BookedNumberId = booked_id;
                                            }
                                        }

                                    }
                                    else
                                    {
                                        // get Booked number detais
                                        bool isNumberValed = CustomerofferNumberDetails.Any(x => x.ID == Customeroffer.BookedNumberId && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                        if (isNumberValed)
                                        {

                                            PromoCode promocode = promocods.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                            if (promocode != null)
                                            {
                                                bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == promocode.ID);
                                                if (!_redeemed)
                                                    Customeroffer.BookedNumberId = booked_id;
                                            }
                                            else
                                            {
                                                var oExtraPromoCode = db.ExtraPromoCode.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                                if (oExtraPromoCode != null)
                                                {
                                                    bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == oExtraPromoCode.Id);
                                                    if (!_redeemed)
                                                        Customeroffer.BookedNumberId = booked_id;
                                                }
                                            }
                                        }

                                    }
                                }
                            }

                            db.SaveChanges();
                        }
                    }
                    else if (UserPlan == null && oCustomerAgeRange != null)
                    {
                        oCustomerAgeRange.BookedNumberId = booked_id;

                        if (Customeroffers != null)
                        {
                            List<int> LOBookedNumberID = Customeroffers.Where(y => y.BookedNumberId != null).Select(y => y.BookedNumberId ?? 0).ToList();
                            List<Booked_Numbers> CustomerofferNumberDetails = db.Booked_Numbers.Where(x => LOBookedNumberID.Contains(x.ID)).ToList();
                            foreach (var Customeroffer in Customeroffers)
                            {
                                if (Customeroffer.BookedNumberId == null)
                                {

                                    PromoCode promocode = promocods.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                    if (promocode != null)
                                    {
                                        bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == promocode.ID);
                                        if (!_redeemed)
                                        {
                                            Customeroffer.BookedNumberId = booked_id;
                                            db.SaveChanges();
                                        }
                                    }
                                    else
                                    {
                                        var oExtraPromoCode = db.ExtraPromoCode.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                        if (oExtraPromoCode != null)
                                        {
                                            bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == oExtraPromoCode.Id);
                                            if (!_redeemed)
                                            {
                                                Customeroffer.BookedNumberId = booked_id;
                                                db.SaveChanges();
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    // get Booked number detais
                                    bool isNumberValed = CustomerofferNumberDetails.Any(x => x.ID == Customeroffer.BookedNumberId && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                    if (isNumberValed)
                                    {

                                        PromoCode promocode = promocods.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                        if (promocode != null)
                                        {
                                            bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == promocode.ID);
                                            if (!_redeemed)
                                            {
                                                Customeroffer.BookedNumberId = booked_id;
                                                db.SaveChanges();
                                            }
                                        }
                                        else
                                        {
                                            var oExtraPromoCode = db.ExtraPromoCode.FirstOrDefault(x => x.PromoID == Customeroffer.PromotionId && x.PluginCode == Customeroffer.PluginCode);
                                            if (oExtraPromoCode != null)
                                            {
                                                bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == oExtraPromoCode.Id);
                                                if (!_redeemed)
                                                {
                                                    Customeroffer.BookedNumberId = booked_id;
                                                    db.SaveChanges();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    //-------------------------ReAssigned Extras ---------------------//
                    Booked_Numbers OldNumberdetails = null;
                    List<UserSelectedAddOns> userAddOns = db.UserSelectedAddOns.Where(x => x.RegID == registration.ID && x.BookedNumberId != null).ToList();
                    int OldBookednumberId = userAddOns.OrderByDescending(x => x.CreationDate).Select(x => x.BookedNumberId).FirstOrDefault() ?? 0;

                    if (OldBookednumberId != 0)
                        OldNumberdetails = db.Booked_Numbers.FirstOrDefault(x => x.ID == OldBookednumberId && !(x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));

                    if (OldNumberdetails != null)
                        userAddOns.Where(x => x.BookedNumberId == OldNumberdetails.ID).ToList().ForEach(x => x.BookedNumberId = booked_id);

                    //---------------------------------------------------------------//


                    PromoForLater _promoforlater = db.PromoForLater.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsReserved == true);
                    if (_promoforlater != null)
                    {


                        bool _redeemed = db.RedeemedPromotion.Any(x => x.RegID == registration.ID && x.PromoCodeID == _promoforlater.PromoCodeID);

                        if (!_redeemed)
                        {
                            _promoforlater.BookedNumberID = booked_id;
                            _promoforlater.RegID = registration.ID;
                        }

                    }

                    db.SaveChanges();
                }
                //----------------------------------------ReAssigned Allowance for the sub Account------------------------------------
                Booked_Numbers UserExpiredNumber = db.Booked_Numbers.OrderByDescending(z => z.BookingExpiryDate).FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.autoCancel);
                if (UserExpiredNumber != null)
                {
                    UserSelectedAddOns userAddOns = db.UserSelectedAddOns.FirstOrDefault(x => x.RegID == UserExpiredNumber.RegId && x.BookedNumberId == UserExpiredNumber.ID);
                    if (userAddOns != null)
                    {
                        userAddOns.BookedNumberId = booked_numbers.ID;
                        db.SaveChanges();
                    }
                }

                //------------------------------------------------------------------------------------------------------------------------
                int vanityId = vanityDetails != null ? vanityDetails.Id : 0;
                Booked_Numbers paidNumber = db.Booked_Numbers.Where(x => x.RegId == registration.ID && x.ServicePaymentId != null && x.ServicePayment.IsConfirmed == true && x.VanityLevelId == vanityId && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel) && x.BookingStatus != 1).OrderByDescending(y => y.ReservationTime).FirstOrDefault();
                if (paidNumber != null && !(db.Booked_Numbers.Any(x => x.ServicePaymentId == paidNumber.ServicePaymentId && x.ReservationStatus == 3)))
                {
                    var plan = db.UserSelectedPlan.FirstOrDefault(x => x.ServicePaymentId == paidNumber.ServicePaymentId);
                    if (!(db.Booked_Numbers.Any(x => x.ID == plan.BookedNumberId && x.ReservationStatus == 3 && x.BookingStatus == 1)))
                    {
                        booked_numbers.ReservationStatus = (int)ReservationType.commit;
                        booked_numbers.ServicePaymentId = paidNumber.ServicePaymentId;
                        VanityLevels vanitylevels = new VanityLevels();
                        string commitPeriod = "";
                        commitPeriod = vanityDetails != null ? vanityDetails.CommitPeriod : "";
                        booked_numbers.CommitReservationTime = DateTime.Now;
                        DateTime commitexpiryDate = Intervalfun(commitPeriod);
                        booked_numbers.BookingExpiryDate = commitexpiryDate;
                        booked_numbers.ProductCode = paidNumber.ProductCode;
                        var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                        booked_numbers.Registration.CustomerID = FatherRegistration.CustomerID;
                        booked_numbers.CRMAccountID = paidNumber.CRMAccountID;

                        db.SaveChanges();
                    }
                }
                _bookingCode = booked_numbers.NumberBookingCode;
                ReservationDate = booked_numbers.ReservationTime.ToWSCFormat();
                return 0;
            }
            catch (Exception ex)
            {
                int NumbermangmentResponse = -1;
                Booked_Numbers unreservednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (unreservednumber == null)
                    NumbermangmentResponse = NumberBookingAPIs.UnReserveNumber(MSISDN);
                LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetFamilyRandomNumbers", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id"), ex + "Numbermangmentresponse" + '=' + NumbermangmentResponse);
                return 0;
            }
        }

        public DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }

        private List<AvailableNumbers> convertToList(string[] numberList)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            VanityLevels MainVanityLevel = GetAllVanityLevel().FirstOrDefault();
            string[] numberArray = Array.FindAll<string>(numberList, delegate (string nameValuePair)
            {
                string[] numberArr = nameValuePair.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (numberArr.Length == 2 && !string.IsNullOrEmpty(numberArr[0]))
                {
                    AvailableNumbers AvailableNumber = new AvailableNumbers();
                    string num = NumPrefix + numberArr[0].Substring(3);
                    AvailableNumber.phoneNumber = num;
                    AvailableNumber.price = MainVanityLevel.Price.ToString();
                    AvailableNumber.DeliveryFees = DeliveryFees;
                    AvailableNumbersList.Add(AvailableNumber);
                    return true;
                }
                return false;
            });

            return AvailableNumbersList;
        }

        private List<VanityLevels> GetAllVanityLevel()
        {
            using (WSCEntities db = new WSCEntities())
            {
                var vanitLevel = db.VanityLevels.Where(v => v.IsActive == true).ToList();
                return vanitLevel;
            }
        }

        public string ViewPUKcode(string msisdn)
        {
            string ViewPUKcode = null;
            msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
            LP.WSC.NobillCommunicator.VMNobillAPIs.SIMData SIMDataDetails = null;
            int result = -1;
            result = NobillCustomerDetails.GetSimeData(msisdn, out SIMDataDetails);
            if (result == 0)
            {
                ViewPUKcode = SIMDataDetails.puk1;
            }
            return ViewPUKcode;
        }

        private void CancelReserveExtraNumber(string MSISDN, int regId, List<Booked_Numbers> MNPlist)
        {
            using (WSCEntities db = new WSCEntities())
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }
                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.MNPInitial || z.ReservationStatus == (int)ReservationType.commit) && z.BookingStatus != 1).ToList();
                int responseCode = -1;
                foreach (var number in bookedNumber)
                {
                    int? ReservationStatus = number.ReservationStatus;
                    responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                    if (responseCode == 0)
                    {
                        try
                        {
                            number.ReservationStatus = (int)ReservationType.autoCancel;
                            number.CancelReservationTime = DateTime.Now;

                            Booked_Numbers MNP = MNPlist.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                            if (MNP != null)
                            {
                                Booked_Numbers MNPnumber = db.Booked_Numbers.FirstOrDefault(p => p.ID == MNP.ID);
                                MNPnumber.ReservationStatus = (int)ReservationType.autoCancel;
                                MNPnumber.CancelReservationTime = DateTime.Now;
                            }
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                            number.ReservationStatus = ReservationStatus;
                            db.SaveChanges();
                        }
                    }
                }
            }
        }

        private List<AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                AvailableNumbers AvailableNumber = new AvailableNumbers();
                string num = NumPrefix + item.Value.Substring(3);
                AvailableNumbersList.Add(new AvailableNumbers() { phoneNumber = num });
            }
            return AvailableNumbersList;
        }

        public bool ReservRandomNumber(string Email, string process, out BookedNumber bookedNumber, out int responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                List<Booked_Numbers> numbersWitheAccess = null;
                List<Booked_Numbers> accountRecoveryNumbers = null;
                List<Access> AllMainAccountSubNumbers = null;
                List<Booked_Numbers> MainAccountReservedNumbers = null;
                List<Booked_Numbers> SubAccountReservedNumbers = null;
                bool CheckForActiveNumberIfTheEmailForChild = false;
                string MSISDN = string.Empty;
                string ReservationDate = string.Empty;
                string _bookingCode = string.Empty;
                bookedNumber = new BookedNumber();
                int regId = -1;
                // string deviceID = null;
                responseCode = 0;
                //  int RegidByEmail = db.Registration.FirstOrDefault(x => x.Email == Email).ID;
                //  deviceID = (string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                List<Registration> UserRegistrations = db.Registration.Where(x => x.ID == FatherRegidInt || x.Email == Email).ToList<Registration>();
                var FatherRegistration = UserRegistrations.FirstOrDefault(x => x.ID == FatherRegidInt);
                var RegidByEmail = UserRegistrations.FirstOrDefault(x => x.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase));
                if (RegidByEmail == null)
                {
                    responseCode = 7;
                    return false;
                }
                else if (FatherRegidInt == RegidByEmail.ID)
                {
                    regId = FatherRegidInt;
                    MainAccountReservedNumbers = db.Booked_Numbers.Where(x => x.RegId == regId).ToList<Booked_Numbers>();
                }
                else
                {
                    regId = RegidByEmail.ID;
                    SubAccountReservedNumbers = db.Booked_Numbers.Include("Access").Where(x => x.RegId == regId).ToList<Booked_Numbers>();
                    CheckForActiveNumberIfTheEmailForChild = SubAccountReservedNumbers.Any(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.ProductCode == ((int)DataContract.FamilydProcesses.FamilyNewEmail).ToString());
                }
                if (SubAccountReservedNumbers != null)
                {
                    if (CheckForActiveNumberIfTheEmailForChild == false)
                    {

                        List<Booked_Numbers> CheckingNumbers = SubAccountReservedNumbers.Where(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)).ToList();
                        //Checking If the Customer Not The owner Have Other Number Initial or Committed in the database 

                        if ((CheckingNumbers != null && CheckingNumbers.Count >= 1) && FatherRegidInt != regId)
                        {
                            List<int> CheckingNumbersId = CheckingNumbers.Select(x => x.ID).ToList<int>();
                            AllMainAccountSubNumbers = db.Access.Where(x => x.RegID == FatherRegidInt && x.AccessTypeID == 1).ToList<Access>();
                            bool CheckingIfNumbersForTheSameMainAccount = AllMainAccountSubNumbers.Any(x => CheckingNumbersId.Contains(x.BookedNumberID));
                            if (CheckingIfNumbersForTheSameMainAccount)
                            {
                                foreach (Booked_Numbers _CheckingNumbers in CheckingNumbers)
                                {

                                    IRestResponse response = null;
                                    RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRemoveBookingURL"]);
                                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RemoveBookingApiURL"], Method.POST);
                                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                    request.AddParameter("MSISDN", _CheckingNumbers.BookedNumber, ParameterType.QueryString);


                                    response = client1.Execute(request);

                                    var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                                    dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());

                                }
                            }

                            else
                            {
                                responseCode = 12;
                                return false;
                            }


                        }
                    }

                    else
                    {
                        responseCode = 13;
                        return false;
                    }
                }
                // List<Booked_Numbers> CheckIfDelaerReg = db.Booked_Numbers.Where(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0 && x.IsDealerReg == true ).ToList();
                if (AllMainAccountSubNumbers != null)
                {
                    List<int> CheckIfDelaerRegHaveAccessPinding = AllMainAccountSubNumbers.Where(z => z.RegID == FatherRegidInt).Select(b => b.BookedNumberID).ToList();
                    numbersWitheAccess = db.Booked_Numbers.Where(y => ((CheckIfDelaerRegHaveAccessPinding.Contains(y.ID) || y.RegId == FatherRegidInt) && y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 0 && y.IsDealerReg == true)).ToList();
                }
                if (numbersWitheAccess != null && numbersWitheAccess.Count > 0)
                {
                    foreach (Booked_Numbers _checkIfDelaerReg in numbersWitheAccess)
                    {

                        using (ExternalApis.SCExternalApisClient client = new ExternalApis.SCExternalApisClient())
                        {
                            var check = client.CancelDelarRegistertion(_checkIfDelaerReg.BookedNumber);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(Email) || regId != -1)
                {
                    if (MainAccountReservedNumbers != null /*|| MainAccountReservedNumbers.Count != 0*/)
                    {
                        accountRecoveryNumbers = MainAccountReservedNumbers.Where(p => p.RegId == regId && p.BookingStatus == 2 && p.Registration.AccountStatus == (int)AccountStatus.AccountRecovery).ToList();
                    }
                    else if (SubAccountReservedNumbers != null || SubAccountReservedNumbers.Count != 0)
                    {
                        accountRecoveryNumbers = SubAccountReservedNumbers.Where(p => p.RegId == regId && p.BookingStatus == 2 && p.Registration.AccountStatus == (int)AccountStatus.AccountRecovery).ToList();
                    }
                    if (accountRecoveryNumbers != null || accountRecoveryNumbers.Count > 0)
                    {
                        foreach (Booked_Numbers num in accountRecoveryNumbers)
                        {
                            DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
                            num.BookingExpiryDate = InitialexpiryDate;
                            num.ReservationStatus = (int)ReservationType.initial;
                            db.SaveChanges();

                        }
                    }
                    var booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookingExpiryDate >= DateTime.Now && x.ReservationStatus == (int)ReservationType.initial);
                    if (booked_numbers != null && FatherRegidInt != regId)
                    {
                        bookedNumber = GetUserInitialBookedNumbers((int)booked_numbers.RegId);
                        responseCode = 0;
                        return true;
                    }
                }
                else
                {
                    var booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookingExpiryDate >= DateTime.Now && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    if (booked_numbers != null && FatherRegidInt != regId)
                    {
                        if (booked_numbers.ReservationStatus == (int)ReservationType.initial)
                        {
                            bookedNumber = GetUserInitialBookedNumbers((int)booked_numbers.RegId);
                            responseCode = 0;
                            return true;
                        }
                    }
                }
                var pindingnumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookingExpiryDate >= DateTime.Now && (x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)));
                if (pindingnumber != null)
                {
                    bookedNumber = GetUserInitialBookedNumbers((int)pindingnumber.RegId);
                    responseCode = 0;
                    return true;
                }
                var numberCollection = NumberBookingAPIs.GetAndReserveFreeNumber((int)VanityLevelId.Free, "FamilyV2_ReservRandomNumber", (string)HttpClientContext.Get("APISessionId"), !string.IsNullOrEmpty(Email) ? Email : null);


                if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
                {
                    if (numberCollection.Numbers[0].Value != null)
                    {
                        MSISDN = numberCollection.Numbers[0].Value; if (MSISDN.StartsWith("0")) MSISDN.Remove(0, 1); if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;
                    }
                    else
                    {
                        responseCode = 11;
                        LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers-numberCollection-NULL", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id"));
                        return false;
                    }
                }
                else
                {
                    responseCode = 12;
                    LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id") + " Message:" + numberCollection.Message);
                    return false;
                }
                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (registrationTbl != null /*&& regId != -1*/)
                {
                    if (regId != FatherRegidInt)
                    {
                        var Access = db.Access.Where(x => x.RegID == FatherRegidInt && x.AccessTypeID == 1).ToList<Access>().Select(x => x.Booked_Numbers).ToList();
                        var AccessCount = Access.Where(x => x.ReservationStatus == 3 && x.BookingStatus == 1).Count();
                        int SIMcount = FatherRegistration.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit);
                        if ((SIMcount + AccessCount) >= MaximumCountOfCommitReservedNumbers)
                        {
                            responseCode = 9;
                            return false;
                        }
                    }
                    if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) >= MaximumCountOfCommitReservedNumbers)
                    {
                        responseCode = 9;
                        return false;
                    }
                    responseCode = Reserve(MSISDN, registrationTbl, Email, process, "en", db, true, out _bookingCode, out ReservationDate, true);
                    bookedNumber = GetUserInitialBookedNumbers(regId);

                    string CRMFamilyNumberBooking = ConfigurationManager.AppSettings["CRMFamilyRandomNumberBooking"];
                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = RegidByEmail.CustomerID.ToString(), customerjourneystatus = CRMFamilyNumberBooking + "_" + process, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + MSISDN + " - Email: " + Email });

                    return true;
                }
                else if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                {
                    registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == (string)HttpClientContext.Get("Virgin-Device-Id") && x.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    if (registrationTbl == null)
                    {
                        registrationTbl = new Registration
                        {
                            DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id"),
                            Email = "DC58BCCFFAE04B1DA89E76E05BAA54A2",
                            IsActive = true,
                        };
                        db.Registration.Add(registrationTbl);
                        db.SaveChanges();
                    }
                    int AccessCount = AllMainAccountSubNumbers != null ? AllMainAccountSubNumbers.Count() : 0;
                    if ((registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) + AccessCount) >= MaximumCountOfCommitReservedNumbers)
                    {
                        responseCode = 9;
                        return false;
                    }
                    responseCode = Reserve(MSISDN, registrationTbl, registrationTbl.Email, process, "en", db, false, out _bookingCode, out ReservationDate, true);
                    HttpClientContext.Add("BookingCode", _bookingCode);
                    HttpClientContext.Add("BookedNumber", MSISDN);
                    bookedNumber = GetUserInitialBookedNumbers(registrationTbl.ID);

                    string CRMFamilyNumberBooking = ConfigurationManager.AppSettings["CRMFamilyRandomNumberBooking"];
                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = RegidByEmail.CustomerID.ToString(), customerjourneystatus = CRMFamilyNumberBooking + "_" + process, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "MSISDN: " + MSISDN + " - Email: " + Email });

                    return true;
                }
                else
                {
                    responseCode = 4;
                    return false;
                }

            }
        }

        public BookedNumber GetUserInitialBookedNumbers(int regId)
        {

            BookedNumber bookednumber = new BookedNumber();
            //POPlanServices client = new POPlanServices();
            //List<Core.ExternalProductAPIs.Product> productList = new List<Core.ExternalProductAPIs.Product>();
            //Dictionary<string, string> customerDetails = new Dictionary<string, string>();
            //customerDetails["OnBoardingSubflowName"] = "true";
            //productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = customerDetails });
            using (WSCEntities db = new WSCEntities())
            {
                //string SessionidForOwner = (string)HttpClientContext.Get("APISessionId");
                //string accessRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == SessionidForOwner && x.APIKey == "RegId").APIValue;
                var bookednumbers = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.initial) || (x.ReservationStatus == (int)ReservationType.initial && x.BookingStatus == 2) || (x.ReservationStatus == (int)ReservationType.commit)) && x.BookingExpiryDate >= DateTime.Now);
                if (bookednumbers != null)
                {
                    bookednumber = new BookedNumber();

                    bookednumber.BookingCode = bookednumbers.NumberBookingCode;
                    bookednumber.BookingStatus = ReservationType.initial;
                    bookednumber.ExpiryDate = bookednumbers.BookingExpiryDate.ToWSCFormat();// as per SA (Lope) request, the dates needed in ISO 8601 Format.
                    bookednumber.MSISDN = bookednumbers.BookedNumber;
                    bookednumber.NumberStatus = 1;
                    bookednumber.ReservationDate = bookednumbers.ReservationTime.ToWSCFormat(); // as per SA (Lope) request, the dates needed in ISO 8601 Format.
                    bookednumber.Status = 1;
                    bookednumber.StatusDesc = Convert.ToString(ReservationType.initial);
                    bookednumber.SubscriptionStatus = 0;
                    bookednumber.SubscriptionStatusChangeDays = 0;
                    bookednumber.TransferStatus = 0;
                    bookednumber.VanityLevelId = (int)bookednumbers.VanityLevels.VanityID;
                    bookednumber.MNPRecentStatus = (int)TransferStatus.noSubmitted;
                    bookednumber.ProductCode = bookednumbers.ProductCode;


                }
            }
            return bookednumber;
        }

    }
}
