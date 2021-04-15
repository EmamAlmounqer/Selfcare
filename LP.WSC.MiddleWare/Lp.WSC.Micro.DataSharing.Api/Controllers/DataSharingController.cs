using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.DataSharing;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace Lp.WSC.Micro.DataSharing.Api.Controllers
{
    [RoutePrefix("")]
    public class DataSharingController : ApiControllerMaster
    {
        [Route("Summary")]
        [HttpGet]
        public PlanShareSummaryResponse Summary(string MSISDN, string Type)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Type", Type);


            var outParam = new Dictionary<string, object>();
            PlanShareSummaryResponse returnParam = new PlanShareSummaryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    //using (ChangePlansOperation subscribePlansOperation = new ChangePlansOperation())
                    //{

                    //    boolResult = subscribePlansOperation.ChangePlan(MSISDN, newID, PromotionCodes);

                    returnParam.TotalPlan = 26843545600;
                    returnParam.Unit = "Data";
                    returnParam.Used = 2469606195;
                    returnParam.MaxAllowedLimit = 10737418240;
                    returnParam.ActiveSharings = new List<ActiveSharingObj>()
                    {
                        new ActiveSharingObj()
                        {
                          Type= "DATA",
                          Limit=2147483648,
                          Used= 536870912,
                          MSISDN= "966receiver",
                          Requests= null
                        },
                        new ActiveSharingObj()
                        {
                          Type= "DATA",
                          Limit=5368709120,
                          Used= 1342177280,
                          MSISDN= "966receiver",
                          Requests=new List<string>(){ "AskingForMorData" }
                        }

                    };
                    returnParam.InactiveSharings = new List<InactiveSharingsObj>()
                    {
                        new InactiveSharingsObj()
                        {
                            MSISDN= "966child1",
                            Type= "DATA",
                            Eligilbity= new EligilbityObj()
                            {
                                IsEligible=false,
                                IneligibilityReasons=new List<IneligibilityReasonsObj>()
                                {
                                    new IneligibilityReasonsObj()
                                    {
                                         Action="ManagePlan",
                                         Key="NoActivePlan",

                                    },
                                    new IneligibilityReasonsObj()
                                    {
                                         Action="Notificaiton",
                                         Key="AlreadyWithSharedData",
                                    }
                                }
                            }

                        },
                        new InactiveSharingsObj()
                        {
                             MSISDN= "966child1",
                            Type= "DATA",
                            Eligilbity= new EligilbityObj()
                            {
                                IsEligible=true,
                                IneligibilityReasons=null

                            }
                        }
                    };
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "PlanShareSummary");
                    returnParam.Response.Code = 8;
                    // return boolResult;
                    //}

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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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

        [Route("Update")]
        [HttpPost]
        public List<PlanShareUpdateResponse> Update(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();
            List<PlanShareUpdateResponse> returnParam = new List<PlanShareUpdateResponse>();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                ResponseResult ListResult = new ResponseResult();
                try
                {
                    //using (ChangePlansOperation subscribePlansOperation = new ChangePlansOperation())
                    //{

                    //    boolResult = subscribePlansOperation.ChangePlan(MSISDN, newID, PromotionCodes);

                    returnParam.Add(new PlanShareUpdateResponse()
                    {
                        MSISDN = "966child1",
                        Type = "DATA",
                        Limit = 3221225472
                    });
                    returnParam.Add(new PlanShareUpdateResponse()
                    {
                        MSISDN = "966dad",
                        Type = "DATA",
                        Limit = 5368709120
                    });
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "PlanShareUpdate");
                    return returnParam;
                    // return boolResult;
                    //}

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

        [Route("RequestMoreData")]
        [HttpPost]
        public RequestMoreDataResponse RequestMoreData(string MSISDN, string CustomerMSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("CustomerMSISDN", CustomerMSISDN);


            var outParam = new Dictionary<string, object>();
            RequestMoreDataResponse returnParam = new RequestMoreDataResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    //using (ChangePlansOperation subscribePlansOperation = new ChangePlansOperation())
                    //{

                    //    boolResult = subscribePlansOperation.ChangePlan(MSISDN, newID, PromotionCodes);

                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "RequestMoreData");
                    returnParam.Response.Code = 8;
                    // return boolResult;
                    //}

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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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

        [Route("NotifyUserToAddPlan")]
        [HttpPost]
        public NotifyUserToAddPlanResponse NotifyUserToAddPlan(string MSISDN, string UserMSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("UserMSISDN", UserMSISDN);


            var outParam = new Dictionary<string, object>();
            NotifyUserToAddPlanResponse returnParam = new NotifyUserToAddPlanResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    //using (ChangePlansOperation subscribePlansOperation = new ChangePlansOperation())
                    //{

                    //    boolResult = subscribePlansOperation.ChangePlan(MSISDN, newID, PromotionCodes);

                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "NotifyUserToAddPlan");
                    returnParam.Response.Code = 8;
                    // return boolResult;
                    //}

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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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
