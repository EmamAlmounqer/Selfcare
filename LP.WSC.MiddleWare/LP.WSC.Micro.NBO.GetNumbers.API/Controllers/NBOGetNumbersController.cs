using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.NBO.GetNumbersV2;
using System.ServiceModel;
using VMSA.Common.AuditLog;
namespace LP.WSC.Micro.NBO.GetNumbers.API.Controllers
{
    [RoutePrefix("GetNumbers")]
    public class NBOGetNumbersController : ApiControllerMaster
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="searchPattern">search pattern</param>
        /// <param name="MNCCode">97158</param>
        /// <param name="pageSize">count of available numbers you will get</param>
        /// <param name="pageNumber">page number</param>
        /// <param name="containClosetNumbers"></param>
        /// <returns></returns>
        [HttpGet]
        public SearchNumbersWithVanityLevelResponse SearchNumber([FromUri]string searchPattern, [FromUri]string MNCCode, [FromUri]int pageSize, [FromUri]int pageNumber, [FromUri]string vanityLevelIDs, [FromUri]bool containClosetNumbers = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("searchPattern", searchPattern);
            param.Add("pageNumber", pageNumber);
            param.Add("pageSize", pageSize);
            param.Add("vanityLevelIDs", vanityLevelIDs);
            SearchNumbersWithVanityLevelResponse returnParam = new SearchNumbersWithVanityLevelResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (NBOGetNumbersOperation opration = new NBOGetNumbersOperation())
                    {
                        returnParam = opration.SearchNumber(searchPattern, MNCCode, pageNumber, pageSize, vanityLevelIDs, containClosetNumbers);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SearchNumber");
                        // return returnParam;
                          var statusCode = returnParam.ListResult == null || !returnParam.ListResult.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        return SendResponse(returnParam, statusCode);
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //return returnParam;

                    return SendResponse(returnParam, HttpStatusCode.GatewayTimeout);

                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.ProxyAuthenticationRequired);

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
            }
        }


    }
}

