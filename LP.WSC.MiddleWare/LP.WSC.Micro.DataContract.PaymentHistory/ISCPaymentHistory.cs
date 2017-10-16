using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.PaymentHistory
{
      [ServiceContract]
    public interface ISCPaymentHistory
    {
      [OperationContract]
      GetPaymentTransactionsHistoryResponse GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN);
      [OperationContract]
      GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN);

  
    }
}
