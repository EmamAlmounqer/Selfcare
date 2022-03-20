using LP.WSC.Micro.DataContract.FAQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.CRM_APIs.FAQ
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/FAQ/V1")]
    interface IFAQ
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CreateTroubleTicket?email={email}&description={description}&code={code}")]
        CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/FAQ/V2")]
    interface IFAQ_V2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CreateTroubleTicket?email={email}&description={description}&code={code}&appversion={appversion}&devicemodel={devicemodel}&deviceosversion={deviceosversion}")]
        CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code, string appversion, string devicemodel, string deviceosversion);

    }
}
