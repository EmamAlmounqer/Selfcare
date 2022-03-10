
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.ChangeNumber
{
    [ServiceContract]
    public interface ISCChangeNumber
    {
        [OperationContract]
        booleanResult ChangeNumber(string oldnumber, string newnumber);


        [OperationContract]
        booleanResult MNPChangeNumber(string oldnumber, string externalNumber, int @operator, Signature signature);


        [OperationContract]
        IsCustomerAllowedToChangeNumberResponse IsCustomerAllowedToChangeNumber(string MSISDN);

        [OperationContract]
        ChangeNumberOnlinePaymentResponse ChangeNumberOnlinePayment(string oldMSISDN, string newMSISDN, string CVV);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ChangeNumber/V1")]
    public interface IChangeNumber
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ChangeNumber?oldnumber={oldnumber}&newnumber={newnumber}")]
        booleanResult ChangeNumber(string oldnumber, string newnumber);

        [OperationContract()]
        [WebInvoke(Method = "POST",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "MNPChangeNumber?oldnumber={oldnumber}&externalNumber={externalNumber}&operator={operator}")]
        booleanResult MNPChangeNumber(string oldnumber, string externalNumber, int @operator, Signature signature);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "IsCustomerAllowedToChangeNumber?MSISDN={MSISDN}")]
        IsCustomerAllowedToChangeNumberResponse IsCustomerAllowedToChangeNumber(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ChangeNumberOnlinePayment?oldMSISDN={oldMSISDN}&newMSISDN={newMSISDN}&CVV={CVV}")]
        ChangeNumberOnlinePaymentResponse ChangeNumberOnlinePayment(string oldMSISDN, string newMSISDN, string CVV);
}

}
