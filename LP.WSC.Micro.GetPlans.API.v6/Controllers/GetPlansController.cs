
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

namespace LP.WSC.Micro.GetPlans.API.V6.Controllers
{

    [RoutePrefix("")]
    public class GetPlansController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-35, "Incorrect Phone Number.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("Current")]
        [HttpGet]
        public LocalAndRoamingAndInternationalResponse Current(string MSISDN, bool IncludeExpiredPromo, bool? isIncludePromotion = false)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "isIncludePromotion", isIncludePromotion } };

            LocalAndRoamingAndInternationalResponse returnParam = new LocalAndRoamingAndInternationalResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.GetCurrentPlans(MSISDN, IncludeExpiredPromo, isIncludePromotion ?? false);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetCurrentPlansv4");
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
        //[Route("Plans")]
        //[HttpGet]
        //public AvailablePlansResponse Plans(string MSISDN, string serviceTypes, bool includeVanityPlan/*, string zonesIds*/)
        //{

        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "serviceTypes", serviceTypes }, { "includeVanityPlan", includeVanityPlan }/*, { "zonesIds", zonesIds ?? null }*/ };


        //    AvailablePlansResponse returnParam = new AvailablePlansResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration.GetAvailablePlans(MSISDN, serviceTypes, includeVanityPlan/*, zonesIds ?? null*/);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetAvailablePlans");
        //                //return returnParam;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}
        //[Route("PackagePrice")]
        //[HttpGet]
        //public PackagePriceResponse PackagePrice(string MSISDN, string subscriptionTypeIDs)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "subscriptionTypeIDs", subscriptionTypeIDs } };

        //    PackagePriceResponse returnParam = new PackagePriceResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration.GetPackagePrice(subscriptionTypeIDs, MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetPackagePrice");
        //                // return returnParam;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}
        //[Route("AvailablePlansWithBundles")]
        //[HttpGet]
        //public AvailablePlansWithBundlesResponse AvailablePlansWithBundles(string MSISDN, string serviceTypes)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "serviceTypes", serviceTypes } };


        //    AvailablePlansWithBundlesResponse returnParam = new AvailablePlansWithBundlesResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetAvailablePlansWithBundles");
        //                // return returnParam;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}
        //[Route("NextRenewal")]
        //[HttpGet]
        //public NextPlansRenewal NextRenewal(string MSISDN)
        //{

        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

        //    NextPlansRenewal returnParam = new NextPlansRenewal();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration.GetNextPlanRewenal(MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "GetNextPlanRewenal");
        //                //  return returnParam;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}
        //[Route("IsApplicableForDataDoubling")]
        //[HttpGet]
        //public IsEligibleForDoublingDataOffer IsApplicableForDataDoubling(string MSISDN)
        //{

        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

        //    IsEligibleForDoublingDataOffer returnParam = new IsEligibleForDoublingDataOffer();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration.IsEligibleForDoublingDataOffer(MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "IsEligibleForDoublingDataOffer");
        //                // return returnParam;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("AvailablePlansByProductCode")]
        [HttpGet]
        public AvailablePlansByProductCodeResponse AvailablePlansByProductCode(string productCodes, string serviceTypes, bool includeVanityPlan, string MSISDN, bool? isIncludePromotion = false, bool? IsEligibleForMviva = false)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "productCode", productCodes }, { "serviceTypes", serviceTypes }, { "includeVanityPlan", includeVanityPlan }, { "MSISDN", MSISDN }, { "isIncludePromotion", isIncludePromotion }, { "IsEligibleForMviva", IsEligibleForMviva } };
            AvailablePlansByProductCodeResponse returnParam = new AvailablePlansByProductCodeResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.GetAvailablePlansByProductCode(productCodes, serviceTypes, includeVanityPlan, MSISDN, isIncludePromotion ?? false, (bool)IsEligibleForMviva);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetAvailablePlansByProductCodev4");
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
        //[Route("RetryRenewal")]
        //[HttpPost]
        //public RetryRenewal RenewCurrent(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
        //    RetryRenewal returnParam = new RetryRenewal();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration._RenewCurrent(MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "PaymentHistoryPDF");
        //                //return returnParam;
        //            }
        //        }

        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        #region API Validation MSG
        [APIResponse(-8002, "Invalid MSISDN.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("StopSubscriptionRenewal")]
        [HttpPost]
        public StopSubscriptionRenewalResponse StopSubscriptionRenewal(string MSISDN, int SubscriptionId)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "SubscriptionId", SubscriptionId } };

            StopSubscriptionRenewalResponse returnParam = new StopSubscriptionRenewalResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.StopSubscriptionRenewal(MSISDN, SubscriptionId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "StopSubscriptionRenewal");
                        //returnParam.Response.Code = 8;
                        //    return returnParam;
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
        [APIResponse(-8002, "Invalid MSISDN.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("GetContentSubscriptionStatus")]
        [HttpGet]
        public GetContentSubscriptionStatusResponse GetContentSubscriptionStatus(string MSISDN, string ServiceType)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "ServiceType", ServiceType } };

            GetContentSubscriptionStatusResponse returnParam = new GetContentSubscriptionStatusResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.GetContentSubscriptionStatus(MSISDN, ServiceType);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetContentSubscriptionStatus");
                        //returnParam.Status = "TrialPeriod";
                        //returnParam.ExpiryDate = DateTime.Now.ToWSCFormat();
                        //returnParam.DaysOfTrailLeft = 30;
                        //returnParam.Response.Code = 8;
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
        [APIResponse(-8002, "Invalid MSISDN.")]
        [APIResponse(-35, "Incorrect Phone Number.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("CurrentPacks")]
        [HttpGet]
        public CurrentPacksResponse CurrentPacks(string MSISDN, bool? isIncludePromotion = false)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "isIncludePromotion", isIncludePromotion } };

            CurrentPacksResponse returnParam = new CurrentPacksResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.CurrentPacks(MSISDN, isIncludePromotion ?? false);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CurrentPacks");
                        //returnParam.Packs = new List<Packs>
                        //{
                        //    new Packs{
                        //    Code = "Mix1",
                        //    Services = new List<Services>()
                        //    {
                        //        new Services
                        //      {
                        //       Price=69.99m,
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
                        //       Ordinal= 1,
                        //       ValidityInDays=30,

                        //       Countries= new List<string>(){ "KWT", "BHR", "ARE"},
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
                        //       Ordinal= 2,
                        //       Countries= null,
                        //       ValidityInDays=30,
                        //        }

                        //    },
                        //    Validity= "2020-09-25T18:33:04Z",
                        //    Price=140.99m,
                        //    ExpiryDate= "2020-09-25T18:33:04Z",
                        //    packagestatus= 2,
                        //    PausedRenewal= false,
                        //    ChargingType="NonRenewableBundle",
                        //    PackageType= "Mix"
                        //    },
                        //    new Packs{
                        //    Code = "Mix2",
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
                        //       Ordinal= 3,
                        //       Countries= null,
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
                        //       Ordinal= 4,
                        //       Countries= null,
                        //        }


                        //    },
                        //    Validity= "2020-09-25T18:33:04Z",
                        //    Price=95.99m,
                        //    ExpiryDate= "2020-09-25T18:33:04Z",
                        //    packagestatus= 2,
                        //    PausedRenewal= false,
                        //    ChargingType="NonRenewableBundle",
                        //    PackageType= "Mix",
                        //    ValidityInDays=30

                        //    }

                        //};

                        // returnParam.Response.Code=8;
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

        #endregion
        [Route("AvailablePacks")]
        [HttpGet]
        public availablePacksResponse AvailablePacks(string MSISDN, string producCodes, string ServiceTypes, int packType, string filter, string sort)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "producCodes", producCodes },{ "ServiceTypes", ServiceTypes },
            {"packType",packType },{"filter",filter },{"sort",sort } };

            availablePacksResponse returnParam = new availablePacksResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        //returnParam = opration.AvailablePacks(MSISDN, producCodes, ServiceTypes, packType, filter, sort);
                        outParam.Add("returnParam", returnParam);
                        // audit.NotifyOutputParameters(outParam, "", "AvailablePacks");
                        returnParam.Packs = new List<availablePacks>
                        {
                            new availablePacks{
                            Code = "Mix1",
                            SubscriptionId=127621,
                            Services = new List<Services>()
                            {
                                new Services
                              {
                               Price=21.000m,
                               Validity="2020-10-17T11:10:36Z",
                               ID= 174,
                               PriceVATExc=21.0m,
                               VATPercentage= 0.0m,
                               ChargingType="Promotion",
                               Name="1GB Social Data",
                               Type= "DATA-SOCIAL",
                               Value=1073741824.0m,
                               Unit= "bytes",
                               Remaining= 1073741824.0,
                               Used= 0.0,
                               RemainingUnit= "BYTES",
                               ExpiryDate= "2020-10-17T11:10:36Z",
                               isBooster= false,
                               SubscriptionID= 127621,
                               ResetDate= "2020-10-17T11:10:36Z",
                               CountryCode= null,
                               PausedRenewal= false,
                               IsChangeBase= false,
                               NextRenewalDate= "2020-10-17T11:10:36Z",
                               Ordinal= 1,
                               ValidityInDays=0,

                               Countries= null
                            },
                              new Services
                                {
                                Price=24.000m,
                               Validity="2020-10-17T11:10:36Z",
                               ID= 10,
                               PriceVATExc= 24.0m,
                               VATPercentage= 0,
                               ChargingType="RenewableBundle",
                               Name="1GB",
                               Type= "DATA",
                               Value=1073741824.0m,
                               Unit= "bytes",
                               Remaining= 1073741824.0,
                               Used= 0,
                               RemainingUnit= "BYTES",
                               ExpiryDate= "2020-10-17T11:10:36Z",
                               isBooster= false,
                               SubscriptionID= 127621,
                               ResetDate= "2020-10-17T11:10:36Z",
                               CountryCode= null,
                               PausedRenewal= false,
                               IsChangeBase= true,
                               NextRenewalDate= "2020-10-17T11:10:36Z",
                               Ordinal= 2,
                               Countries= null,
                               ValidityInDays=0,
                                }
                              , new Services
                                {
                                Price=15.000m,
                               Validity="2020-10-17T11:10:36Z",
                               ID= 50,
                               PriceVATExc= 15.0m,
                               VATPercentage= 0,
                               ChargingType="RenewableBundle",
                               Name="100Min",
                               Type= "VOICE-LCL",
                               Value=6000000.0m,
                               Unit= "milliseconds",
                               Remaining= 1073741824.0,
                               Used= 0,
                               RemainingUnit= "MilliSeconds",
                               ExpiryDate= "2020-10-17T11:10:36Z",
                               isBooster= false,
                               SubscriptionID= 127621,
                               ResetDate= "2020-10-17T11:10:36Z",
                               CountryCode= null,
                               PausedRenewal= false,
                               IsChangeBase= true,
                               NextRenewalDate= "2020-10-17T11:10:36Z",
                               Ordinal= 3,
                               Countries= null,
                               ValidityInDays=0,
                                }

                            },
                            Validity= "2020-10-17T11:10:36Z",
                            Price=25.0m,
                            ExpiryDate= "2020-10-17T11:10:36Z",
                            packagestatus= 2,
                            PausedRenewal= false,
                            ChargingType="RenewableBundle",
                            PackageType= "Mix",
                            ValidityInDays=0
                            },
                            new availablePacks{
                            Code = "Mix2",
                            SubscriptionId=127111,
                            Services = new List<Services>()
                            {
                                new Services
                              {
                               Price=22.99m,
                               Validity="2020-09-25T18:33:04Z",
                               ID= 172,
                               PriceVATExc= 69.99m,
                               VATPercentage= 0,
                               ChargingType="NonRenewableBundle",
                               Name="50Min",
                               Type= "VOICE-LCL",
                               Value=1.95E7m,
                               Unit= "milliseconds",
                               Remaining= 19500000,
                               Used= 0,
                               RemainingUnit= "milliseconds",
                               ExpiryDate= "2020-09-25T18:33:04Z",
                               isBooster= false,
                               SubscriptionID= 127111,
                               ResetDate= "2020-09-25T18:33:04Z",
                               CountryCode= null,
                               PausedRenewal= false,
                               IsChangeBase= false,
                               NextRenewalDate= null,
                               Ordinal= 4,
                               Countries= null,
                            },
                              new Services
                                {
                                Price=69.99m,
                               Validity="2020-09-25T18:33:04Z",
                               ID= 177,
                               PriceVATExc= 69.99m,
                               VATPercentage= 0,
                               ChargingType="NonRenewableBundle",
                               Name="Pakistan325",
                               Type= "VOICE-INT",
                               Value=1.95E7m,
                               Unit= "milliseconds",
                               Remaining= 19500000,
                               Used= 0,
                               RemainingUnit= "milliseconds",
                               ExpiryDate= "2020-09-25T18:33:04Z",
                               isBooster= false,
                               SubscriptionID= 127111,
                               ResetDate= "2020-09-25T18:33:04Z",
                               CountryCode= null,
                               PausedRenewal= false,
                               IsChangeBase= false,
                               NextRenewalDate= null,
                               Ordinal= 5,
                               Countries= new List<string>(){ "KWT", "BHR", "ARE"},
                               Zones= new List<string>(){ "GCC" }
                                }


                            },
                            Validity= "2020-09-25T18:33:04Z",
                            Price=95.99m,
                            ExpiryDate= "2020-09-25T18:33:04Z",
                            packagestatus= 2,
                            PausedRenewal= false,
                            ChargingType="NonRenewableBundle",
                            PackageType= "Mix",
                            ValidityInDays=30,
                             Countries= new List<string>(){ "KWT", "BHR", "ARE"},
                               Zones= new List<string>(){ "GCC" }

                            }

                        };

                        returnParam.Response.Code = 8;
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
        [Route("PackDetails")]
        [HttpGet]
        public PackDetailsResponse PackDetails(string MSISDN, string SeviceIds, bool includingMVIVA = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "SeviceIds", SeviceIds }, { "includingMVIVA", includingMVIVA } };
            PackDetailsResponse returnParam = new PackDetailsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.PackDetails(MSISDN, SeviceIds, includingMVIVA);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PackDetails");
                    }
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

        [Route("SwitchContentService")]
        [HttpPost]
        public SwitchContentServiceResponse SwitchContentService(int fromServiseId, int ToServiseId, string PromotionCode, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "fromServiseId", fromServiseId }, { "ToServiseId", ToServiseId }, { "MSISDN", MSISDN } };
            SwitchContentServiceResponse returnParam = new SwitchContentServiceResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.SwitchContentService(fromServiseId, ToServiseId, PromotionCode, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SwitchContentService");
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

        [Route("AvaliableContentServices")]
        [HttpGet]
        public AvaliableContentServicesResponse AvaliableContentServicesToSwitch(string MSISDN, string selectedSubscriptionTypeIDs = "")
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "selectedSubscriptionTypeIDs", selectedSubscriptionTypeIDs } };

            AvaliableContentServicesResponse returnParam = new AvaliableContentServicesResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.AvaliableContentServicesToSwitch(MSISDN, selectedSubscriptionTypeIDs);
                        //returnParam.Services = new List<ContentServicesToSwitch>() { new ContentServicesToSwitch() { ID = 194, Type = "STARZPLAY", Unit = "BYTES", Value = 0, Duration = 30, Commitment = 1, PromotionDuration = 180, AlreadyUsed = false, AlreadyStarted = false, Worth = 7, IsOptional = true, IsSelected = false, GroupName = "Content6M", WalletTopupTriggerValue = 0, IsDouble = false, Scheduled = true, ChargingType = "StandaloneRenewable", Status = "Active", PromotionCode = "2_StarzPlay3M" }, new ContentServicesToSwitch() { ID = 185, Type = "ANGHAMI", Unit = "BYTES", Value = 0, Duration = 30, Commitment = 1, PromotionDuration = 180, AlreadyUsed = false, AlreadyStarted = false, Worth = Convert.ToDecimal(8.50), IsOptional = true, IsSelected = false, GroupName = "Content6M", WalletTopupTriggerValue = 0, IsDouble = false, Scheduled = false, ChargingType = "StandaloneRenewable", Status = "Active", PromotionCode = "2_Anghami3M" } };
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "AvaliableContentServicesToSwitch");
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


        //#region API Validation MSG
        //[APIResponse(-7129, "No Promo Code Set For User.")]
        //[APIResponse(-7131, "Promo Code not valid anymore.")]
        //[APIResponse(-7224, "You already generated the code.")]
        //[APIResponse(-5003, "Phone Number not found.")]
        //[APIResponse(-7246, "You already have this promo.")]
        //[APIResponse(-4020, "Unknown Error.")]
        //[APIResponse(-438, "Promo Code Not Exist Or Expired.")]
        //[APIResponse(-7223, "Must Be Active From Month Ago.")]
        //[APIResponse(-27, "Please call login first.")]
        //[APIResponse(-180, "FAILED.")]
        //#endregion
        //[HttpGet]
        //[Route("EvaluateContentServices")]
        //public EvaluateContentServicesResponse EvaluateContentServices(string Code, string MSISDN, string ServicesIDs)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "Code", Code }, { "MSISDN", MSISDN }, { "ServicesIDs", ServicesIDs } };

        //    EvaluateContentServicesResponse returnParam = new EvaluateContentServicesResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration.EvaluateContentServices(Code, MSISDN, ServicesIDs);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "EvaluateContentServices");

        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        //[Route("CheckLineValidityEligibility")]
        //[HttpGet]
        //public EvaluateContentServicesResponse CheckLineValidityEligibility(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
        //    EvaluateContentServicesResponse returnParam = new EvaluateContentServicesResponse();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (GetPlansOperation opration = new GetPlansOperation())
        //            {
        //                returnParam = opration.IsEligibleForLineValidity(MSISDN);
        //                outParam.Add("returnParam", returnParam);
        //                audit.NotifyOutputParameters(outParam, "", "CheckLineValidityEligibility");
        //            }
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}


    }
}
