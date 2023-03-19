using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;
using LP.WSC.Core.Integration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.Micro.Promotion.API.v2
{
    public class Promotion
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int LimitPromoCodeToEID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("LimitPromoCodeToEID"));
        private bool ValidatePromoWithDevicesIdFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithDevicesIdFlag"));
        private bool ValidatePromoWithIdNumberFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithIdNumberFlag"));
        private int UnderAge = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UnderAge"));
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
        private string MGMUnit = System.Configuration.ConfigurationManager.AppSettings["MGMUnit"];
        private string Validity = ConfigurationManager.AppSettings.Get("Validity") ?? "30";
        private int MGMExpiryPeriodInMin = Convert.ToInt32(ConfigurationManager.AppSettings.Get("MGMExpiryPeriodInMin"));
        private bool IsITGMAConnection = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsITGMAConnection") ?? "false");
        /// <summary>
        /// Validate And Reserve Promo Code
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="idNumber"></param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>

        /// <summary>
        /// Get Promotion Equation(PromotionType)
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>



        /// <summary>
        /// RedeemPromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public booleanResult RedeemPromoCode(string promoCode, int regId, string MSISDN)
        {
            double orignalSize = 0;
            string orignalUnit = string.Empty;
            List<int> ServiceId = null;
            PromotionBenefit AddPromoresult = new PromotionBenefit();
            PromoCode promocode = null;
            Booked_Numbers bookednumber = null;
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            booleanResult Results = new booleanResult();
            PromotionV5 promotion = new PromotionV5();

            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                }
                else
                {
                    bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) && x.IsPrimary == true);
                }

                if (bookednumber != null)
                {
                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    if (promocode != null && promocode.PluginCode != null)
                    {
                        bool isMGM = promocode.IsMGM ?? false;

                        if (isMGM)
                        {
                            DateTime UserActivationDateTime = DateTime.MinValue;
                            SubscribtionData subscribtionDetails = null;
                            int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                            if (NobillResult == 0)
                            {
                                string accountNumber = subscribtionDetails.account_number;
                                if (IsITGMAConnection)
                                {
                                    using (ITGMAActivationService.ActivationServiceClient Client = new ITGMAActivationService.ActivationServiceClient())
                                    {

                                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                        {
                                            string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                            string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                            Client.ClientCredentials.UserName.UserName = _activationUsername;
                                            Client.ClientCredentials.UserName.Password = _activationPassword;
                                        }

                                        try
                                        {
                                            UserActivationDateTime = Convert.ToDateTime(Client.GetActivationDateByAccountNo(accountNumber));
                                        }
                                        catch (Exception ex)
                                        {
                                            LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                            Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                            return Results;
                                        }
                                    }
                                }
                                else
                                {

                                    ActivationService.GetClient Client = new ActivationService.GetClient();
                                    try
                                    {
                                        var ActivationDetails = Client.ActivationDetailsByNobillAccountNo(Convert.ToInt32(accountNumber));
                                        UserActivationDateTime = ActivationDetails.ActivationDate;
                                    }
                                    catch
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                        Results.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                                        return Results;
                                    }
                                }
                            }
                            else
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + bookednumber.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                                Results.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                                return Results;
                            }

                            int NoOfActiveDays = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays"));
                            if ((DateTime.Now.AddDays(-NoOfActiveDays)) > UserActivationDateTime)
                            {
                                Results.Response = (new ValidationMsg())[ResponseCode.MustBeActiveFromMonthAgo].Result;
                                return Results;
                            }



                            PromoForLater IfHadpromo = db.PromoForLater.FirstOrDefault(x => x.RegID == regId && x.PromoCodeID == promocode.ID);
                            foreach (var code in db.PromoForLater.Where(x => x.RegID == regId && x.PromoCodeID != promocode.ID).ToList())
                            {
                                code.IsReserved = false;
                            }
                            if (IfHadpromo == null)
                            {
                                PromoForLater UserPromoDetails = new PromoForLater()
                                {
                                    BookedNumberID = bookednumber?.ID ?? 0,
                                    PromoCodeID = promocode.ID,
                                    IsReserved = true,
                                    RegID = regId,
                                    ReservationTime = DateTime.Now,
                                    ExpiryTime = DateTime.Now.AddMinutes(MGMExpiryPeriodInMin)
                                };
                                db.PromoForLater.Add(UserPromoDetails);
                                db.SaveChanges();
                                try
                                {
                                    NotificationEngine notification = new NotificationEngine();
                                    List<EventParam> parameterList = new List<EventParam>();
                                    parameterList = new List<EventParam>();
                                    parameterList.Add(new EventParam() { Name = "MGMCode", Value = promocode.Code });
                                    notification.CallNotification("MGM/ReservePromoForLater", MSISDN, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                }

                                catch (Exception e)
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MGM", "MSISDN=" + MSISDN + ",Message=" + e);

                                }
                            }
                            else if (promocode.IsMGM == true && (IfHadpromo.ExpiryTime <= DateTime.Now || IfHadpromo.ExpiryTime == null))
                            {
                                IfHadpromo.ReservationTime = DateTime.Now;
                                IfHadpromo.ExpiryTime = DateTime.Now.AddMinutes(MGMExpiryPeriodInMin);
                                db.SaveChanges();

                                try
                                {
                                    NotificationEngine notification = new NotificationEngine();
                                    List<EventParam> parameterList = new List<EventParam>();
                                    parameterList = new List<EventParam>();
                                    parameterList.Add(new EventParam() { Name = "MGMCode", Value = promocode.Code });
                                    notification.CallNotification("MGM/ReservePromoForLater", MSISDN, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                }

                                catch (Exception e)
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MGM", "MSISDN=" + MSISDN + ",Message=" + e);

                                }
                            }

                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Results;
                        }

                        if ((promocode.MaxNumberOfUses != 0 && promocode.MaxNumberOfUses != -1) && db.RedeemedPromotion.Count(x => x.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                            return Results;
                        }
                        bool UserHadPromo = db.RedeemedPromotion.Any(x => x.RegID == bookednumber.RegId && x.BookedNumberID == bookednumber.ID && x.PromoCodeID == promocode.ID);
                        if (!UserHadPromo)
                        {
                            using (POPlanServices client = new POPlanServices())
                            {
                                AddPromoresult = client.RedeemPromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, bookednumber.BookedNumber, ServiceId, out resultCode);
                                //-------------------------------------------Promo Details---------------------------------------------------
                                PromotionDetails PromoDetails = client.GetPromotionDetails(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, out resultCode);
                                string PromoID = PromoDetails.PromotionBenefit.PromotionDTO.Value;
                                string PromoSize = PromoID.Split(':')[4].Split(',')[0];
                                PromoSize = PromoSize.Replace("}", "");
                                string INTPromoSize = PromoSize;
                                string PromoType = PromoID.Split(':')[2].Split(',')[0];
                                PromoType = PromoType.Replace("\"", "");
                                //------------------------geting the Expiry Data for the Promo Code ---------------------------------
                                int PromoCurrentId = PromoDetails.PromotionBenefit.FreeServiceId;
                                CustomerSubscriptionInfo CustomerSubscriptionDetails = client.GetCustomerSubscriptionInfo(bookednumber.BookedNumber, out resultCode);
                                var promoSubscribtionDetails = CustomerSubscriptionDetails.CustomerServices.FirstOrDefault(x => x.CurrentServiceID == PromoCurrentId);

                                //-----------------------------------------------------------------------------------------------------------
                                if (resultCode.ErrorCode == "000")
                                {

                                    RedeemedPromotion UserPromoData = new RedeemedPromotion()
                                    {
                                        BookedNumberID = bookednumber.ID,
                                        RedumptionTime = DateTime.Now,
                                        RegID = bookednumber?.RegId ?? 0,
                                        PromoCodeID = promocode.ID
                                    };
                                    db.RedeemedPromotion.Add(UserPromoData);
                                    db.SaveChanges();

                                    //send A notification on case of succses 

                                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promoCode });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails?.ExpiresOn.ToString() ?? null });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                    HttpClientContext.Add("PromoRedeem", param);
                                    HttpClientContext.Add("ResponseCode", "Success");

                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                }
                                else
                                {
                                    Results.Response.ErrorMessage = resultCode.Message;
                                    Results.Response.IsSuccess = false;
                                    Results.Response.SuccessMessage = "";
                                    Results.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Activation", "ErrorMessage=" + resultCode.Message + "ResponseCode=" + Convert.ToInt16(resultCode.ErrorCode), null);

                                    if (promoSubscribtionDetails != null)
                                    {
                                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promoCode });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails.ExpiresOn.ToString() ?? null });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                        HttpClientContext.Add("PromoRedeem", param);
                                        HttpClientContext.Add("ResponseCode", "Failed");
                                    }
                                    return Results;
                                }
                            }
                        }
                        else
                        {

                            Results.Response = (new ValidationMsg())[ResponseCode.PromoUsed].Result;
                            return Results;
                        }

                    }
                    else
                    {

                        Results.Response = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                        return Results;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }
            }
        }


        /// <summary>
        /// ValidatePromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public ValidatePromoCodeV5 ValidatePromoCode(string MSISDN, string promoCode, int regId, out ResponseCode responseCode)
        {
            LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit promotionBenefit = new LP.WSC.Micro.Promotion.API.v2.PromotionService.svc.PromotionBenefit();
            PromoCode promocode = null;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers bookednumber = null;
            ValidatePromoCodeV5 promotion = new ValidatePromoCodeV5();
            string devicesId = (string)HttpClientContext.Get("Virgin-Device-Id");
            ReadCustomerResponse readCustomer = null;
            int result = 0;
            bool ShowNationalID = false; ;
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrWhiteSpace(promoCode))
                {

                    var UserPromoDetails = db.PromoForLater.FirstOrDefault(z => z.RegID == regId);
                    if (UserPromoDetails != null)
                    {
                        promocode = db.PromoCode.FirstOrDefault(x => x.ID == UserPromoDetails.PromoCodeID && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    }
                    else
                    {
                        responseCode = ResponseCode.NoPromoCode;
                        return promotion;
                    }
                }
                else
                {
                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                }

                if (promocode == null)
                {
                    responseCode = ResponseCode.PromoNotValidAnyMore;
                    return promotion;
                }

                if ((promocode.MaxNumberOfUses != 0 && promocode.MaxNumberOfUses != -1) && db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                {
                    responseCode = ResponseCode.PromoNotValidAnyMore;

                    return promotion;
                }
                if (db.RedeemedPromotion.Count(x => x.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses)
                {
                    if (promocode.MaxNumberOfUses != 0 && promocode.MaxNumberOfUses != -1)
                    {

                        responseCode = ResponseCode.PromoNotValidAnyMore;

                        return promotion;
                    }
                }


                if (promocode != null && promocode.PluginCode != null)
                {
                    if (MSISDN != null)
                    {
                        if (promocode.IsMGM != true)
                            bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                        else
                        {

                            var promoforlater = db.PromoForLater.FirstOrDefault(e => e.RegID == regId && e.PromoCodeID == promocode.ID);
                            if (promoforlater != null)
                            {
                                if (db.PromoCode.Any(x => x.ID == promoforlater.PromoCodeID && x.IsMGM == true))
                                {
                                    if (promoforlater.ExpiryTime != null && promoforlater.ExpiryTime <= DateTime.Now)
                                    {
                                        if (db.RedeemedPromotion.Any(x => x.PromoCodeID == promoforlater.PromoCodeID && x.RegID == regId))
                                        {
                                            responseCode = ResponseCode.ThisCustomerAlreadyRedeemedMGMCode;
                                            return promotion;
                                        }
                                    }
                                    else
                                    {
                                        if (db.RedeemedPromotion.Any(x => x.PromoCodeID == promoforlater.PromoCodeID && x.RegID == regId))
                                        {
                                            responseCode = ResponseCode.ThisCustomerAlreadyRedeemedMGMCode;
                                            return promotion;
                                        }

                                    }

                                }
                            }
                            bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                            if (bookednumber != null && bookednumber.ID == promocode.BookedNumberId)
                            {
                                responseCode = ResponseCode.YouAlreadyGeneratedTheCode;
                                return promotion;
                            }
                        }
                        if (bookednumber == null)
                        {
                            responseCode = ResponseCode.PhoneNumberNotFound;
                            return promotion;
                        }
                    }
                    using (PromotionService.svc.PromotionServiceClient client = new PromotionService.svc.PromotionServiceClient())
                    {
                        POPlanServices POclient = new POPlanServices();
                        if (MSISDN != null && !string.IsNullOrEmpty(MSISDN) && bookednumber.BookingStatus == 1 && promocode.IsMGM != true)
                        {
                            promotionBenefit = client.EvaluatePromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, null, null);
                            var CustomerSubscripthioninfo = POclient.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                            if (resultCode.ErrorCode == "000" && CustomerSubscripthioninfo != null)
                            {
                                List<CustomerService> promos = CustomerSubscripthioninfo.CustomerServices.Where(x => x.ServiceChargingType == eServiceChargingType.Promotion).ToList();

                                foreach (var promo in promos)
                                {
                                    if (promo.FreePlanSubscription != null && promo.FreePlanSubscription.PromotionId == promocode.PromoID)
                                    {
                                        responseCode = ResponseCode.YouAluradyhavethispromo;
                                        return promotion;
                                    }
                                }
                            }
                        }
                        else
                        {
                            bool IsMGM = promocode.IsMGM ?? false;
                            if (IsMGM)
                            {
                                DateTime UserActivationDateTime = DateTime.MinValue;
                                SubscribtionData subscribtionDetails = null;
                                int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                                if (NobillResult == 0)
                                {
                                    string accountNumber = subscribtionDetails.account_number;
                                    if (IsITGMAConnection)
                                    {
                                        using (ITGMAActivationService.ActivationServiceClient Client = new ITGMAActivationService.ActivationServiceClient())
                                        {

                                            if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                            {
                                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                                Client.ClientCredentials.UserName.UserName = _activationUsername;
                                                Client.ClientCredentials.UserName.Password = _activationPassword;
                                            }

                                            try
                                            {
                                                UserActivationDateTime = Convert.ToDateTime(Client.GetActivationDateByAccountNo(accountNumber));
                                            }
                                            catch (Exception ex)
                                            {
                                                LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                                responseCode = ResponseCode.LpGeneralerror;
                                                return promotion;
                                            }
                                        }
                                    }
                                    else
                                    {


                                        ActivationService.GetClient Client = new ActivationService.GetClient();
                                        try
                                        {
                                            var ActivationDetails = Client.ActivationDetailsByNobillAccountNo(Convert.ToInt32(accountNumber));
                                            UserActivationDateTime = ActivationDetails.ActivationDate;
                                        }
                                        catch
                                        {
                                            LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + bookednumber.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + bookednumber.BookedNumber);
                                            responseCode = ResponseCode.UnknownErrorFromNobil;
                                            return promotion;
                                        }
                                    }
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + bookednumber.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                                    responseCode = ResponseCode.UnknownErrorFromNobil;
                                    return promotion;
                                }
                                //int NoOfActiveDays = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays"));
                                //if (!((DateTime.Now.AddDays(-NoOfActiveDays)) > UserActivationDateTime))
                                //{
                                    if (UserActivationDateTime > DateTime.ParseExact(ConfigurationManager.AppSettings.Get("MGMDateOfUserActivation"), "yyyy-MM-dd HH:mm:ss,fff", System.Globalization.CultureInfo.InvariantCulture))
                                    {
                                        if (promocode.ExpiryDate > DateTime.Now)
                                        {
                                            try
                                            {
                                                promotion.Type = ConfigurationManager.AppSettings.Get("MGMPromoType");
                                                promotion.Value = "";
                                                promotion.PromotionCategory = "MGM";
                                                using (new OperationContextScope(client.InnerChannel))
                                                {
                                                    Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
                                                    var generatorCustomer = db.Booked_Numbers.FirstOrDefault(x => x.ID == promocode.BookedNumberId);
                                                    promotionDetails.Add("ReferrerMSISDN", generatorCustomer.BookedNumber);
                                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                                    promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, null, promotionDetails);
                                                }
                                            }
                                            catch (FaultException<PromotionService.svc.ResultCode> ex)
                                            {

                                                switch (ex.Detail.ErrorCode)
                                                {
                                                    case "150":
                                                        {
                                                            responseCode = ResponseCode.TheMGMPromoReachedTheMax;
                                                            return promotion;
                                                        }
                                                    case "152":
                                                        {
                                                            responseCode = ResponseCode.RefereeOlderThanReferrer;
                                                            return promotion;
                                                        }
                                                    case "153":
                                                        {
                                                            responseCode = ResponseCode.MustBeActiveLessThanMonthAgo;
                                                            return promotion;
                                                        }
                                                    case "154":
                                                        {
                                                            responseCode = ResponseCode.MustBeActiveFromMonthAgo;
                                                            return promotion;
                                                        }
                                                    case "171":

                                                        {
                                                            responseCode = ResponseCode.Noteligibleredemptionforthisduration;
                                                            return promotion;
                                                        }
                                                }
                                            }
                                            if (!promotionBenefit.IsApplicable)
                                            {
                                                responseCode = ResponseCode.TheMGMPromoReachedTheMax;
                                                return promotion;
                                            }
                                            else
                                            {
                                                promotion.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                responseCode = ResponseCode.Success;
                                                return promotion;
                                            }


                                        }
                                        else
                                        {
                                            responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                                            return promotion;
                                        }
                                    }
                                    else
                                    {
                                        responseCode = ResponseCode.TheUserActivationDateBeforeTheAllowedPeriod;
                                        return promotion;
                                    }
                                //}
                                //else
                                //{

                                //    responseCode = ResponseCode.MustBeActiveLessThanMonthAgo;
                                //    return promotion;
                                //}
                            }
                            if (string.IsNullOrWhiteSpace(MSISDN))
                            {
                                bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                if (bookednumber != null)
                                    MSISDN = bookednumber.BookedNumber;
                            }
                            UserSelectedPlan planDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                            if (planDetails != null)
                            {
                                List<int> servicesList = planDetails.SubscriptionTypeIDs.ToIntegerList();
                                int[] ArServicesList = servicesList.ToArray();
                                promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, ArServicesList, null);
                            }
                            else
                            {
                                promotionBenefit = client.EvaluatePromotion(POclient.GetProductCode(regId), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, null, null);
                            }

                        }


                        if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                        {
                            bool _IsPromotion = true;
                            OffersDetail Offers = db.OffersDetail.FirstOrDefault(x => x.PromotionId == promotionBenefit.PromotionId);
                            if (Offers != null)
                            {
                                _IsPromotion = false;
                            }
                            if (bookednumber != null && bookednumber.BookingStatus == 1)
                            {
                                promotion.Type = "PromoPlanId"/*promotionBenefit.PromotionDTO.Type*/;
                                string PromoID = promotionBenefit.PromotionDTO.Value;
                                string Promo = PromoID.Split(':')[1].Split(',')[0];
                                int IntPromo = Convert.ToInt16(Promo);
                                promotion.Value = IntPromo;
                            }
                            else
                            {
                                if (promotionBenefit.PromotionDTO != null)
                                {
                                    promotion.Type = promotionBenefit?.PromotionDTO.Type;
                                    promotion.Value = promotionBenefit.PromotionDTO.Value.Replace("_", "-");
                                }
                                else
                                {
                                    promotion.Type = "FreePlan";
                                    promotion.Value = null;
                                }

                            }

                            //CustomersOffers offer = new CustomersOffers
                            //{
                            //    BookedNumberId = bookednumber?.ID,
                            //    RegId = regId,
                            //    GroupName = null,
                            //    PromotionId = promocode.PromoID
                            //};
                            //db.CustomersOffers.Add(offer);
                            //db.SaveChanges();

                            responseCode = ResponseCode.Success;

                            return promotion;
                        }
                        else
                        {
                            responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                            return promotion;
                        }
                    }



                }
                else
                {
                    responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                    return promotion;
                }

            }

        }


        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }

        public int GetProductCodeByRegid(int regId)
        {
            int DefaultProduct = 1;
            using (WSCEntities db = new WSCEntities())
            {
                Registration rege = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (rege != null && rege.ProductCode != null)
                    return Convert.ToInt32(rege.ProductCode);
                else
                    return DefaultProduct;
            }

        }


        public int GetProductCodeByMSISDN(int regId, string MSISDN)
        {
            int DefaultProduct = 1;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (BookedNumberDetails != null && BookedNumberDetails.ProductCode != null)
                    return Convert.ToInt32(BookedNumberDetails.ProductCode);
                else
                    return DefaultProduct;
            }

        }

        public booleanResult RedeemAdsPromoCode(string AdsId, int regId, string MSISDN)
        {
            int nAdsId = Convert.ToInt32(AdsId);
            double orignalSize = 0;
            string orignalUnit = string.Empty;
            List<int> ServiceId = null;
            PromotionBenefit AddPromoresult = new PromotionBenefit();
            PromotionalAds promocode = null;
            Booked_Numbers bookednumber = null;
            Core.POPlanServices.ResultCode RedemResultCode = new Core.POPlanServices.ResultCode();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            booleanResult Results = new booleanResult();
            PromotionV5 promotion = new PromotionV5();

            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                }
                else
                {
                    bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1) && x.IsPrimary == true);
                }

                if (bookednumber != null)
                {
                    promocode = db.PromotionalAds.FirstOrDefault(x => x.ID == (int)nAdsId && x.EndDate >= DateTime.Now);
                    if (promocode != null)
                    {
                        using (POPlanServices client = new POPlanServices())
                        {
                            AddPromoresult = client.RedeemPromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromotionId), promocode.PluginCode, bookednumber.BookedNumber, ServiceId, out RedemResultCode);
                            //-------------------------------------------Promo Details---------------------------------------------------
                            PromotionDetails PromoDetails = client.GetPromotionDetails(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromotionId), promocode.PluginCode, out resultCode);
                            string PromoID = PromoDetails.PromotionBenefit.PromotionDTO?.Value;
                            string INTPromoSize = "";
                            string PromoType = "";
                            if (!string.IsNullOrEmpty(PromoID))
                            {
                                string PromoSize = PromoID.Split(':')[4].Split(',')[0];
                                PromoSize = PromoSize.Replace("}", "");
                                INTPromoSize = PromoSize;
                                PromoType = PromoID.Split(':')[2].Split(',')[0];
                                PromoType = PromoType.Replace("\"", "");
                            }
                            //------------------------geting the Expiry Data for the Promo Code ---------------------------------
                            int PromoCurrentId = PromoDetails.PromotionBenefit.FreeServiceId;
                            CustomerSubscriptionInfo CustomerSubscriptionDetails = client.GetCustomerSubscriptionInfo(bookednumber.BookedNumber, out resultCode);
                            var promoSubscribtionDetails = CustomerSubscriptionDetails.CustomerServices.FirstOrDefault(x => x.CurrentServiceID == PromoCurrentId);

                            //-----------------------------------------------------------------------------------------------------------
                            if (RedemResultCode.ErrorCode == "000")
                            {
                                //send A notification on case of succses 
                                List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promocode.PluginCode ?? "" });
                                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails?.ExpiresOn.ToString() ?? null });
                                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                HttpClientContext.Add("PromoRedeem", param);
                                HttpClientContext.Add("ResponseCode", "Success");

                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Results;
                            }
                            else
                            {
                                Results.Response.ErrorMessage = RedemResultCode.Message;
                                Results.Response.IsSuccess = false;
                                Results.Response.SuccessMessage = "";
                                Results.Response.Code = Convert.ToInt16(RedemResultCode.ErrorCode);
                                LP.WSC.Core.Logs.Logs.IntegrationError("AdsPromoRedeem", "ErrorMessage=" + resultCode.Message + "ResponseCode=" + Convert.ToInt16(RedemResultCode.ErrorCode), null);

                                if (promoSubscribtionDetails != null)
                                {
                                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = promocode.PluginCode ?? "" });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails.ExpiresOn.ToString() ?? null });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                    HttpClientContext.Add("PromoRedeem", param);
                                    HttpClientContext.Add("ResponseCode", "Failed");
                                }
                                return Results;
                            }
                        }
                    }
                    else
                    {

                        Results.Response = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                        return Results;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }
            }
        }

    }
}