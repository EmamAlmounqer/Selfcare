using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hubs;
using System.Linq;
using System.Threading.Tasks;

namespace LP.CMS.UI
{
    public class CMSHub : Hub
    {
        #region -------------- hub overridden tasks

        private string CurrentDateTime { get { return System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"); } }
        private string CurrentLoginID { get { return System.Security.Principal.WindowsIdentity.GetCurrent().Name; } }

        public override Task OnConnected()
        {
            string loggedInUser = CurrentUser.UserNameForSignalR;
            if (!string.IsNullOrEmpty(loggedInUser))
            {
                SignalRHelper.Add(loggedInUser, Context.ConnectionId);
            }
            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            SignalRHelper.Remove(Context.ConnectionId);
            return base.OnDisconnected(stopCalled);
        }

        public override Task OnReconnected()
        {
            string loggedInUser = CurrentUser.UserNameForSignalR;
            if (!string.IsNullOrEmpty(loggedInUser))
            {
                if (!SignalRHelper.GetConnections(loggedInUser).Contains(Context.ConnectionId))
                {
                    SignalRHelper.Add(loggedInUser, Context.ConnectionId);
                }
            }
            return base.OnReconnected();
        }

        #endregion -------------- hub overridden tasks

        [HubMethodName("notifyNewLogin")]
        public void notifyNewLogin(string loggerName)
        {
            Clients.All.notifyNewLogin(loggerName);
        }
    }
}