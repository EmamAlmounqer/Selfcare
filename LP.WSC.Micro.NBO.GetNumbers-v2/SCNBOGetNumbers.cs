using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.NBO.GetNumbersV2;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.GetNumbersV2
{
    public class SCNBOGetNumbers : ISCNBOGetNumbersV2, IGetNumbersV2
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
        public SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, string vanityLevelIDs, bool containClosetNumbers = false)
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
                        returnParam= opration.SearchNumber(searchPattern, MNCCode, pageNumber, pageSize, vanityLevelIDs, containClosetNumbers);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SearchNumber");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;

                }
                catch (UnAuthorizedException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;

                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

     
    }
}