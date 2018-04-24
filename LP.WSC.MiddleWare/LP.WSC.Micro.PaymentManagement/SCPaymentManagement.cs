using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.PaymentManagement;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.PaymentManagement
{
    public class SCPaymentManagement : ISCPaymentManagement, IPaymentManagement
    {
       

        public ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status)
        {
            var param = new Dictionary<string, object>();
            param.Add("orderId", orderId);
            param.Add("status", status);
            var outParam = new Dictionary<string, object>();

            #pragma warning disable CS0219 // Variable is assigned but its value is never used
            Core.General.ResponseResult returnParam = null;
            #pragma warning restore CS0219 // Variable is assigned but its value is never used

            ConfirmOnlinePaymentTransactionResult boolResult = new ConfirmOnlinePaymentTransactionResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
                    {

                        boolResult = subscribePlansOperation.ConfirmOnlinePaymentTransaction(orderId, status);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmOnlinePaymentTransaction");
                        return boolResult;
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

        public PaymentTransactionByOrderIDResult GetPaymentTransactionByOrderID(string orderID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "orderID", orderID } };
            PaymentTransactionByOrderIDResult returnParam = new PaymentTransactionByOrderIDResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentManagementOperation opration = new PaymentManagementOperation())
                    {
                        returnParam = opration.GetPaymentTransactionByOrderID(orderID);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionByOrderID");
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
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


        public PaymentTransactionResult GetPendingPayments(int serviceType)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "serviceType", serviceType }  };
            PaymentTransactionResult returnParam = new PaymentTransactionResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentManagementOperation opration = new PaymentManagementOperation())
                    {
                        returnParam = opration.GetPendingPayments(serviceType);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPendingPayments");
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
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

        public RetryPaymentResponse RetryPayment(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            RetryPaymentResponse returnParam = new RetryPaymentResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentManagementOperation opration = new PaymentManagementOperation())
                    {
                        returnParam = opration.RetryPayment(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RetryPayment");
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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException )
                {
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

        public SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransactionOnlinePayment(string planIds, string MSISDN, string CVV, int transactionType, bool skipPendingPaymentCheck)
        {

            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("planIds", planIds);
            param.Add("CVV", CVV);
            param.Add("transactionType", transactionType);
            param.Add("skipPendingPaymentCheck", skipPendingPaymentCheck);
            var outParam = new Dictionary<string, object>();

            Core.General.ResponseResult returnParam = new ResponseResult();

            SubmitPlanTransactionOnlinePaymentResult boolResult = new SubmitPlanTransactionOnlinePaymentResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (PaymentManagementOperation subscribePlansOperation = new PaymentManagementOperation())
                    {
                        
                        
                        boolResult = subscribePlansOperation.SubmitPlanTransactionOnlinePayment(planIds, MSISDN, CVV, transactionType, skipPendingPaymentCheck);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "SubmitPlanTransactionOnlinePayment");
                        return boolResult;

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

    }
}