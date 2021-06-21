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

                    //returnParam.TotalPlan = 26843545600;
                    //returnParam.Unit = "bytes";
                    //returnParam.Used = 2469606195;
                    //returnParam.MaxAllowedLimit = 10737418240;
                    //returnParam.MaxAllowedConsumers = 5;
                    //returnParam.ActiveSharings = new List<ActiveSharingObj>()
                    //    {
                    //        new ActiveSharingObj()
                    //        {
                    //          Type= "Data",
                    //          Limit=2147483648,
                    //          Used= 536870912,
                    //          Available=1073741824,
                    //          MSISDN= "966receiver",
                    //          Requests= null,
                    //          PlanShareId=10011,
                    //          Relation="Family",
                    //          AvatarName=null,
                    //          Name="Family1",
                    //          IsSuspended=false,
                    //          NextCycleShareAction=null

                    //        },
                    //        new ActiveSharingObj()
                    //        {
                    //          Type= "Data",
                    //          Limit=5368709120,
                    //          Used= 1342177280,
                    //          Available=1073741824,
                    //          MSISDN= "966receiver",
                    //          Requests=new List<string>(){ "AskingForMorData" },
                    //          PlanShareId=10012,
                    //          Relation="Friends",
                    //          AvatarName=null,
                    //          Name="Friends1",
                    //          IsSuspended=false,
                    //          NextCycleShareAction =  new NextCycleShareActionObj()
                    //              {
                    //                  Action="Downgrade",
                    //                  Amount=1073741824
                    //              }




                    //        },
                    //         new ActiveSharingObj()
                    //        {
                    //          Type= "Data",
                    //          Limit=5368709120,
                    //          Used= 1342177280,
                    //          Available=1073741824,
                    //          MSISDN= "966receiver",
                    //          Requests=new List<string>(){ "AskingForMorData" },
                    //          PlanShareId=10012,
                    //          Relation="Friends",
                    //          AvatarName=null,
                    //          Name="",
                    //          IsSuspended=true,
                    //          NextCycleShareAction =  new NextCycleShareActionObj()
                    //              {
                    //                  Action="Suspend",
                    //                  Amount=0
                    //              }




                    //        }

                    //    };
                    //returnParam.InactiveSharings = new List<InactiveSharingsObj>()
                    //    {
                    //        new InactiveSharingsObj()
                    //        {
                    //            MSISDN= "966child1",
                    //            Type= "Data",
                    //            Relation="Friends",
                    //            AvatarName=null,
                    //            Name="Friends2",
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
                    //                    },
                    //                       new IneligibilityReasonsObj()
                    //                    {
                    //                         Action="",
                    //                         Key="ExceedTotalSharingLimit",
                    //                    },
                    //                        new IneligibilityReasonsObj()
                    //                    {
                    //                         Action="",
                    //                         Key="ExceedMaxNumberOfConsumers",
                    //                    }
                    //                },
                    //                Warnings=null
                    //            },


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
                    //returnParam.RemovedSharings = new List<RemovedSharingsObj>()
                    //{
                    //    new RemovedSharingsObj()
                    //    {
                    //        MSISDN="966friend3",
                    //        Type="DATA",
                    //        Limit=5368709120,
                    //        Unit="Byte",
                    //        Used=1342177280,
                    //        RemoveDate="20210607T123122"


                    //    },
                    //    new RemovedSharingsObj()
                    //    {
                    //        MSISDN="966friend4",
                    //        Type="DATA",
                    //        Limit=1073741824,
                    //        Unit="Byte",
                    //        Used=1073741824,
                    //        RemoveDate="20210607T123122"


                    //    }
                    //};




                    //returnParam.Response.Code = 8;
                    //return returnParam;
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
            param.Add("planShareDetails", planShareDetails);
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
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {
                        returnParam = dataShareOperation.NotifyUserToAddPlan(MSISDN, UserMSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "NotifyUserToAddPlan");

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
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {

                        returnParam = dataShareOperation.Delete(MSISDN, PlanShareId ?? 0);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "DeletePlanShare");
                      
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

                        returnParam = dataShareOperation.MainNumber(MSISDN);

                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PlanShareMainNumber");
                        //returnParam.Eligilbity = new EligilbityObj()
                        //{
                        //    IsEligible = true,
                        //    IneligibilityReasons = null,
                        //    Warnings = new List<WarningsObj>()
                        //    {
                        //        new WarningsObj()
                        //        {
                        //              Key = "MaxLimitReached",
                        //              Action = ""
                        //        }

                        //    }

                        //};
                        //returnParam.Response.Code = 8;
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
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {

                        returnParam = dataShareOperation.Consumer(MSISDN, ServiceType);
                        //returnParam.SharedPlanDetails = new SharedPlanDetailsObj();
                        //returnParam.SharedPlanDetails.Available = 1073741824;
                        //returnParam.SharedPlanDetails.Limit = 3221225472;
                        //returnParam.SharedPlanDetails.MaxAllowedLimit = 10737418240;
                        //returnParam.SharedPlanDetails.MSISDN = "966receiver";
                        //returnParam.SharedPlanDetails.PlanShareId = 10011;
                        //returnParam.SharedPlanDetails.SharedFrom = "966sharer";
                        //returnParam.SharedPlanDetails.Unit = "Byte";
                        //returnParam.SharedPlanDetails.Type = "DATA";
                        //returnParam.SharedPlanDetails.Used = 1073741824;


                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PlanShareConsumer");
                        //returnParam.Response.Code = 8;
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

        [Route("Status")]
        [HttpGet]
        public PlanShareStatusResponse Status(string MSISDN, string ServiceType)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("ServiceType", ServiceType);


            var outParam = new Dictionary<string, object>();
            PlanShareStatusResponse returnParam = new PlanShareStatusResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (DataShareOperation dataShareOperation = new DataShareOperation())
                    {
                        //returnParam.IsPlanShared = true;
                        //returnParam.TotalSharingAmounts = 5368709120;
                        //returnParam.Unit = "Byte";
                        //returnParam.ActiveSharingCount = 3;

                        //outParam.Add("returnParam", returnParam);
                        //audit.NotifyOutputParameters(outParam, "", "PlanShareStatus");
                        //returnParam.Response.Code = 8;
                        //return returnParam;


                        returnParam = dataShareOperation.Status(MSISDN, ServiceType);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PlanShareStatus");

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
    }
}



