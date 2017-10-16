using LP.WSC.Micro.DataContract.UpdateEmail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;

namespace LP.WSC.ServiceAPIHost.RestWrapper.UpdateEmail
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/UpdateEmail/V1")]
    interface IUpdateEmail
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "UpdateEmailRequest?newEmail={newEmail}")]
        booleanResult UpdateEmailRequest(string newEmail);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmUpdateEmail?code={code}&oldEmail={ oldEmail}")]
        booleanResult ConfirmUpdateEmail(string code,string oldEmail);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelEmailRequest?newEmail={newEmail}")]
        booleanResult CancelEmailRequest(string newEmail);
    }
}
