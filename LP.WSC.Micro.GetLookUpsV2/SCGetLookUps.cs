using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetLookUps;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetLookUpsV2
{
    public class SCGetLookUps : ISCGetLookUps, IGetLookUps
    {

        /// <summary>
        ///  get all Countrys
        /// </summary>
        /// <param name="lang">language</param>
        /// <returns></returns>
        public GetCountryResponse GetCountry(string lang)
        {
            var param = new Dictionary<string, object>();
            param.Add("lang", lang);

            var outParam = new Dictionary<string, object>();
            GetCountryResponse boolResult = new GetCountryResponse();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (GetLookUpsOperation subscribePlansOperation = new GetLookUpsOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "GetCountry");

                        return subscribePlansOperation.GetCountry(lang);
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return boolResult;


                }
                catch (UnAuthorizedException e)
                {

                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return boolResult;
                }
            }
        }

        /// <summary>
        /// get change number fee
        /// </summary>
        /// <returns></returns>
        public GetChangeNumberFeesResponse GetChangeNumberFees()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            GetChangeNumberFeesResponse boolResult = new GetChangeNumberFeesResponse();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (GetLookUpsOperation getLookUpsOperation = new GetLookUpsOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "GetChangeNumberFees");
                        return getLookUpsOperation.GetChangeNumberFees();
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return boolResult;


                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return boolResult;
                }
            }
        }

        /// <summary>
        /// get cancellation delivery fee
        /// </summary>
        /// <returns></returns>
        public GetdeliveryCancellationFeesResponse GetDeliveryCancellationFees()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            GetdeliveryCancellationFeesResponse boolResult = new GetdeliveryCancellationFeesResponse();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (GetLookUpsOperation getLookUpsOperation = new GetLookUpsOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "GetDeliveryCancellationFees");
                        return getLookUpsOperation.GetDeliveryCancellationFees();
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return boolResult;
                }
            }
        }
        /// <summary>
        /// get server datetime
        /// </summary>
        /// <returns></returns>
        public GetCurrentDateTimeResponse GetCurrentDateTime()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            GetCurrentDateTimeResponse getCurrentDateTimeResponse = new GetCurrentDateTimeResponse();
            using (Audit audit = new Audit(param, () => getCurrentDateTimeResponse))
            {
                try
                {
                    using (GetLookUpsOperation getLookUpsOperation = new GetLookUpsOperation())
                    {

                        getCurrentDateTimeResponse = getLookUpsOperation.GetCurrentDateTime();
                        outParam.Add("getCurrentDateTimeResponse", getCurrentDateTimeResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetCurrentDateTime");
                        return getCurrentDateTimeResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return getCurrentDateTimeResponse;
                }
                catch (UnAuthorizedException e)
                {
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return getCurrentDateTimeResponse;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return getCurrentDateTimeResponse;
                }
                catch (FaultException ex)
                {
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return getCurrentDateTimeResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return getCurrentDateTimeResponse;
                }
            }
        }
    }
}