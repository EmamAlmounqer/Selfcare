using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.BusinessSettings
{
    [ServiceContract]
    public interface ISCBusinessSettings
    {

        [OperationContract]
        SettingsResponse GetBusinessConfiguration();

    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Settings/V1")]
   public interface IBusinessSettings
    {
        [OperationContract]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetBusinessConfiguration")]
        SettingsResponse GetBusinessConfiguration();
    }
}
