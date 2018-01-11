using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Runtime;
using System.Runtime.Remoting.Messaging;
using System.ServiceModel.Web;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace LP.WSC.Core.General
{
    public abstract class OperationBase : IDisposable
    {

        private string ExcludedAPIsList = ConfigurationManager.AppSettings.Get("EXCLUDED_APIS_LIST") ?? "";
        private string EnableUserAccessInfo = ConfigurationManager.AppSettings.Get("ENABLE_USER_ACCESS_INFO") ?? "true";
        string GloAPISessionID;
        bool NotValidSessionId = false;
        private delegate void FetishSession();
        private string ModuleName;
        private string InvokedMethodName;
        private string RegId; // user Registration Id
        private bool CheckToBlocking;
        private bool IsSuccess;

        public OperationBase()
        {

            if ((string)HttpContext.Current.Items["APISessionId"] == "Unauthorized" || (string)HttpContext.Current.Items["APISessionId"] == "LoginIDNotBelog")
            {
                throw new UnAuthorizedException(ResponseCode.UnauthorizedCall);
            }
            if ((string)HttpContext.Current.Items["APISessionId"] == "LoginIdExpire")
            {
                throw new LoginIdExpireException();
            }
            if ((string)HttpContext.Current.Items["APISessionId"] == "devicewithsessionnotbinding")
            {
                throw new UnAuthorizedException(ResponseCode.Invalidinput_value);
            }

            if ((string)HttpContext.Current.Items["UserIP"] == "Unauthorized")
            {
                throw new UnAuthorizedException(ResponseCode.UserIPMissingError);
            }
            GloAPISessionID = ClientContext.APISessionId();
            ClientContext.FinishGetSession(false);
            ClientContext.Dirty(false);
            GetSessionsFromDb();
        }

        private void AuditUserAccess(object auth)
        {
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ScUsersAccessInfo Info = new ScUsersAccessInfo()
                    {
                        ServiceName = InvokedMethodName ?? ((auth != null && (auth as VMKSAAuthentication).UserName != null) ?
                        (auth as VMKSAAuthentication).UserName : string.Empty),
                        RegID = int.Parse(RegId ?? "0"),
                        ChannelID = (auth != null && (auth as VMKSAAuthentication).ChannelID != null) ?
                        (auth as VMKSAAuthentication).ChannelID : null,

                        ModuleID = ModuleName ?? string.Empty,
                        DateTime = DateTime.Now,
                        IsSuccess = IsSuccess,
                        CountableForBlocking = CheckToBlocking
                    };

                    db.ScUsersAccessInfo.Add(Info);
                    db.SaveChanges();
                }
            }
            catch (Exception e)
            {
                LP.WSC.Core.Logs.Logs.Error(e, null);
            }


        }
        internal static bool IsGuid(string candidate)
        {
            Regex isGuid = new Regex(@"^(\{){0,1}[0-9a-fA-F]{8}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{12}(\}){0,1}$", RegexOptions.Compiled);

            bool isValid = false;

            if (candidate != null)
            {

                if (isGuid.IsMatch(candidate))
                {
                    isValid = true;
                }
            }
            return isValid;
        }
        internal void GetSessionsFromDb()
        {

            NotValidSessionId = false;
            IncomingWebRequestContext req = WebOperationContext.Current.IncomingRequest;
            WebHeaderCollection headers = req.Headers;
            APISession session = new APISession();
            DicCollection dic = new DicCollection();

            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    string APISessionId = ClientContext.APISessionId();

                    var Sessions = db.WSCAPISession.Where(z => z.WSCAPISessionID == APISessionId).ToList();

                    if (Sessions.Count == 0)
                        NotValidSessionId = true;

                    foreach (var se in Sessions)
                    {
                        dic.Add(se.APIKey, se.APIValue, WSCClientContextOption.SavetoDB);
                    }
                }
            }
            catch
            {
            }
            ClientContext.FinishGetSession(true);
            if (!NotValidSessionId)
            {
                session.SetWSCSession(dic);

                ClientContext.Instance = session;
            }
            else
            {
                ClientContext.ClearOnlySession(ClientContext.APISessionId());
            }



        }
        public bool ADD_METHOD()
        {
            bool AddMethod = true;

            string[] Excluded_APIs_List = new string[] { }; ;
            try
            {
                if (!string.IsNullOrEmpty(ExcludedAPIsList))
                {
                    Excluded_APIs_List = ExcludedAPIsList.Split(',').Select(s => s.Trim()).ToArray();
                    foreach (var item in Excluded_APIs_List)
                    {
                        if (item.ToLower().Equals(InvokedMethodName.ToLower()))
                        {
                            AddMethod = false;
                            break;
                        }
                    }
                }
                else
                {
                    AddMethod = true;
                }
            }
            catch (Exception)
            {
                AddMethod = true;
            }

            return AddMethod;

        }

        public void Dispose()
        {

            string APISessionId = GloAPISessionID ?? "NoSession";

            if (ClientContext.Dirty())
            {
                SaveSessiontoDb(ClientContext.GetInstancebyKey(APISessionId));
            }
            else
                UpdateLastAccess(ClientContext.GetInstancebyKey(APISessionId));



            try
            {
                if (bool.Parse(EnableUserAccessInfo.ToLower()))
                {
                    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                        HttpClientContext.Add("uniqueDeviceId", ClientContext.Instance["Email"]);
                    ModuleName = string.Empty;
                    InvokedMethodName = string.Empty;
                    RegId = "0";
                    if (HttpContext.Current != null && HttpContext.Current.Items != null)
                    {
                        if (HttpContext.Current.Items["SCModule"] != null)
                            ModuleName = HttpContext.Current.Items["SCModule"].ToString().Replace(".svc", "");

                        if (HttpContext.Current.Items["IsSuccess"] != null)
                            IsSuccess = (string)HttpContext.Current.Items["IsSuccess"] == "true";

                        InvokedMethodName = ClientContext.InvokedMethodName();
                        if (string.IsNullOrEmpty(InvokedMethodName) && HttpContext.Current.Items["MethodName"] != null)
                            InvokedMethodName = HttpContext.Current.Items["MethodName"].ToString();

                        #region Blocking Engine Changes

                        if (InvokedMethodName == LP.WSC.Core.Utilites.BusinessProcess.Login.ToString() || InvokedMethodName == LP.WSC.Core.Utilites.BusinessProcess.SendResetPasswordEmail.ToString())
                        {

                            string email = string.Empty;
                            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                                email = ClientContext.Instance["Email"];

                            if (ClientContext.Instance != null && ClientContext.Instance["ReleaseBlockedTime"] != null)
                            {
                                CheckToBlocking = false;
                            }
                            else
                            {
                                CheckToBlocking = true;
                            }

                            if (string.IsNullOrEmpty(email) && HttpContext.Current.Items["userEmail"] != null)
                                email = HttpContext.Current.Items["userEmail"].ToString();

                            if (!string.IsNullOrEmpty(email))
                            {
                                using (WSCEntities db = new WSCEntities())
                                {
                                    LP.WSC.DataAccess.Registration registration = db.Registration.FirstOrDefault(p => p.Email == email && p.IsActive);
                                    if (registration != null)
                                    {
                                        RegId = registration.ID.ToString();
                                    }
                                }
                            }
                            else
                            {

                                RegId = "0";
                                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                                {
                                    RegId = ClientContext.Instance["RegId"].ToString();
                                }
                            }
                        }
                        #endregion Blocking Engine Changes
                    }

                    if (IsLogin())
                        RegId = ClientContext.Instance["RegId"];

                    if (ADD_METHOD())
                    {
                        string channelId = null;
                        string methodName = string.Empty;
                        if (HttpContext.Current != null && HttpContext.Current.Items != null)
                        {
                            channelId = HttpContext.Current.Items["ChannelID"] != null ? HttpContext.Current.Items["ChannelID"].ToString() : null;
                            methodName = HttpContext.Current.Items["MethodName"] != null ? HttpContext.Current.Items["MethodName"].ToString() : string.Empty;
                        }
                        VMKSAAuthentication authInfo = ClientContext.GetAuthInfo();
                        if (authInfo == null)
                        {
                            //User name setted to method name, to retrieve the methodname in case no session 
                            authInfo = new VMKSAAuthentication { ChannelID = channelId, UserName = methodName };
                        }
                        else if (string.IsNullOrEmpty(authInfo.ChannelID))
                        {
                            authInfo.ChannelID = channelId;
                        }

                        try
                        {
                            if (methodName.ToLower() == LP.WSC.Core.Utilites.BusinessProcess.ValidateAndReservePromoCode.ToString().ToLower())
                                Task.Run(async () => await Utilites.CommonUtilites.SaveBlocked(Convert.ToInt32(RegId), LP.WSC.Core.Utilites.BusinessProcess.ValidateAndReservePromoCode).ConfigureAwait(false));
                        }
                        catch { }
                        ThreadPool.QueueUserWorkItem(this.AuditUserAccess, authInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
            }
            finally
            {
                GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
                GC.Collect();
            }
            ClientContext.ClearSession(APISessionId);
            //CallContext.FreeNamedDataSlot(APISessionId);
            // GC.SuppressFinalize(this);
        }

        private void SaveSessiontoDb(object obj)
        {
            APISession Sessionobj = obj as APISession;
            using (WSCEntities db = new WSCEntities())
            {


                string APISessionId = GloAPISessionID;
                DicCollection Dic = ClientContext.GetInstancebyKey(APISessionId).GetWSCSession();
                var session = db.WSCAPISession.Where(z => z.WSCAPISessionID == APISessionId).ToList();

                foreach (var se in session)
                {
                    db.WSCAPISession.Remove(se);
                }
                db.SaveChanges();
                foreach (var dic in Dic.Where(z => z.option == WSCClientContextOption.SavetoDB))
                {
                    WSCAPISession WSCse = new WSCAPISession();
                    WSCse.WSCAPISessionID = GloAPISessionID;
                    WSCse.APIKey = dic.Id;
                    WSCse.CreationDate = DateTime.Now;
                    WSCse.APIValue = dic.value;
                    if (db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == GloAPISessionID && z.APIKey == dic.Id) == null)
                    {
                        db.WSCAPISession.Add(WSCse);
                    }

                }
                db.SaveChanges();
            }


        }

        private void UpdateLastAccess(object obj)
        {
            APISession Sessionobj = obj as APISession;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string APISessionId = ClientContext.APISessionId();
                    var session = db.WSCAPISession.Where(z => z.WSCAPISessionID == APISessionId && z.APIKey == "IsConnected").FirstOrDefault();
                    if (session != null)
                    {
                        session.CreationDate = DateTime.Now;
                        db.SaveChanges();
                    }
                }
                catch
                {
                }

            }
        }
        internal bool IsLogin()
        {
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                return true;
            }
            else
                return false;
        }

    }
}
