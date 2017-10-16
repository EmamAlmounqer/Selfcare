using LP.WSC.Micro.DataContract.NBO.CancelCommitReservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.CancelCommitReservation
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelCommitReservation/V1")]
    public interface ICancelCommitReservation
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelCommitReservation?bookingCode={bookingCode}")]
        booleanResult CancelCommitReservation(string bookingCode);
    }
}
