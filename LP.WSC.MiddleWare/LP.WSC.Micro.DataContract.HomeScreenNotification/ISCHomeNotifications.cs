using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.HomeNotifications
{
    [ServiceContract]
    public interface ISCHomeNotifications
    {
        [OperationContract]
        HomeNotificationsList GetHomeNotifications();

        [OperationContract]
        booleanResult DismissNotification(int stripeID);

        [OperationContract]
        booleanResult CheckEmailVerification(string Email);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/HomeNotification/V1")]
    public interface IHomeScreenNotifications
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetHomeNotifications")]
        HomeNotificationsList GetHomeNotifications();

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "DismissNotification?notificationID={notificationID}")]
        booleanResult DismissNotification(int notificationID);


    }
}
