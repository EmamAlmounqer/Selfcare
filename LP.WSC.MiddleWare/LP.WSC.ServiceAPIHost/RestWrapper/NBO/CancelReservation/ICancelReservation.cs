using LP.WSC.Micro.DataContract.NBO.CancelReservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.CancelReservation
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelReservation/V1")]
    public interface ICancelReservation
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelReservation?MSISDN={MSISDN}")]
        booleanResult CancelReservation(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelReservation/V2")]
    public interface ICancelReservationV2
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelReservation?MSISDN={MSISDN}")]
        booleanResult CancelReservation(string MSISDN);
    }
}
