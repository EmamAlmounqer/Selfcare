namespace LP.CMS.UI
{
    public class OnlineUsersInfo
    {
        [DisplayName("SessionDate")]
        public System.DateTime SessionDate { get; set; }

        [DisplayName("IPAddress")]
        public string IPAddress { get; set; }

        [DisplayName("LoginID")]
        public string UserName { get; set; }

        [DisplayName("NumberOfSessions")]
        public int NumberOfSessions { get { if (Connections == null) return 0; return Connections.Count; } }

        public System.Collections.Generic.HashSet<string> Connections { get; set; }
    }
}