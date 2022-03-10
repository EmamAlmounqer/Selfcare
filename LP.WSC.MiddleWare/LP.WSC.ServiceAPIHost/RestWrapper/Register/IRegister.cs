using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Register
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Register/V1")]
   public interface IRegister
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
           ResponseFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmRegistrationEmail?Email={Email}&Key={Key}")]
        booleanResult ConfirmRegistrationEmail(string Email, string Key);
    }
}
