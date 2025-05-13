using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.PACI;
using System;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using System.Linq;
using System.Configuration;
using RestSharp;
using Newtonsoft.Json;
using System.Collections.Generic;
using LP.WSC.Core.ITgmaDMSIntegration;
using LP.WSC.Core.CRMIntegration;
using System.Text.RegularExpressions;
using LP.WSC.Core.PACIIntegration;
using System.Web;
using System.Threading.Tasks;
using System.Diagnostics;
using LP.WSC.Core.Utilites;
using System.Net.Http;
using System.Text;
using System.Net.Http.Headers;

namespace LP.WSC.Micro.PACI.API
{
    public class PACIOperation : OperationBase
    {
        private int DaysToCheck = Convert.ToInt16(ConfigurationManager.AppSettings["DaysToCheck"]);
        private int AcceptedIDsExpirationinDayes = Convert.ToInt16(ConfigurationManager.AppSettings["AcceptedIDsExpirationinDayes"]);
        private string CustomerIdUpdateNotificaitonBaseURL = ConfigurationManager.AppSettings["CustomerIdUpdateNotificaitonBaseURL"] ?? "";
        private string customerIdUpdateNotificaitonAPI = ConfigurationManager.AppSettings["customerIdUpdateNotificaitonAPI"] ?? "";

        public CheckAndSubmitPACIResponse CheckAndSubmitPACI(string CivilID, bool IsUpdate)
        {
            CheckAndSubmitPACIResponse Result = new CheckAndSubmitPACIResponse();
            Stopwatch processStopwatch = null;

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }


                if (IsUpdate)
                {
                    var identity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);
                    var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && x.IsPrimary);
                    bool NeedUpdate = identity != null && (oBooked_Numbers != null && ((DateTime)identity.ExpiryDate - DateTime.Now).TotalDays <= AcceptedIDsExpirationinDayes);
                    if (!NeedUpdate && IsUpdate)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
                        return Result;
                    }
                    if (NeedUpdate && (DataContract.PACI.IdType)identity.IDType == DataContract.PACI.IdType.CivilID && CivilID != identity.IDNumber)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.IdMismatch].Result;
                        return Result;
                    }
                }

                string referenceId = Guid.NewGuid().ToString();
                string ChannelID = "Web";
                if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
                {
                    ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                }


                DateTime HasMobileIDRequestTime = DateTime.Now;
                processStopwatch = new Stopwatch();
                processStopwatch.Start();

                var hasMobileID = PACIWrapper.PACI_HasMobileID(new HasMobileIDRequest()
                {
                    civilNo = CivilID,
                    channelID = ChannelID,
                    channelTrxID = referenceId + "_1",
                    validatePACIresponse = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["PACIHasMobileIDValidatePACIresponse"] ?? "false"),
                    additionalData = null
                });
                processStopwatch.Stop();
                DateTime HasMobileIDResponseTime = DateTime.Now;
                int HasMobileIDSendTimeElapsed = (int)processStopwatch.ElapsedMilliseconds;


                if (hasMobileID.errorObj.errorNumber == 0)
                {
                    int VerificationLevel = (int)((VerificationLevels)Enum.Parse(typeof(VerificationLevels), hasMobileID.verificationLevel));
                    List<PACIRequests> requests = db.PACIRequests.Where(x => x.RegId == regId).ToList();

                    if (requests.Count > 0)
                    {
                        requests.ForEach(x => x.IsActive = false);
                        db.SaveChanges();
                    }

                    db.PACIRequests.Add(new PACIRequests()
                    {
                        RegId = regId,
                        CivilID = CivilID,
                        ReferenceId = referenceId,
                        HasMobileIDRequestTime = HasMobileIDRequestTime,
                        HasMobileIDResponseTime = HasMobileIDResponseTime,
                        HasMobileIDSendTimeElapsed = HasMobileIDSendTimeElapsed,
                        VerificationLevel = VerificationLevel,
                        Response = string.Empty,
                        IsActive = true,
                        IsMatch = true,
                    });
                    db.SaveChanges();


                    Result.HasPACI = VerificationLevel == 20 || VerificationLevel == 30;


                    if (Result.HasPACI)
                    {

                        DateTime InitiateAuthRequestPNRequestTime = DateTime.Now;
                        processStopwatch = new Stopwatch();
                        processStopwatch.Start();


                        var request = new InitiateAuthRequestPNRequest()
                        {
                            civilNo = CivilID,
                            RequestUserDetails = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["PACIRequestUserDetails"] ?? "false"),
                            //AssuranceLevel = ConfigurationManager.AppSettings["PACIAssuranceLevel"],
                            AssuranceLevel = VerificationLevel.ToString(),
                            AuthenticationReasonAr = ConfigurationManager.AppSettings["PACIAuthenticationReasonAr"],
                            AuthenticationReasonEn = ConfigurationManager.AppSettings["PACIAuthenticationReasonEn"],
                            ServiceDescriptionAR = ConfigurationManager.AppSettings["PACIServiceDescriptionAR"],
                            ServiceDescriptionEN = ConfigurationManager.AppSettings["PACIServiceDescriptionEN"],
                            channelID = ChannelID,
                            channelTrxID = referenceId + "_2",
                            additionalData = null,
                            AdditionalDataPACI = "colleration_id=" + referenceId,
                            clientCallBackEndPoint = ConfigurationManager.AppSettings["PACIClientCallBackEndPoint"] + regId,
                            validatePACIresponse = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["PACIInitiateAuthRequestPNValidatePACIresponse"] ?? "false"),
                        };

                        PACIRequests PACIRequest = db.PACIRequests.FirstOrDefault(x => x.RegId == regId && x.IsActive);
                        if (PACIRequest != null)
                        {
                            PACIRequest.InitiateAuthRequestPNRequest = JsonConvert.SerializeObject(request);
                            db.SaveChanges();
                        }

                        var initiateAuthRequest = PACIWrapper.PACI_InitiateAuthRequestPN(request);

                        processStopwatch.Stop();
                        DateTime InitiateAuthRequestPNResponseTime = DateTime.Now;
                        int InitiateAuthRequestPNSendTimeElapsed = (int)processStopwatch.ElapsedMilliseconds;



                        if (PACIRequest != null)
                        {
                            PACIRequest.InitiateAuthRequestPNRequestTime = InitiateAuthRequestPNRequestTime;
                            PACIRequest.InitiateAuthRequestPNResponseTime = InitiateAuthRequestPNResponseTime;
                            PACIRequest.InitiateAuthRequestPNSendTimeElapsed = InitiateAuthRequestPNSendTimeElapsed;

                            if (hasMobileID.errorObj.errorNumber == 0)
                            {
                                PACIRequest.DSPCorrelationID = initiateAuthRequest.dspCorrelationID;
                                PACIRequest.Response = JsonConvert.SerializeObject(initiateAuthRequest);
                                db.SaveChanges();
                            }
                            else
                            {
                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                                return Result;
                            }
                        }
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return Result;
                }


            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public bool ClientCallBackPACI(int regId, InitiateAuthRequestPNResponseCallBack request)
        {
            if (request != null)
            {
                var result = UpdatePACICallback(regId, request);
                return result;
            }
            return false;
        }

        private bool UpdatePACICallback(int regId, InitiateAuthRequestPNResponseCallBack request)
        {
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    PACIRequests PACIRequest = db.PACIRequests.FirstOrDefault(x => x.RegId == regId && x.IsActive);
                    if (PACIRequest != null)
                    {
                        PACIRequest.Response = JsonConvert.SerializeObject(request);
                        PACIRequest.CallBackTime = DateTime.Now;
                        db.SaveChanges();

                        var identity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);
                        var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && x.IsPrimary);
                        bool IsUpdate = identity != null && oBooked_Numbers != null;
                        if (oBooked_Numbers == null || IsUpdate)
                        {
                            if (request.PACIData.MIDAuthSignResponse.PersonalData != null)
                            {
                                #region "UserIdentity"
                                var personalData = request.PACIData.MIDAuthSignResponse.PersonalData;
                                //string fullName = personalData.FullNameEn;
                                int identityID = 0;
                                string closest = string.Empty;
                                string customerAddress = string.Empty;
                                bool IsMatch = true;
                                if (identity != null && (DataContract.PACI.IdType)identity.IDType != DataContract.PACI.IdType.CivilID)
                                {
                                    IsMatch = identity.IDNumber == personalData.CivilID || identity.IDNumber == personalData.PassportNumber;
                                    //IsMatch = (identity.NationalityID == personalData.NationalityEn && identity.DateOfBirth == Convert.ToDateTime(personalData.BirthDate)) && (identity.FirstName == personalData.FullNameEn || identity.LastName == personalData.FullNameAr);
                                }
                                if (IsUpdate && !IsMatch)
                                {
                                    PACIRequest.IsMatch = false;
                                    db.SaveChanges();
                                    return false;
                                }
                                if ((identity != null && !IsUpdate) || (identity != null && IsUpdate && IsMatch))
                                {
                                    identityID = identity.ID;
                                    identity.IDNumber = personalData.CivilID;
                                    identity.IDType = (int)DataContract.PACI.IdType.CivilID;
                                    identity.FirstName = personalData.FullNameEn;
                                    identity.SecondName = string.Empty;
                                    identity.ThirdName = string.Empty;
                                    identity.LastName = personalData.FullNameAr;
                                    identity.NationalityID = personalData.NationalityEn;
                                    identity.NationalityName = personalData.NationalityEn;
                                    identity.DateOfBirth = Convert.ToDateTime(personalData.BirthDate);
                                    identity.ExpiryDate = Convert.ToDateTime(personalData.CardExpiryDate);
                                    identity.Gender = (personalData.Gender == "M" ? (int)Gender.Male : (int)Gender.Female);
                                    identity.PACINumber = personalData?.Address?.PaciBuildingNumber;
                                    identity.ContactNumber = personalData.MobileNumber;
                                    identity.Provider = (int)DataContract.PACI.IdentityProvider.PACI;
                                    db.SaveChanges();
                                    if (IsUpdate)
                                    {
                                        identity.UpdateDate = DateTime.Now;
                                        db.SaveChanges();
                                        string subscriptionType = String.Empty;
                                        string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(oBooked_Numbers.BookedNumber, out subscriptionType);
                                        string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
                                        if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                        {
                                            List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
                                            List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();
                                            string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
                                            if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                            {
                                                subscriptionType = NotificationBrandFriendi;
                                            }
                                            else if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                            {
                                                subscriptionType = NotificationBrandVirgin;
                                            }

                                        }
                                        else
                                        {
                                            subscriptionType = NotificationBrandVirgin;
                                        }
                                        var SendInDayes = ConfigurationManager.AppSettings["SendInDayes"]?.Split(',').ToList();
                                        NotificationEngine notification = new NotificationEngine();
                                        notification.CallNotification("Cancel/Identity/Update", oBooked_Numbers.BookedNumber, new PostEventData() { EventParam = new List<EventParam>() }, "8", subscriptionType).GetAwaiter().GetResult();
                                        System.Threading.Thread.Sleep(500);
                                        foreach (string Days in SendInDayes)
                                        {
                                            int NoOfDays = Convert.ToInt16(Days);
                                            string date = Convert.ToDateTime(personalData.CardExpiryDate).AddDays(-NoOfDays).AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute).ToWSCFormat();
                                            date = date.Remove(date.Length - 1);
                                            List<EventParam> parameterList = new List<EventParam>
                                            {
                                                new EventParam() { Name = "scheduledDate", Value =date },
                                                new EventParam() { Name = "ExpiryDate", Value =Convert.ToDateTime(personalData.CardExpiryDate).ToString("dd-MM-yyyy") },
                                                new EventParam() { Name = "IDNumber", Value =personalData.CivilID},
                                                new EventParam() { Name = "MSISDN", Value = oBooked_Numbers.BookedNumber}
                                            };
                                            notification.CallNotification("Identity/Update", oBooked_Numbers.BookedNumber, new PostEventData() { EventParam = parameterList }, Days, subscriptionType).GetAwaiter().GetResult();
                                        }
                                    }
                                }
                                else
                                {
                                    var userIdentityObj = new DataAccess.UserIdentity
                                    {
                                        RegId = regId,
                                        CreationDate = DateTime.Now,
                                        IDNumber = personalData.CivilID,
                                        IDType = (int)DataContract.PACI.IdType.CivilID,
                                        FirstName = personalData.FullNameEn,
                                        SecondName = string.Empty,
                                        ThirdName = string.Empty,
                                        LastName = personalData.FullNameAr,
                                        NationalityID = personalData.NationalityEn,
                                        NationalityName = personalData.NationalityEn,
                                        DateOfBirth = Convert.ToDateTime(personalData.BirthDate),
                                        ExpiryDate = Convert.ToDateTime(personalData.CardExpiryDate),
                                        Gender = (personalData.Gender == "M" ? (int)Gender.Male : (int)Gender.Female),
                                        PACINumber = personalData?.Address?.PaciBuildingNumber,
                                        ContactNumber = personalData.MobileNumber,
                                        Provider = (int)DataContract.PACI.IdentityProvider.PACI,
                                    };
                                    db.UserIdentity.Add(userIdentityObj);
                                    db.SaveChanges();

                                    identityID = userIdentityObj.ID;
                                }
                                #endregion

                                #region "Identity Address"
                                if (personalData.Address != null)
                                {
                                    int governorateID = 0;
                                    int areaID = 0;
                                    GovernorateAreas governorateAreas = null;
                                    List<string> governorateAreasList = new List<string>();


                                    string Area = personalData.Address.Area;

                                    if (Regex.IsMatch(Area, @"\p{IsArabic}"))
                                    {
                                        governorateAreasList = db.GovernorateAreas.Select(x => x.NameAr).ToList();
                                    }
                                    else
                                    {
                                        governorateAreasList = db.GovernorateAreas.Select(x => x.Name).ToList();
                                    }

                                    Dictionary<string, int> dict = new Dictionary<string, int>();

                                    foreach (string item in governorateAreasList)
                                    {
                                        dict.Add(item, Compute(Area, item));
                                    }

                                    int maxLength = governorateAreasList.OrderByDescending(s => s.Length).First().Length;
                                    int count = 0;
                                    while (count < maxLength)
                                    {
                                        if (dict.ContainsValue(count))
                                            break;

                                        count++;
                                    }

                                    if (count != maxLength)
                                    {
                                        closest = dict.FirstOrDefault(x => x.Value == count).Key;

                                        if (Regex.IsMatch(Area, @"\p{IsArabic}"))
                                        {
                                            governorateAreas = db.GovernorateAreas.FirstOrDefault(x => x.NameAr == closest);
                                        }
                                        else
                                        {
                                            governorateAreas = db.GovernorateAreas.FirstOrDefault(x => x.Name == closest);
                                        }

                                    }

                                    if (governorateAreas != null)
                                    {
                                        areaID = governorateAreas.ID;
                                        governorateID = governorateAreas.GovernorateID;

                                        if (db.IdentityAddresses.Any(x => x.UserIdentityID == identityID))
                                        {
                                            IdentityAddresses address = db.IdentityAddresses.FirstOrDefault(x => x.UserIdentityID == identityID);
                                            address.GovernorateID = governorateID;
                                            address.AreaID = areaID;
                                            address.Area = closest;
                                            address.Block = personalData.Address.BlockNumber;
                                            address.Street = personalData.Address.StreetName;
                                            address.Building = personalData.Address.BuildingNumber;
                                            address.Floor = (string.IsNullOrEmpty(personalData.Address.FloorNumber) ? address.Floor : personalData.Address.FloorNumber);
                                            address.Direction = string.Empty;
                                        }
                                        else
                                        {
                                            db.IdentityAddresses.Add(new IdentityAddresses()
                                            {
                                                UserIdentityID = identityID,
                                                GovernorateID = governorateID,
                                                AreaID = areaID,
                                                Area = closest,
                                                Block = personalData.Address.BlockNumber,
                                                Street = personalData.Address.StreetName,
                                                Building = personalData.Address.BuildingNumber,
                                                Floor = personalData.Address.FloorNumber,
                                                Direction = string.Empty
                                            });
                                        }

                                        db.SaveChanges();
                                    }
                                    customerAddress = personalData.Address.Governerate + "-" + personalData.Address.Area + "-" +
                                   personalData.Address.StreetName;
                                }
                                #endregion

                                #region Update Customer CRM
                                Registration user = db.Registration.FirstOrDefault(x => x.ID == regId);
                                if (!string.IsNullOrEmpty(user.CustomerID))
                                {
                                    string _verificationchannel;
                                    if (PACIRequest.VerificationLevel == 30)
                                    {
                                        _verificationchannel = VerificationLevels.High.ToString();
                                    }
                                    else if (PACIRequest.VerificationLevel == 20)
                                    {
                                        _verificationchannel = VerificationLevels.Medium.ToString();
                                    }
                                    else if (PACIRequest.VerificationLevel == 10)
                                    {
                                        _verificationchannel = VerificationLevels.Low.ToString();
                                    }
                                    else
                                    {
                                        _verificationchannel = VerificationLevels.None.ToString();
                                    }



                                    var updateCustomerRequest = new UpdateCustomerRequest()
                                    {
                                        contactid = user.CustomerID,
                                        emailaddress = user.Email,
                                        mobilephone = personalData.MobileNumber,
                                        firstname = personalData.FullNameEn,
                                        lastname = string.Empty,
                                        idnumber = request.PACIData.MIDAuthSignResponse.PersonalData.CivilID,
                                        idtype = ((int)DataContract.PACI.IdType.CivilID).ToString(),
                                        nationality = personalData.NationalityEn,
                                        GenderCode = (personalData.Gender == "M" ? ((int)Gender.Male).ToString() : ((int)Gender.Female).ToString()),
                                        birthdate = Convert.ToDateTime(personalData.BirthDate),
                                        expirydate = Convert.ToDateTime(personalData.CardExpiryDate),
                                        issueddate = Convert.ToDateTime(personalData.BirthDate),
                                        verificationdate = DateTime.Now,
                                        verificationstatus = "Verified",
                                        verificationchannel = "SC-PACI-" + _verificationchannel,
                                        //LanguagePreference = HttpClientContext.Get("Virgin-Lang") ?? "EN"


                                    };

                                    if (personalData.Address != null)
                                    {
                                        updateCustomerRequest.address = customerAddress;
                                        updateCustomerRequest.Governerate = personalData.Address.Governerate;
                                        updateCustomerRequest.Area = personalData.Address.Area;
                                        updateCustomerRequest.BlockNumber = personalData.Address.BlockNumber;
                                        updateCustomerRequest.BuildingNumber = personalData.Address.BuildingNumber;
                                        updateCustomerRequest.BuildingType = personalData.Address.BuildingType;
                                        updateCustomerRequest.FloorNumber = personalData.Address.FloorNumber;
                                        updateCustomerRequest.PaciBuildingNumber = personalData.Address.PaciBuildingNumber;
                                        updateCustomerRequest.StreetName = personalData.Address.StreetName;
                                        updateCustomerRequest.UnitNumber = personalData.Address.UnitNumber;
                                        updateCustomerRequest.UnitType = personalData.Address.UnitType;

                                    }

                                    CRMWrapper.UpdateCustomer(updateCustomerRequest);

                                    if (IsUpdate)
                                    {
                                        CustomerIdUpdateNotificaitonRequest oCustomerIdUpdateNotificaitonRequest = new CustomerIdUpdateNotificaitonRequest()
                                        {
                                            crmContactId = Convert.ToInt32(user.CustomerID),
                                            dealerInfo = new DealerInfo() { channel = "Online", dealerCode = "Online" },
                                            msisdn = oBooked_Numbers.BookedNumber
                                        };
                                        CustomerIdUpdateNotificaiton(oCustomerIdUpdateNotificaitonRequest);
                                    }
                                }
                                #endregion


                            }
                            else
                            {
                                return false;
                            }
                        }
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                return false;
            }
        }

        public StatusPACIResponse StatusPACI()
        {
            StatusPACIResponse Result = new StatusPACIResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                var PACIRequest = db.PACIRequests.FirstOrDefault(x => x.RegId == regId && x.IsActive);

                if (PACIRequest != null)
                {
                    if (PACIRequest.CallBackTime == null)
                    {
                        Result.Status = (int)PACIStatus.Pending_InProgress;
                    }
                    else
                    {
                        if (PACIRequest.IsMatch == false)
                        {
                            Result.Status = (int)PACIStatus.Mismatch;
                        }
                        else
                        {
                            InitiateAuthRequestPNResponseCallBack responseObj = JsonConvert.DeserializeObject<InitiateAuthRequestPNResponseCallBack>(PACIRequest.Response);
                            if (responseObj.errorObj.errorNumber == 0)
                            {
                                if (responseObj.PACIData.MIDAuthSignResponse.ResultDetails.ResultCode == "1")
                                    Result.Status = (int)PACIStatus.Success;
                                else
                                    Result.Status = (int)PACIStatus.Failed;
                            }
                            else
                            {
                                Result.Status = (int)PACIStatus.Failed;
                            }
                        }
                    }
                }
                else
                {
                    Result.Status = (int)PACIStatus.NoRequestReceived;
                }
            }


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public CheckExpiryDateResponse CheckExpiryDate()
        {
            CheckExpiryDateResponse Result = new CheckExpiryDateResponse();
            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                var oUserIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (oUserIdentity != null)
                {
                    if (((DateTime)oUserIdentity.ExpiryDate - DateTime.Now).TotalDays <= DaysToCheck)
                    {
                        Result.DisplayWidget = true;
                        Result.ExpiryDate = oUserIdentity.ExpiryDate;
                        Result.IdType = ((DataContract.PACI.IdType)oUserIdentity.IDType).ToString();
                        var numberOfDays = ((DateTime)oUserIdentity.ExpiryDate - DateTime.Now).TotalDays;
                        Result.RemainingDays = numberOfDays < 0 ? 0 : Convert.ToInt32(numberOfDays);
                    }
                    else
                        Result.DisplayWidget = false;
                }
                else
                {
                    Result.DisplayWidget = false;
                }
            }


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public int Compute(string s, string t)
        {
            int n = s.Length;
            int m = t.Length;
            int[,] d = new int[n + 1, m + 1];

            // Step 1
            if (n == 0)
            {
                return m;
            }

            if (m == 0)
            {
                return n;
            }

            // Step 2
            for (int i = 0; i <= n; d[i, 0] = i++)
            {
            }

            for (int j = 0; j <= m; d[0, j] = j++)
            {
            }

            // Step 3
            for (int i = 1; i <= n; i++)
            {
                //Step 4
                for (int j = 1; j <= m; j++)
                {
                    // Step 5
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;

                    // Step 6
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }
            // Step 7
            return d[n, m];
        }

        public bool CustomerIdUpdateNotificaiton(CustomerIdUpdateNotificaitonRequest customerIdUpdateNotificaitonRequest)
        {
            HttpResponseMessage serviceResponse = new HttpResponseMessage();
            try
            {
                HttpClient client = new HttpClient()
                {
                    BaseAddress = new Uri(CustomerIdUpdateNotificaitonBaseURL)
                };
                string UserNameAndPassword = ConfigurationManager.AppSettings["CustomerIdUpdateNotificaitonUserNameAndPassword"];
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, customerIdUpdateNotificaitonAPI);
                request.Headers.Add("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(UserNameAndPassword)));
                var json = JsonConvert.SerializeObject(customerIdUpdateNotificaitonRequest);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                serviceResponse = Task.Run(() => client.SendAsync(request)).Result;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("PACI-ustomerIdUpdateNotificaiton", " ex: " + ex + "," + "msisdn=" + customerIdUpdateNotificaitonRequest.msisdn);
                return false;
            }
            bool isSuccess = serviceResponse.StatusCode == System.Net.HttpStatusCode.OK;
            if (!isSuccess)
                LP.WSC.Core.Logs.Logs.IntegrationError("PACI-ustomerIdUpdateNotificaiton", "StatusCode" + serviceResponse.StatusCode + "," + "msisdn=" + customerIdUpdateNotificaitonRequest.msisdn);
            return isSuccess;
        }

    }
}