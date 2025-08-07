using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.FraudManagement;
using VMSA.Common.AuditLog;
using LP.WSC.DataAccess;
using System.Web.UI.WebControls;
using System.IO;

namespace LP.WSC.Micro.FraudManagement.API.v2.Controllers
{

    [RoutePrefix("")]
    public class FraudManagementController : ApiControllerMaster
    {


        [Route("Lookups")]
        [HttpGet]
        public List<GetLookupsV2Response> GetLookups()
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            ResponseResult ListResult = new ResponseResult();

            List<GetLookupsV2Response> returnParam = new List<GetLookupsV2Response>();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FraudManagmaentoperation opration = new FraudManagmaentoperation())
                    {
                        returnParam = opration.GetLookups(out ListResult);
                        outParam.Add("ListResult", ListResult);
                        audit.NotifyOutputParameters(outParam, "", "FMGetLookupsv2");

                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ListResult = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    ListResult = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    ListResult = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (ListResult.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        [Route("InsertFraud")]
        [APIResponse(-1001, "Data validation error.")]
        [APIResponse(-97, "The session has been logged off or has expired.")]
        [APIResponse(-999, "LoginIdExpired")]
        [APIResponse(-29, "General error.")]
        [HttpPost]
        public InsertFraudResult InsertFraud(string ReportingMSISDN, string ReportedMSISDN, string UserName, int FraudRequestTypeID, int SubTypeID, string Notes, string OTP)
        {
           

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
                { "ReportingMSISDN", ReportingMSISDN },
                { "ReportedMSISDN", ReportedMSISDN },
                { "UserName", UserName },
                { "FraudRequestTypeID", FraudRequestTypeID },
                { "fraudSubTypeID", SubTypeID },
                { "Notes", Notes },
                { "OTP", OTP } };



            InsertFraudResult returnParam = new InsertFraudResult();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FraudManagmaentoperation opration = new FraudManagmaentoperation())
                    {
                        returnParam = opration.InsertFraud(ReportingMSISDN, ReportedMSISDN, UserName, FraudRequestTypeID, SubTypeID, Notes, OTP);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "InsertFraudv2");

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



        [Route("SubmitFraudSurveyFeedback")]
        [HttpPost]
        public booleanResult SubmitFraudSurveyFeedback(string ServiceRating, string ServiceFeedback, string OperatorTCN)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            ResponseResult ListResult = new ResponseResult();

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FraudManagmaentoperation opration = new FraudManagmaentoperation())
                    {
                        returnParam = opration.SubmitFraudSurveyFeedback(ServiceRating, ServiceFeedback, OperatorTCN);
                        outParam.Add("ListResult", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SubmitFraudSurveyFeedback");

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

        [Route("test")]
        [HttpGet]
        public int test() 
        {
            return 2 + 2;
        }
    }
}
