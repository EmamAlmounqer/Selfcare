using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.NBO.CommitReservationWithoutCheck;

namespace LP.WSC.ServiceAPIHost.RestWrapper.CommitResrevationWithoutCheck
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CommitResrevationWithoutCheck/V1")]
    public interface ICommitResrevationWithoutCheck
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
           ResponseFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "commitReservationWithoutCheck?bookingCode={bookingCode}")]
        CommitResult commitReservationWithoutCheck(string bookingCode);
    }
}
