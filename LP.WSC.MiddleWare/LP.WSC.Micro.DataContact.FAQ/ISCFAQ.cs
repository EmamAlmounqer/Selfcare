using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.FAQ
{
    [ServiceContract]
    public interface ISCFAQ
    {
        [OperationContract]
        CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code);
    }
    [ServiceContract]
    public interface ISCFAQ_V2
    {
        [OperationContract]
        CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code, string appversion, string devicemodel, string deviceosversion);
        [OperationContract]
        ReportCoverageIssueResult ReportCoverageIssue(string locationType, string problemDescription, string notes, double longitude, double latitude);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/FAQ/V2")]
    public interface IFAQ_V2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CreateTroubleTicket?email={email}&description={description}&code={code}&appversion={appversion}&devicemodel={devicemodel}&deviceosversion={deviceosversion}")]
        CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code, string appversion, string devicemodel, string deviceosversion);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ReportCoverageIssue?locationType={locationType}&problemDescription={problemDescription}&notes={notes}&longitude={longitude}&latitude={latitude}")]
        ReportCoverageIssueResult ReportCoverageIssue(string locationType, string problemDescription, string notes, double longitude, double latitude);
    }
}
