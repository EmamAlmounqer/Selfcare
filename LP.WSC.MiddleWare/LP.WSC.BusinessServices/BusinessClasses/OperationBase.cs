using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using WCF.Validation.Engine;

namespace LP.WSC.BusinessServices.BusinessClasses
{
    public abstract class OperationBase : IDisposable
    {

        private string ExcludedAPIsList = ConfigurationManager.AppSettings.Get("EXCLUDED_APIS_LIST");
        private string EnableUserAccessInfo = ConfigurationManager.AppSettings.Get("ENABLE_USER_ACCESS_INFO");
        string GloAPISessionID;
        bool NotValidSessionId = false;
        private delegate void FetishSession();
        private string ModuleName;
        private string InvokedMethodName;
        private string RegId; // user Registration Id
        private bool IsSuccess;

        public OperationBase(ModelState ModelState)
        {
            if (ModelState != null && !ModelState.IsValid)
            {
                var error = new StringBuilder();
                foreach (var e in ModelState.Errors)
                {
                    error.Append(string.Format("{0} , ", e.Message));
                }
                throw new FaultException("Validation error " + error.ToString().TrimEnd(" , ".ToCharArray()) + ".");
            }

            if (HttpContext.Current.Items["APISessionId"] == "Unauthorized" || HttpContext.Current.Items["APISessionId"] == "LoginIDNotBelog")
            {
                throw new UnAuthorizedException(ResponseCode.UnauthorizedCall);
            }
            if (HttpContext.Current.Items["APISessionId"] == "LoginIdExpire")
            {
                throw new LoginIdExpireException();
            }
            if (HttpContext.Current.Items["UserIP"] == "Unauthorized")//&& ClientContext.InvokedMethodName() != null && ClientContext.InvokedMethodName().ToLower() != "connect")
            {
                throw new UnAuthorizedException(ResponseCode.UserIPMissingError);
            }
            GloAPISessionID = ClientContext.APISessionId();


            ClientContext.FinishGetSession(false);
            ClientContext.Dirty(false);

            GetSessionsFromDb();


            //if (HttpContext.Current.Items["APISessionId"].ToString().ToLower().Contains("connect"))
            //{
            //    ModuleName = HttpContext.Current.Items["SCModule"].ToString().Replace(".svc", "");
            //    InvokedMethodName = ClientContext.InvokedMethodName();
            //    RegId = ClientContext.Instance["RegId"];
            //    ThreadPool.QueueUserWorkItem(this.AuditUserAccess, ClientContext.GetAuthInfo());
            //}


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

                        ModuleID = ConfigurationManager.AppSettings[ModuleName] ?? string.Empty,
                        DateTime = DateTime.Now,
                        IsSuccess = IsSuccess
                    };

                    db.ScUsersAccessInfo.Add(Info);
                    db.SaveChanges();
                }
            }
            catch (Exception e)
            {
                LP.Core.Utilities.Logging.LPLogger.Error(e);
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


            using (WSCEntities db = new WSCEntities())
            {
                string APISessionId = ClientContext.APISessionId();

                var Sessions = db.WSCAPISession.Where(z => z.WSCAPISessionID == APISessionId).ToList();

                if (Sessions.Count == 0)
                    NotValidSessionId = true;

                foreach (var se in Sessions)
                {
                    dic.Add(se.APIKey, se.APIValue);
                }
            }

            ClientContext.FinishGetSession(true);
            if (!NotValidSessionId)
            {
                session.SetWSCSession(dic);

                ClientContext.Instance = session;
            }
            //TODO
            //if not in db --> remove it from _internal,_apiSession
            //ClientContext.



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
            catch (Exception ex)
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
                SaveSessiontoDb(ClientContext.GetInstancebyKey(APISessionId)); //   ThreadPool.QueueUserWorkItem(this.SaveSessiontoDb, ClientContext.Instance);
            }
            else
                UpdateLastAccess(ClientContext.GetInstancebyKey(APISessionId));//    ThreadPool.QueueUserWorkItem(this.UpdateLastAccess, ClientContext.Instance);



            try
            {
                if (bool.Parse(EnableUserAccessInfo.ToLower()))
                {
                    ModuleName = string.Empty;
                    InvokedMethodName = string.Empty;
                    RegId = "0";
                    if (HttpContext.Current != null && HttpContext.Current.Items != null)
                    {
                        if (HttpContext.Current.Items["SCModule"] != null)
                            ModuleName = HttpContext.Current.Items["SCModule"].ToString().Replace(".svc", "");

                        if (HttpContext.Current.Items["IsSuccess"] != null)
                            IsSuccess = HttpContext.Current.Items["IsSuccess"] == "true";

                        InvokedMethodName = ClientContext.InvokedMethodName();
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
                        ThreadPool.QueueUserWorkItem(this.AuditUserAccess, authInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error(ex);
            }

            GC.SuppressFinalize(this);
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
                foreach (var dic in Dic)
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
            //if (ClientContext.Instance != null)
            //    ClientContext.Instance.Clear();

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
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null && ClientContext.Instance["IsLogin"] != null)
            {
                return true;
            }
            else
                return false;
        }

    }
}
