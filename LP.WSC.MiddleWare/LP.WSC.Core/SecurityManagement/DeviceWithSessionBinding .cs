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
                //--------------Old Table----------------------
                //if (db.WSCAPISession.Any(x => x.WSCAPISessionID == sessionId))
                //{
                //    return db.WSCAPISession.Any(x => x.WSCAPISessionID == sessionId && x.APIValue == deviceId);
                //}
                //else
                //{
                //    return true;
                //}
                //------------------------------------
                //-----------New Table-------------------
                if (db.WSCSession.Any(x => x.WSCAPISessionID == sessionId))
                {
                    return db.WSCSession.Include("WSCSessionData").Any(x => x.WSCAPISessionID == sessionId && x.WSCSessionData.FirstOrDefault(z => z.APIValue == deviceId) != null);
                }
                else
                {
                    return true;
                }
                //------------------------------
            }
        }

        public static void CheckDeviceWithSessionBinding()
        {
            using (WSCEntities db = new WSCEntities())
            {
                string RegId = ClientContext.Instance["RegId"];
                //--------------Old Table------------
                //var userSessions = db.WSCAPISession.Where(z => z.APIValue == RegId && z.APIKey == "RegId").Select(si => si.WSCAPISessionID).ToList();
                //var AlluserSessions = db.WSCAPISession.Where(z => userSessions.Contains(z.WSCAPISessionID)).ToList();
                //int count = AlluserSessions.Where(p => p.APIKey == "DeviceID").GroupBy(t => t.APIValue).ToList().Count;
                //if (count > 1)
                //{
                //    HttpClientContext.Add("ResponseCode", "10");
                //}
                //--------------------------
                //------------New Table------------
                var userSessions = db.WSCSession.Include("WSCSessionData").Where(z => z.WSCSessionData.FirstOrDefault(c => c.APIValue == RegId) != null && z.WSCSessionData.FirstOrDefault(y => y.APIKey == "RegId") != null).Select(si => si.WSCAPISessionID).ToList();
                var AlluserSessions = db.WSCSession.Include("WSCSessionData").Where(z => userSessions.Contains(z.WSCAPISessionID)).ToList();
                int count = AlluserSessions.Where(p => p.WSCSessionData.FirstOrDefault(x => x.APIKey == "DeviceID") != null).GroupBy(t => t.WSCSessionData.Select(c => c.APIValue)).ToList().Count;
                if (count > 1)
                {
                    HttpClientContext.Add("ResponseCode", "10");
                }
                //-------------------------------------------------
            }
        }
    }
}
