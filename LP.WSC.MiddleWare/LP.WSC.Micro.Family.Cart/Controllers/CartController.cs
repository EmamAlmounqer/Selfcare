using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.Cart;

namespace LP.WSC.Micro.Family.Cart.Controllers
{
    public class CartController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-29, "General error.")]
        #endregion
        [Route("Summary")]
        [HttpGet]
        public CartSummary Summary()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            CartSummary returnParam = new CartSummary();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CartOperation opration = new CartOperation())
                    {

                        //                returnParam = new CartSummary
                        //                {
                        //                    Payment = new CartTotal
                        //                    {
                        //                        PaymnetAmount = 3240,
                        //                        VatAmount = 162,
                        //                        TotalVatIncluded = 3402,

                        //                    },
                        //                    SimCards = new List<FamilySimCard> {
                        //                        new FamilySimCard {
                        //                            Name = "Athena",
                        //                            MSISDN = "966575564488",
                        //                            BookingCode="5V5EY2MJEY",
                        //                            NumberPrice = 1000,
                        //                            Allowance = 1240,
                        //                            total =2240,
                        //                            IsMonthlyTopup=false,
                        //                            VanityId = 3,


                        //},
                        //                        new FamilySimCard {
                        //                            Name = "Sameera",
                        //                            MSISDN = "966575561645",
                        //                            BookingCode="WC3CCEQNRY",
                        //                            NumberPrice = 0,
                        //                            Allowance = 1000,
                        //                            total =1000,
                        //                            IsMonthlyTopup=false,
                        //                            VanityId = 1,

                        //                        }
                        //                    },
                        //                    Response = new ResponseResult { Code = 8, IsSuccess = true }
                        //                };
                        returnParam = opration.Summary();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CartSummary");
                        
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
