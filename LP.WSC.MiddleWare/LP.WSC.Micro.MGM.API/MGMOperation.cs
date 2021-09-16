using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.MGM;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;


namespace LP.WSC.Micro.MGM.API
{
    public class MGMOperation : OperationBase
    {
        private int DefaultProduct = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DefaultProduct") ?? "1");
        private int PromoID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PromoID"));

        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");

        public MGMCodeDetailsResponse CodeDetails(string MSISDN)
        {
            DateTime UserActivationDateTime = DateTime.MinValue;
            MGMCodeDetailsResponse Response = new MGMCodeDetailsResponse();
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (MSISDN != null)
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                        SubscribtionData subscribtionDetails = null;
                        int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NobillResult == 0)
                        {
                            string accountNumber = subscribtionDetails.account_number;
                            ActivationService.GetClient Client = new ActivationService.GetClient();
                            try
                            {
                               var ActivationDetails = Client.ActivationDetailsByNobillAccountNo(Convert.ToInt32(accountNumber));
                                UserActivationDateTime = ActivationDetails.ActivationDate;


                            }
                            catch
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + NumbersDetails.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + NumbersDetails.BookedNumber);
                                Response.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                                return Response;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + NumbersDetails.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                            Response.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Response;
                        }
                        int NoOfActiveDays = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays"));
                        if ((DateTime.Now.AddDays(-NoOfActiveDays)) > UserActivationDateTime)
                        {
                            PromoCode oPromoCode = db.PromoCode.FirstOrDefault(e => e.IsMGM == true && e.BookedNumberId == NumbersDetails.ID);
                            if (oPromoCode != null && oPromoCode.ExpiryDate > DateTime.Now)
                            {
                                Response.Code = oPromoCode.Code;
                                Response.CanGenerateAfter = UserActivationDateTime.AddDays(NoOfActiveDays);
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                            else
                            {
                                Random rand = new Random();
                                string refererCode = string.Empty;
                                string randomCode;
                                for (int retry = 1; retry <= 20; retry++)
                                {
                                    randomCode = string.Empty;
                                    //for (int item = 1; item <= 5; item++)
                                    //{
                                    //    randomCode = randomCode + rand.Next(1, 9);
                                    //}
                                    //refererCode = customerFullName.Substring(0, 5).ToUpper() + randomCode;
                                    //refererCode = randomCode;
                                    //const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                                    //refererCode = new string(Enumerable.Repeat(chars, 10)
                                    // .Select(s => s[rand.Next(s.Length)]).ToArray());
                                    refererCode = LP.WSC.Micro.MGM.API.CodeGenerator.CodeGenerator.GetGeneratedCode(MSISDN.Substring(MSISDN.Length - 7, 7)).Substring(0, 10);
                                    PromoCode promoCode = db.PromoCode.FirstOrDefault(x => x.Code == refererCode);
                                    if (promoCode == null)
                                    {
                                        db.PromoCode.Add(new PromoCode
                                        {
                                            IsMGM = true,
                                            BookedNumberId = NumbersDetails.ID,
                                            Code = refererCode,
                                            MaxNumberOfUses = 5000,
                                            ExpiryDate = DateTime.Now.AddDays(NoOfActiveDays),
                                            Status = 1,
                                            PromoID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PromoID")),
                                            PromoTypeID = 1,
                                            PluginCode = "",
                                        });
                                        db.SaveChanges();
                                        Response.Code = refererCode;
                                        Response.CanGenerateAfter = UserActivationDateTime.AddDays(NoOfActiveDays);
                                        break;
                                    }
                                }
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.MustBeActiveFromMonthAgo].Result;
                            return Response;
                        }
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }

        public MGMRecentRefereesResponse RecentReferees(string MSISDN)
        {
            MGMRecentRefereesResponse Response = new MGMRecentRefereesResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                        POPlanServices POclient = new POPlanServices();
                        var currents = POclient.GetRecentMGMReferees(MSISDN, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            Response.Referees = new List<Referees>();
                            Referees oReferees;
                            if (currents.RefereeDetails != null && currents.RefereeDetails.Count > 0)
                            {
                                foreach (MGMRefereeDetails item in currents.RefereeDetails)
                                {
                                    oReferees = new Referees();
                                    oReferees.MSISDN = item.MSISDN;
                                    Response.Referees.Add(oReferees);
                                }
                            }
                            Response.Limits = new Limits();
                            //Limits oLimits = new Limits();
                            if (currents != null)
                            {
                                Response.Limits.Remaining = currents.RemainingReferees;
                                Response.Limits.MaxAllowed = currents.MGMConfigurations.MaxAllowedReferees;
                                //Response.Limits.Add(oLimits);
                            }
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;
                        }
                        else
                        {
                            Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                            Response.Response.IsSuccess = false;
                            Response.Response.ErrorMessage = resultCode.Message;
                            Response.Response.SuccessMessage = null;
                            return Response;
                        }
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public MGMPromoResponse Check(string MSISDN)
        {
            MGMPromoResponse Response = new MGMPromoResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = new Booked_Numbers();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    }
                    if (NumbersDetails != null)
                    {
                        POPlanServices POclient = new POPlanServices();
                        var currents = POclient.GetRecentMGMReferees(MSISDN, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            if (currents.RefereeDetails != null)
                            {
                                PromotionDetails oPromotionDetails = currents.RefereeDetails.FirstOrDefault().Promotion;
                                if (oPromotionDetails != null && oPromotionDetails.PromotionSubscription != null && oPromotionDetails.PromotionSubscription.PromotionDTO != null)
                                {
                                    Response.Type = oPromotionDetails.PromotionSubscription.PromotionDTO.Type;
                                    Response.Value = Convert.ToInt32(oPromotionDetails.PromotionSubscription.PromotionDTO.Value);
                                    Response.PromotionCategory = "MGM";
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                        }
                        else
                        {
                            Response.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                            Response.Response.IsSuccess = false;
                            Response.Response.ErrorMessage = resultCode.Message;
                            Response.Response.SuccessMessage = null;
                            return Response;
                        }
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
            }
            else
            {

                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }


        public MGMCodeResponse Code(string MSISDN, string Code)
        {
            MGMCodeResponse Result = new MGMCodeResponse();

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

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }


                SubscribtionData subscribtionDetails = null;
                DateTime UserActivationDateTime;
                int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NobillResult == 0)
                {
                    int accountNumber = Convert.ToInt32(subscribtionDetails.account_number);
                    ActivationService.GetClient Client = new ActivationService.GetClient();
                    try
                    {
                        var ActivationDetails  = Client.ActivationDetailsByNobillAccountNo(accountNumber);
                        UserActivationDateTime = ActivationDetails.ActivationDate;
                    }
                    catch
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + number.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + number.BookedNumber);
                        Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                        return Result;
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + number.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Result;
                }

                if ((DateTime.Now.AddDays(-Convert.ToInt32(ConfigurationManager.AppSettings.Get("NoOfActivationDays")))) > UserActivationDateTime)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.MustBeActiveFromMonthAgo].Result;
                    return Result;
                }

                List<int> ServiceId = null;
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();

                PromoCode promocode = db.PromoCode.FirstOrDefault(x => x.Code == Code && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                if (promocode != null && promocode.PluginCode != null)
                {
                    if (db.RedeemedPromotion.Count(x => x.PromoCodeID == promocode.ID) >= promocode.MaxNumberOfUses && promocode.MaxNumberOfUses != 0)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return Result;
                    }
                    bool UserHadPromo = db.RedeemedPromotion.Any(x => x.RegID == number.RegId && x.BookedNumberID == number.ID && x.PromoCodeID == promocode.ID);
                    if (!UserHadPromo)
                    {
                        using (POPlanServices client = new POPlanServices())
                        {
                            PromotionBenefit AddPromoresult = client.RedeemPromotion(Convert.ToInt16(number.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, number.BookedNumber, ServiceId, out resultCode);
                            //-------------------------------------------Promo Details---------------------------------------------------
                            //PromotionDetails PromoDetails = client.GetPromotionDetails(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, out resultCode);
                            //string PromoID = AddPromoresult.PromotionDTO.Value;
                            //string PromoSize = PromoID.Split(':')[4].Split(',')[0];
                            //PromoSize = PromoSize.Replace("}", "");
                            //string INTPromoSize = PromoSize;
                            //string PromoType = PromoID.Split(':')[2].Split(',')[0];
                            //PromoType = PromoType.Replace("\"", "");
                            //------------------------geting the Expiry Data for the Promo Code ---------------------------------
                            int PromoCurrentId = AddPromoresult.FreeServiceId;
                            CustomerSubscriptionInfo CustomerSubscriptionDetails = client.GetCustomerSubscriptionInfo(number.BookedNumber, out resultCode);
                            var promoSubscribtionDetails = CustomerSubscriptionDetails.CustomerServices.FirstOrDefault(x => x.CurrentServiceID == PromoCurrentId);

                            //-----------------------------------------------------------------------------------------------------------
                            if (resultCode.ErrorCode == "000")
                            {

                                RedeemedPromotion UserPromoData = new RedeemedPromotion()
                                {
                                    BookedNumberID = number.ID,
                                    RedumptionTime = DateTime.Now,
                                    RegID = number?.RegId ?? 0,
                                    PromoCodeID = promocode.ID
                                };
                                db.RedeemedPromotion.Add(UserPromoData);
                                db.SaveChanges();

                                //send A notification on case of succses 

                                //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = Code });
                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails?.ExpiresOn.ToString() ?? null });
                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                //HttpClientContext.Add("PromoRedeem", param);
                                //HttpClientContext.Add("ResponseCode", "Success");

                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {
                                Result.Response.ErrorMessage = resultCode.Message;
                                Result.Response.IsSuccess = false;
                                Result.Response.SuccessMessage = "";
                                Result.Response.Code = Convert.ToInt16(resultCode.ErrorCode);
                                LP.WSC.Core.Logs.Logs.IntegrationError("Activation", "ErrorMessage=" + resultCode.Message + "ResponseCode=" + Convert.ToInt16(resultCode.ErrorCode), null);

                                if (promoSubscribtionDetails != null)
                                {
                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "promoCode", Value = Code });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ExpiryDate", Value = promoSubscribtionDetails.ExpiresOn.ToString() ?? null });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Type", Value = PromoType });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Value", Value = INTPromoSize });
                                    //HttpClientContext.Add("PromoRedeem", param);
                                    //HttpClientContext.Add("ResponseCode", "Failed");
                                }
                                return Result;
                            }
                        }
                    }
                    else
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.PromoUsed].Result;
                        return Result;
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoPromoCode].Result;
                    return Result;
                }
            }





            //    #region ---------Generate Deeplink & Notification Parameters----------

            //    DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            //List<@params> param = new List<@params>();
            //param.Add(new @params { key = "MSISDN", value = MSISDN });
            //param.Add(new @params { key = "Code", value = Code });

            //string Url = deepLinkingGeneration.GetDeepLinking("profile", "MGM Code", param);

            ////HttpClientContext.Add("URl_VerificationCode_DP", Url);
            ////HttpClientContext.Add("VerficationCode", verficationCode);
            ////HttpClientContext.Add("FriendMSISD", FriendMSISDN);
            ////HttpClientContext.Add("uniqueDeviceId", MSISDN);


            //#endregion ---------Generate Deeplink & Notification Parameters----------


            //NotificationEngine notification = new NotificationEngine();
            //List<EventParam> parameterList = new List<EventParam>();

            //parameterList = new List<EventParam>();
            //parameterList.Add(new EventParam() { Name = "MSISDN", Value = MSISDN });
            //parameterList.Add(new EventParam() { Name = "Code", Value = Code });

            ////notification.CallNotification("CreditTransfer/Transfer", ReceiverEmail, new PostEventData() { EventParam = parameterList }, "Receiver").GetAwaiter().GetResult();

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public List<MGMPromotionsResponse> Promotions(string MSISDN, out ResponseResult ListResult)
        {
            List<MGMPromotionsResponse> Result = new List<MGMPromotionsResponse>();

            int regId = 0;
            int productCode = 0;
            List<LP.WSC.DataAccess.PlanType> plantypes = null;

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

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    ListResult = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }

                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (registration != null && registration.ProductCode != null)
                    productCode = Convert.ToInt32(registration.ProductCode);
                else
                    productCode = DefaultProduct;

                plantypes = db.PlanType.ToList();
            }

            ResultCode resultCode;
            
            List<Service> Services = null;
            


            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
            {
                PromotionService.PromotionDetails[] promotionEligibilityDetails = client.GetPromotionEligibilityDetails(productCode, PromoID);



                foreach (var item in promotionEligibilityDetails)
                {
                    List<int> ListIDs = new List<int>();
                    MGMPromotionsResponse obj = new MGMPromotionsResponse();
                    obj.Type = item.PromotionBenefit.PromotionDTO.Type;
                    obj.Value = item.PromotionBenefit.PromotionDTO.Value;
                    obj.EligibleServices = new List<DataContract.MGM.Services>();



                    var attributes = item.PromotionAttributes.Select(x => x.Value);



                    foreach (var attr in attributes)
                    {
                        if (attr.Contains(','))
                        {
                            var lst = attr.Split(',').Select(int.Parse).ToList();
                            ListIDs.AddRange(lst);
                        }
                        else
                        {
                            ListIDs.Add(int.Parse(attr));
                        }
                    }




                    //foreach (var attr in item.PromotionAttributes)
                    //{
                    //    ListIDs.Add(int.Parse(attr.Value));
                    //}



                    using (POPlanServices POclient = new POPlanServices())
                    {
                        Services = POclient.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = POclient.GetProductCode(regId) }, out resultCode);



                        foreach (var service in Services)
                        {
                            double orignalSize = 0;
                            string orignalUnit = string.Empty;
                            if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                            {
                                orignalSize = GetSizeType(service.InitialValue).Size;
                                orignalUnit = GetSizeType(service.InitialValue).Type;
                            }



                            obj.EligibleServices.Add(new DataContract.MGM.Services()
                            {
                                Price = service.Cost,
                                Validity = service.DurationInDays.ToString(),
                                ID = service.Id,
                                PriceVATExc = service.CostVATExc,
                                VATPercentage = service.VATPercentage,
                                ChargingType = Enum.GetName(typeof(eServiceChargingType), service.ChargingType),
                                Name = service.Name,
                                Type = ((int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString()),
                                Value = string.IsNullOrEmpty(orignalUnit) ? Convert.ToDecimal(service.InitialValue) : (decimal)orignalSize,
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit,
                                Remaining = 0,
                                Used = 0,
                                RemainingUnit = string.Empty,
                                ExpiryDate = string.Empty,
                                isBooster = false,
                                SubscriptionID = 0,
                                ResetDate = string.Empty,
                                CountryCode = string.Empty,
                                PausedRenewal = false,
                                IsChangeBase = false,
                                NextRenewalDate = string.Empty,
                                Ordinal = 0,
                                ValidityInDays = 0,
                                Countries = null,
                                Zones = null,
                                TimeSegment = string.Empty,
                                SocialChannels = null,
                                WalletTopupTriggerValue = 0
                            });
                        }
                    }

                    Result.Add(obj);
                }
            }

            ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }

        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
    }
}