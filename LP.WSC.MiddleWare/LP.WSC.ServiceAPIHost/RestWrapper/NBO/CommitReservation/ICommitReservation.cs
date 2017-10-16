using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.NBO.CommitReservation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.CommitReservation
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CommitReservation/V1")]
    public interface ICommitReservation
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
                   ResponseFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CommitReservation?bookingCode={bookingCode}")]
        CommitResult CommitReservation(string bookingCode);


        //[OperationContract()]
        //[WebInvoke(Method = "GET",
        //ResponseFormat = WebMessageFormat.Json,
        //BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmCommitReservation?orderId={orderId}&status={status}")]
        //LP.WSC.Micro.DataContract.NBO.CommitReservation.booleanResult ConfirmCommitReservation(string orderId, string status);

        [OperationContract()]
        [WebInvoke(Method = "GET",
                   ResponseFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "commitReservationForMNP?bookingCode={bookingCode}&externalNumber={externalNumber}&Operator={Operator}")]
        CommitResult commitReservationForMNP(string bookingCode, string externalNumber, int Operator);
    }
}
