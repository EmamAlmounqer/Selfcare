using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts
{
    [ServiceContract]
    public interface IAccountManagment : IHasModelStateService
    {
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        UserAccountHistoryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string quantity, string MSISDN);

     

        //[OperationContract]
        //[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        //UserAccountHistoryResponse GetAccumulativeAccountHistoryByType(DateTime fromDate, DateTime toDate, LP.WSC.DataContracts.eEventType eventType);

        [OperationContract]
        Stream PrintAccountHistoryByType(string fromDate, string toDate, string eventType, string MSISDN ,string lang);


        [OperationContract]
        GetRelatedMSISDNsResponse GetRelatedMSISDNs();

        [OperationContract]
        UserAccountHistoryResponse GetPaymentAccountHistory(string fromDate, string toDate);

        [OperationContract]
        Stream PrintPaymentAccountHistory(string fromDate, string toDate);
    }
}
