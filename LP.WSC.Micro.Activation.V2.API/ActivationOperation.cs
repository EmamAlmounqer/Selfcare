using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.Activations;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using RestSharp;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.CRMIntegration;
using System.Threading.Tasks;
using LP.WSC.Core.wsPaymentGateWay;
using Newtonsoft.Json;
using LP.WSC.Core.AbsherIntegration;

namespace LP.WSC.Micro.Activation.V2.API
{
    public class ActivationOperation : OperationBase
    {
        private static string _confirmationAPIURL = ConfigurationManager.AppSettings["ConfirmationAPIURLFull"];
        private static string _creditCardInfoAPIURL = ConfigurationManager.AppSettings["CreditCardInfoAPIURL"];
        private static int ExpectedTimeOfDelivery = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTimeOfDeliveryInMin"]);
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static double ExpectedExpiryTimeOfAbsherInMin = Convert.ToDouble(ConfigurationManager.AppSettings["ExpectedExpiryTimeOfAbsherInMin"]);
        private static string ratePlan = ConfigurationManager.AppSettings["RatePlan"];
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        //private static bool IsEligibleForAbsher = Convert.ToBoolean(ConfigurationManager.AppSettings["IsEligibleForAbsher"]);

        //public DataContract.Activations.booleanResult token(string Token, string CreationDate)
        //{
        //    DateTime ExpiryDate = Convert.ToDateTime(CreationDate);
        //    ExpiryDate = ExpiryDate.AddSeconds(ExpectedExpiryTimeOfAbsherInMin);
        //    DataContract.Activations.booleanResult tokenResult = new DataContract.Activations.booleanResult();
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    if (regId != 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {

        //            AbsherDetails AbsherDetail = (new AbsherDetails
        //            {
        //                RegID = regId,
        //                Token = Token,
        //                ExpiryTime = ExpiryDate
        //            });
        //            db.AbsherDetails.Add(AbsherDetail);
        //            db.SaveChanges();
        //            tokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //        }

        //        return tokenResult;

        //    }

        //    else
        //    {
        //        tokenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return tokenResult;
        //    }
        //    return tokenResult;
        //}

        //public TokenResponse GetToken()
        //{
        //    TokenResponse GettokenResult = new TokenResponse();
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    if (regId != 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now);
        //            if (AbsherDetails != null)
        //            {
        //                GettokenResult.Token = AbsherDetails.Token;
        //                GettokenResult.ExpiryDate = AbsherDetails.ExpiryTime.ToWSCFormat();

        //                GettokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                return GettokenResult;
        //            }
        //            else
        //            {
        //                GettokenResult.Token = null;
        //                GettokenResult.ExpiryDate = null;

        //                GettokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                return GettokenResult;
        //                //GettokenResult.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
        //                //return GettokenResult;
        //            }
        //        }



        //    }

        //    else
        //    {
        //        GettokenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return GettokenResult;
        //    }

        //}

        //public DataContract.Activations.booleanResult SIM(bool IsESIM, string IMSI)
        //{
        //    int ValidateSimCardResponse = 0;
        //    DataContract.Activations.booleanResult tokenResult = new DataContract.Activations.booleanResult();
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

        //    if (regId != 0)
        //    {

        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
        //            Booked_Numbers UserBookedNumber = UserRegistration.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 1 || (x.ReservationStatus == 3 && x.BookingStatus == 0)) && x.BookingExpiryDate > DateTime.Now);
        //            if (UserBookedNumber != null)
        //            {
        //                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
        //                {
        //                    if (!IsESIM && IMSI != null)
        //                    {
        //                        var Result = client.ValidateSimCard(new ActivationService.ValidateSimCardRequest { Brand = ActivationService.BrandsEnum.Virgin, SIM = IMSI, ProductCode = UserRegistration.ProductCode });
        //                        ValidateSimCardResponse = Result.ResponseCode;
        //                    }


        //                    if (ValidateSimCardResponse == 0)
        //                    {


        //                        List<ESimDetails> usereSimDetails = db.ESimDetails.Where(x => x.RegID == regId).ToList();
        //                        usereSimDetails.ForEach(x => x.IsValid = false);
        //                        if (IsESIM == true && IMSI == null)
        //                        {
        //                            ESimDetails eSimDetails = (new ESimDetails
        //                            {
        //                                RegID = regId,
        //                                //IMSI = IMSI,
        //                                IsValid = true,
        //                                IsESIM = IsESIM,
        //                                BookedNumberID = UserBookedNumber.ID
        //                            });
        //                            db.ESimDetails.Add(eSimDetails);
        //                            db.SaveChanges();
        //                        }
        //                        else if (IsESIM == false && IMSI != null)
        //                        {
        //                            ESimDetails eSimDetails = (new ESimDetails
        //                            {
        //                                RegID = regId,
        //                                IMSI = IMSI,
        //                                IsValid = true,
        //                                IsESIM = IsESIM,
        //                                BookedNumberID = UserBookedNumber.ID
        //                            });
        //                            db.ESimDetails.Add(eSimDetails);
        //                            db.SaveChanges();
        //                        }
        //                        else if (IsESIM == false && IMSI == null)
        //                        {

        //                            usereSimDetails.ForEach(x => x.IsValid = false);
        //                            db.SaveChanges();
        //                        }
        //                        tokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                    }
        //                    else
        //                    {
        //                        switch (ValidateSimCardResponse)
        //                        {
        //                            case 1:
        //                                tokenResult.Response = (new ValidationMsg())[ResponseCode.EmptySIM].Result;
        //                                return tokenResult;
        //                            case 2:
        //                                tokenResult.Response = (new ValidationMsg())[ResponseCode.SIMIsNotAssociated].Result;
        //                                return tokenResult;
        //                            case 3:
        //                                tokenResult.Response = (new ValidationMsg())[ResponseCode.InValidSIMFormat].Result;
        //                                return tokenResult;
        //                            case 4:
        //                                tokenResult.Response = (new ValidationMsg())[ResponseCode.SIMIsActive].Result;
        //                                return tokenResult;
        //                            case 5:
        //                                tokenResult.Response = (new ValidationMsg())[ResponseCode.SIMNotAllocatedForSelfActivation].Result;
        //                                return tokenResult;
        //                            default:
        //                                tokenResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //                                return tokenResult;

        //                        }
        //                    }
        //                }

        //                return tokenResult;
        //            }
        //            else
        //            {
        //                tokenResult.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
        //                return tokenResult;
        //            }
        //        }
        //    }

        //    else
        //    {
        //        tokenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return tokenResult;
        //    }
        //}

        public DataContract.Activations.booleanResult SIM(bool IsESIM, string IMSI, string MSISDN)
        {
            string _esimQR = string.Empty;
            string UIProcess;
            ActivationService.ValidateSimCardResponse Result = new ActivationService.ValidateSimCardResponse();
            int ValidateSimCardResponse = 0;
            DataContract.Activations.booleanResult SIMResult = new DataContract.Activations.booleanResult();

            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            //int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                if (IMSI != null && IMSI != null && IMSI != string.Empty)
                {
                    bool IMSIUsed = db.ESimDetails.Any(x => x.IMSI == IMSI && x.IsValid == true);
                    if (IMSIUsed)
                    {
                        SIMResult.Response = (new ValidationMsg())[ResponseCode.IMSIUsed].Result;
                        return SIMResult;
                    }
                }
                string strListOfPlanIds;
                UserSelectedPlan UserPlan = new UserSelectedPlan();
                Booked_Numbers UserBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (UserBookedNumber != null && UserBookedNumber.BookingStatus == 0)
                {

                    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                    {
                        if (!IsESIM && IMSI != null)
                        {
                            if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                            {
                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                client.ClientCredentials.UserName.UserName = _activationUsername;
                                client.ClientCredentials.UserName.Password = _activationPassword;
                            }

                            Result = client.ValidateSimCard(new ActivationService.ValidateSimCardRequest { Brand = ActivationService.BrandsEnum.Virgin, SIM = IMSI, ProductCode = UserBookedNumber.ProductCode });
                            ValidateSimCardResponse = Result.ResponseCode;


                            if (UserBookedNumber.ID == 0 && ValidateSimCardResponse == 0 && Result.IsValid && Result.Promotion.PromotionID == 0)
                            {
                                SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMHasNoPromo].Result;
                                //return SIMResult;
                            }
                        }

                        List<ESimDetails> UserSimDetails = db.ESimDetails.Where(x => x.RegID == UserBookedNumber.RegId && x.BookedNumberID == UserBookedNumber.ID).ToList();
                        UserSimDetails.ForEach(x => x.IsValid = false);
                        if (IsESIM == true && IMSI == null)
                        {
                            ESimDetails SimDetails = (new ESimDetails
                            {
                                RegID = UserBookedNumber.RegId ?? 0,
                                //IMSI = IMSI,
                                IsValid = true,
                                IsESIM = IsESIM,
                                BookedNumberID = UserBookedNumber.ID
                            });
                            db.ESimDetails.Add(SimDetails);
                            db.SaveChanges();
                        }
                        else if (IsESIM == false && IMSI != null)
                        {
                            if (ValidateSimCardResponse == 0 && Result.IsValid)
                            {
                                ESimDetails eSimDetails = (new ESimDetails
                                {
                                    RegID = UserBookedNumber.RegId ?? 0,
                                    IMSI = IMSI,
                                    IsValid = true,
                                    IsESIM = IsESIM,
                                    BookedNumberID = UserBookedNumber.ID
                                });
                                db.ESimDetails.Add(eSimDetails);
                                db.SaveChanges();

                                //Special case for IOT If QR Code Scanned we will commit the number And mark As paid
                                UIProcess = "iot";
                                Core.ExternalProductAPIs.ExternalProductAPIsClient ExternalProductclient = new Core.ExternalProductAPIs.ExternalProductAPIsClient();
                                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                                product = ExternalProductclient.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == UIProcess.ToLower());
                                string IOTProdactCode = product?.ProductCode.ToString();

                                if (UserBookedNumber.ReservationStatus == (int)ReservationType.initial && UserBookedNumber.ProductCode == IOTProdactCode)
                                {
                                    var vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == UserBookedNumber.VanityLevelId);
                                    string commitPeriod = "";
                                    commitPeriod = vanitylevels.CommitPeriod;
                                    DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                    UserBookedNumber.CommitReservationTime = DateTime.Now;
                                    UserBookedNumber.BookingStatus = 0;
                                    UserBookedNumber.ReservationStatus = (int)ReservationType.commit;
                                    UserBookedNumber.BookingExpiryDate = commitexpiryDate;

                                    AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { EmailAddress = UserBookedNumber.Registration.Email, ContactID = Convert.ToInt32(UserBookedNumber.Registration.CustomerID) });
                                    if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccount, in Register API , Email=" + UserBookedNumber.Registration.Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                                        throw new ApplicationException();
                                    }


                                    UserBookedNumber.Registration.CustomerID = UserBookedNumber.Registration.CustomerID;
                                    UserBookedNumber.CRMAccountID = AddAccounts.Data.AccountNo;


                                    LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                                    LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = UserBookedNumber.Registration.CustomerID, description = "Booked Number: " + UserBookedNumber.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                                    db.SaveChanges();
                                }

                            }
                            else
                            {
                                switch (ValidateSimCardResponse)
                                {
                                    case 1:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.EmptySIM].Result;
                                        return SIMResult;
                                    case 2:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsNotAssociated].Result;
                                        return SIMResult;
                                    case 3:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.InValidSIMFormat].Result;
                                        return SIMResult;
                                    case 4:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsActive].Result;
                                        return SIMResult;
                                    case 5:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMNotAllocatedForSelfActivation].Result;
                                        return SIMResult;
                                    default:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                        return SIMResult;

                                }
                            }
                        }
                        else if (IsESIM == false && IMSI == null)
                        {

                            UserSimDetails.ForEach(x => x.IsValid = false);
                            db.SaveChanges();
                        }

                        SIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;


                    }
                    if (SIMResult.Response.Code == 0) SIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return SIMResult;
                }
                else if (UserBookedNumber != null && UserBookedNumber.BookingStatus == 1 && UserBookedNumber.SimReplacement != null && UserBookedNumber.SimReplacement.IsBlocked == true)
                {
                    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                    {
                        if (!IsESIM && IMSI != null)
                        {
                            if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                            {
                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                client.ClientCredentials.UserName.UserName = _activationUsername;
                                client.ClientCredentials.UserName.Password = _activationPassword;
                            }

                            Result = client.ValidateSimCard(new ActivationService.ValidateSimCardRequest { Brand = ActivationService.BrandsEnum.Virgin, SIM = IMSI, ProductCode = UserBookedNumber.ProductCode });
                            ValidateSimCardResponse = Result.ResponseCode;

                            _esimQR = client.GetSMDPByMSISDN(MSISDN);
                        }

                        List<ESimDetails> UserSimDetails = db.ESimDetails.Where(x => x.RegID == UserBookedNumber.RegId && x.BookedNumberID == UserBookedNumber.ID).ToList();
                        UserSimDetails.ForEach(x => x.IsValid = false);
                        if (IsESIM == true && IMSI == null)
                        {
                            ESimDetails SimDetails = (new ESimDetails
                            {
                                RegID = UserBookedNumber.RegId ?? 0,
                                //IMSI = IMSI,
                                IsValid = true,
                                IsESIM = IsESIM,
                                BookedNumberID = UserBookedNumber.ID
                            });
                            db.ESimDetails.Add(SimDetails);
                            // UserBookedNumber.SimReplacement.ReplacementOperation = ereplacementOperation.eSIM.ToString();
                            db.SaveChanges();
                        }
                        else if (IsESIM == false && IMSI != null)
                        {
                            if (ValidateSimCardResponse == 0 && Result.IsValid)
                            {
                                ESimDetails eSimDetails = (new ESimDetails
                                {
                                    RegID = UserBookedNumber.RegId ?? 0,
                                    IMSI = IMSI,
                                    IsValid = true,
                                    IsESIM = IsESIM,
                                    BookedNumberID = UserBookedNumber.ID
                                });
                                db.ESimDetails.Add(eSimDetails);
                                //UserBookedNumber.SimReplacement.ReplacementOperation = ereplacementOperation.SIM.ToString();
                                db.SaveChanges();

                                //Special case for IOT If QR Code Scanned we will commit the number And mark As paid
                                UIProcess = "iot";
                                Core.ExternalProductAPIs.ExternalProductAPIsClient ExternalProductclient = new Core.ExternalProductAPIs.ExternalProductAPIsClient();
                                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                                product = ExternalProductclient.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == UIProcess.ToLower());
                                string IOTProdactCode = product?.ProductCode.ToString();
                                if (UserBookedNumber.ReservationStatus == (int)ReservationType.initial && UserBookedNumber.ProductCode == IOTProdactCode)
                                {

                                    var vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == UserBookedNumber.VanityLevelId);
                                    string commitPeriod = "";
                                    commitPeriod = vanitylevels.CommitPeriod;
                                    DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                    UserBookedNumber.CommitReservationTime = DateTime.Now;
                                    UserBookedNumber.BookingStatus = 0;
                                    UserBookedNumber.ReservationStatus = (int)ReservationType.commit;
                                    UserBookedNumber.BookingExpiryDate = commitexpiryDate;
                                    db.SaveChanges();
                                }

                            }
                            else
                            {
                                switch (ValidateSimCardResponse)
                                {
                                    case 1:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.EmptySIM].Result;
                                        return SIMResult;
                                    case 2:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsNotAssociated].Result;
                                        return SIMResult;
                                    case 3:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.InValidSIMFormat].Result;
                                        return SIMResult;
                                    case 4:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsActive].Result;
                                        return SIMResult;
                                    case 5:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMNotAllocatedForSelfActivation].Result;
                                        return SIMResult;
                                    default:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                        return SIMResult;

                                }
                            }
                        }
                        else if (IsESIM == false && IMSI == null)
                        {

                            UserSimDetails.ForEach(x => x.IsValid = false);
                            db.SaveChanges();
                        }
                        SIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;


                    }

                    return SIMResult;
                }
                else
                {
                    SIMResult.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
                    return SIMResult;
                }
            }
        }

        //public SIMResponse GetSIM()
        //{
        //    SIMResponse GetSIMResult = new SIMResponse();
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    if (regId != 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            var usereSimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
        //            if (usereSimDetails != null)
        //            {
        //                GetSIMResult.IMSI = usereSimDetails.IMSI;
        //                GetSIMResult.IsESIM = usereSimDetails.IsESIM ?? false;

        //                GetSIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                return GetSIMResult;
        //            }
        //            else
        //            {
        //                //GetSIMResult.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
        //                GetSIMResult.IMSI = null;
        //                GetSIMResult.IsESIM = false;
        //                GetSIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                return GetSIMResult;
        //            }
        //        }



        //    }

        //    else
        //    {
        //        GetSIMResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return GetSIMResult;
        //    }

        //}

        public SIMResponse GetSIM(string MSISDN)
        {
            ResultCode resultCode;
            PlanPrice price;
            SIMResponse GetSIMResult = new SIMResponse();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers MSISDNDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) /*&& x.BookingStatus == 0)*/ /*&& x.BookingExpiryDate > DateTime.Now*/);
                UserSelectedPlan userplanIds = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == MSISDNDetails.RegId && x.BookedNumberId == MSISDNDetails.ID);
                if (MSISDNDetails != null)
                {


                    ESimDetails UserSimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == MSISDNDetails.RegId && x.IsValid == true && x.BookedNumberID == MSISDNDetails.ID);
                    if (UserSimDetails != null)
                    {
                        GetSIMResult.IMSI = UserSimDetails.IMSI;
                        GetSIMResult.IsESIM = UserSimDetails.IsESIM ?? false;
                        GetSIMResult.SimPrice = GetSIMResult.IsESIM ? decimal.Parse(ConfigurationManager.AppSettings["FamilyESIMPrice"]) : decimal.Parse(ConfigurationManager.AppSettings["FamilySIMPrice"]);
                        GetSIMResult.IsQSA = UserSimDetails.IsQSA;


                        if (GetSIMResult.IsESIM == true)
                        {


                            if (userplanIds != null && MSISDNDetails != null)
                            {
                                int prodactcode = 0;
                                if (MSISDNDetails.ProductCode != null) prodactcode = Convert.ToInt32(MSISDNDetails.ProductCode);
                                else prodactcode = Convert.ToInt32(MSISDNDetails.Registration.ProductCode);

                                List<int> ListIDs = userplanIds.SubscriptionTypeIDs.ToIntegerList();
                                using (POPlanServices Client = new POPlanServices())
                                {
                                    price = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { MSISDN = null, ProductCode = prodactcode } }, true, out resultCode);
                                    if (price.Promotions != null)
                                    {
                                        var Promotion = price.Promotions.Where(x => x.PromotionDTO != null).ToList();
                                        PromotionBenefit esimPromo = Promotion.FirstOrDefault(x => x.PromotionDTO.Type == "FreeSim" && x.PromotionDTO.Value == "eSIM");
                                        if (esimPromo != null)
                                        {
                                            GetSIMResult.promotedEsim = true;
                                            GetSIMResult.PlanName = esimPromo.PromotionDTO.Type;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                GetSIMResult.promotedEsim = false;
                                GetSIMResult.PlanName = null;
                            }
                        }
                        GetSIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GetSIMResult;
                    }
                    else
                    {
                        GetSIMResult.IMSI = null;
                        GetSIMResult.IsESIM = false;
                        GetSIMResult.SimPrice = decimal.Parse(ConfigurationManager.AppSettings["FamilyESIMPrice"]);
                        if (userplanIds != null && MSISDNDetails != null)
                        {
                            int prodactcode = 0;
                            if (MSISDNDetails.ProductCode != null) prodactcode = Convert.ToInt32(MSISDNDetails.ProductCode);
                            else prodactcode = Convert.ToInt32(MSISDNDetails.Registration.ProductCode);

                            List<int> ListIDs = userplanIds.SubscriptionTypeIDs.ToIntegerList();
                            using (POPlanServices Client = new POPlanServices())
                            {
                                price = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { MSISDN = null, ProductCode = prodactcode } }, true, out resultCode);
                                if (price.Promotions != null)
                                {
                                    var Promotion = price.Promotions.Where(x => x.PromotionDTO != null).ToList();
                                    PromotionBenefit esimPromo = Promotion.FirstOrDefault(x => x.PromotionDTO.Type == "FreeSim" && x.PromotionDTO.Value == "eSIM");
                                    if (esimPromo != null)
                                    {
                                        GetSIMResult.promotedEsim = true;
                                        GetSIMResult.PlanName = esimPromo.PromotionDTO.Type;
                                    }
                                }
                            }
                        }
                        GetSIMResult.promotedEsim = false;
                        GetSIMResult.IsQSA = false;
                        GetSIMResult.PlanName = string.Empty;
                        GetSIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GetSIMResult;
                    }
                }
                else
                {
                    GetSIMResult.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return GetSIMResult;
                }
            }





        }

        //public ModulesResponse Modules(bool IncludeCustomerData)
        //{
        //    AbsherDetails AbsherDetail = null;
        //    ESimDetails EsimDetail = null;
        //    List<FulfillmentPreRequisites> ListOfFulfillmentPreRequisites = new List<FulfillmentPreRequisites>();
        //    int DeliveryOperation = 0;
        //    POPlanServices POPlanServices = new POPlanServices();
        //    ResultCode resultCode = new ResultCode();
        //    ConfirmationResponse ConfirmationResult = null;
        //    CreditCardInfo CreditCardInfo = null;
        //    List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
        //    List<Fulfuilments> listOfFulfuilmentsTest = new List<Fulfuilments>();
        //    List<modules> listOfModules = new List<modules>();
        //    ModulesResponse modules = new ModulesResponse();
        //    bool isfulfilledForSim = false;
        //    int mandatoryCounter = 0;
        //    bool isfulfilledForAbsher = false;
        //    bool isPlansPaid = false;
        //    int userServicePaymentId = 0;
        //    bool isValidToken = true;
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    if (regId != 0)
        //    {
        //        if (IncludeCustomerData)
        //        {
        //            var confirmationClient = new RestClient(_confirmationAPIURL);
        //            var confirmationRequest = new RestRequest(Method.GET);
        //            confirmationRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //            confirmationRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //            confirmationRequest.AddHeader("Content-Type", "application/json");
        //            confirmationRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //            confirmationRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
        //            confirmationRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //            confirmationRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //            IRestResponse confirmationResponse = confirmationClient.Execute(confirmationRequest);
        //            if (confirmationResponse.IsSuccessful)
        //            {
        //                ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
        //            }
        //            else
        //            {
        //                ConfirmationResult = new ConfirmationResponse();
        //                ConfirmationResult.TotalAmountVatIncluded = 0;
        //            }

        //            var creditCardInfoclient = new RestClient(_creditCardInfoAPIURL);
        //            var creditCardInforequest = new RestRequest(Method.GET);
        //            creditCardInforequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //            creditCardInforequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //            creditCardInforequest.AddHeader("Content-Type", "application/json");
        //            creditCardInforequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //            creditCardInforequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
        //            creditCardInforequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //            creditCardInforequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //            IRestResponse creditCardInfoResponse = creditCardInfoclient.Execute(creditCardInforequest);
        //            if (creditCardInfoResponse.IsSuccessful)
        //            {
        //                CreditCardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<CreditCardInfo>(creditCardInfoResponse.Content);
        //            }
        //            else
        //            {
        //                CreditCardInfo = new CreditCardInfo();
        //            }

        //            using (WSCEntities db = new WSCEntities())
        //            {
        //                bool IsTripEnded = false;
        //                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
        //                DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
        //                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
        //                {
        //                    if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
        //                        //delivery = null;
        //                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
        //                        {
        //                            try
        //                            {
        //                                IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
        //                                tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                delivery = null;
        //                                LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                            }
        //                        }
        //                }

        //                var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.ServicePaymentId != null);

        //                if (ifUserHadServicePaymentId != null)
        //                {
        //                    userServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.ServicePayment != null).ServicePaymentId ?? 0;
        //                    isPlansPaid = db.ServicePayment.Any(x => x.ID == userServicePaymentId && /*x.PaymentStatus == 4*/ x.IsConfirmed == true);
        //                }
        //                ListOfFulfillmentPreRequisites = db.FulfillmentPreRequisites.Select(x => x).ToList<FulfillmentPreRequisites>();
        //                Registration user = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);

        //                List<Booked_Numbers> userbookedNumber = user.Booked_Numbers.Where(x => x.RegId == user.ID).ToList<Booked_Numbers>();
        //                if (tripInfo != null && tripInfo.status != null) DeliveryOperation = (int)eDelivery.SIMDelivered;
        //                else if (tripInfo.status != null && (tripInfo.status.ToUpper() == "UPCOMING") && !(userbookedNumber.Any(x => x.BookingStatus == 1))) DeliveryOperation = (int)eDelivery.DeliveryRequested;
        //                else if (!IsTripEnded && delivery != null && !(userbookedNumber.Any(x => x.BookingStatus == 1))) DeliveryOperation = (int)eDelivery.DeliveryInProgress;
        //                else DeliveryOperation = (int)eDelivery.NoDelivery;
        //                EsimDetail = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
        //                AbsherDetail = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now);
        //            }

        //        }
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            List<ActivationModules> _activationModules = db.ActivationModules.Select(x => x).ToList();
        //            _activationModules = _activationModules.Where(x => x.IsActive == true).ToList();
        //            List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.Select(x => x).ToList();
        //            List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.Select(x => x).ToList<ActivationModuleFulfuilments>();
        //            if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
        //            else { isfulfilledForSim = true; }
        //            if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
        //            else { isfulfilledForAbsher = true; }

        //            foreach (var _activationModule in _activationModules)
        //            {
        //                LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
        //                _modules.Code = _activationModule.Code;
        //                _modules.Name = _activationModule.Name;
        //                _modules.ID = _activationModule.ID;
        //                _modules.ProcessName = _activationModule.ProcessName;
        //                _modules.IsFulfilled = false;

        //                foreach (var _processFulfuilments in processFulfuilments)
        //                {
        //                    bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID);
        //                    if (IfRequiredFulfuilment)
        //                    {
        //                        LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
        //                        _fulfuilments.Id = _processFulfuilments.ID;
        //                        _fulfuilments.Key = _processFulfuilments.Key;
        //                        _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID).IsMandotry;

        //                        if (IncludeCustomerData)
        //                        {
        //                            if (_fulfuilments.Id == (int)eFulfilment.Sim)
        //                            {
        //                                if (_fulfuilments.Mandatory)
        //                                {
        //                                    mandatoryCounter = +1;
        //                                    _modules.IsFulfilled = isfulfilledForSim;
        //                                }
        //                                _fulfuilments.IsFulfilled = isfulfilledForSim;
        //                                _fulfuilments.Data =
        //                                 new data
        //                                 {
        //                                     IsESimSelected = EsimDetail.IsESIM ?? false,
        //                                     IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI
        //                                 };

        //                                if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                else _fulfuilments.ModuleState = (int)eModuleState.Enabled;

        //                            }
        //                            else if (_fulfuilments.Id == (int)eFulfilment.Payment)
        //                            {
        //                                if (_fulfuilments.Mandatory)
        //                                {
        //                                    mandatoryCounter = +1;
        //                                    _modules.IsFulfilled = isPlansPaid;
        //                                }
        //                                _fulfuilments.IsFulfilled = isPlansPaid;
        //                                _fulfuilments.Data =
        //                                new data
        //                                {
        //                                    TotalCost = ConfirmationResult.TotalAmountVatIncluded,
        //                                    CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO,
        //                                    CardExpiry = CreditCardInfo.ExpiryDate ?? "",
        //                                    IsPaid = isPlansPaid/*db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive) || Convert.ToBoolean(POPlanServices.GetProductByCode(Convert.ToInt32(user?.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == flowStatusFlagsIsPlanPaid.ToLower())?.Value)*/
        //                                };
        //                                if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }
        //                            else if (_fulfuilments.Id == (int)eFulfilment.Absher)
        //                            {
        //                                if (_fulfuilments.Mandatory)
        //                                {
        //                                    mandatoryCounter = +1;
        //                                    _modules.IsFulfilled = isfulfilledForAbsher;

        //                                }
        //                                _fulfuilments.IsFulfilled = isfulfilledForAbsher;
        //                                _fulfuilments.Data =
        //                                new data
        //                                {
        //                                    Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token,
        //                                    ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "",
        //                                    IsValid = isValidToken,
        //                                };
        //                                if (isfulfilledForAbsher) _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }

        //                            else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery)
        //                            {
        //                                if (_fulfuilments.Mandatory)
        //                                {
        //                                    mandatoryCounter = +1;
        //                                    if (DeliveryOperation == 3)
        //                                    {
        //                                        _modules.IsFulfilled = true; _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                    }

        //                                    else _modules.IsFulfilled = false;
        //                                }
        //                                if (DeliveryOperation == 3)
        //                                {

        //                                    _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                    _fulfuilments.IsFulfilled = true;
        //                                }
        //                                else if (DeliveryOperation == 2)
        //                                {
        //                                    _fulfuilments.IsFulfilled = false;
        //                                    _fulfuilments.ModuleState = (int)eModuleState.InProgress;
        //                                }
        //                                else
        //                                {
        //                                    _fulfuilments.ModuleState = (int)eModuleState.Disabled;
        //                                }
        //                                _fulfuilments.Data = new data
        //                                {
        //                                    Operation = (int)Core.Utilites.OperationType.ActivationSIM
        //                                };



        //                            }
        //                            else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery)
        //                            {

        //                                if (_fulfuilments.Mandatory)
        //                                {
        //                                    mandatoryCounter = +1;

        //                                    if (DeliveryOperation == 3) _modules.IsFulfilled = true;
        //                                    else _modules.IsFulfilled = false;
        //                                }

        //                                if (DeliveryOperation == 3)
        //                                {
        //                                    _fulfuilments.IsFulfilled = true;
        //                                    _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                }
        //                                else if (DeliveryOperation == 2)
        //                                {
        //                                    _fulfuilments.IsFulfilled = false;
        //                                    _fulfuilments.ModuleState = (int)eModuleState.InProgress;
        //                                }
        //                                else
        //                                {
        //                                    _fulfuilments.ModuleState = (int)eModuleState.Disabled;
        //                                }
        //                                _fulfuilments.Data = new data
        //                                {
        //                                    Operation = (int)Core.Utilites.OperationType.SIMOnly
        //                                };



        //                            }
        //                        }
        //                        else
        //                        {
        //                            _fulfuilments.Data = new data();

        //                            if (_fulfuilments.Id == (int)eFulfilment.Sim)
        //                            {
        //                                if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }

        //                            else if (_fulfuilments.Id == (int)eFulfilment.Payment)
        //                            {
        //                                if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }

        //                            else if (_fulfuilments.Id == (int)eFulfilment.Payment)
        //                            {
        //                                if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }
        //                            else if (_fulfuilments.Id == (int)eFulfilment.Absher)
        //                            {
        //                                if (isfulfilledForAbsher) _fulfuilments.ModuleState = (int)eModuleState.Completed;
        //                                else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }
        //                            else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery)
        //                            {
        //                                _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }
        //                            else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery)
        //                            {
        //                                _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                            }

        //                            if (_fulfuilments.Mandatory)
        //                            {
        //                                mandatoryCounter = +1;

        //                                isfulfilledForSim = _modules.IsFulfilled;


        //                            };
        //                            if (_fulfuilments.Mandatory)
        //                            {
        //                                mandatoryCounter = +1;
        //                                isPlansPaid = _modules.IsFulfilled;

        //                            };

        //                            if (_fulfuilments.Mandatory)

        //                            {
        //                                mandatoryCounter = +1;
        //                                isfulfilledForAbsher = _modules.IsFulfilled;
        //                            };
        //                        }

        //                        listOfFulfuilments.Add(_fulfuilments);
        //                    }

        //                }
        //                if (mandatoryCounter == 0) _modules.IsFulfilled = true;
        //                _modules.Fulfilments = listOfFulfuilments;
        //                listOfModules.Add(_modules);
        //                if (listOfFulfuilments.Count != 0)
        //                {
        //                    List<FulfillmentPreRequisites> PreRequisites = ListOfFulfillmentPreRequisites.Where(x => x.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();
        //                    if (PreRequisites != null || PreRequisites.Count != 0)
        //                    {
        //                        int PreRequisiteCounter = 0;
        //                        foreach (var _preRequisite in PreRequisites)
        //                        {

        //                            var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
        //                            var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
        //                            if (preRequisites != null && Fulfillment != null)
        //                            {

        //                                if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId && PreRequisiteCounter == 0)
        //                                {
        //                                    if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;

        //                                }
        //                                else
        //                                {
        //                                    PreRequisiteCounter += 1;
        //                                    if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
        //                                }
        //                            }

        //                        }
        //                    }
        //                }
        //                listOfFulfuilments = new List<Fulfuilments>();
        //                mandatoryCounter = 0;
        //            }

        //        }
        //        modules.Modules = listOfModules;
        //        modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return modules;
        //    }
        //    else
        //    {
        //        modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return modules;
        //    }
        //}

        public SelfActivationResponse Activation(string MSISDN)
        {
            ActivationService.SelfActivationProcess Process;
            SelfActivationResponse selfActivation = new SelfActivationResponse();
            string userIMSI;
            bool isESIM = false;
            ResultCode resultCode = new ResultCode();
            POPlanServices POPlanServices = new POPlanServices();
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string absherToken;
            using (WSCEntities db = new WSCEntities())
            {
                //Extra Call to get the Father Crm Account Id 
                Registration ParentCrmAccountId = db.Registration.FirstOrDefault(x => x.ID == RegId);

                Booked_Numbers UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && ((x.ReservationStatus == 3 && x.BookingStatus == 0) || (x.ReservationStatus == 1)) && x.BookingExpiryDate >= DateTime.Now);
                if (UserCommitNumber != null)
                {

                    //string absherToken = db.AbsherDetails.FirstOrDefault(x => x.RegID == RegId && x.ExpiryTime >= DateTime.Now && x.IsValid)?.Token ?? "";
                    var CheckIdentity = CheckUserIdentity(RegId);
                    if (/*absherToken != ""*/CheckIdentity.Response.IsSuccess == true && CheckIdentity.Response.Code == 8)
                    {
                        ESimDetails _eSimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == UserCommitNumber.RegId && x.IsValid == true && x.BookedNumberID == UserCommitNumber.ID);
                        if (_eSimDetails != null)
                        {
                            userIMSI = _eSimDetails.IMSI;
                            isESIM = _eSimDetails.IsESIM ?? false;


                            POPlanServices POPlanclient = new POPlanServices();

                            Core.ExternalProductAPIs.Product product = POPlanclient.GetProductById(Convert.ToInt32(UserCommitNumber.ProductCode));

                            string ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value;

                            if (ProductCategory == "IoT")
                            { Process = ActivationService.SelfActivationProcess.IOT; }
                            else
                                Process = ActivationService.SelfActivationProcess.Family;



                            if (UserCommitNumber.ReservationStatus == (int)ReservationType.commit)
                            {


                                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                                {
                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                    {
                                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                        client.ClientCredentials.UserName.UserName = _activationUsername;
                                        client.ClientCredentials.UserName.Password = _activationPassword;
                                    }
                                    ActivationService.EngineLanguage language;
                                    string lang = HttpClientContext.Get("Lang").ToLower();
                                    if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                                    else language = ActivationService.EngineLanguage.Local;
                                    absherToken = CheckIdentity.AbsherToken;
                                    string NewAbsherToken = null;
                                    bool IsAbsher = false;
                                    if (!string.IsNullOrEmpty(CheckIdentity.transactionId))
                                    {
                                        NewAbsherToken = absherToken;
                                        absherToken = null;
                                        IsAbsher = true;
                                    }
                                    if (postpaidproducts.Contains(UserCommitNumber.ProductCode))
                                    {
                                        ratePlan = "postpaid";
                                    }
                                    var Results = client.ActivateByIAMToken(new ActivationService.ActivateByIAMTokenRequest
                                    {
                                        Email = UserCommitNumber.Email,
                                        ParentCRMAccountId = ParentCrmAccountId.AccountNumber,
                                        MSISDN = UserCommitNumber.BookedNumber,
                                        Process = Process,
                                        IAMToken = absherToken,
                                        IsESIMActivation = isESIM,
                                        Brand = ActivationService.BrandsEnum.Virgin,
                                        Address = string.Empty,
                                        RatePlan = ratePlan,
                                        IsDefaultSubscription = true,
                                        Language = language,
                                        KitID = userIMSI ?? null,
                                        AbsherToken=NewAbsherToken,
                                        MNPPortIn = UserCommitNumber.IsMNP ? new ActivationService.MNPPortIn
                                        {
                                            ContactNumber = UserCommitNumber.MNPContactNumber,
                                            MSISDN = UserCommitNumber.BookedNumber,
                                            OperatorID = UserCommitNumber.OperatorId ?? 0,
                                            IsPortIn = true
                                        } : new ActivationService.MNPPortIn()
                                    });
                                    if (Results.IsSuccess == true)
                                    {
                                        if (IsAbsher)
                                        {
                                            AbsherProxy.UpdateMobileNumberForAbsherAsync(UserCommitNumber.BookedNumber, CheckIdentity.transactionId);
                                        }
                                        if (isESIM)
                                        {
                                            selfActivation.SMDP_URL = Results.ESIMData.SMDP_URL;
                                        }
                                        else
                                        {
                                            selfActivation.SMDP_URL = string.Empty;
                                        }
                                    }
                                    else
                                    {
                                        //selfActivation.Response.ErrorMessage = Results?.ResponseMessage ?? "";
                                        //selfActivation.Response.IsSuccess = false;
                                        //selfActivation.Response.SuccessMessage = "";
                                        //selfActivation.Response.Code = 0;
                                        selfActivation.Response = ActivationMapedResponseError(Convert.ToInt16(Results.ResponseCode));
                                        LP.WSC.Core.Logs.Logs.IntegrationError("Activation", "ErrorMessage=" + Results.ResponseMessage + "ResponseCode=" + Results.ResponseCode, null);

                                        if (Results.ResponseCode == ConfigurationManager.AppSettings["AbsherInvalidTokenResponseCode"])
                                        {
                                            var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
                                            if (absherToken != null)
                                            {
                                                db.AbsherDetails.FirstOrDefault(x => x.RegID == RegId && x.Token == absherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                                db.SaveChanges();
                                            }
                                            else if (IsAbsher)
                                            {
                                                db.AbsherDetails.FirstOrDefault(x => x.RegID == RegId && x.AbsherToken == NewAbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                                db.SaveChanges();
                                            }

                                        }

                                        return selfActivation;
                                    }
                                }

                                selfActivation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return selfActivation;


                            }
                            else
                            {
                                selfActivation.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                                return selfActivation;

                            }


                        }
                        else
                        {
                            selfActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                            return selfActivation;
                        }
                    }
                    else
                    {
                        //selfActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        selfActivation.Response = CheckIdentity.Response;
                        return selfActivation;
                    }
                }
                else
                {
                    selfActivation.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
                    return selfActivation;
                }

            }

        }

        //public ModulesResponse NewModules(bool IncludeCustomerData)
        //{
        //    AbsherDetails AbsherDetail = null;
        //    ESimDetails EsimDetail = null;
        //    ConfirmationResponse ConfirmationResult = null;
        //    CreditCardInfo CreditCardInfo = null;
        //    ModulesResponse modules = new ModulesResponse();
        //    List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
        //    List<modules> listOfModules = new List<modules>();
        //    bool isfulfilledForSim = false;
        //    bool isfulfilledForAbsher = false;
        //    bool isPlansPaid = false;
        //    bool isValidToken = true;
        //    int DeliveryOperation = 0;
        //    int mandatoryCounter = 0;
        //    int userServicePaymentId = 0;
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

        //    if (regId != 0)
        //    {
        //        if (IncludeCustomerData)
        //        {
        //            IRestResponse confirmationResponse = null;
        //            if (FillHeaders(_confirmationAPIURL, Method.GET, out confirmationResponse))
        //                ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
        //            else
        //            {
        //                ConfirmationResult = new ConfirmationResponse();
        //                ConfirmationResult.TotalAmountVatIncluded = 0;
        //            }

        //            IRestResponse creditCardInfoResponse = null;
        //            if (FillHeaders(_creditCardInfoAPIURL, Method.GET, out creditCardInfoResponse))
        //                CreditCardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<CreditCardInfo>(creditCardInfoResponse.Content);
        //            else
        //                CreditCardInfo = new CreditCardInfo();

        //            GetDelivaeryOperation(regId, out DeliveryOperation);
        //        }

        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            var userSelectedPlanWithPayment = db.UserSelectedPlan.FirstOrDefault(userPlan => userPlan.RegId == regId && userPlan.ServicePaymentId != null);
        //            if (userSelectedPlanWithPayment != null)
        //            {
        //                userServicePaymentId = userSelectedPlanWithPayment.ServicePaymentId ?? 0;
        //                isPlansPaid = db.ServicePayment.Any(payment => payment.ID == userServicePaymentId && payment.IsConfirmed == true);
        //            }

        //            List<ActivationModules> _activationModules = db.ActivationModules.Where(module => module.IsActive == true).ToList();
        //            List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.ToList();
        //            List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.ToList();

        //            EsimDetail = db.ESimDetails.FirstOrDefault(details => details.RegID == regId && details.IsValid == true);
        //            AbsherDetail = db.AbsherDetails.FirstOrDefault(details => details.RegID == regId && details.ExpiryTime >= DateTime.Now);
        //            if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
        //            else { isfulfilledForSim = true; }
        //            if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
        //            else { isfulfilledForAbsher = true; }

        //            foreach (var _activationModule in _activationModules)
        //            {
        //                LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
        //                _modules.Code = _activationModule.Code;
        //                _modules.Name = _activationModule.Name;
        //                _modules.ID = _activationModule.ID;
        //                _modules.ProcessName = _activationModule.ProcessName;
        //                _modules.IsFulfilled = false;

        //                foreach (var _processFulfuilments in processFulfuilments)
        //                {
        //                    bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID);
        //                    if (IfRequiredFulfuilment)
        //                    {
        //                        LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
        //                        _fulfuilments.Id = _processFulfuilments.ID;
        //                        _fulfuilments.Key = _processFulfuilments.Key;
        //                        _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID).IsMandotry;

        //                        if (IncludeCustomerData)
        //                        {
        //                            IsFulfilledAndData isFulfilledAndData = new IsFulfilledAndData();
        //                            data _Data = new data();
        //                            switch (_fulfuilments.Id)
        //                            {
        //                                case (int)eFulfilment.Sim:
        //                                    _Data.IsESimSelected = EsimDetail.IsESIM ?? false;
        //                                    _Data.IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI;

        //                                    isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForSim, Data = _Data };
        //                                    UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
        //                                    break;

        //                                case (int)eFulfilment.Payment:
        //                                    _Data.TotalCost = ConfirmationResult.TotalAmountVatIncluded;
        //                                    _Data.CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO;
        //                                    _Data.CardExpiry = CreditCardInfo.ExpiryDate ?? "";
        //                                    _Data.IsPaid = isPlansPaid;

        //                                    isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isPlansPaid, Data = _Data };
        //                                    UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
        //                                    break;

        //                                case (int)eFulfilment.Absher:
        //                                    _Data.Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token;
        //                                    _Data.ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "";
        //                                    _Data.IsValid = isValidToken;

        //                                    isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForAbsher, Data = _Data };
        //                                    UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
        //                                    break;

        //                                case (int)eFulfilment.ActivationDelivery:
        //                                case (int)eFulfilment.SIMDelivery:
        //                                    if (_fulfuilments.Mandatory) mandatoryCounter = +1;

        //                                    if (DeliveryOperation == (int)eDelivery.SIMDelivered) _modules.IsFulfilled = true;
        //                                    else _modules.IsFulfilled = false;
        //                                    _fulfuilments.Data = new data
        //                                    {
        //                                        Operation = DeliveryOperation
        //                                    };
        //                                    _fulfuilments.ModuleState = (int)eModuleState.Disabled;
        //                                    break;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            _fulfuilments.Data = new data();

        //                            switch (_fulfuilments.Id)
        //                            {
        //                                case (int)eFulfilment.Sim:
        //                                    _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForSim, _fulfuilments.ModuleState);
        //                                    break;
        //                                case (int)eFulfilment.Payment:
        //                                    _fulfuilments.ModuleState = UpdateModuleState(isPlansPaid, _fulfuilments.ModuleState);
        //                                    break;
        //                                case (int)eFulfilment.Absher:
        //                                    _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForAbsher, _fulfuilments.ModuleState);
        //                                    break;

        //                                case (int)eFulfilment.ActivationDelivery:
        //                                case (int)eFulfilment.SIMDelivery:
        //                                    _fulfuilments.ModuleState = (int)eModuleState.Enabled;
        //                                    break;
        //                            }

        //                            if (_fulfuilments.Mandatory)
        //                            {
        //                                mandatoryCounter = +3;
        //                                isfulfilledForSim = _modules.IsFulfilled;
        //                                isPlansPaid = _modules.IsFulfilled;
        //                                isfulfilledForAbsher = _modules.IsFulfilled;
        //                            };
        //                        }
        //                        listOfFulfuilments.Add(_fulfuilments);
        //                    }
        //                }

        //                if (mandatoryCounter == 0) _modules.IsFulfilled = true;
        //                _modules.Fulfilments = listOfFulfuilments;
        //                listOfModules.Add(_modules);
        //                if (listOfFulfuilments.Count != 0)
        //                {
        //                    List<FulfillmentPreRequisites> PreRequisites = db.FulfillmentPreRequisites.Where(preRequisite => preRequisite.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();

        //                    if (PreRequisites != null || PreRequisites.Count != 0)
        //                    {
        //                        int PreRequisiteCounter = 0;
        //                        foreach (var _preRequisite in PreRequisites)
        //                        {
        //                            var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
        //                            var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
        //                            if (preRequisites != null && Fulfillment != null)
        //                            {
        //                                if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId && PreRequisiteCounter == 0)
        //                                {
        //                                    Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;
        //                                }
        //                                else
        //                                {
        //                                    PreRequisiteCounter += 1;
        //                                    Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //                listOfFulfuilments = new List<Fulfuilments>();
        //                mandatoryCounter = 0;
        //            }
        //        }
        //        modules.Modules = listOfModules;
        //        modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        return modules;
        //    }
        //    else
        //    {
        //        modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return modules;
        //    }
        //}

        //public bool FillHeaders(string ApiUrl, Method MethodVerb, out IRestResponse RestResponseAsJSON)
        //{
        //    var client = new RestClient(ApiUrl);
        //    var request = new RestRequest(MethodVerb);

        //    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //    request.AddHeader("Content-Type", "application/json");
        //    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
        //    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

        //    RestResponseAsJSON = client.Execute(request);

        //    return RestResponseAsJSON.IsSuccessful;
        //}

        //public void GetDelivaeryOperation(int regId, out int DeliveryOperation)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        bool IsTripEnded = false;
        //        DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
        //        DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(deliveryRequest => deliveryRequest.RequestDateTime)
        //            .FirstOrDefault(deliveryRequest => deliveryRequest.RegID == regId && (deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.WaitingToAssignToDelivery || deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.Confirmed) && !string.IsNullOrEmpty(deliveryRequest.CareemBookingID));

        //        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
        //        {
        //            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
        //                delivery = null;
        //            if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
        //            {
        //                try
        //                {
        //                    IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
        //                    tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
        //                }
        //                catch (Exception ex)
        //                {
        //                    delivery = null;
        //                    LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                }
        //            }
        //        }
        //        Registration user = db.Registration.FirstOrDefault(reg => reg.ID == regId && reg.IsActive);
        //        bool IsAnyNumberChanged = user.Booked_Numbers.Where(bookedNo => bookedNo.RegId == user.ID).Any(bookedNo => bookedNo.BookingStatus == (int)eBookingStatus.NumberChanged);

        //        if (tripInfo != null && tripInfo.status != null)
        //            DeliveryOperation = (int)eDelivery.SIMDelivered;
        //        else if (tripInfo.status != null && (tripInfo.status.ToUpper() == "UPCOMING") && !IsAnyNumberChanged)
        //            DeliveryOperation = (int)eDelivery.DeliveryRequested;
        //        else if (!IsTripEnded && delivery != null && !IsAnyNumberChanged)
        //            DeliveryOperation = (int)eDelivery.DeliveryInProgress;
        //        else
        //            DeliveryOperation = (int)eDelivery.NoDelivery;
        //    }
        //}

        //public void UpdateFulfuilmentDetails(bool mandatory, IsFulfilledAndData isFulfilledAndData, ref modules modules, ref Fulfuilments fulfuilments, ref int mandatoryCounter)
        //{
        //    if (mandatory)
        //    {
        //        mandatoryCounter = +1;
        //        modules.IsFulfilled = isFulfilledAndData.IsFulfilled;
        //    }

        //    fulfuilments.IsFulfilled = isFulfilledAndData.IsFulfilled;
        //    fulfuilments.Data = isFulfilledAndData.Data;

        //    fulfuilments.ModuleState = UpdateModuleState(isFulfilledAndData.IsFulfilled, fulfuilments.ModuleState);
        //}

        //public int UpdateModuleState(bool isfulfilled, int _ModuleStates)
        //{
        //    if (isfulfilled)
        //        _ModuleStates = (int)eModuleState.Completed;
        //    else
        //        _ModuleStates = (int)eModuleState.Enabled;

        //    return _ModuleStates;
        //}

        public UserCityResponse GetUserCity()
        {
            UserCityResponse UserCityResult = new UserCityResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                WSCEntities db = new WSCEntities();
                Booked_Numbers MainAccountMSISD = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (MainAccountMSISD != null)
                {
                    SubscribtionData subscribtionDetails = null;
                    int result = NobillCustomerDetails.GetSubscribtionData(MainAccountMSISD.BookedNumber, out subscribtionDetails);

                    if (result == 0)
                    {
                        string accountNumber = subscribtionDetails.account_number;

                        ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient();
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                        {
                            string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                            string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                            client.ClientCredentials.UserName.UserName = _activationUsername;
                            client.ClientCredentials.UserName.Password = _activationPassword;
                        }
                        bool Result = client.ValidateCity(MainAccountMSISD.BookedNumber, accountNumber);
                        UserCityResult.ValidateCity = Result;
                        UserCityResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return UserCityResult;
                    }
                    else
                    {
                        UserCityResult.Response.Code = Convert.ToInt16(subscribtionDetails.response_code);
                        UserCityResult.Response.ErrorMessage = subscribtionDetails.response_description;
                        return UserCityResult;
                    }

                }

                else
                {

                    Registration UserRegistrationDetail = db.Registration.FirstOrDefault(x => x.ID == regId);
                    if (UserRegistrationDetail.CustomerEligibililtyID != null)
                    {
                        if (UserRegistrationDetail?.CustomerEligibililty.ID != 0)
                        {
                            UserCityResult.ValidateCity = true;
                            UserCityResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return UserCityResult;
                        }
                        else
                        {
                            UserCityResult.ValidateCity = false;
                            UserCityResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return UserCityResult;
                        }
                    }
                    else
                    {
                        UserCityResult.ValidateCity = false;
                        UserCityResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return UserCityResult;
                    }

                }
            }
            else
            {

                UserCityResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return UserCityResult;
            }
        }

        public DataContract.Activations.booleanResult UserCity(string CityId)
        {
            int IntCityId = Convert.ToInt32(CityId);
            DataContract.Activations.booleanResult UserCityResult = new DataContract.Activations.booleanResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {


                WSCEntities db = new WSCEntities();
                Booked_Numbers MainAccountMSISD = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (MainAccountMSISD != null)
                {
                    SubscribtionData subscribtionDetails = null;
                    int result = NobillCustomerDetails.GetSubscribtionData(MainAccountMSISD.BookedNumber, out subscribtionDetails);

                    if (result == 0)
                    {
                        string accountNumber = subscribtionDetails.account_number;

                        ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient();
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                        {
                            string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                            string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                            client.ClientCredentials.UserName.UserName = _activationUsername;
                            client.ClientCredentials.UserName.Password = _activationPassword;
                        }
                        bool Result = client.UpdateCity(MainAccountMSISD.BookedNumber, accountNumber, IntCityId);
                        if (Result) UserCityResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        else UserCityResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                        return UserCityResult;
                    }
                    else
                    {
                        UserCityResult.Response.Code = Convert.ToInt16(subscribtionDetails.response_code);
                        UserCityResult.Response.ErrorMessage = subscribtionDetails.response_description;
                        return UserCityResult;
                    }
                }
                else
                {
                    UserCityResult.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
                    return UserCityResult;
                }

            }
            else
            {

                UserCityResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return UserCityResult;
            }


        }

        public Core.General.ResponseResult ActivationMapedResponseError(int ErrorCode)
        {
            Core.General.ResponseResult _activationMapedResponseError = new Core.General.ResponseResult();

            switch (ErrorCode)
            {
                case 1:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.GeneralErrorFromCAS].Result;
                    return _activationMapedResponseError;
                case 3:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotValidInNobill].Result;
                    return _activationMapedResponseError;
                case 13:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.IMSINotValidInNobill].Result;
                    return _activationMapedResponseError;
                case 15:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidCustomerId].Result;
                    return _activationMapedResponseError;
                case 16:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.Kitalreadyactivated].Result;
                    return _activationMapedResponseError;
                case 21:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableNumbersAtNobill].Result;
                    return _activationMapedResponseError;
                case 22:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.FailedToGetAvailableNumbersFromNobill].Result;
                    return _activationMapedResponseError;
                case 24:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SimSubscriptionTypeIsNotFound].Result;
                    return _activationMapedResponseError;
                case 25:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MaxNumberOfSubscriptionsReached].Result;
                    return _activationMapedResponseError;
                case 34:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.PreAssignedMsisdnNIsNotAvailable].Result;
                    return _activationMapedResponseError;
                case 60:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.IDNotFoundInNIC].Result;
                    return _activationMapedResponseError;
                case 61:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.DeviceIdNotRegistered].Result;
                    return _activationMapedResponseError;
                case 62:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotMatchNIC].Result;
                    return _activationMapedResponseError;
                case 65:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SematiRequestError].Result;
                    return _activationMapedResponseError;
                case 70:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIdDigits].Result;
                    return _activationMapedResponseError;
                case 103:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIDType].Result;
                    return _activationMapedResponseError;
                case 105:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSIMNumber].Result;
                    return _activationMapedResponseError;
                case 106:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileAlreadyActivated].Result;
                    return _activationMapedResponseError;
                case 107:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileNumberNotFound].Result;
                    return _activationMapedResponseError;
                case 108:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileNumberActivatedWithDifferentID].Result;
                    return _activationMapedResponseError;
                case 109:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoActiveSIMFoundForMobileNumber].Result;
                    return _activationMapedResponseError;
                case 110:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MinimumOneActiveSIMShouldRemain].Result;
                    return _activationMapedResponseError;
                case 111:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ActivationAlreadyInProgress].Result;
                    return _activationMapedResponseError;
                case 112:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotValidVirginKit].Result;
                    return _activationMapedResponseError;
                case 119:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidGeoLocation].Result;
                    return _activationMapedResponseError;
                case 131:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.RestrictedIdType].Result;
                    return _activationMapedResponseError;
                case 150:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ExpiredSematiToken].Result;
                    return _activationMapedResponseError;
                case 151:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSematiGeofence].Result;
                    return _activationMapedResponseError;
                case 159:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ActivationBlockedForSameIDNumber].Result;
                    return _activationMapedResponseError;
                case 163:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SematiNoExceptionCaseForDiplomatic].Result;
                    return _activationMapedResponseError;
                case 166:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotEligible].Result;
                    return _activationMapedResponseError;
                case 167:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSematiOTP].Result;
                    return _activationMapedResponseError;
                case 173:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSubscriptionType].Result;
                    return _activationMapedResponseError;
                case 181:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableNumbers].Result;
                    return _activationMapedResponseError;
                case 191:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoBookingAvailable].Result;
                    return _activationMapedResponseError;
                case 220:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.PaymentIsNotCompleted].Result;
                    return _activationMapedResponseError;
                case 221:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIAMToken].Result;
                    return _activationMapedResponseError;
                case 222:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ExpiredIAMToken].Result;
                    return _activationMapedResponseError;
                case 224:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableESIM].Result;
                    return _activationMapedResponseError;
                case 225:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.AuthenticationMethodExceededTheLimit].Result;
                    return _activationMapedResponseError;
                default:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.GeneralErrorFromCAS].Result;
                    return _activationMapedResponseError;

            }
            _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ValidateMSISDNFirst].Result;

            return _activationMapedResponseError;
        }

        //------------------------------------------Module API -------------------------------------------------

        public ModulesResponse Modules(bool IncludeCustomerData)
        {
            Registration user = new Registration();
            AbsherDetails AbsherDetail = null;
            ESimDetails EsimDetail = null;
            List<FulfillmentPreRequisites> ListOfFulfillmentPreRequisites = new List<FulfillmentPreRequisites>();
            int DeliveryOperation = 0;
            POPlanServices POPlanServices = new POPlanServices();
            ResultCode resultCode = new ResultCode();
            ConfirmationResponse ConfirmationResult = null;
            CreditCardInfo CreditCardInfo = null;
            List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
            List<Fulfuilments> listOfFulfuilmentsTest = new List<Fulfuilments>();
            List<modules> listOfModules = new List<modules>();
            ModulesResponse modules = new ModulesResponse();
            bool isfulfilledForSim = false;
            int mandatoryCounter = 0;
            bool isfulfilledForAbsher = false;
            bool isPlansPaid = false;
            bool isValidToken = true;
            bool IsEligibleForAbsher = true;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                if (IncludeCustomerData)
                {
                    var confirmationClient = new RestClient(_confirmationAPIURL);
                    var confirmationRequest = new RestRequest(Method.GET);
                    confirmationRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    confirmationRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    confirmationRequest.AddHeader("Content-Type", "application/json");
                    confirmationRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    confirmationRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    confirmationRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    confirmationRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    IRestResponse confirmationResponse = confirmationClient.Execute(confirmationRequest);
                    if (confirmationResponse.IsSuccessful)
                    {
                        ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
                    }
                    else
                    {
                        ConfirmationResult = new ConfirmationResponse();
                        ConfirmationResult.TotalAmountVatIncluded = 0;
                    }

                    CreditCardInfo = GetCreditCardInfo(regId);
                    if (CreditCardInfo == null)
                    {
                        CreditCardInfo = new CreditCardInfo();
                    }

                    using (WSCEntities db = new WSCEntities())
                    {
                        bool IsTripCompleted = false;
                       DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                        DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null /*&& delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now*/)
                                if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                                {
                                    try
                                    {


                                        IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
                                        tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
                                    }
                                    catch (Exception ex)
                                    {
                                        delivery = null;
                                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                                    }


                                }
                        }
                        user = db.Registration.Include("CustomerEligibililty").FirstOrDefault(p => p.ID == regId && p.IsActive);
                        Booked_Numbers userbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == 1));
                        var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId /*&& x.ServicePaymentId != null*/);
                        if (ifUserHadServicePaymentId != null && ifUserHadServicePaymentId.ServicePaymentId != null)
                        {
                            isPlansPaid = db.ServicePayment.Any(x => x.ID == ifUserHadServicePaymentId.ServicePaymentId && x.IsConfirmed == true);
                        }
                        else if (ifUserHadServicePaymentId != null && ifUserHadServicePaymentId.IsPlanPaid == true)
                        {
                            if (userbookedNumber.VanityLevelId == 0)
                            {
                                isPlansPaid = true;
                            }

                            else
                            {
                                if (userbookedNumber.ServicePaymentId == null)
                                {
                                    isPlansPaid = false;

                                }
                                else
                                {
                                    isPlansPaid = true;
                                }
                            }

                        }

                        if (userbookedNumber.ServicePaymentId == null && isPlansPaid == true)
                        {
                            if (ifUserHadServicePaymentId.IsPlanPaid == true && userbookedNumber.VanityLevelId == 0)
                            {
                                isPlansPaid = true;
                            }
                            else { isPlansPaid = false; }

                        }


                        if (!isPlansPaid && delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID) && IsTripCompleted)
                        {
                            try
                            {
                                string Results;

                                //LP.WSC.Micro.NBO.DeliveryInformation.API.DeliveryInformation clent = new NBO.DeliveryInformation.API.DeliveryInformation();
                                //clent.GetDeliverSIMTripTracking(delivery.CareemBookingID, regId, out Results);
                                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                                {
                                    var TripInformationResponseobj = Client.GetTripInformation(delivery.CareemBookingID, regId);
                                }
                                isPlansPaid = true;
                            }
                            catch (Exception ex)
                            {
                                delivery = null;
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                            }

                        }

                        //--------------------------------------in case of delivery canceled
                        //if (isPlansPaid && delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID) && tripInfo.status == "CANCELED")
                        //{
                        //    try
                        //    {
                        //        string Results;
                        //        LP.WSC.Micro.NBO.DeliveryInformation.API.DeliveryInformation clent = new NBO.DeliveryInformation.API.DeliveryInformation();
                        //        clent.GetDeliverSIMTripTracking(delivery.CareemBookingID, regId, out Results);
                        //        //isPlansPaid = true;
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        delivery = null;
                        //        LP.WSC.Core.Logs.Logs.Error(ex, null);
                        //    }

                        //}


                        ListOfFulfillmentPreRequisites = db.FulfillmentPreRequisites.Select(x => x).ToList<FulfillmentPreRequisites>();



                        if (IsTripCompleted && tripInfo != null && tripInfo.status == "TRIP_ENDED") DeliveryOperation = (int)DataContract.Activations.eDelivery.SIMDelivered;
                        else if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED") DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryInProgress;
                        else DeliveryOperation = (int)DataContract.Activations.eDelivery.NoDelivery;
                        if (userbookedNumber != null) EsimDetail = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true && (x.BookedNumberID == userbookedNumber.ID || x.BookedNumberID == 0));
                        AbsherDetail = db.AbsherDetails.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegID == regId && /*x.ExpiryTime >= DateTime.Now &&*/ x.IsValid);
                        //------------------------------Notification For Delivery it will remove After ShipCallBack Deployed-------------------------------------------------------
                        if (tripInfo.status == "DRIVER_HERE")
                        {
                            NotificationEngine notification = new NotificationEngine();
                            notification.CallNotification("CheckStatus", user.Email, new LP.WSC.Core.Utilites.PostEventData() { }, "DeliveryDriverArrived").GetAwaiter().GetResult();
                        }
                        if (tripInfo.status == "CANCELED" && delivery.DriverCancellationID != null)
                        {
                            Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == delivery.RegID);
                            NotificationEngine notification = new NotificationEngine();
                            notification.CallNotification("CheckStatus", UserDetails.Email, new LP.WSC.Core.Utilites.PostEventData() { }, "DeliveryCancelledByDriver").GetAwaiter().GetResult();
                        }
                    }

                }
                using (WSCEntities db = new WSCEntities())
                {
                    List<ActivationModules> _activationModules;
                    if (bool.Parse(ConfigurationManager.AppSettings["PayInStoreOnly"]) == true)
                        _activationModules = new List<ActivationModules>() { new ActivationModules { Code = "Store", ID = 3, IsActive = true, Name = "Pick up at store", ProcessName = "store_pickup_activation" } };
                    else
                        _activationModules = db.ActivationModules.Select(x => x).ToList();
                    _activationModules = _activationModules.Where(x => x.IsActive == true).ToList();
                    List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.Select(x => x).ToList();
                    List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.Include("Activationmoduledependency").Select(x => x).ToList<ActivationModuleFulfuilments>();
                    if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
                    else { isfulfilledForSim = true; }
                    if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
                    else { isfulfilledForAbsher = true; }
                    if (IncludeCustomerData && ConfirmationResult.isPlanPaid && (ConfirmationResult.NumberDetails.IsMNP == true || ConfirmationResult.NumberDetails.Price == 0)) isPlansPaid = ConfirmationResult.isPlanPaid;

                    //-------------------------------------check Absher Status ------------------------------------------------------
                    IsEligibleForAbsher = user.CustomerEligibililty?.IsEligibleForAbsher ?? true;
                    if (!IsEligibleForAbsher)
                    {
                        ActivationModules ModuleToHide = _activationModules.FirstOrDefault(x => x.Code == "FullD");
                        _activationModules.Remove(ModuleToHide);
                    }

                    //-------------------------------------------------------------------------------------------------------------
                    //if (EsimDetail.IsQSA /*!= null && (EsimDetail.IMSI != null || EsimDetail.IsESIM == true)*/)
                    //{
                    //    List<ActivationModules> ModulesToHide = _activationModules.Where(x => x.Code == "HomeDelivery" || x.Code == "Store").ToList();
                    //    foreach (var ModuleToHide in ModulesToHide)
                    //    {
                    //        _activationModules.Remove(ModuleToHide);
                    //    }

                    //}
                    //---------------------------------------------------------------------------------------------------------------
                    foreach (var _activationModule in _activationModules)
                    {
                        LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
                        _modules.Code = _activationModule.Code;
                        _modules.Name = _activationModule.Name;
                        _modules.ID = _activationModule.ID;
                        _modules.ProcessName = _activationModule.ProcessName;
                        _modules.IsFulfilled = false;

                        foreach (var _processFulfuilments in processFulfuilments)
                        {
                            bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID);
                            if (IfRequiredFulfuilment)
                            {
                                LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
                                _fulfuilments.Id = _processFulfuilments.ID;
                                _fulfuilments.Key = _processFulfuilments.Key;
                                _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID).IsMandotry;

                                if (IncludeCustomerData)
                                {
                                    if (_fulfuilments.Id == (int)eFulfilment.Sim)
                                    {
                                        if (_fulfuilments.Mandatory) { mandatoryCounter = +1; }
                                        _fulfuilments.IsFulfilled = isfulfilledForSim;
                                        _fulfuilments.Data =
                                         new data
                                         {
                                             IsESimSelected = EsimDetail.IsESIM ?? false,
                                             IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI
                                         };
                                        if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (_fulfuilments.Mandatory) { mandatoryCounter = +1; }
                                        _fulfuilments.IsFulfilled = isPlansPaid;
                                        _fulfuilments.Data =
                                        new data
                                        {
                                            TotalCost = ConfirmationResult.TotalAmountVatIncluded,
                                            CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO,
                                            CardExpiry = CreditCardInfo.ExpiryDate ?? "",
                                            IsPaid = isPlansPaid
                                        };
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Absher)
                                    {
                                        if (_fulfuilments.Mandatory) { mandatoryCounter = +1; }
                                        _fulfuilments.IsFulfilled = isfulfilledForAbsher;
                                        _fulfuilments.Data =
                                        new data
                                        {
                                            Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token,
                                            ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "",
                                            IsValid = isValidToken,
                                        };
                                        //--------------------------------new check for Absher Expiry--------------------------------------------------------------------------------
                                        if (isfulfilledForAbsher && !(AbsherDetail.ExpiryTime <= DateTime.Now) && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else if (AbsherDetail.ExpiryTime <= DateTime.Now && (AbsherDetail.Token != null && AbsherDetail.Token != ""))
                                        {
                                            _fulfuilments.ModuleState = (int)eModuleState.Expired;
                                            _fulfuilments.IsFulfilled = false;
                                        }
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;

                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;
                                        }
                                        switch (DeliveryOperation)
                                        {
                                            case 3:
                                                _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                                _fulfuilments.IsFulfilled = true;
                                                break;
                                            case 2:
                                                _fulfuilments.IsFulfilled = false;
                                                _fulfuilments.ModuleState = (int)eModuleState.InProgress;
                                                break;
                                            default:
                                                _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                                break;
                                        }

                                        _fulfuilments.Data = new data
                                        {
                                            Operation = (int)Core.Utilites.OperationType.ActivationSIM
                                        };

                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;

                                            if (DeliveryOperation == 3) _modules.IsFulfilled = true;
                                            else _modules.IsFulfilled = false;
                                        }
                                        switch (DeliveryOperation)
                                        {
                                            case 3:
                                                _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                                _fulfuilments.IsFulfilled = true;
                                                break;
                                            case 2:
                                                _fulfuilments.IsFulfilled = false;
                                                _fulfuilments.ModuleState = (int)eModuleState.InProgress;
                                                break;
                                            default:
                                                _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                                break;
                                        }
                                        _fulfuilments.Data = new data
                                        {
                                            Operation = (int)Core.Utilites.OperationType.SIMOnly
                                        };
                                    }
                                }
                                else
                                {
                                    _fulfuilments.Data = new data();
                                    if (_fulfuilments.Id == (int)eFulfilment.Sim)
                                    {
                                        if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }

                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }

                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Absher)
                                    {
                                        //--------------------------------new check for Absher Expiry--------------------------------------------------------------------------------
                                        if (isfulfilledForAbsher && !(AbsherDetail.ExpiryTime <= DateTime.Now) && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else if (AbsherDetail.ExpiryTime <= DateTime.Now && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Expired;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery)
                                    {
                                        _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery)
                                    {
                                        _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;
                                        isfulfilledForSim = _modules.IsFulfilled;
                                    };
                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;
                                        isPlansPaid = _modules.IsFulfilled;
                                    };
                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;
                                        isfulfilledForAbsher = _modules.IsFulfilled;
                                    };
                                }

                                listOfFulfuilments.Add(_fulfuilments);

                            }

                        }
                        if (mandatoryCounter == 0) _modules.IsFulfilled = true;
                        else
                        {
                            if (_modules.ID == 1)
                                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            _modules.IsFulfilled = !(listOfFulfuilments.Any(x => x.IsFulfilled == false && x.Mandatory == true));

                        }
                        _modules.Fulfilments = listOfFulfuilments;
                        listOfModules.Add(_modules);

                        //---------------------------------------new fetcher for adding dependency for the modules ----------------------------------------

                        if (_activationModuleFulfuilments.Select(x => x.ActivationModuleDependency) != null || _activationModuleFulfuilments.Select(x => x.ActivationModuleDependency).Count() != 0)
                        {

                            List<int> FullfilmentIds = new List<int>();
                            FullfilmentIds = listOfFulfuilments.Select(x => x.Id).ToList();
                            foreach (var _activationModuleFulfuilment in _activationModuleFulfuilments)
                            {
                                bool IsActivatioModule = (_activationModule.ID == _activationModuleFulfuilment.ActivationModuleID);
                                List<ActivationModuleDependency> DependencyDetails = new List<ActivationModuleDependency>();
                                if (IsActivatioModule) DependencyDetails = _activationModuleFulfuilment.ActivationModuleDependency.Where(x => FullfilmentIds.Contains(x.Module ?? 0) && x.ModuleFulfuilmentsID == _activationModuleFulfuilment.Id).ToList();
                                if (DependencyDetails != null && DependencyDetails.Count() != 0)
                                {
                                    foreach (var DependencyDetail in DependencyDetails)
                                    {
                                        Fulfuilments DependencyFulfuilmentsDetails = listOfFulfuilments.FirstOrDefault(x => x.Id == DependencyDetail.Module);
                                        List<int> states = DependencyDetail.State.ToIntegerList();
                                        Fulfuilments Dependent = new Fulfuilments();
                                        if (DependencyDetail.ActivationModuleFulfuilments.ProcessFulfuilmentID != 0) Dependent = listOfFulfuilments.FirstOrDefault(x => x.Id == DependencyDetail.ActivationModuleFulfuilments.ProcessFulfuilmentID);
                                        if (Dependent != null && states.Contains(Dependent.ModuleState) && DependencyFulfuilmentsDetails != null)
                                        {
                                            if (DependencyDetail.IsHidden == true)
                                            {
                                                _modules.Fulfilments.Remove(DependencyFulfuilmentsDetails);
                                            }
                                            else if (DependencyDetail.DialogueId != 0 && DependencyFulfuilmentsDetails != null)
                                            {

                                                DependencyFulfuilmentsDetails.Data.DialogType = DependencyDetail.ModuleDialogues.Type.Trim();
                                                DependencyFulfuilmentsDetails.Data.DialogKey = DependencyDetail.ModuleDialogues.Key.Trim();
                                                if (DependencyFulfuilmentsDetails.Data.DialogType == "Error" && DependencyFulfuilmentsDetails.Data.DialogKey == "eSIMCompleted")
                                                {
                                                    var payment = listOfFulfuilments.FirstOrDefault(x => x.Id == (int)eFulfilment.Payment);
                                                    if (payment != null && payment.ModuleState == (int)eModuleState.Completed)
                                                    {
                                                        if (DependencyFulfuilmentsDetails.Data.IsESimSelected == false)
                                                        {
                                                            DependencyFulfuilmentsDetails.Data.DialogType = string.Empty;
                                                            DependencyFulfuilmentsDetails.Data.DialogKey = string.Empty;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        DependencyFulfuilmentsDetails.Data.DialogType = string.Empty;
                                                        DependencyFulfuilmentsDetails.Data.DialogKey = string.Empty;
                                                    }
                                                }
                                            }
                                            else { DependencyFulfuilmentsDetails.Mandatory = DependencyDetail.Mandatory ?? false; }



                                        }
                                    }

                                }

                            }

                            if (!IsEligibleForAbsher)
                            {
                                Fulfuilments AbsherFulfuilments = listOfFulfuilments.FirstOrDefault(x => x.Id == (int)eFulfilment.Absher);
                                _modules.Fulfilments.Remove(AbsherFulfuilments);
                            }
                        }

                        //----------------------------------------------------------------------------------------------------------------------------------

                        //--------------------------------------PreRequisites changes it must be uncommited when we---------------------------------------------- -
                        if (listOfFulfuilments.Count != 0)
                        {
                            List<FulfillmentPreRequisites> PreRequisites = ListOfFulfillmentPreRequisites.Where(x => x.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();
                            if (PreRequisites != null || PreRequisites.Count != 0)
                            {
                                int PreRequisiteCounter = 0;
                                foreach (var _preRequisite in PreRequisites)
                                {

                                    var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
                                    var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
                                    if (preRequisites != null && Fulfillment != null)
                                    {

                                        if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId /*&& _preRequisite.InitialStateId== Fulfillment.ModuleState*/ && PreRequisiteCounter == 0)
                                        {
                                            if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;

                                        }
                                        else
                                        {
                                            PreRequisiteCounter += 1;
                                            if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
                                        }
                                    }

                                }
                            }
                        }
                        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

                        listOfFulfuilments = new List<Fulfuilments>();
                        mandatoryCounter = 0;
                    }

                }
                modules.Modules = listOfModules;
                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return modules;
            }
            else
            {
                modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return modules;
            }
        }


        public ModulesResponse NewModules(bool IncludeCustomerData)
        {
            AbsherDetails AbsherDetail = null;
            ESimDetails EsimDetail = null;
            ConfirmationResponse ConfirmationResult = null;
            CreditCardInfo CreditCardInfo = null;
            ModulesResponse modules = new ModulesResponse();
            List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
            List<modules> listOfModules = new List<modules>();
            bool isfulfilledForSim = false;
            bool isfulfilledForAbsher = false;
            bool isPlansPaid = false;
            bool isValidToken = true;
            int DeliveryOperation = 0;
            int mandatoryCounter = 0;
            int userServicePaymentId = 0;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                if (IncludeCustomerData)
                {
                    IRestResponse confirmationResponse = null;
                    if (FillHeaders(_confirmationAPIURL, Method.GET, out confirmationResponse))
                        ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
                    else
                    {
                        ConfirmationResult = new ConfirmationResponse();
                        ConfirmationResult.TotalAmountVatIncluded = 0;
                    }

                    IRestResponse creditCardInfoResponse = null;
                    if (FillHeaders(_creditCardInfoAPIURL, Method.GET, out creditCardInfoResponse))
                        CreditCardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<CreditCardInfo>(creditCardInfoResponse.Content);
                    else
                        CreditCardInfo = new CreditCardInfo();

                    GetDelivaeryOperation(regId, out DeliveryOperation);
                }

                using (WSCEntities db = new WSCEntities())
                {
                    var userSelectedPlanWithPayment = db.UserSelectedPlan.FirstOrDefault(userPlan => userPlan.RegId == regId && userPlan.ServicePaymentId != null);
                    if (userSelectedPlanWithPayment != null)
                    {
                        userServicePaymentId = userSelectedPlanWithPayment.ServicePaymentId ?? 0;
                        isPlansPaid = db.ServicePayment.Any(payment => payment.ID == userServicePaymentId && payment.IsConfirmed == true);
                    }

                    List<ActivationModules> _activationModules = db.ActivationModules.Where(module => module.IsActive == true).ToList();
                    List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.ToList();
                    List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.ToList();

                    EsimDetail = db.ESimDetails.FirstOrDefault(details => details.RegID == regId && details.IsValid == true);
                    AbsherDetail = db.AbsherDetails.FirstOrDefault(details => details.RegID == regId && details.ExpiryTime >= DateTime.Now && details.IsValid);
                    if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
                    else { isfulfilledForSim = true; }
                    if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
                    else { isfulfilledForAbsher = true; }

                    foreach (var _activationModule in _activationModules)
                    {
                        LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
                        _modules.Code = _activationModule.Code;
                        _modules.Name = _activationModule.Name;
                        _modules.ID = _activationModule.ID;
                        _modules.ProcessName = _activationModule.ProcessName;
                        _modules.IsFulfilled = false;

                        foreach (var _processFulfuilments in processFulfuilments)
                        {
                            bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID);
                            if (IfRequiredFulfuilment)
                            {
                                LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
                                _fulfuilments.Id = _processFulfuilments.ID;
                                _fulfuilments.Key = _processFulfuilments.Key;
                                _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID).IsMandotry;

                                if (IncludeCustomerData)
                                {
                                    IsFulfilledAndData isFulfilledAndData = new IsFulfilledAndData();
                                    data _Data = new data();
                                    switch (_fulfuilments.Id)
                                    {
                                        case (int)eFulfilment.Sim:
                                            _Data.IsESimSelected = EsimDetail.IsESIM ?? false;
                                            _Data.IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForSim, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.Payment:
                                            _Data.TotalCost = ConfirmationResult.TotalAmountVatIncluded;
                                            _Data.CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO;
                                            _Data.CardExpiry = CreditCardInfo.ExpiryDate ?? "";
                                            _Data.IsPaid = isPlansPaid;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isPlansPaid, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.Absher:
                                            _Data.Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token;
                                            _Data.ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "";
                                            _Data.IsValid = isValidToken;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForAbsher, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.ActivationDelivery:
                                        case (int)eFulfilment.SIMDelivery:
                                            if (_fulfuilments.Mandatory) mandatoryCounter = +1;

                                            if (DeliveryOperation == (int)DataContract.Activations.eDelivery.SIMDelivered) _modules.IsFulfilled = true;
                                            else _modules.IsFulfilled = false;
                                            _fulfuilments.Data = new data
                                            {
                                                Operation = DeliveryOperation
                                            };
                                            _fulfuilments.ModuleState = (int)eModuleState.Disabled;
                                            break;
                                    }
                                }
                                else
                                {
                                    _fulfuilments.Data = new data();

                                    switch (_fulfuilments.Id)
                                    {
                                        case (int)eFulfilment.Sim:
                                            _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForSim, _fulfuilments.ModuleState);
                                            break;
                                        case (int)eFulfilment.Payment:
                                            _fulfuilments.ModuleState = UpdateModuleState(isPlansPaid, _fulfuilments.ModuleState);
                                            break;
                                        case (int)eFulfilment.Absher:
                                            _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForAbsher, _fulfuilments.ModuleState);
                                            break;

                                        case (int)eFulfilment.ActivationDelivery:
                                        case (int)eFulfilment.SIMDelivery:
                                            _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                            break;
                                    }

                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +3;
                                        isfulfilledForSim = _modules.IsFulfilled;
                                        isPlansPaid = _modules.IsFulfilled;
                                        isfulfilledForAbsher = _modules.IsFulfilled;
                                    };
                                }
                                listOfFulfuilments.Add(_fulfuilments);
                            }
                        }

                        if (mandatoryCounter == 0) _modules.IsFulfilled = true;
                        _modules.Fulfilments = listOfFulfuilments;
                        listOfModules.Add(_modules);
                        if (listOfFulfuilments.Count != 0)
                        {
                            List<FulfillmentPreRequisites> PreRequisites = db.FulfillmentPreRequisites.Where(preRequisite => preRequisite.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();

                            if (PreRequisites != null || PreRequisites.Count != 0)
                            {
                                int PreRequisiteCounter = 0;
                                foreach (var _preRequisite in PreRequisites)
                                {
                                    var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
                                    var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
                                    if (preRequisites != null && Fulfillment != null)
                                    {
                                        if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId && PreRequisiteCounter == 0)
                                        {
                                            Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;
                                        }
                                        else
                                        {
                                            PreRequisiteCounter += 1;
                                            Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
                                        }
                                    }
                                }
                            }
                        }
                        listOfFulfuilments = new List<Fulfuilments>();
                        mandatoryCounter = 0;
                    }
                }
                modules.Modules = listOfModules;
                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return modules;
            }
            else
            {
                modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return modules;
            }
        }

        public bool FillHeaders(string ApiUrl, Method MethodVerb, out IRestResponse RestResponseAsJSON)
        {
            var client = new RestClient(ApiUrl);
            var request = new RestRequest(MethodVerb);

            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

            RestResponseAsJSON = client.Execute(request);

            return RestResponseAsJSON.IsSuccessful;
        }

        public void GetDelivaeryOperation(int regId, out int DeliveryOperation)
        {
            using (WSCEntities db = new WSCEntities())
            {
                bool IsTripEnded = false;
                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(deliveryRequest => deliveryRequest.RequestDateTime)
                    .FirstOrDefault(deliveryRequest => deliveryRequest.RegID == regId && (deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.WaitingToAssignToDelivery || deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.Confirmed) && !string.IsNullOrEmpty(deliveryRequest.CareemBookingID));

                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                        delivery = null;
                    if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                    {
                        try
                        {
                            IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
                            tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
                        }
                        catch (Exception ex)
                        {
                            delivery = null;
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                        }
                    }
                }
                Registration user = db.Registration.FirstOrDefault(reg => reg.ID == regId && reg.IsActive);
                bool IsAnyNumberChanged = user.Booked_Numbers.Where(bookedNo => bookedNo.RegId == user.ID).Any(bookedNo => bookedNo.BookingStatus == (int)eBookingStatus.NumberChanged);

                if (tripInfo != null && tripInfo.status != null)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.SIMDelivered;
                else if (tripInfo.status != null && (tripInfo.status.ToUpper() == "UPCOMING") && !IsAnyNumberChanged)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryRequested;
                else if (!IsTripEnded && delivery != null && !IsAnyNumberChanged)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryInProgress;
                else
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.NoDelivery;
            }
        }

        public void UpdateFulfuilmentDetails(bool mandatory, IsFulfilledAndData isFulfilledAndData, ref modules modules, ref Fulfuilments fulfuilments, ref int mandatoryCounter)
        {
            if (mandatory)
            {
                mandatoryCounter = +1;
                modules.IsFulfilled = isFulfilledAndData.IsFulfilled;
            }

            fulfuilments.IsFulfilled = isFulfilledAndData.IsFulfilled;
            fulfuilments.Data = isFulfilledAndData.Data;

            fulfuilments.ModuleState = UpdateModuleState(isFulfilledAndData.IsFulfilled, fulfuilments.ModuleState);
        }

        public int UpdateModuleState(bool isfulfilled, int _ModuleStates)
        {
            if (isfulfilled)
                _ModuleStates = (int)eModuleState.Completed;
            else
                _ModuleStates = (int)eModuleState.Enabled;

            return _ModuleStates;
        }


        public CreditCardInfo GetCreditCardInfo(int regId)
        {
            CreditCardInfo creditCardInfo = null;
            using (WSCEntities db = new WSCEntities())
            {
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                using (POPlanServices POPlanServices = new POPlanServices())
                {
                    var paymentgateway = new PaymentGateWayAPIs();
                    if (credit != null)
                    {
                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(credit.CreditID);
                        if (!string.IsNullOrWhiteSpace(creditCard.ExpiryDate))
                        {
                            DateTime ExpiryDate = DateTime.Parse(creditCard.ExpiryDate);
                            creditCardInfo = new CreditCardInfo()
                            {
                                ID = credit.CreditID,
                                ALIAS = creditCard.ALIAS,
                                HolderName = creditCard.HolderName,
                                ExpiryDate = ExpiryDate.ToWSCFormat(),// CreditCardExpiryFormat(ExpiryDate),
                                CARDNO = creditCard.CARDNO,
                                CardType = creditCard.CardType,
                                SupportRecurringPayment = POPlanServices.IsCardPriority(POPlanServices.GetProductCode(regId)) ? creditCard.CreditCardBlockedMethodID != 0 ? false : true : false,
                            };
                        }
                    }
                }
            }
            return creditCardInfo;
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

        public DataContract.Activations.booleanResult SendeSIMQR(string MSISDN)
        {
            Registration UserRegistration = new Registration();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            NotificationEngine notification = new NotificationEngine();
            List<LP.WSC.Core.Utilites.EventParam> parameterList = new List<LP.WSC.Core.Utilites.EventParam>();
            string _esimQR = string.Empty;
            DataContract.Activations.booleanResult Results = new DataContract.Activations.booleanResult();
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                try
                {
                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                    {
                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                        client.ClientCredentials.UserName.UserName = _activationUsername;
                        client.ClientCredentials.UserName.Password = _activationPassword;
                    }
                    _esimQR = client.GetSMDPByMSISDN(MSISDN);
                    WSCEntities db = new WSCEntities();
                    if (regId != 0) UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    parameterList = new List<LP.WSC.Core.Utilites.EventParam>();
                    parameterList.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "MSISDN", Value = MSISDN });
                    parameterList.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "EsimQR", Value = _esimQR });

                    notification.CallNotification("Activation/SendeSIMQR", UserRegistration.Email, new LP.WSC.Core.Utilites.PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Results;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "SendeSIMQR");
                }
            }
            return Results;
        }

        public DataContract.Activations.booleanResult SubmitSimRequest(string fullName, string email, string number, string address)
        {
            DataContract.Activations.booleanResult Results = new DataContract.Activations.booleanResult();
            Registration UserRegistration = new Registration();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId == 0)
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            NotificationEngine notification = new NotificationEngine();
            List<LP.WSC.Core.Utilites.EventParam> parameterList = new List<LP.WSC.Core.Utilites.EventParam>();

            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                try
                {


                    WSCEntities db = new WSCEntities();
                    if (regId != 0) UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    parameterList = new List<LP.WSC.Core.Utilites.EventParam>();
                    parameterList.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "CustomerName", Value = fullName });
                    parameterList.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "Email", Value = email });
                    parameterList.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "CustomerAddress", Value = address });
                    parameterList.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "ContactNumber", Value = number });

                    notification.CallNotification("Activation/SubmitSimRequest", email, new LP.WSC.Core.Utilites.PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Results;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "SubmitSimRequest");
                }
            }
            return Results;
        }

        public RequestActivation RequestActivation(string MSISDN)
        {

            ActivationService.SelfActivationProcess Process;
            RequestActivation requestActivation = new RequestActivation();
            string userIMSI;
            bool isESIM = false;
            ResultCode resultCode = new ResultCode();
            POPlanServices POPlanServices = new POPlanServices();
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string absherToken;
            using (WSCEntities db = new WSCEntities())
            {
                //Extra Call to get the Father Crm Account Id 
                Registration ParentCrmAccountId = db.Registration.FirstOrDefault(x => x.ID == RegId);

                Booked_Numbers UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && ((x.ReservationStatus == 3 && x.BookingStatus == 0) /*|| (x.ReservationStatus == 1)*/) && x.BookingExpiryDate >= DateTime.Now);
                if (UserCommitNumber != null)
                {
                    if (UserCommitNumber.RedemptionTime != null && UserCommitNumber.ActivationState != 3)
                    {
                        requestActivation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return requestActivation;
                    }
                    CustomerEligibililty customerEligibililtyDetails = ParentCrmAccountId.CustomerEligibililty;


                    //string absherToken = db.AbsherDetails.FirstOrDefault(x => x.RegID == RegId && x.ExpiryTime >= DateTime.Now && x.IsValid)?.Token ?? "";
                    var CheckIdentity = CheckUserIdentity(RegId);
                    if (/*absherToken != ""*/CheckIdentity.Response.IsSuccess == true && CheckIdentity.Response.Code == 8)
                    {
                        ESimDetails _eSimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == UserCommitNumber.RegId && x.IsValid == true && x.BookedNumberID == UserCommitNumber.ID);
                        if (_eSimDetails != null)
                        {
                            userIMSI = _eSimDetails.IMSI;
                            isESIM = _eSimDetails.IsESIM ?? false;


                            POPlanServices POPlanclient = new POPlanServices();

                            Core.ExternalProductAPIs.Product product = POPlanclient.GetProductById(Convert.ToInt32(UserCommitNumber.ProductCode));

                            string ProductCategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value;
                            string PAYID = "";
                            if (ProductCategory == "IoT") Process = ActivationService.SelfActivationProcess.IOT;
                            else Process = ActivationService.SelfActivationProcess.Family;
                            if (customerEligibililtyDetails != null && customerEligibililtyDetails.IsEligibile == true)
                            {
                                if (UserCommitNumber.ReservationStatus == (int)ReservationType.commit && UserCommitNumber.ServicePaymentId != null && UserCommitNumber.ServicePayment.IsServiceDelivered == true && UserCommitNumber.ServicePayment.IsConfirmed == true)
                                {
                                    if (UserCommitNumber.ServicePayment != null && (UserCommitNumber.ServicePayment.ServiceId== (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment|| UserCommitNumber.ServicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard))
                                    {
                                        int PaymentTransactionId = UserCommitNumber.ServicePayment.PaymentTransactionId ?? 0;
                                         PAYID = UserCommitNumber.ServicePayment.PAYID;
                                        var paymentgateway = new PaymentGateWayAPIs();
                                        var PaymentStatus = paymentgateway.CheckPaymentStatusV3(PaymentTransactionId);
                                        if (PaymentStatus.Status == 21)
                                        {
                                            bool isPlansPaid = false;
                                            UserCommitNumber.ServicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;

                                            UserCommitNumber.ReservationStatus = (int)ReservationType.cancel;
                                            UserCommitNumber.CancelReservationTime = DateTime.Now;

                                            //db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID).AsEnumerable());
                                            db.SaveChanges();
                                            requestActivation.Response = (new ValidationMsg())[ResponseCode.PaymentAuthorizedIsExpired].Result;
                                            return requestActivation;
                                        }
                                    }
                                    UserCommitNumber.ActivationState = 1;
                                    db.SaveChanges();
                                    absherToken = CheckIdentity.AbsherToken;
                                    Task.Run(() => ActivationServiceClient(ParentCrmAccountId, UserCommitNumber, customerEligibililtyDetails, Process, absherToken, CheckIdentity.transactionId, isESIM, userIMSI, RegId, PAYID));


                                    if (UserCommitNumber.IsMNP)
                                    {
                                        UserCommitNumber.MNPStatusID = (int)MNPStatus.Pending;
                                        UserCommitNumber.ActivationState = 1;
                                    }
                                    db.SaveChanges();

                                    requestActivation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return requestActivation;


                                }
                                else
                                {
                                    requestActivation.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                                    return requestActivation;

                                }
                            }
                            else
                            {
                                requestActivation.Response = (new ValidationMsg())[ResponseCode.ValidateMSISDNFirst].Result;
                                return requestActivation;
                            }


                        }
                        else
                        {
                            requestActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                            return requestActivation;
                        }
                    }
                    else
                    {
                        requestActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        requestActivation.Response = CheckIdentity.Response;
                        return requestActivation;
                    }
                }
                else
                {
                    requestActivation.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
                    return requestActivation;
                }

            }




        }


        public void ActivationServiceClient(Registration ParentCrmAccountId, Booked_Numbers UserCommitNumber, CustomerEligibililty oCustomerEligibililty, ActivationService.SelfActivationProcess Process, string absherToken, string absherTransactionID, bool isESIM, string userIMSI, int regId,string PAYID)
        {
            string NewAbsherToken = null;
            bool IsAbsher = false;
            if (!string.IsNullOrEmpty(absherTransactionID))
            {
                NewAbsherToken = absherToken;
                absherToken = null;
                IsAbsher = true;
            }
            RequestActivation requestActivation = new RequestActivation();
            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
            {
                if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                {
                    string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                    string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                    client.ClientCredentials.UserName.UserName = _activationUsername;
                    client.ClientCredentials.UserName.Password = _activationPassword;
                }

                ActivationService.EngineLanguage language;
                string lang = HttpClientContext.Get("Lang").ToLower();
                if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                else language = ActivationService.EngineLanguage.Local;
                if (postpaidproducts.Contains(UserCommitNumber.ProductCode) &&( UserCommitNumber.ProductCode == "10" || UserCommitNumber.ProductCode == "11"))
                {
                    ratePlan = "postpaid";
                }
                else
                {
                    ratePlan = "prepaid";
                }
                var Results = client.ActivateByIAMToken(new ActivationService.ActivateByIAMTokenRequest
                {
                    Email = UserCommitNumber.Email,
                    ParentCRMAccountId = ParentCrmAccountId.AccountNumber,
                    MSISDN = UserCommitNumber.BookedNumber,
                    IDNumber = oCustomerEligibililty.IDNumber,
                    IDTypeCode = oCustomerEligibililty.IDType,
                    CountryCode = oCustomerEligibililty.NationalityID,
                    CityID = Convert.ToInt32(oCustomerEligibililty.CityID),
                    Process = Process,
                    IAMToken = absherToken,
                    IsESIMActivation = isESIM,
                    Brand = ActivationService.BrandsEnum.Virgin,
                    Address = string.Empty,
                    RatePlan = ratePlan,
                    IsDefaultSubscription = true,
                    Language = language,
                    KitID = userIMSI ?? null,
                    AbsherToken = NewAbsherToken,
                    MNPPortIn = UserCommitNumber.IsMNP ? new ActivationService.MNPPortIn
                    {
                        ContactNumber = UserCommitNumber.MNPContactNumber,
                        MSISDN = UserCommitNumber.BookedNumber,
                        OperatorID = UserCommitNumber.OperatorId ?? 0,
                        IsPortIn = true
                    } : new ActivationService.MNPPortIn()
                });
                LP.WSC.Core.Logs.Logs.Information("RequestActivationv2", "RatePlan=" + ratePlan + "" + "Email=" + UserCommitNumber.Email, null);
                using (WSCEntities db = new WSCEntities())
                {
                    if (Results.IsSuccess == true)
                    {
                        if (IsAbsher)
                        {
                            AbsherProxy.UpdateMobileNumberForAbsherAsync(UserCommitNumber.BookedNumber, absherTransactionID);
                        }
                        var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => /*x.RegId == regId&&*/ x.BookedNumber == UserCommitNumber.BookedNumber && ((x.ReservationStatus == 3) || (x.ReservationStatus == 1)) && x.BookingExpiryDate >= DateTime.Now);
                        if (BookedNumber != null)
                        {
                            BookedNumber.RetryActivationCount = (BookedNumber.RetryActivationCount == null ? 0 : (BookedNumber.RetryActivationCount + 1));
                            if (!BookedNumber.IsMNP)
                                BookedNumber.ActivationState = 2;
                            //else
                            //{
                            //    BookedNumber.ActivationState = 1;
                            //    BookedNumber.MNPStatusID = (int)MNPStatus.Pending;
                            //}
                            var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
                            if (absherToken != null)
                            {
                                db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.Token == absherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                            }
                            else if (IsAbsher)
                            {
                                db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.AbsherToken == NewAbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                            }
                            db.SaveChanges();

                            #region Capturepayment
                            //if (!string.IsNullOrEmpty(PAYID))
                            //{
                            //    PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
                            //    UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                            //    UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                            //    UpdateAuthorizeRequest.AuthID = PAYID;
                            //    UpdateAuthorizeRequest.Subscribername = null;
                            //    UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                            //    UpdateAuthorizeRequest.Channel = null;
                            //    UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString() + "_" + BookedNumber.BookedNumber + "_Charge";
                            //    UpdateAuthorizeRequest.Ownertelno = null;
                            //    UpdateAuthorizeRequest.Ownertown = null;
                            //    UpdateAuthorizeRequest.Device = null;
                            //    UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            //    UpdateAuthorizeRequest.IsSuccess = true;


                            //    UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                            //    var AuthPayment = db.ServicePayment.FirstOrDefault(x => x.PAYID == PAYID && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard));
                            //    if (UpdateAuthorizeResponse.response.IsSuccess)
                            //    {
                            //        var strData = JsonConvert.DeserializeObject<dynamic>(UpdateAuthorizeResponse.response.SuccessMessage);
                            //        var servicePayment = new ServicePayment
                            //        {
                            //            PaymentTransactionId = strData.PaymentTransactionsId,
                            //            ServiceId = (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment,
                            //            MSISDN = AuthPayment.MSISDN,
                            //            CreationDate = DateTime.Now,
                            //            RegId = regId,
                            //            PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                            //            Amount = AuthPayment.Amount,
                            //            PAYID = PAYID,
                            //            OrderID = strData.OrderId,
                            //            IsConfirmed = true,
                            //            IsServiceDelivered = true,
                            //            PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed,
                            //        };
                            //        db.ServicePayment.Add(servicePayment);
                            //        db.SaveChanges();
                            //        //service payment
                            //    }
                            //    else
                            //    {
                            //        var PaymentStatus = paymentgateway.CheckPaymentStatusV3((int)AuthPayment.PaymentTransactionId);
                            //        var strData = JsonConvert.DeserializeObject<dynamic>(UpdateAuthorizeResponse.response.ErrorMessage);
                            //        var servicePayment = new ServicePayment
                            //        {
                            //            PaymentTransactionId = strData.PaymentTransactionsId,
                            //            ServiceId = (int)LP.WSC.Core.Utilites.Services.CaptureForFamilyPayment,
                            //            MSISDN = AuthPayment.MSISDN,
                            //            CreationDate = DateTime.Now,
                            //            RegId = regId,
                            //            PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                            //            Amount = AuthPayment.Amount,
                            //            PAYID = PAYID,
                            //            OrderID = strData.OrderId,
                            //            PaymentStatus = PaymentStatus.Status
                            //        };
                            //        db.ServicePayment.Add(servicePayment);
                            //        db.SaveChanges();
                            //        //add new table to retry capture
                            //    }
                            //}
                            #endregion
                        }

                    }
                    else
                    {

                        var BookedNumber = db.Booked_Numbers.FirstOrDefault(x =>/* x.RegId == regId &&*/x.BookedNumber == UserCommitNumber.BookedNumber && ((x.ReservationStatus == 3) || (x.ReservationStatus == 1)) && x.BookingExpiryDate >= DateTime.Now);
                        if (BookedNumber != null)
                        {
                            BookedNumber.RetryActivationCount = (BookedNumber.RetryActivationCount == null ? 0 : (BookedNumber.RetryActivationCount + 1));
                            BookedNumber.ActivationState = 3;
                            var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
                            if (absherToken != null)
                            {
                                db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.Token == absherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                            }
                            else if (IsAbsher)
                            {
                                db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.AbsherToken == NewAbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                            }
                            db.SaveChanges();
                            requestActivation.Response = ActivationMapedResponseError(Convert.ToInt16(Results.ResponseCode));
                            LP.WSC.Core.Logs.Logs.IntegrationError("RequestActivationV2", "ErrorMessage=" + requestActivation.Response.ErrorMessage + "" + "ResponseCode=" + requestActivation.Response.Code, null);

                        }




                    }
                }
            }


        }




        public DataContract.Activations.UserIdentity CheckUserIdentity(int RegId)
        {
            DataContract.Activations.UserIdentity _userIdentity = new DataContract.Activations.UserIdentity();
            using (WSCEntities db = new WSCEntities())
            {
                var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
               
                AbsherDetails AbsherToken = db.AbsherDetails.FirstOrDefault(x => x.RegID == RegId && x.IsValid == true && x.ExpiryTime >= DateTime.Now && (x.Category == AbsherCategory.ID || x.Category == null));
                if (AbsherToken != null)
                {
                    _userIdentity.AbsherToken = AbsherToken.Token;
                    _userIdentity.IsValid = true;
                    if (!string.IsNullOrEmpty(AbsherToken.transactionId))
                    {
                        _userIdentity.transactionId = AbsherToken.transactionId;
                        _userIdentity.AbsherToken = AbsherToken.AbsherToken;
                    }
                    //_userIdentity.AbsherToken = null;
                    _userIdentity.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }
                else if (db.UserIdentity.Any(x => x.RegId == RegId))
                {
                    DataAccess.UserIdentity _userIdentityDetails = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);
                    IdentityImages image = _userIdentityDetails.IdentityImages.FirstOrDefault(x => x.UserIdentityID == _userIdentityDetails.ID && x.Type == (int)IdentityImageType.UserSignature);
                    if (image != null)
                    {
                        _userIdentity.IsValid = true;
                        _userIdentity.AbsherToken = null;
                        _userIdentity.Response = (new ValidationMsg())[ResponseCode.Success].Result;



                    }
                    else
                    {
                        _userIdentity.IsValid = false;
                        _userIdentity.AbsherToken = null;
                        _userIdentity.Response = (new ValidationMsg())[ResponseCode.NoUserSignatureData].Result;
                    }



                }
                else
                {
                    _userIdentity.IsValid = false;
                    _userIdentity.AbsherToken = null;
                    _userIdentity.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                }



            }



            return _userIdentity;
        }


    }


}
