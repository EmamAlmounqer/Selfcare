using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using System.ServiceModel.Activation;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using System.Configuration;
using LP.WSC.Micro.DataContract.Loyalty;
using LP.WSC.Micro.Loyalty.API;
using System.Threading.Tasks;

namespace LP.WSC.Micro.Loyalty.Controllers
{
    [RoutePrefix("")]
    public class LoyaltyController : ApiControllerMaster
    {
        [Route("getDashboardData")]
        [HttpPost]
        public async Task<dynamic> getDashboardData(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            getDashboardDataResponse returnParam = new getDashboardDataResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getDashboardDataAsync(MSISDN, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getDashboardData");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getMyVoucherList")]
        [HttpPost]
        public async Task<dynamic> getMyVoucherList(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            getMyVoucherListResponse returnParam = new getMyVoucherListResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getMyVoucherListAsync(MSISDN, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getMyVoucherList");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("totalSavings")]
        [HttpPost]
        public async Task<dynamic> totalSavings(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            totalSavingsResponse returnParam = new totalSavingsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.totalSavingsAsync(MSISDN, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "totalSavings");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("saveFeedback")]
        [HttpPost]
        public async Task<dynamic> saveFeedback(string MSISDN, string feedbackContent, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("feedbackContent", feedbackContent);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            saveFeedbackResponse returnParam = new saveFeedbackResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.saveFeedbackAsync(MSISDN, feedbackContent, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "saveFeedback");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("addToFavorite")]
        [HttpPost]
        public async Task<dynamic> addToFavorite(string MSISDN, int offerID, int favStatus, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("favStatus", favStatus);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            addToFavoriteResponse returnParam = new addToFavoriteResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.addToFavoriteAsync(MSISDN, offerID, favStatus, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "addToFavorite");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getOffers")]
        [HttpPost]
        public async Task<dynamic> getOffers(string MSISDN, int categoryID, int offerFilter, int offerSort, string pageNumber, string noOfRecords, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("categoryID", categoryID);
            param.Add("offerFilter", offerFilter);
            param.Add("offerSort", offerSort);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            if (!(string.IsNullOrEmpty(pageNumber) || pageNumber.Trim() == "0"))
            {
                param.Add("pageNumber", pageNumber);
            }
            if (!(string.IsNullOrEmpty(noOfRecords) || noOfRecords.Trim() == "0"))
            {
                param.Add("noOfRecords", noOfRecords);
            }

            var outParam = new Dictionary<string, object>();
            getOffersResponse returnParam = new getOffersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getOffersAsync(MSISDN, categoryID, offerFilter, offerSort, pageNumber, noOfRecords, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getOffers");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getCategoryOfferDetails")]
        [HttpPost]
        public async Task<dynamic> getCategoryOfferDetails(string MSISDN, int offerID, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            getCategoryOfferDetailsResponse returnParam = new getCategoryOfferDetailsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getCategoryOfferDetailsAsync(MSISDN, offerID, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getCategoryOfferDetails");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getFavouriteOffer")]
        [HttpPost]
        public async Task<dynamic> getFavouriteOfferAsync(string MSISDN, string pageNumber, string noOfRecords, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);
            if (!(string.IsNullOrEmpty(pageNumber) || pageNumber.Trim() == "0"))
            {
                param.Add("pageNumber", pageNumber);
            }
            if (!(string.IsNullOrEmpty(noOfRecords) || noOfRecords.Trim() == "0"))
            {
                param.Add("noOfRecords", noOfRecords);
            }

            var outParam = new Dictionary<string, object>();
            getFavouriteOfferResponse returnParam = new getFavouriteOfferResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getFavouriteOfferAsync(MSISDN, pageNumber, noOfRecords, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getFavouriteOffer");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getNearByOffers")]
        [HttpPost]
        public async Task<dynamic> getNearByOffers(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            getNearByOffersResponse returnParam = new getNearByOffersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getNearByOffersAsync(MSISDN, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getNearByOffers");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("searchOffers")]
        [HttpPost]
        public async Task<dynamic> searchOffers(string MSISDN, string searchKey, string pageNumber, string noOfRecords, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("searchKey", searchKey);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            if (!(string.IsNullOrEmpty(pageNumber) || pageNumber.Trim() == "0"))
            {
                param.Add("pageNumber", pageNumber);
            }
            if (!(string.IsNullOrEmpty(noOfRecords) || noOfRecords.Trim() == "0"))
            {
                param.Add("noOfRecords", noOfRecords);
            }

            var outParam = new Dictionary<string, object>();
            searchOffersResponse returnParam = new searchOffersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.searchOffersAsync(MSISDN, searchKey, pageNumber, noOfRecords, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "searchOffers");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getAppVoucher")]
        [HttpPost]
        public async Task<dynamic> getAppVoucher(string MSISDN, int offerID, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            getAppVoucherResponse returnParam = new getAppVoucherResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getAppVoucherAsync(MSISDN, offerID, Latitude, Longitude, apikey);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getAppVoucher");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("appVoucherRedeem")]
        [HttpPost]
        public async Task<dynamic> appVoucherRedeem(string MSISDN, int offerID, string couponCode, int outletPin, string Latitude, string Longitude, string apikey, bool? redeemNow =false)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("couponCode", couponCode);
            param.Add("outletPin", outletPin);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);
            param.Add("redeemNow", apikey);

            var outParam = new Dictionary<string, object>();
            appVoucherRedeemResponse returnParam = new appVoucherRedeemResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                    using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                    {
                        return await loyaltyOperation.appVoucherRedeemAsync(MSISDN, offerID, couponCode, outletPin, Latitude, Longitude, apikey, redeemNow??false);

                        //outParam.Add("returnParam", returnParam);
                        //audit.NotifyOutputParameters(outParam, "", "appVoucherRedeem");
                    }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getCountryList")]
        [HttpPost]
        public async Task<dynamic> getCountryList(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            getCountryListResponse returnParam = new getCountryListResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                    using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                    {
                        return await loyaltyOperation.getCountryListAsync(MSISDN, Latitude, Longitude, apikey);

                        //outParam.Add("returnParam", returnParam);
                        //audit.NotifyOutputParameters(outParam, "", "getCountryList");
                    }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("addReviewRating")]
        [HttpPost]
        public async Task<dynamic> addReviewRating(string MSISDN, int offerID, int rating, string review, string Latitude, string Longitude, string apikey)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("rating", rating);
            param.Add("review", review);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apikey", apikey);

            var outParam = new Dictionary<string, object>();
            addReviewRatingResponse returnParam = new addReviewRatingResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                    using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                    {
                        return await loyaltyOperation.addReviewRatingAsync(MSISDN, offerID, rating, review, Latitude, Longitude, apikey);

                        //outParam.Add("returnParam", returnParam);
                        //audit.NotifyOutputParameters(outParam, "", "addReviewRating");
                    }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

        [Route("getSavedVoucher")]
        [HttpPost]
        public async Task<dynamic> getSavedVoucher(string apiKey, string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("apiKey", apiKey);
            param.Add("MSISDN", MSISDN);
          

            var outParam = new Dictionary<string, object>();
            getAppVoucherResponse returnParam = new getAppVoucherResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                //try
                //{
                using (LoyaltyOperation loyaltyOperation = new LoyaltyOperation())
                {
                    return await loyaltyOperation.getSavedVoucher(apiKey, MSISDN);

                    //outParam.Add("returnParam", returnParam);
                    //audit.NotifyOutputParameters(outParam, "", "getAppVoucher");
                }
                //}
                //catch (FaultException ex)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = ex.Message;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //}
                //catch (SessionTimeOutException stoe)
                //{
                //    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}

                //catch (UnAuthorizedException e)
                //{
                //    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (LoginIdExpireException)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                //}
                //catch (Exception ex)
                //{
                //    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);

                //    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    LP.WSC.Core.Logs.Logs.Error(ex, null);
                //}

                //if (returnParam.Response.Code == 8)
                //    return SendResponse(returnParam, HttpStatusCode.OK);
                //else
                //{
                //    faildresponse = new WebAPIResponse();
                //    faildresponse.ErrorCode = returnParam.Response.Code;
                //    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                //    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                //    return returnParam;
                //}
            }
        }

    }
}
