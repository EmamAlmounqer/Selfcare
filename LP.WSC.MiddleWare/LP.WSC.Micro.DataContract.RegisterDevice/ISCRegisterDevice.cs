using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.RegisterDevice
{
    [ServiceContract]
    public interface ISCRegisterDevice
    {
        [OperationContract]
        booleanResult RegisterDevice(string Token);

        [OperationContract]
        booleanResult RevokePushNotificationPermission(string Token);

        [OperationContract]
        UserDevice GetCustomerReferenceAndNotification(string Param, int ID);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/RegisterDevice/V1")]
    public interface IRegisterDevice
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RegisterDevice?Token={Token}")]
        booleanResult RegisterDevice(string Token);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RevokePushNotificationPermission?Token={Token}")]
        booleanResult RevokePushNotificationPermission(string Token);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCustomerReferenceAndNotification?Param={Param}&ID={ID}")]
        UserDevice GetCustomerReferenceAndNotification(string Param, int ID);

    }
}
