
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetPlans.API.V7.Controllers
{

    [RoutePrefix("")]
    public class GetPlansController : ApiControllerMaster
    {

        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("AvailablePlansByProductCode")]
        [HttpGet]
        public AvailablePlansByProductCodeResponse AvailablePlansByProductCode(string productCodes, string serviceTypes, bool includeVanityPlan, string MSISDN, bool Is5G, bool? isIncludePromotion = false)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "productCode", productCodes }, { "serviceTypes", serviceTypes }, { "includeVanityPlan", includeVanityPlan }, { "MSISDN", MSISDN }, { "isIncludePromotion", isIncludePromotion } };
            AvailablePlansByProductCodeResponse returnParam = new AvailablePlansByProductCodeResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.GetAvailablePlansByProductCode(productCodes, serviceTypes, includeVanityPlan, MSISDN, Is5G, isIncludePromotion ?? false);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetAvailablePlansByProductCodev5");
                        // return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("AvailablePacks")]
        [HttpGet]
        public availablePacksResponse AvailablePacks(string MSISDN, string producCodes, string ServiceTypes, int packType, string filter, string sort, bool IsEligibleForMviva = false)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "producCodes", producCodes },{ "ServiceTypes", ServiceTypes },
            {"packType",packType },{"filter",filter },{"sort",sort },{"IsEligibleForMviva",IsEligibleForMviva } };

            availablePacksResponse returnParam = new availablePacksResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.AvailablePacks(MSISDN, producCodes, ServiceTypes, packType, filter, sort, IsEligibleForMviva);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "AvailablePacks");
                        //returnParam.Packs = new List<availablePacks>
                        //{
                        //    new availablePacks{
                        //    ID="90",
                        //    Code = "",
                        //    SubscriptionId=0,
                        //    Services = new List<Services>()
                        //    {
                        //        new Services
                        //      {
                        //       Price=1.000m,
                        //       Validity=null,
                        //       ID=90,
                        //       PriceVATExc=1.0m,
                        //       VATPercentage= 0.0m,
                        //       ChargingType="ConsumptionBasedOnetime",
                        //       Name="Voice Nat 60Min",
                        //       Type= "VOICE-LCL",
                        //       Value=3600000.0m,
                        //       Unit= "milliseconds",
                        //       Remaining= 0.0,
                        //       Used= 0.0,
                        //       RemainingUnit= null,
                        //       ExpiryDate= null,
                        //       isBooster= false,
                        //       SubscriptionID= 127621,
                        //       ResetDate= "2020-10-17T11:10:36Z",
                        //       CountryCode= null,
                        //       PausedRenewal= false,
                        //       IsChangeBase= false,
                        //       NextRenewalDate= "2020-10-17T11:10:36Z",
                        //       Ordinal= 1,
                        //       ValidityInDays=-1.0,
                        //       TimeSegment="All",
                        //       SocialChannels= null,
                        //       Countries= null,
                        //       WalletTopupTriggerValue= null
                        //    },
                        //      new Services
                        //       {
                        //        Price=0.000m,
                        //       Validity="2020-10-17T11:10:36Z",
                        //       ID= 10,
                        //       PriceVATExc=0.0m,
                        //       VATPercentage= 0,
                        //       ChargingType="Promotion",
                        //       Name="500MB",
                        //       Type= "DATA",
                        //       Value=524288000.0m,
                        //       Unit= "bytes",
                        //       Remaining= 1073741824.0,
                        //       Used= 0,
                        //       RemainingUnit= "BYTES",
                        //       ExpiryDate= null,
                        //       isBooster= false,
                        //       SubscriptionID= 0,
                        //       ResetDate= null,
                        //       CountryCode= null,
                        //       PausedRenewal= false,
                        //       IsChangeBase= true,
                        //       NextRenewalDate= null,
                        //       Ordinal= 2,
                        //       Countries= null,
                        //       ValidityInDays=5,
                        //       SocialChannels= null,
                        //       WalletTopupTriggerValue= null,
                        //       TimeSegment="All",
                        //        }


                        //    },
                        //    Validity= null,
                        //    Price=1.0m,
                        //    ExpiryDate=null,
                        //    packagestatus=0 ,
                        //    PausedRenewal= false,
                        //    ChargingType="ConsumptionBasedOnetime",
                        //    PackageType= "VOICE-LCL",
                        //    ValidityInDays=-1.0,
                        //    packCode= "Single_90"
                        //    },
                        //    new availablePacks{
                        //    Code = "Mix2",
                        //    SubscriptionId=127111,
                        //    Services = new List<Services>()
                        //    {
                        //        new Services
                        //      {
                        //       Price=22.99m,
                        //       Validity="2020-09-25T18:33:04Z",
                        //       ID= 172,
                        //       PriceVATExc= 69.99m,
                        //       VATPercentage= 0,
                        //       ChargingType="NonRenewableBundle",
                        //       Name="50Min",
                        //       Type= "VOICE-LCL",
                        //       Value=1.95E7m,
                        //       Unit= "milliseconds",
                        //       Remaining= 19500000,
                        //       Used= 0,
                        //       RemainingUnit= "milliseconds",
                        //       ExpiryDate= "2020-09-25T18:33:04Z",
                        //       isBooster= false,
                        //       SubscriptionID= 127111,
                        //       ResetDate= "2020-09-25T18:33:04Z",
                        //       CountryCode= null,
                        //       PausedRenewal= false,
                        //       IsChangeBase= false,
                        //       NextRenewalDate= null,
                        //       Ordinal= 4,
                        //       Countries= null,
                        //        SocialChannels= null,
                        //       WalletTopupTriggerValue= null,
                        //       TimeSegment="All",
                        //    },
                        //      new Services
                        //        {
                        //        Price=69.99m,
                        //       Validity="2020-09-25T18:33:04Z",
                        //       ID= 177,
                        //       PriceVATExc= 69.99m,
                        //       VATPercentage= 0,
                        //       ChargingType="NonRenewableBundle",
                        //       Name="Pakistan325",
                        //       Type= "VOICE-INT",
                        //       Value=1.95E7m,
                        //       Unit= "milliseconds",
                        //       Remaining= 19500000,
                        //       Used= 0,
                        //       RemainingUnit= "milliseconds",
                        //       ExpiryDate= "2020-09-25T18:33:04Z",
                        //       isBooster= false,
                        //       SubscriptionID= 127111,
                        //       ResetDate= "2020-09-25T18:33:04Z",
                        //       CountryCode= null,
                        //       PausedRenewal= false,
                        //       IsChangeBase= false,
                        //       NextRenewalDate= null,
                        //       Ordinal= 5,
                        //       Countries= null,
                        //        SocialChannels= null,
                        //       WalletTopupTriggerValue= null,
                        //       TimeSegment="All",
                        //        },
                        //      new Services
                        //       {
                        //        Price=0.000m,
                        //       Validity="2020-10-17T11:10:36Z",
                        //       ID= 10,
                        //       PriceVATExc=0.0m,
                        //       VATPercentage= 0,
                        //       ChargingType="Promotion",
                        //       Name="500MB",
                        //       Type= "DATA",
                        //       Value=524288000.0m,
                        //       Unit= "bytes",
                        //       Remaining= 1073741824.0,
                        //       Used= 0,
                        //       RemainingUnit= "BYTES",
                        //       ExpiryDate= null,
                        //       isBooster= false,
                        //       SubscriptionID= 0,
                        //       ResetDate= null,
                        //       CountryCode= null,
                        //       PausedRenewal= false,
                        //       IsChangeBase= true,
                        //       NextRenewalDate= null,
                        //       Ordinal= 2,
                        //       Countries= null,
                        //       ValidityInDays=5,
                        //       SocialChannels= null,
                        //       WalletTopupTriggerValue= null,
                        //       TimeSegment="All",
                        //        }


                        //    },
                        //    Validity= "2020-09-25T18:33:04Z",
                        //    Price=95.99m,
                        //    ExpiryDate= "2020-09-25T18:33:04Z",
                        //    packagestatus= 2,
                        //    PausedRenewal= false,
                        //    ChargingType="NonRenewableBundle",
                        //    PackageType= "Mix",
                        //    ValidityInDays=30,
                        //    packCode="Mix_Mix2"
                        //    }

                        //};

                        //returnParam.Response.Code = 8;
                    }
                }

                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        [Route("OPTIn")]
        [HttpPost]
        public EnableOPTinResponse OPTinCustomer(string MSISDN)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            EnableOPTinResponse returnParam = new EnableOPTinResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.OPTinCustomer(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "OPTinCustomer");
                    }
                }

                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }


        #region API Validation MSG
        [APIResponse(-35, "Incorrect Phone Number.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("Current")]
        [HttpGet]
        public LocalResponse Current(string MSISDN, bool IncludeExpiredPromo, bool? isIncludePromotion = false)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "isIncludePromotion", isIncludePromotion } };

            LocalResponse returnParam = new LocalResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.GetCurrentPlans(MSISDN, IncludeExpiredPromo, isIncludePromotion ?? false);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetCurrentPlansv5");
                        // return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        #region API Validation MSG
        [APIResponse(-35, "Incorrect Phone Number.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("OutOfBundlePlan")]
        [HttpGet]
        public OutOfBundelResponse OutOfBundlePlan(string MSISDN, bool IncludeExpiredPromo = false, bool? isIncludePromotion = false)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "isIncludePromotion", isIncludePromotion } };

            OutOfBundelResponse returnParam = new OutOfBundelResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.GetOutOfBundlePlan(MSISDN, IncludeExpiredPromo, isIncludePromotion ?? false);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "OutOfBundlePlan");
                        // return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

    }
}

