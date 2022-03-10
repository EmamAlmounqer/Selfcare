using LP.WSC.Micro.DataContact.Connect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Connect
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Connect/V1")]
  public  interface IConnect
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Connect?UserName={UserName}&Password={Password}")]
        ServicesLoginData Connect(string UserName, string Password);
    }
}
