using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.PaymentHistory
{
    public class SCPaymentHistory : ISCPaymentHistoryV2, IPaymentHistoryV2
    {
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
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


    }
}