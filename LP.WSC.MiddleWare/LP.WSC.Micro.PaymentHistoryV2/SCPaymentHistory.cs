using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.PaymentHistoryV2
{
    public class SCPaymentHistory : ISCPaymentHistoryV3, IPaymentHistoryV3
    {
        /// <summary>
        ///  to get payment transactions history
        /// </summary>
        /// <param name="fromDate">form date</param>
        /// <param name="toDate">to date</param>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        public PaymentTransactionsLogs GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "fromDate", fromDate }, { "toDate", toDate }, { "MSISDN", MSISDN } };
            PaymentTransactionsLogs returnParam = new PaymentTransactionsLogs();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentHistoryOperation opration = new PaymentHistoryOperation())
                    {
                        returnParam = opration._GetPaymentTransactionsHistory(fromDate, toDate,MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetPaymentTransactionsHistory");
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
        /// <summary>
        /// to get the transactions that affect the spending limit
        /// </summary>
        /// <param name="fromDate">from date</param>
        /// <param name="toDate">to date</param>
        /// <param name="MSISDN">phone number</param>
        /// <returns></returns>
        public GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "fromDate", fromDate }, { "toDate", toDate }, { "MSISDN", MSISDN } };
            GetSpendingTransactionResponse returnParam = new GetSpendingTransactionResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PaymentHistoryOperation opration = new PaymentHistoryOperation())
                    {
                        returnParam = opration.GetSpendingTransactions(fromDate, toDate, MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetSpendingTransactions");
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


    }
}