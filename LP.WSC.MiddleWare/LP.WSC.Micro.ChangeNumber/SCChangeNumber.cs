using LP.Core.Utilities.Logging;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.ChangeNumber;

namespace LP.WSC.Micro.ChangeNumber
{
    public class SCChangeNumber : ISCChangeNumber, IChangeNumber
    {
        public IsCustomerAllowedToChangeNumberResponse IsCustomerAllowedToChangeNumber(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN); 
            var outParam = new Dictionary<string, object>();
            IsCustomerAllowedToChangeNumberResponse boolResult = new IsCustomerAllowedToChangeNumberResponse();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ChangeNumberOperation ChangeNumberOperation = new ChangeNumberOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "IsCustomerAllowedToChangeNumber");
                        return ChangeNumberOperation.IsCustomerAllowedToChangeNumber(MSISDN);
 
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

        public booleanResult ChangeNumber(string oldnumber, string newnumber)
        {
            var param = new Dictionary<string, object>();
            param.Add("oldnumber", oldnumber);
            param.Add("newnumber", newnumber);
            var outParam = new Dictionary<string, object>();
            booleanResult boolResult = new booleanResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ChangeNumberOperation ChangeNumberOperation = new ChangeNumberOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "ChangeNumber");
                        return ChangeNumberOperation.ChangeNumber(oldnumber, newnumber);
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
                    //   boolResult.response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //     boolResult.response.ErrorMessage = ex.Message;

                    return boolResult;//
                }
            }
        }

        public booleanResult MNPChangeNumber(string oldnumber, string externalNumber, int @operator, Signature signature)
        {

            var param = new Dictionary<string, object>();
            param.Add("ExternalNumber", externalNumber);
            param.Add("Operator", @operator);
            param.Add("Signature", signature);
            var outParam = new Dictionary<string, object>();
            booleanResult boolResult = new booleanResult();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ChangeNumberOperation ChangeNumberOperation = new ChangeNumberOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "MNPChangeNumber");
                        return ChangeNumberOperation.MNPChangeNumber(oldnumber, externalNumber, @operator, signature);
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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
                    //   boolResult.response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //     boolResult.response.ErrorMessage = ex.Message;

                    return boolResult;//
                }
            }
        }

        public ChangeNumberOnlinePaymentResponse ChangeNumberOnlinePayment(string oldMSISDN, string newMSISDN, string CVV)
        {
            var param = new Dictionary<string, object>();
            param.Add("oldMSISDN", oldMSISDN);
            param.Add("newMSISDN", newMSISDN);
            param.Add("CVV", CVV);

            var outParam = new Dictionary<string, object>();
            ChangeNumberOnlinePaymentResponse boolResult = new ChangeNumberOnlinePaymentResponse();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (ChangeNumberOperation ChangeNumberOperation = new ChangeNumberOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "ChangeNumberOnlinePayment");
                        return ChangeNumberOperation.ChangeNumberOnlinePayment(oldMSISDN, newMSISDN,CVV);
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
                    //   boolResult.response.ErrorMessage = ex.Message;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //     boolResult.response.ErrorMessage = ex.Message;

                    return boolResult;//
                }
            }
        }


    }
}

