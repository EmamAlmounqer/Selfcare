using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.SecurityManagement
{
    public class DeviceWithSessionBinding
    {
        private static string SessionFlag = System.Configuration.ConfigurationManager.AppSettings["SessionFlag"];

        public static bool CheckDeviceWithSessionBinding(string sessionId, string deviceId)
        {
            using (WSCEntities db = new WSCEntities())
            {

                if (db.WSCAPISession.Any(x => x.WSCAPISessionID == sessionId))
                {
                    return db.WSCAPISession.Any(x => x.WSCAPISessionID == sessionId && x.APIValue == deviceId);
                }
                else
                {
                    return true;
                }

            }
        }

        public static void CheckDeviceWithSessionBinding()
        {
            using (WSCEntities db = new WSCEntities())
            {
                string RegId = ClientContext.Instance["RegId"];

                var userSessions = db.WSCAPISession.Where(z => z.APIValue == RegId && z.APIKey == "RegId").Select(si => si.WSCAPISessionID).ToList();
                var AlluserSessions = db.WSCAPISession.Where(z => userSessions.Contains(z.WSCAPISessionID)).ToList();
                int count = AlluserSessions.Where(p => p.APIKey == "DeviceID").GroupBy(t => t.APIValue).ToList().Count;
                if (count > 1)
                {
                    HttpClientContext.Add("ResponseCode", "10");
                }
            }
        }
    }
}
