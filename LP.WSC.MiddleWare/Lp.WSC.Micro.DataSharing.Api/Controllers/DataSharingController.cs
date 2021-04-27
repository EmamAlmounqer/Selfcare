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
        public PlanShareSummaryResponse Summary(string MSISDN, string ServiceType)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Type", ServiceType);


            var outParam = new Dictionary<string, object>();
            PlanShareSummaryResponse returnParam = new PlanShareSummaryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {

                    //    returnParam.TotalPlan = 26843545600;
                    //    returnParam.Unit = "bytes";
                    //    returnParam.Used = 2469606195;
                    //    returnParam.MaxAllowedLimit = 10737418240;
                    //    returnParam.MaxAllowedConsumers = 5;
                    //    returnParam.ActiveSharings = new List<ActiveSharingObj>()
                    //    {
                    //        new ActiveSharingObj()
                    //        {
                    //          Type= "Data",
                    //          Limit=2147483648,
                    //          Used= 536870912,
                    //          MSISDN= "966receiver",
                    //          Requests= null,
                    //          PlanShareId=10011,
                    //          Relation="Family",
                    //          AvatarName=null,
                    //          Name="Family1"
                    //        },
                    //        new ActiveSharingObj()
                    //        {
                    //          Type= "Data",
                    //          Limit=5368709120,
                    //          Used= 1342177280,
                    //          MSISDN= "966receiver",
                    //          Requests=new List<string>(){ "AskingForMorData" },
                    //          PlanShareId=10012,
                    //          Relation="Friends",
                    //          AvatarName=null,
                    //          Name="Friends1"
                    //        }

                    //    };
                    //    returnParam.InactiveSharings = new List<InactiveSharingsObj>()
                    //    {
                    //        new InactiveSharingsObj()
                    //        {
                    //            MSISDN= "966child1",
                    //            Type= "Data",
                    //            Relation="Friends",
                    //             AvatarName=null,
                    //              Name="Friends2",
                    //            Eligilbity= new EligilbityObj()
                    //            {
                    //                IsEligible=false,
                    //                IneligibilityReasons=new List<IneligibilityReasonsObj>()
                    //                {
                    //                    new IneligibilityReasonsObj()
                    //                    {
                    //                         Action="ManagePlan",
                    //                         Key="NoActivePlan",

                    //                    },
                    //                    new IneligibilityReasonsObj()
                    //                    {
                    //                         Action="Notificaiton",
                    //                         Key="AlreadyWithSharedData",
                    //                    },
                    //                     new IneligibilityReasonsObj()
                    //                    {
                    //                         Action="",
                    //                         Key="ProductNotAllowed",
                    //                    },
                    //                      new IneligibilityReasonsObj()
                    //                    {
                    //                         Action="",
                    //                         Key="NotActive",
                    //                    },
                    //                      new IneligibilityReasonsObj()
                    //                    {
                    //                         Action="",
                    //                         Key="LeftByConsumer",
                    //                    }
                    //                }
                    //            }

                    //        },
                    //        new InactiveSharingsObj()
                    //        {
                    //            MSISDN= "966child1",
                    //            Type= "Data",
                    //            Relation="Friends",
                    //            AvatarName=null,
                    //            Name="Friends3",
                    //            Eligilbity= new EligilbityObj()
                    //            {
                    //                IsEligible=true,
                    //                IneligibilityReasons=null,
                    //                Warnings=new List<WarningsObj>()
                    //                {
                    //                    new WarningsObj()
                    //                    {
                    //                         Key="MaxLimitReached",
                    //                         Action=""
                    //                    }

                    //                }


                    //            }
                    //        }
                    //    };
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {

                        returnParam = dataShareOperation.Summary(MSISDN, ServiceType);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PlanShareSummary");
                        // returnParam.Response.Code = 8;
                        // return boolResult;
                        //}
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
        public PlanShareUpdateResponse Update(string MSISDN, List<PlanShareUpdateRequest> planShareDetails)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();
            PlanShareUpdateResponse returnParam = new PlanShareUpdateResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                // ResponseResult ListResult = new ResponseResult();
                try
                {
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {

                        returnParam = dataShareOperation.Update(MSISDN, planShareDetails);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PlanShareUpdate");
                        // returnParam.Response.Code = 8;

                        // return boolResult;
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
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {

                        returnParam = dataShareOperation.RequestMoreData(MSISDN, CustomerMSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RequestMoreData");
                    }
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


        [Route("Delete")]
        [HttpDelete]
        public DeletePlanShareResponse Delete(string MSISDN, int? PlanShareId = 0)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("PlanShareId", PlanShareId);


            var outParam = new Dictionary<string, object>();
            DeletePlanShareResponse returnParam = new DeletePlanShareResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    //using (DataShareOperation dataShareOperation = new DataShareOperation())
                    //{

                    //    returnParam = dataShareOperation.Delete(MSISDN, PlanShareId);

                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DeletePlanShare");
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


        [Route("MainNumber")]
        [HttpPost]
        public MainNumberResponse MainNumber(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);

            var outParam = new Dictionary<string, object>();
            MainNumberResponse returnParam = new MainNumberResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {

                        // returnParam = dataShareOperation.RequestMoreData(MSISDN, CustomerMSISDN);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PlanShareMainNumber");
                        returnParam.Eligilbity = new EligilbityObj()
                        {
                            IsEligible = true,
                            IneligibilityReasons = null,
                            Warnings = new List<WarningsObj>()
                            {
                                new WarningsObj()
                                {
                                      Key = "MaxLimitReached",
                                      Action = ""
                                }

                            }

                        };
                        returnParam.Response.Code = 8;
                    }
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


        [Route("Consumer")]
        [HttpGet]
        public PlanShareConsumerResponse Consumer(string MSISDN, string ServiceType)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Type", ServiceType);


            var outParam = new Dictionary<string, object>();
            PlanShareConsumerResponse returnParam = new PlanShareConsumerResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    //using (DataShareOperation dataShareOperation = new DataShareOperation())
                    //{

                    //    returnParam = dataShareOperation.Consumer(MSISDN, ServiceType);
                    returnParam.SharedPlanDetails = new SharedPlanDetailsObj();
                    returnParam.SharedPlanDetails.Available = 1073741824;
                    returnParam.SharedPlanDetails.Limit = 3221225472;
                    returnParam.SharedPlanDetails.MaxAllowedLimit = 10737418240;
                    returnParam.SharedPlanDetails.MSISDN = "966receiver";
                    returnParam.SharedPlanDetails.PlanShareId = 10011;
                    returnParam.SharedPlanDetails.SharedFrom = "966sharer";
                    returnParam.SharedPlanDetails.Unit = "Byte";
                    returnParam.SharedPlanDetails.Type = "DATA";
                    returnParam.SharedPlanDetails.Used = 1073741824;


                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "PlanShareConsumer");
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



