using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;

using LP.WSC.Micro.DataContact.WebComplaints;
using VMSA.Common.AuditLog;
using LP.WSC.DataAccess;
using System.Web.UI.WebControls;

namespace LP.WSC.Micro.WebComplaints.API.v2.Controllers
{
    [RoutePrefix("")]
    public class WebComplaintsController : ApiControllerMaster
    {


        #region API Validation MSG       
        [APIResponse(-8002, "Invalid MSISDN.")]
        #endregion
        [Route("GetCategoires")]
        [HttpGet]
        public List<CategoiresResponse> GetCategoires(string MSISDN)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { {"MSISDN", MSISDN }};
            ResponseResult ListResult = new ResponseResult();

            List<CategoiresResponse> returnParam = new List<CategoiresResponse>();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WebComplaintsOperation opration = new WebComplaintsOperation())
                    {
                        returnParam = opration.GetCategoires(MSISDN, out ListResult);
                        outParam.Add("ListResult", ListResult);
                        audit.NotifyOutputParameters(outParam, "", "GetCategoiresV2");
                        //returnParam = new List<CategoiresResponse>()
                        //{
                        //    new CategoiresResponse()
                        //    {
                        //        Id="1",
                        //        Category="Service",
                        //        SubCategory=new List<SubCategory>()
                        //        {
                        //            new SubCategory()
                        //            {
                        //                 Id="1",
                        //                 Category="Data",
                        //            },
                        //            new SubCategory()
                        //            {

                        //                 Id="3",
                        //                 Category="RBT",
                        //            },
                        //            new SubCategory()
                        //            {

                        //                 Id="4",
                        //                 Category="SMS",
                        //            }
                        //        },



                        //    },
                        //     new CategoiresResponse()
                        //    {
                        //        Id="2",
                        //        Category="Vouchers",
                        //        SubCategory=new List<SubCategory>()
                        //        {
                        //            new SubCategory()
                        //            {
                        //                 Id="18",
                        //                 Category="Recharge issue",
                        //            },
                        //            new SubCategory()
                        //            {

                        //                 Id="59",
                        //                 Category="validity period",
                        //            },
                        //            new SubCategory()
                        //            {

                        //                 Id="60",
                        //                 Category="damage vouchers",
                        //            }
                        //        },
                        //     }
                        //};

                        //ListResult.Code = 8;
                        //return returnParam;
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
