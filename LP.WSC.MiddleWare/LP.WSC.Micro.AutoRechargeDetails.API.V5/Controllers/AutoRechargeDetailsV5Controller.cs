using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.AutoRechargeDetails.API.V5.Controllers
{
    [RoutePrefix("")]
    public class AutoRechargeDetailsV5Controller : ApiControllerMaster
    {

     
        [Route("AvailableTopupDenominations")]
        [HttpGet]
        public AvailableTopupDenominationsResponseV2 AvailableTopupDenominations(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            AvailableTopupDenominationsResponseV2 returnParam = new AvailableTopupDenominationsResponseV2();
            WebAPIResponse faildresponse;
            ResponseResult ListResult = new ResponseResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AutoRechargeDetailsOperation opration = new AutoRechargeDetailsOperation())
                    {

                        returnParam = opration.AvailableTopupDenominations(MSISDN, out ListResult);
                        //returnParam.DenominationsTopUp = new List<denominationV2>()
                        //{
                        //    new denominationV2
                        //    {
                        //       Value=10,
                        //       BonusPercentage=0.20m,
                        //       BonusTopup=2,
                        //       WalletTopupTriggerValue=2,


                        //    },
                        //    new denominationV2
                        //    {
                        //       Value=15,
                        //       BonusPercentage=0.20m,
                        //       BonusTopup=3,
                        //       WalletTopupTriggerValue=3,


                        //    },
                        //    new denominationV2
                        //    {
                        //       Value=20,
                        //       BonusPercentage=0.50m,
                        //       BonusTopup=10,
                        //       WalletTopupTriggerValue=10,


                        //    },
                        //    new denominationV2
                        //    {
                        //       Value=30,
                        //       BonusPercentage=0.50m,
                        //       BonusTopup=15,
                        //       WalletTopupTriggerValue=15,


                        //    },
                        //     new denominationV2
                        //    {
                        //       Value=50,
                        //       BonusPercentage=1.0m,
                        //       BonusTopup=50,
                        //       WalletTopupTriggerValue=50,


                        //    },
                        //       new denominationV2
                        //    {
                        //       Value=100,
                        //       BonusPercentage=1.0m,
                        //       BonusTopup=100,
                        //       WalletTopupTriggerValue=100,


                        //    },
                        //};


                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "AvailableTopupDenominations_V2");
                        returnParam.Response.Code = 8;
                        return returnParam;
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


    }
}
