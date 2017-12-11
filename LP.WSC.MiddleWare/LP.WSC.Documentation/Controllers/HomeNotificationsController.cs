using System.ServiceModel;
using System.Web.Http;

namespace LP.WSC.Documentation.Controllers
{
    public class HomeNotificationsController : ApiController
    {
        /// <summary>
        /// To get home screen notifications
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetHomeNotifications_v1")]
        public HomeNotifications_V1.HomeNotificationsList GetHomeNotifications(string loginId, string sessionID)
        {
            HomeNotifications_V1.HomeNotificationsList objHomeNotificationsListResult = null;
            using (HomeNotifications_V1.SCHomeNotificationsClient client = new HomeNotifications_V1.SCHomeNotificationsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    objHomeNotificationsListResult = client.GetHomeNotifications();
                }
            }
            return objHomeNotificationsListResult;
        }

        /// <summary>
        /// To dismiss notification for specific customer by notification Id
        /// </summary>
        /// <param name="notificationID">notification Id</param>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("DismissNotification_v1")]
        public HomeNotifications_V1.booleanResult DismissNotification(int notificationID,string loginId, string sessionID)
        {
            HomeNotifications_V1.booleanResult objBooleanResult = null;
            using (HomeNotifications_V1.SCHomeNotificationsClient client = new HomeNotifications_V1.SCHomeNotificationsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    objBooleanResult = client.DismissNotification(notificationID);
                }
            }
            return objBooleanResult;
        }

    }
}