using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.UserIdentity;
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
using System.Globalization;
using Microsoft.SqlServer.Server;
using LP.WSC.Core.Utilites;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.PACI;

namespace LP.WSC.Micro.UserIdentity.API
{
    public class OCRImagesAttr
    {
        public string FrontPageDocument { get; set; }
        public string BackPageDocument { get; set; }
    }

    public class UserIdentityOperation : OperationBase
    {
        private int DaysToCheck = Convert.ToInt16(ConfigurationManager.AppSettings["DaysToCheck"]);
        private string CustomerIdUpdateNotificaitonBaseURL = ConfigurationManager.AppSettings["CustomerIdUpdateNotificaitonBaseURL"] ?? "";
        private string customerIdUpdateNotificaitonAPI = ConfigurationManager.AppSettings["customerIdUpdateNotificaitonAPI"] ?? "";

        public OCRDataResponse OCRData(string IDNumber, int IDType, string FirstName, string SecondName, string ThirdName, string LastName, string NationalityID, string NationalityName, DateTime DateOfBirth, DateTime ExpiryDate, int? Gender, string Signature, string PACINumber, string ContactNumber, bool IsUpdate)
        {
            OCRDataResponse Result = new OCRDataResponse();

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

                if (!Enum.IsDefined(typeof(DataContract.UserIdentity.IdType), IDType))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidIDType].Result;
                    return Result;
                }

                if (string.IsNullOrEmpty(NationalityID))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidNationalityID].Result;
                    return Result;
                }
                var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit);

                //if (string.IsNullOrEmpty(Signature))
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
                //    return Result;
                //}

                IDNumber = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(IDNumber);
                DataAccess.UserIdentity identity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);
                if (identity != null)
                {
                    if (oBooked_Numbers != null && IsUpdate == false)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                        return Result;
                    }
                    #region Check Update ID 
                    if (IsUpdate)
                    {
                        if (!(oBooked_Numbers != null && ((DateTime)identity.ExpiryDate - DateTime.Now).TotalDays <= DaysToCheck))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
                            return Result;
                        }
                        if (identity.IDNumber != IDNumber)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.IdMismatch].Result;
                            return Result;
                        }
                        if (!((identity.NationalityID == NationalityID && Convert.ToDateTime(identity.DateOfBirth) == Convert.ToDateTime(DateOfBirth)) && (identity.FirstName == FirstName)))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.IdMismatch].Result;
                            return Result;
                        }
                    }

                    #endregion
                    identity.IDNumber = IDNumber;
                    identity.IDType = IDType;
                    identity.FirstName = FirstName;
                    identity.SecondName = SecondName;
                    identity.ThirdName = ThirdName;
                    identity.LastName = LastName;
                    identity.NationalityID = NationalityID;
                    identity.NationalityName = NationalityName;
                    identity.DateOfBirth = DateOfBirth;
                    identity.ExpiryDate = ExpiryDate;
                    identity.Gender = Gender;
                    identity.PACINumber = (string.IsNullOrEmpty(PACINumber) ? identity.PACINumber : PACINumber);
                    identity.ContactNumber = (string.IsNullOrEmpty(ContactNumber) ? identity.ContactNumber : ContactNumber);
                    identity.Provider = (int)DataContract.UserIdentity.IdentityProvider.OCR;
                    identity.Channel = ClientContext.Instance["ChannelID"];
                    if (IsUpdate)
                        identity.UpdateDate = DateTime.Now;
                    if (!string.IsNullOrEmpty(Signature))
                    {

                        string SignatureDocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                        {
                            Base64 = Signature,
                            FileName = "image_" + regId,
                            Extention = "jpg",
                            Tags = new List<string>() { "UID", "CONTACTID" }
                        }).DocumentId;

                        if (string.IsNullOrEmpty(SignatureDocumentId))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
                            return Result;
                        }

                        if (db.IdentityImages.Any(x => x.UserIdentityID == identity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.SignatureOnID))
                        {
                            IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == identity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.SignatureOnID);
                            image.Base64String = SignatureDocumentId;
                        }
                        else
                        {
                            db.IdentityImages.Add(new IdentityImages()
                            {
                                Type = (int)DataContract.UserIdentity.IdentityImageType.SignatureOnID,
                                Base64String = SignatureDocumentId,
                                UserIdentityID = identity.ID
                            });
                        }
                    }


                    db.SaveChanges();
                }
                else
                {
                    var userIdentityObj = new DataAccess.UserIdentity
                    {
                        CreationDate = DateTime.Now,
                        IDNumber = IDNumber,
                        IDType = IDType,
                        FirstName = FirstName,
                        SecondName = SecondName,
                        ThirdName = ThirdName,
                        LastName = LastName,
                        NationalityID = NationalityID,
                        NationalityName = NationalityName,
                        DateOfBirth = DateOfBirth,
                        ExpiryDate = ExpiryDate,
                        Gender = Gender,
                        RegId = regId,
                        PACINumber = PACINumber,
                        ContactNumber = ContactNumber,
                        Provider = (int)DataContract.UserIdentity.IdentityProvider.OCR,
                        Channel = ClientContext.Instance["ChannelID"]

                    };
                    db.UserIdentity.Add(userIdentityObj);
                    db.SaveChanges();

                    if (!string.IsNullOrEmpty(Signature))
                    {
                        string SignatureDocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                        {
                            Base64 = Signature,
                            FileName = "image_" + regId,
                            Extention = "jpg",
                            Tags = new List<string>() { "UID", "CONTACTID" }
                        }).DocumentId;

                        if (string.IsNullOrEmpty(SignatureDocumentId))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
                            return Result;
                        }

                        db.IdentityImages.Add(new IdentityImages()
                        {
                            Type = (int)DataContract.UserIdentity.IdentityImageType.SignatureOnID,
                            Base64String = SignatureDocumentId,
                            UserIdentityID = userIdentityObj.ID
                        });
                    }

                    db.SaveChanges();
                }


                #region Update Customer CRM
                Registration user = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    CRMWrapper.UpdateCustomer(new UpdateCustomerRequest()
                    {
                        contactid = user.CustomerID,
                        emailaddress = user.Email,
                        mobilephone = ContactNumber,
                        firstname = FirstName,
                        lastname = LastName,
                        idnumber = IDNumber,
                        idtype = IDType.ToString(),
                        nationality = NationalityName,
                        GenderCode = Gender.GetValueOrDefault().ToString(),
                        birthdate = DateOfBirth,
                        expirydate = ExpiryDate,
                        issueddate = Convert.ToDateTime(DateOfBirth)
                    });
                }
                #endregion

                if (IsUpdate)
                {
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
                        string date = Convert.ToDateTime(ExpiryDate).AddDays(-NoOfDays).AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute).ToWSCFormat();
                        date = date.Remove(date.Length - 1);
                        List<EventParam> parameterList = new List<EventParam>
                                            {
                                                new EventParam() { Name = "scheduledDate", Value =date },
                                                new EventParam() { Name = "ExpiryDate", Value =Convert.ToDateTime(ExpiryDate).ToString("dd-MM-yyyy") },
                                                new EventParam() { Name = "IDNumber", Value =IDNumber},
                                                new EventParam() { Name = "MSISDN", Value = oBooked_Numbers.BookedNumber}
                                            };
                        notification.CallNotification("Identity/Update", oBooked_Numbers.BookedNumber, new PostEventData() { EventParam = parameterList }, Days, subscriptionType).GetAwaiter().GetResult();
                    }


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
            }


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public OCRImagesResponse OCRImages(string FrontPageDocument, string BackPageDocument)
        {

            OCRImagesResponse Result = new OCRImagesResponse();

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

                if (string.IsNullOrEmpty(FrontPageDocument))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
                    return Result;
                }

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);
                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit) && userIdentity != null && userIdentity.UpdateDate == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                    return Result;
                }


                if (userIdentity == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
                    return Result;
                }


                string FrontPageDocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                {
                    Base64 = FrontPageDocument,
                    FileName = "image_" + regId,
                    Extention = "jpg",
                    Tags = new List<string>() { "UID", "CONTACTID" }
                }).DocumentId;

                if (string.IsNullOrEmpty(FrontPageDocumentId))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
                    return Result;
                }

                if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.FrontPageDocument))
                {
                    IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.FrontPageDocument);
                    image.Base64String = FrontPageDocumentId;
                }
                else
                {
                    db.IdentityImages.Add(new IdentityImages()
                    {
                        Type = (int)DataContract.UserIdentity.IdentityImageType.FrontPageDocument,
                        Base64String = FrontPageDocumentId,
                        UserIdentityID = userIdentity.ID
                    });
                }

                if (!string.IsNullOrEmpty(BackPageDocument))
                {
                    string BackPageDocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                    {
                        Base64 = BackPageDocument,
                        FileName = "image_" + regId,
                        Extention = "jpg",
                        Tags = new List<string>() { "UID", "CONTACTID" }
                    }).DocumentId;

                    if (string.IsNullOrEmpty(BackPageDocumentId))
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
                        return Result;
                    }

                    if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.BackPageDocument))
                    {
                        IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.BackPageDocument);
                        image.Base64String = BackPageDocumentId;
                    }
                    else
                    {
                        db.IdentityImages.Add(new IdentityImages()
                        {
                            Type = (int)DataContract.UserIdentity.IdentityImageType.BackPageDocument,
                            Base64String = BackPageDocumentId,
                            UserIdentityID = userIdentity.ID
                        });
                    }
                }

                db.SaveChanges();
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public SignatureResponse Signature(string UserSignature)
        {

            SignatureResponse Result = new SignatureResponse();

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

                if (string.IsNullOrEmpty(UserSignature))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
                    return Result;
                }

                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                    return Result;
                }

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
                    return Result;
                }

                string UserSignatureDocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                {
                    Base64 = UserSignature,
                    FileName = "image_" + regId,
                    Extention = "jpg",
                    Tags = new List<string>() { "UID", "CONTACTID" }
                }).DocumentId;

                if (string.IsNullOrEmpty(UserSignatureDocumentId))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
                    return Result;
                }

                if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.UserSignature))
                {
                    IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)DataContract.UserIdentity.IdentityImageType.UserSignature);
                    image.Base64String = UserSignatureDocumentId;
                }
                else
                {
                    db.IdentityImages.Add(new IdentityImages()
                    {
                        Type = (int)DataContract.UserIdentity.IdentityImageType.UserSignature,
                        Base64String = UserSignatureDocumentId,
                        UserIdentityID = userIdentity.ID
                    });
                }

                db.SaveChanges();
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public CheckEligiiblityStatusResponse CheckEligiiblityStatus()
        {
            CheckEligiiblityStatusResponse Result = new CheckEligiiblityStatusResponse();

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

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity != null)
                {
                    //IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature);

                    //if (image != null)
                    //{
                    string IDTypeValue = string.Empty;
                    switch (userIdentity.IDType.Value)
                    {
                        case (int)DataContract.UserIdentity.IdType.Passport:
                            IDTypeValue = "P";
                            break;
                        case (int)DataContract.UserIdentity.IdType.CivilID:
                            IDTypeValue = "K";
                            break;
                        case (int)DataContract.UserIdentity.IdType.GCCId:
                            IDTypeValue = "G";
                            break;
                        case (int)DataContract.UserIdentity.IdType.Bedon:
                            IDTypeValue = "B";
                            break;
                    }

                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    if (UserRegistration.CustomerEligibililty == null)
                    {
                        UserRegistration.CustomerEligibililty = new CustomerEligibililty()
                        {
                            IDNumber = userIdentity.IDNumber,
                            IDType = IDTypeValue,
                            NationalityID = userIdentity.NationalityID,
                            //CityID = CityId
                        };

                    }
                    else
                    {
                        UserRegistration.CustomerEligibililty.IDNumber = userIdentity.IDNumber;
                        UserRegistration.CustomerEligibililty.IDType = IDTypeValue;
                        UserRegistration.CustomerEligibililty.NationalityID = userIdentity.NationalityID;
                        //UserRegistration.CustomerEligibililty.CityID = CityId;
                    }

                    string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                    string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                    {
                        client.ClientCredentials.UserName.UserName = _activationUsername;
                        client.ClientCredentials.UserName.Password = _activationPassword;


                        try
                        {
                            DateTime dtDateOfBirth = Convert.ToDateTime(userIdentity.DateOfBirth);
                            DateTime dtExpiryDate = Convert.ToDateTime(userIdentity.ExpiryDate);
                            ActivationService.EligibilityServiceResponse checkEligibility = new ActivationService.EligibilityServiceResponse();
                            checkEligibility = client.CheckEligibilityServiceV2(new ActivationService.CheckEligibilityV2
                            {
                                IDNumber = userIdentity.IDNumber,
                                IDType = userIdentity.IDType.ToString(),
                                NationalityCode = userIdentity.NationalityID,
                                DoB = dtDateOfBirth.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                                IDExpiryDate = dtExpiryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                                SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid
                            });
                            Result.IsEligible = checkEligibility.IsEligible;
                            UserRegistration.CustomerEligibililty.IsEligibile = checkEligibility.IsEligible;
                            db.SaveChanges();


                            Result.IdType = userIdentity.IDType.ToString();
                            Result.Nationalitydescription = userIdentity.NationalityName;
                            Result.IdNumber = userIdentity.IDNumber;

                            int age = 0;
                            if (userIdentity.DateOfBirth.HasValue)
                                age = DateTime.Now.AddYears(-userIdentity.DateOfBirth.Value.Year).Year;
                            Result.Age = age.ToString();

                            if (!checkEligibility.IsEligible)
                            {
                                Result.ResponseCode = checkEligibility.ResponseCode;
                                Result.ResponseMessage = checkEligibility.ResponseMessage;

                            }

                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                            db.SaveChanges();
                            return Result;
                        }
                    }
                    //}
                    //else
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.NoUserSignatureData].Result;
                    //    return Result;
                    //}
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoIdentityData].Result;
                    return Result;
                }
            }
        }


        public List<GovernoratesAreasResponse> GetGovernoratesAreas(out ResponseResult ListResult)
        {
            List<GovernoratesAreasResponse> Result = new List<GovernoratesAreasResponse>();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                List<Governorates> governorates = db.Governorates.ToList();

                foreach (var gov in governorates)
                {
                    GovernoratesAreasResponse obj = new GovernoratesAreasResponse();
                    obj.Code = gov.Code;
                    obj.Name = gov.Name;
                    obj.NameAr = gov.NameAr;
                    obj.Areas = new List<Area>();

                    foreach (var area in gov.GovernorateAreas)
                    {
                        obj.Areas.Add(new Area()
                        {
                            Code = area.Code,
                            Name = area.Name,
                            NameAr = area.NameAr
                        });
                    }
                    Result.Add(obj);
                }

            }

            ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }


        public SubmitAddressResponse SubmitAddress(string GovernorateID, string AreaID, string Area, string Block, string Street, string Building, string Floor, string Direction)
        {
            SubmitAddressResponse Result = new SubmitAddressResponse();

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

                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                    return Result;
                }

                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
                    return Result;
                }


                int governorateID = 0;
                int areaID = 0;
                GovernorateAreas governorateAreas = null;
                List<string> governorateAreasList = new List<string>();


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

                if (count == maxLength)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoAreaMatched].Result;
                    return Result;
                }
                string closest = dict.FirstOrDefault(x => x.Value == count).Key;

                if (Regex.IsMatch(Area, @"\p{IsArabic}"))
                {
                    governorateAreas = db.GovernorateAreas.FirstOrDefault(x => x.NameAr == closest);
                }
                else
                {
                    governorateAreas = db.GovernorateAreas.FirstOrDefault(x => x.Name == closest);
                }



                ///////////////////

                if (governorateAreas == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoAreaMatched].Result;
                    return Result;
                }
                areaID = governorateAreas.ID;
                governorateID = governorateAreas.GovernorateID;



                if (db.IdentityAddresses.Any(x => x.UserIdentityID == userIdentity.ID))
                {
                    IdentityAddresses address = db.IdentityAddresses.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID);
                    address.GovernorateID = governorateID;
                    address.AreaID = areaID;
                    address.Area = closest;
                    address.Block = Block;
                    address.Street = Street;
                    address.Building = Building;
                    address.Floor = (string.IsNullOrEmpty(Floor) ? address.Floor : Floor);
                    address.Direction = (string.IsNullOrEmpty(Direction) ? address.Direction : Direction);
                }
                else
                {
                    db.IdentityAddresses.Add(new IdentityAddresses()
                    {
                        UserIdentityID = userIdentity.ID,
                        GovernorateID = governorateID,
                        AreaID = areaID,
                        Area = closest,
                        Block = Block,
                        Street = Street,
                        Building = Building,
                        Floor = Floor,
                        Direction = Direction
                    });
                }

                db.SaveChanges();



                #region Update Customer CRM
                string customerAddress = string.Empty;
                string governerate = string.Empty;
                if (Regex.IsMatch(Area, @"\p{IsArabic}"))
                {
                    governerate = governorateAreas.Governorates.NameAr;
                    customerAddress += governorateAreas.Governorates.NameAr;
                }
                else
                {
                    governerate = governorateAreas.Governorates.Name;
                    customerAddress += governorateAreas.Governorates.Name;
                }
                customerAddress += "-" + closest + "-" + Street;
                Registration user = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (!string.IsNullOrEmpty(user.CustomerID))
                {
                    var updateCustomerRequest = new UpdateCustomerRequest()
                    {
                        contactid = user.CustomerID,
                        address = customerAddress,
                        Governerate = governerate,
                        Area = closest,
                        BlockNumber = Block,
                        BuildingNumber = Building,
                        StreetName = Street,

                    };

                    if (!string.IsNullOrEmpty(Floor))
                        updateCustomerRequest.FloorNumber = Floor;

                    CRMWrapper.UpdateCustomer(updateCustomerRequest);
                }
                #endregion
            }




            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }


        public UploadCustomerImageResponse UploadCustomerImageResponse(int imageType, string imageBase64)
        {

            UploadCustomerImageResponse Result = new UploadCustomerImageResponse();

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

                if (string.IsNullOrEmpty(imageBase64))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
                    return Result;
                }

                if (!db.ImagesLookup.Any(x => x.ID == imageType))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidImageType].Result;
                    return Result;
                }

                if (db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
                    return Result;
                }
                Registration reg = db.Registration.Where(x => x.ID == regId).FirstOrDefault();
                DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

                if (userIdentity == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
                    return Result;
                }

                string DocumentId = ITgmaDMSWrapper.CustomerDocuments(new ITgmaDMSCustomerDocumentsRequest()
                {
                    Base64 = imageBase64,
                    FileName = "image_" + regId,
                    Extention = "jpg",
                    Tags = new List<string>() { "UID", "CONTACTID" }
                }).DocumentId;

                if (string.IsNullOrEmpty(DocumentId))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
                    return Result;
                }

                if (db.IdentityImages.Any(x => x.UserIdentityID == userIdentity.ID && x.Type == imageType))
                {
                    IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == imageType);
                    image.Base64String = DocumentId;
                }
                else
                {
                    db.IdentityImages.Add(new IdentityImages()
                    {
                        Type = imageType,
                        Base64String = DocumentId,
                        UserIdentityID = userIdentity.ID
                    });
                }
                db.SaveChanges();


                List<Documents> docs = new List<Documents> { new Documents { DocumentType = Enum.GetName(typeof(DataContract.UserIdentity.IdentityImageType), imageType), Key = DocumentId } };

                CRMWrapper.UpdateCustomer(new UpdateCustomerRequest()
                {
                    contactid = reg.CustomerID,
                    Document = docs
                });

            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        //private string GetImageExtensionFromBase64(string base64String)
        //{
        //    byte[] bytes = Convert.FromBase64String(base64String);
        //    string hex = BitConverter.ToString(bytes);

        //    return "jpg";
        //}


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