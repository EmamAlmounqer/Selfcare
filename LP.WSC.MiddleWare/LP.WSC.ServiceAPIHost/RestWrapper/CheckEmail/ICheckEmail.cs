using LP.WSC.Micro.DataContact.CheckEmail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.CheckEmail
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CheckEmail/V1")]
    public interface ICheckEmail
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CheckEmail?Email={Email}")]
        CheckEmailResponse CheckEmail(string Email);
    }
}