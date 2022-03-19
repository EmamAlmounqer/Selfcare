using System.Collections.Generic;
using System.Linq;

namespace LP.CMS.UI
{
    public static class SignalRHelper
    {
        private static string CurrentIPAddress
        {
            get
            {
                return System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ??
                    System.Web.HttpContext.Current.Request.UserHostAddress;
            }
        }

        private static List<OnlineUsersInfo> _onlineUsers;

        public static List<OnlineUsersInfo> OnlineUsers
        {
            get
            {
                if (_onlineUsers == null)
                {
                    _onlineUsers = new List<OnlineUsersInfo>();
                }
                return _onlineUsers;
            }
        }

        public static void Add(string key, string connectionId)
        {
            if (_onlineUsers == null) _onlineUsers = new List<OnlineUsersInfo>();
            key = key.ToLower();
            lock (_onlineUsers)
            {
                if (!_onlineUsers.Exists(x => x.UserName.ToLower() == key))
                {
                    HashSet<string> connections = new HashSet<string>(); connections.Add(connectionId);
                    _onlineUsers.Add(new OnlineUsersInfo { UserName = key, IPAddress = CurrentIPAddress, Connections = connections, SessionDate = System.DateTime.Now });
                }
                else if (!_onlineUsers.Exists(x => x.UserName.ToLower() == key && x.IPAddress == CurrentIPAddress))
                {
                    HashSet<string> connections = new HashSet<string>(); connections.Add(connectionId);
                    _onlineUsers.Add(new OnlineUsersInfo { UserName = key, IPAddress = CurrentIPAddress, Connections = connections, SessionDate = System.DateTime.Now });
                }
                else
                {
                    int i = _onlineUsers.FindIndex(x => x.UserName.ToLower() == key && x.IPAddress == CurrentIPAddress);
                    if (_onlineUsers[i].Connections == null) _onlineUsers[i].Connections = new HashSet<string>();
                    _onlineUsers[i].Connections.Add(connectionId);
                }
            }
        }

        public static void Remove(string connectionId)
        {
            if (_onlineUsers == null) _onlineUsers = new List<OnlineUsersInfo>();
            lock (_onlineUsers)
            {
                List<OnlineUsersInfo> toBeRemoved = new List<OnlineUsersInfo>();
                foreach (OnlineUsersInfo info in _onlineUsers)
                {
                    if (info.Connections == null) info.Connections = new HashSet<string>();
                    if (info.Connections.Contains(connectionId))
                    {
                        info.Connections.Remove(connectionId);
                        if (info.Connections.Count == 0) toBeRemoved.Add(info);
                    }
                }
                if (toBeRemoved.Count > 0)
                {
                    foreach (OnlineUsersInfo info in toBeRemoved)
                    {
                        _onlineUsers.Remove(info);
                    }
                }
            }
        }

        public static void AddAfterLogin(string key)
        {
            if (_onlineUsers == null) _onlineUsers = new List<OnlineUsersInfo>();
            key = key.ToLower();
            lock (_onlineUsers)
            {
                if (!_onlineUsers.Exists(x => x.UserName.ToLower() == key))
                {
                    _onlineUsers.Add(new OnlineUsersInfo { UserName = key, IPAddress = CurrentIPAddress, Connections = new HashSet<string>() });
                }
                else if (!_onlineUsers.Exists(x => x.UserName.ToLower() == key && x.IPAddress == CurrentIPAddress))
                {
                    _onlineUsers.Add(new OnlineUsersInfo { UserName = key, IPAddress = CurrentIPAddress, Connections = new HashSet<string>() });
                }
            }
        }

        public static void RemoveAfterLogout(string key)
        {
            key = key.ToLower();
            if (_onlineUsers == null) _onlineUsers = new List<OnlineUsersInfo>();
            lock (_onlineUsers)
            {
                int index = _onlineUsers.FindIndex(x => x.UserName.ToLower() == key && x.IPAddress == CurrentIPAddress);
                if (index != -1) _onlineUsers.RemoveAt(index);
            }
        }

        public static IEnumerable<string> GetConnections(string key)
        {
            if (_onlineUsers == null) _onlineUsers = new List<OnlineUsersInfo>();
            HashSet<string> connections = new HashSet<string>();
            List<OnlineUsersInfo> list = _onlineUsers.Where(x => x.UserName.ToLower() == key.ToLower()).ToList();
            foreach (OnlineUsersInfo obj in list) { if (obj.Connections != null) { foreach (string con in obj.Connections) { connections.Add(con); } }; }
            return connections;
        }

        public static IEnumerable<string> GetIPAddressConnections(string key)
        {
            if (_onlineUsers == null) _onlineUsers = new List<OnlineUsersInfo>();
            HashSet<string> connections = new HashSet<string>();
            List<OnlineUsersInfo> list = _onlineUsers.Where(x => x.UserName.ToLower() == key.ToLower() && x.IPAddress == CurrentIPAddress).ToList();
            foreach (OnlineUsersInfo obj in list) { if (obj.Connections != null) { foreach (string con in obj.Connections) { connections.Add(con); } }; }
            return connections;
        }
    }
}