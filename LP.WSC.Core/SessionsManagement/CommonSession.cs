using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LP.WSC.Core.SessionsManagement
{
    public class CommonSession
    {
        public static bool CheckConcurrentSessions(string RegID = "", string Channel = "")
        {
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrEmpty(RegID))
                    RegID = ClientContext.Instance["RegId"];
                if (string.IsNullOrEmpty(Channel))
                    Channel = ClientContext.Instance["ChannelID"] ?? "Web";
                //-------------------Old Table-------------------------
                //var userSessions = db.WSCAPISession.Where(z => z.APIValue == RegID && z.APIKey == "RegId").Select(si => si.WSCAPISessionID).ToList();
                //var userSessions_Channels = db.WSCAPISession.Where(z => userSessions.Contains(z.WSCAPISessionID) && z.APIKey == "ChannelID").ToList();
                // var channel = db.SCChannels.Where(z => z.ID.ToLower() == Channel.ToLower()).FirstOrDefault();
                //var concurrentSessions_Channel = userSessions_Channels.Where(z => z.APIValue == channel.ID).OrderBy(z => z.CreationDate).ToList();
                //-------------------------------------------

                //-------------------New Table-------------------------
                var userSessions = db.WSCSession/*.Include("WSCSessionData")*/.Where(z => z.WSCSessionData.Any(c => c.APIValue == RegID) && z.WSCSessionData.Any(m => m.APIKey == "RegId"))/*.Select(si => si.WSCAPISessionID)*/.ToList();
                var userSessions_Channels = userSessions/*.Include("WSCSessionData")*/.Where(z => /*userSessions.Contains(z.WSCAPISessionID) &&*/ z.WSCSessionData.Any(x => x.APIKey == "ChannelID")).ToList();
                var channel = db.SCChannels.Where(z => z.ID.ToLower() == Channel.ToLower()).FirstOrDefault();
                var concurrentSessions_Channel = userSessions_Channels.Where(z => z.WSCSessionData.FirstOrDefault().APIValue == channel.ID).OrderBy(z => z.CreationDate).ToList();
                //-------------------------------------------



                if (concurrentSessions_Channel.Count >= channel.MaxAllowedConcurrentSessions)
                {
                    LogOutSession(concurrentSessions_Channel.FirstOrDefault().WSCAPISessionID);
                }
            }
            return true;
        }

        public static bool ClearAllDbSessions()
        {
            using (WSCEntities db = new WSCEntities())
            {
                string RegId = ClientContext.Instance["RegId"];

                //-----------------Old Table--------------------
                //var UserSessions = db.WSCAPISession.Where(z => z.APIValue == RegId).ToList();
                //foreach (var see in UserSessions)
                //{
                //    LogOutSession(see.WSCAPISessionID);
                //}
                //----------------------------------------------

                //--------------New Table---------------------------
                var UserSessions = db.WSCSession/*.Include("WSCSessionData")*/.Where(z => z.WSCSessionData.Where(x => x.APIValue == RegId) != null).ToList();
                foreach (var see in UserSessions)
                {
                    LogOutSession(see.WSCAPISessionID);
                }
                //-------------------------------------------------------

            }
            return true;
        }

        public static bool ClearSessionsDB(string SessionID)
        {
            //-------------------New Table-----------------------------------
            using (WSCEntities db = new WSCEntities())
            {
                var sessionOut = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCAPISessionID == SessionID);
                //foreach (var seOut in sessionOut.WSCSessionData)
                //{
                //    db.WSCSessionData.Remove(seOut);
                //}
                //db.WSCSession.Remove(sessionOut);
                //db.SaveChanges();
                db.Database.ExecuteSqlCommand("delete from [VMWSC.Digital].[dbo].[WSCSessionData]  where sessionID='" + sessionOut.ID + "'");
                db.Database.ExecuteSqlCommand("delete from [VMWSC.Digital].[dbo].[WSCSession]  where WSCAPISessionID='" + sessionOut.WSCAPISessionID + "'");

            }
            //------------------------------------------------
            //---------------Old Table
            //using (WSCEntities db = new WSCEntities())
            //{
            //    db.Database.ExecuteSqlCommand("delete from [VMWSC].[dbo].[WSCAPISession]  where WSCAPISessionID='" + SessionID.ToString() + "'");
            //    db.Database.ExecuteSqlCommand("delete from [VMWSC].[dbo].[WSCAPISession]  where WSCAPISessionID='" + SessionID.ToString() + "'");
            //}
            return true;
        }

        public static bool ClearSessionsDBbyEmail(string Email)
        {

            using (WSCEntities db = new WSCEntities())
            {
                //------------------Old Table---------------------------------
                // var list = db.WSCAPISession.Where(z => z.APIValue == Email && z.APIKey == "Email").Select(si => si.WSCAPISessionID).ToList();
                //--------------------------------------------------
                //-----------------New Table---------------------------------
                var list = db.WSCSession/*.Include("WSCSessionData")*/.Where(z => z.WSCSessionData.Where(c => c.APIValue == Email) != null && z.WSCSessionData.Where(y => y.APIKey == "Email") != null).Select(si => si.WSCAPISessionID).ToList();
                //--------------------------------------------------
                foreach (var seOut in list)
                {
                    LogOutSession(seOut);
                }

            }
            return true;
        }
        public static bool ClearSessionsDBExceptSessionID(string Email, string SessionID)
        {

            using (WSCEntities db = new WSCEntities())
            {
                //-------------Old Table ----------------------
                //var list = db.WSCAPISession.Where(z => z.APIValue == Email && z.WSCAPISessionID != SessionID).Select(si => si.WSCAPISessionID).ToList();

                //foreach (var seOut in list)
                //{

                //    LogOutSession(seOut);
                //}

                //-----------------New Table -----------
                var list = db.WSCSession/*.Include("WSCSessionData")*/.Where(z => z.WSCSessionData.Any(x => x.APIValue == Email) && z.WSCAPISessionID != SessionID).Select(si => si.WSCAPISessionID).ToList();

                foreach (var seOut in list)
                {

                    LogOutSession(seOut);
                }
                //-------------------------------------------------------

            }
            return true;
        }
        public static bool LogOutSession(string sessionId)
        {

            ClearSessionsDB(sessionId);
            ClientContext.ClearSession(sessionId);
            return true;
        }

        public static void addRegIDToUserDevice(int regid, string DeviceID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                UserDevices userDevices = db.UserDevices.FirstOrDefault(p => p.ID == DeviceID);
                if (userDevices != null && regid != 0)
                {
                    userDevices.RegID = Convert.ToInt32(regid);
                    userDevices.IsActive = true;
                    db.SaveChanges();
                }
            }
        }

        public static void UnRegisterUserDevice(string DeviceID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                UserDevices userDevices = db.UserDevices.FirstOrDefault(p => p.ID == DeviceID);
                if (userDevices != null)
                {
                    userDevices.IsActive = false;
                    db.SaveChanges();
                }
            }
        }

        public static bool ClearAllDbSessionsESB(WSCEntities db, string email)
        {
            //--------------Old Table----------------------
            //try
            //{
            //    var list = db.WSCAPISession.Where(z => z.APIValue == email && z.APIKey == "Email").Select(si => si.WSCAPISessionID).ToList();
            //    foreach (var seOut in list)
            //    {
            //        db.Database.ExecuteSqlCommand("delete from [WSCAPISession]  where WSCAPISessionID='" + seOut + "'");


            //    }
            //    return true;
            //}
            //catch (Exception ex)
            //{
            //    LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService-ClearAllDbSessionsESB", "Email:" + email);
            //    return true;
            //}
            //--------------------------------------

            //--------------New Table------------------------
            try
            {
                var list = db.WSCSession/*.Include("WSCSessionData")*/.Where(z => z.WSCSessionData.Where(x => x.APIValue == email) != null && z.WSCSessionData.Where(x => x.APIKey == "Email") != null)/*.Select(si => si.WSCAPISessionID)*/.ToList();
                foreach (var seOut in list)
                {

                    db.Database.ExecuteSqlCommand("delete from [WSCSessionData]  where SessionID='" + seOut.ID + "'");
                    db.Database.ExecuteSqlCommand("delete from [WSCSession]  where WSCAPISessionID='" + seOut.WSCAPISessionID + "'");


                }
                return true;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService-ClearAllDbSessionsESB", "Email:" + email);
                return true;
            }

            //---------------------------------------------
        }
    }
}
