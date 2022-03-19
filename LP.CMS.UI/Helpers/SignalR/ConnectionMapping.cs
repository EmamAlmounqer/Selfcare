//using System.Collections.Generic;
//using System.Linq;

//namespace LP.CMS.UI
//{
//    public enum SpineSessionsLogState
//    {
//        Connected = 1,
//        Disconnected
//    }

//    public class ConnectionMapping
//    {
//        private readonly Dictionary<string, HashSet<string>> onlineUsers = new Dictionary<string, HashSet<string>>();

//        public void Add(string key, string connectionId)
//        {
//            key = key.ToLower();
//            lock (onlineUsers)
//            {
//                HashSet<string> connections;
//                if (!onlineUsers.TryGetValue(key, out connections))
//                {
//                    connections = new HashSet<string>();
//                    onlineUsers.Add(key, connections);
//                }
//                lock (connections)
//                {
//                    connections.Add(connectionId);
//                }
//            }
//        }

//        public void Remove(string connectionId)
//        {
//            try
//            {
//                lock (onlineUsers)
//                {
//                    foreach (string key in onlineUsers.Keys)
//                    {
//                        HashSet<string> connections;
//                        if (onlineUsers.TryGetValue(key.ToLower(), out connections))
//                        {
//                            lock (connections)
//                            {
//                                connections.Remove(connectionId);
//                                if (connections.Count == 0)
//                                {
//                                    onlineUsers.Remove(key.ToLower());
//                                }
//                            }
//                        }
//                    }
//                }
//            }
//            catch { }
//        }

//        public List<OnlineUsersInfo> OnlineUsers()
//        {
//            List<OnlineUsersInfo> users = new List<OnlineUsersInfo>();
//            foreach (string key in onlineUsers.Keys)
//            {
//                HashSet<string> connections;
//                onlineUsers.TryGetValue(key.ToLower(), out connections);
//                if (connections != null && connections.Count > 0)
//                {
//                    users.Add(new OnlineUsersInfo { LoginID = key, SessionsCount = connections.Count });
//                }
//            }
//            return users;
//        }

//        public IEnumerable<string> GetConnections(string key)
//        {
//            HashSet<string> connections;
//            if (onlineUsers.TryGetValue(key.ToLower(), out connections))
//            {
//                return connections;
//            }

//            return Enumerable.Empty<string>();
//        }
//    }
//}