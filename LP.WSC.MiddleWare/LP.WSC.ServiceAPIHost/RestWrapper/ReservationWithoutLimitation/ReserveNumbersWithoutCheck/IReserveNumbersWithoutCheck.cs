using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbersWithoutCheck;

namespace LP.WSC.ServiceAPIHost.RestWrapper.ReserveNumbersWithoutCheck
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ReserveNumbersWithoutCheck/V1")]
    public interface IReserveNumbersWithoutCheck
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
           ResponseFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ReservationWithoutCheck?MSISDN={MSISDN}")]
        ReservationResponse ReservationWithoutCheck(string MSISDN);

        //[OperationContract()]
        //[WebInvoke(Method = "GET",
        //   ResponseFormat = WebMessageFormat.Json,
        //   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ExtendReservationsWithoutCheck?Email={MSISDN}&Key={ExtendDays}")]
        //booleanResult ExtendReservationsWithoutCheck(string MSISDN, int ExtendDays);

    }
}
