using System;
using System.Collections.Generic;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using VMSA.Common.AuditLog;
using System.Net;
using System.Linq;

namespace LP.WSC.Micro.GetPreDefinedBundle.API.Controllers
{
    [RoutePrefix("")]
    public class GetPreDefinedBundleController : ApiControllerMaster
    {
        [Route("Bundles")]
        [HttpGet]
        public GetPreDefinedBundlesResponse Bundles([FromUri]string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundles(MSISDN);
                        outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPreDefinedBundles");
                        // return getPreDefinedBundlesResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (getPreDefinedBundlesResponse.Response.Code == 8)
                    return SendResponse(getPreDefinedBundlesResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getPreDefinedBundlesResponse;
                }
            }
        }

        public GetPreDefinedBundlesByProductCodeResponse GetPreDefinedBundlesByProductCode(int productCode)
        {
            throw new NotImplementedException();
        }
        [Route("PreDefined")]
        [HttpGet]
        public GetPreDefinedBundlesByProductCodeResponse PreDefined(string productCodes /*, string zonesIds*/)
        {
            var param = new Dictionary<string, object>();

            param.Add("productCode", productCodes);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesByProductCodeResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesByProductCodeResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundlesByProductCode(productCodes/*, zonesIds??null*/);
                        outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPreDefinedBundlesByProductCode");
                      //  return getPreDefinedBundlesResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
               

              
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (getPreDefinedBundlesResponse.Response.Code == 8)
                    return SendResponse(getPreDefinedBundlesResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getPreDefinedBundlesResponse;
                }

            }
        }
    }
    }


