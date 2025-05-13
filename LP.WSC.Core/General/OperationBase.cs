using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime;
using System.Runtime.InteropServices;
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
        private bool ProcessRestrictionFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ProcessRestrictionFlag"));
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

            if ((string)HttpClientContext.Get("APISessionId") == "Unauthorized" || (string)HttpClientContext.Get("APISessionId") == "LoginIDNotBelog")
            {
                throw new UnAuthorizedException(ResponseCode.UnauthorizedCall);
            }
            if ((string)HttpClientContext.Get("APISessionId") == "LoginIdExpire")
            {
                throw new LoginIdExpireException();
            }
            if ((string)HttpClientContext.Get("APISessionId") == "devicewithsessionnotbinding")
            {
                throw new UnAuthorizedException(ResponseCode.Invalidinput_value);
            }

            if ((string)HttpClientContext.Get("UserIP") == "Unauthorized")
            {
                throw new UnAuthorizedException(ResponseCode.UserIPMissingError);
            }

            GloAPISessionID = ClientContext.APISessionId();
            ClientContext.FinishGetSession(false);
            ClientContext.Dirty(false);
            GetSessionsFromDb();
            if (IsLogin() && ProcessRestrictionFlag)
            {
                string InvokedMethodName = ClientContext.InvokedMethodName();
                if (string.IsNullOrEmpty(InvokedMethodName) && !string.IsNullOrEmpty(HttpClientContext.Get("MethodName")))
                    InvokedMethodName = (string)HttpClientContext.Get("MethodName").ToString();
                if (CheckMethodRestricted(InvokedMethodName.ToLower()))
                {
                    UnAuthorizedException s1 = new UnAuthorizedException(ResponseCode.ThisFunctionalityIsRestricted);
                    HttpClientContext.Add("APISessionId", "thisfunctionalityisrestricted");
                }
                if ((string)HttpClientContext.Get("APISessionId") == "thisfunctionalityisrestricted")
                {
                    throw new UnAuthorizedException(ResponseCode.ThisFunctionalityIsRestricted);
                }
            }
        }
        /// <summary>
        /// Check if the method is restricted depending on product code
        /// </summary>
        /// <param name="methodName">methodName</param>
        /// <returns></returns>
        private bool CheckMethodRestricted(string methodName)
        {
            try
            {
                using (POPlanServices.POPlanServices planServices = new POPlanServices.POPlanServices())
                {
                    POPlanServices.ResultCode resultCode = new POPlanServices.ResultCode();
                    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    using (WSCEntities db = new WSCEntities())
                    {
                        Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                        if (registration != null)
                        {
                            ExternalProductAPIs.Product product = planServices.GetProductByCode(Convert.ToInt32(registration.ProductCode), out resultCode);
                            if (product != null && product?.ProcessRestriction.Count > 0)
                            {

                                if (methodName == "SubmitPlanTransactionOnlinePayment".ToLower())
                                {
                                    if (Convert.ToInt32(HttpContext.Current.Request.QueryString["transactionType"]) == (int)eTransactionTypes.RetryRenewal)
                                    {
                                        methodName = eTransactionTypes.RetryRenewal.ToString().ToLower();
                                    }
                                }
                                //SCMethods sCMethods = db.SCMethods.FirstOrDefault(x => x.MethodName.ToLower() == methodName);
                                //if (sCMethods != null)
                                //{
                                //    if (product.ProcessRestriction.Any(x => x.ToLower() == sCMethods.POFunctionKey))
                                //    {
                                //        return true;
                                //    }
                                //}
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckMethodRestricted", ex.ToString(), ex);
                return false;
            }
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
                //LP.WSC.Core.Logs.Logs.Error(e, null);
            }
            //finally
            //{
            //    if (System.Configuration.ConfigurationManager.AppSettings["GlobalMemoryRestriction"] != null)
            //    {
            //        System.Diagnostics.Process proc = Process.GetCurrentProcess();
            //        int memsize = 0; // memsize in Megabyte
            //        PerformanceCounter PC = new PerformanceCounter();
            //        PC.CategoryName = "Process";
            //        PC.CounterName = "Working Set - Private";
            //        PC.InstanceName = GetProcessInstanceName(proc.Id) ?? "w3wp";
            //        memsize = (Convert.ToInt32(PC.NextValue()) / (int)(1024)) / (int)(1024);
            //        PC.Close();
            //        PC.Dispose();
            //        var ConfigMemoryRestriction = System.Configuration.ConfigurationManager.AppSettings["MemoryRestriction-" + ModuleName] ?? "0";
            //        int MemoryRestriction = int.Parse(ConfigMemoryRestriction);
            //        if (int.Parse(ConfigMemoryRestriction) <= 0)
            //        {
            //            var GlobalMemoryRestriction = int.Parse(System.Configuration.ConfigurationManager.AppSettings["GlobalMemoryRestriction"]);
            //            MemoryRestriction = GlobalMemoryRestriction;
            //        }
            //        if (memsize > MemoryRestriction)
            //        {
            //            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            //            GC.Collect();

            //            //GC.Collect(GC.MaxGeneration);
            //            //GC.WaitForPendingFinalizers();
            //            //SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle,
            //            //    (UIntPtr)0xFFFFFFFF, (UIntPtr)0xFFFFFFFF);

            //            SaveMemoryExecute(ModuleName, memsize, true);
            //        }
            //        else
            //        {
            //            SaveMemoryExecute(ModuleName, memsize, false);
            //        }
            //    }
            //}


        }
        //[DllImport("kernel32.dll")]
        //[return: MarshalAs(UnmanagedType.Bool)]
        //private static extern bool SetProcessWorkingSetSize(IntPtr process,
        //UIntPtr minimumWorkingSetSize, UIntPtr maximumWorkingSetSize);

        private static void SaveMemoryExecute(string ModuleName, int Memsize, bool IsExecuted)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Latency latency = db.Latency.FirstOrDefault(x => x.ModuleName == ModuleName);
                if (latency != null)
                {
                    if (IsExecuted)
                    {
                        latency.ExecuteCount += 1;
                        latency.TotalTime = Memsize;
                    }
                    else
                    {
                        latency.NonExecuteCount += 1;
                        latency.TotalTime = Memsize;
                    }
                }
                else
                {
                    if (IsExecuted)
                        latency = new Latency
                        {
                            ExecuteCount = 1,
                            NonExecuteCount = 0,
                            ModuleName = ModuleName,
                            TotalTime = Memsize,
                            MethodName = ModuleName
                        };
                    else
                        latency = new Latency
                        {
                            ExecuteCount = 0,
                            NonExecuteCount = 1,
                            ModuleName = ModuleName,
                            TotalTime = Memsize,
                            MethodName = ModuleName
                        };
                    db.Latency.Add(latency);
                }
                db.SaveChanges();
            }
        }


        private static string GetProcessInstanceName(int pid, string InstanceName = "w3wp")
        {
            PerformanceCounterCategory cat = new PerformanceCounterCategory("Process");

            string[] instances = cat.GetInstanceNames().Where(z => z == InstanceName || z.StartsWith(InstanceName + "#")).ToArray();
            foreach (string instance in instances)
            {

                using (PerformanceCounter cnt = new PerformanceCounter("Process",
                "ID Process", instance, true))
                {
                    int val = (int)cnt.RawValue;

                    if (val == pid)
                    {
                        return instance;
                    }
                }
            }

            return null;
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
            //IncomingWebRequestContext req = WebOperationContext.Current.IncomingRequest;
            //WebHeaderCollection headers = req.Headers;
            APISession session = new APISession();
            DicCollection dic = new DicCollection();
            //----------------------------------------------Old Table---------------------------------------------------------------------
            //try
            //{
            //    using (WSCEntities db = new WSCEntities())
            //    {
            //        string APISessionId = ClientContext.APISessionId();

            //        var Sessions = db.WSCAPISession.Where(z => z.WSCAPISessionID == APISessionId).ToList();

            //        if (Sessions.Count == 0)
            //            NotValidSessionId = true;

            //        foreach (var se in Sessions)
            //        {
            //            dic.Add(se.APIKey, se.APIValue, WSCClientContextOption.SavetoDB);
            //        }
            //    }
            //}
            //catch
            //{
            //}
            //ClientContext.FinishGetSession(true);
            //if (!NotValidSessionId)
            //{
            //    session.SetWSCSession(dic);

            //    ClientContext.Instance = session;
            //}
            //else
            //{
            //    ClientContext.ClearOnlySession(ClientContext.APISessionId());
            //}
            //-------------------------------------------------------------------------------------------------------------------
            //-------------------------------------------------New Table------------------------------------------------------------------
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    string APISessionId = ClientContext.APISessionId();

                    var Sessions = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCAPISessionID == APISessionId);

                    if (Sessions == null)
                        NotValidSessionId = true;

                    foreach (var se in Sessions.WSCSessionData)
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

            //-------------------------------------------------------------------------------------------------------------------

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
                    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null && string.IsNullOrEmpty(HttpClientContext.Get("uniqueDeviceId")))
                        HttpClientContext.Add("uniqueDeviceId", ClientContext.Instance["Email"]);
                    ModuleName = string.Empty;
                    InvokedMethodName = string.Empty;
                    RegId = "0";
                    //if (CallContext.HostContext != null && HttpContext.Current.Items != null)
                    //{
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("SCModule")))
                        ModuleName = ((string)HttpClientContext.Get("SCModule")).Replace(".svc", "");

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("IsSuccess")))
                        IsSuccess = (string)HttpClientContext.Get("IsSuccess") == "true";

                    InvokedMethodName = ClientContext.InvokedMethodName();
                    if (!string.IsNullOrEmpty(InvokedMethodName) && string.IsNullOrEmpty(HttpClientContext.Get("MethodName")))
                        InvokedMethodName = HttpClientContext.Get("MethodName").ToString();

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

                        if (!string.IsNullOrEmpty(email) && string.IsNullOrEmpty(HttpClientContext.Get("userEmail")))
                            email = HttpClientContext.Get("userEmail").ToString();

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
                    //}

                    if (IsLogin())
                        RegId = ClientContext.Instance["RegId"];

                    if (ADD_METHOD())
                    {
                        string channelId = null;
                        string methodName = string.Empty;
                        //if (HttpContext.Current != null && HttpContext.Current.Items != null)
                        //{
                        channelId = !string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")) ? HttpClientContext.Get("ChannelID").ToString() : null;
                        methodName = !string.IsNullOrEmpty(HttpClientContext.Get("MethodName")) ? HttpClientContext.Get("MethodName").ToString() : string.Empty;
                        //}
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
                            if (methodName.ToLower() == LP.WSC.Core.Utilites.BusinessProcess.UpdateEmailRequest.ToString().ToLower())
                                Task.Run(async () => await Utilites.CommonUtilites.SaveBlocked(Convert.ToInt32(RegId), LP.WSC.Core.Utilites.BusinessProcess.UpdateEmailRequest).ConfigureAwait(false));
                            if (methodName.ToLower() == LP.WSC.Core.Utilites.BusinessProcess.SendVerificationCode.ToString().ToLower())
                                Task.Run(async () => await Utilites.CommonUtilites.SaveBlocked(Convert.ToInt32(RegId), LP.WSC.Core.Utilites.BusinessProcess.SendVerificationCode).ConfigureAwait(false));

                        }
                        catch { }
                        //Task.Run(() => AuditUserAccess(authInfo));
                        ThreadPool.QueueUserWorkItem(this.AuditUserAccess, authInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
            }
            //finally
            //{

            //    GC.Collect(GC.MaxGeneration);
            //    GC.WaitForPendingFinalizers();
            //    SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle,(UIntPtr)0xFFFFFFFF, (UIntPtr)0xFFFFFFFF);
            //}
            ClientContext.ClearSession(APISessionId);
            GC.SuppressFinalize(this);
        }

        private void SaveSessiontoDb(object obj)
        {
            //-----------------Old Table-----------------------------
            APISession Sessionobj = obj as APISession;
            //using (WSCEntities db = new WSCEntities())
            //{


            //    string APISessionId = GloAPISessionID;
            //    DicCollection Dic = ClientContext.GetInstancebyKey(APISessionId).GetWSCSession();
            //    var session = db.WSCAPISession.Where(z => z.WSCAPISessionID == APISessionId).ToList();

            //    foreach (var se in session)
            //    {
            //        db.WSCAPISession.Remove(se);
            //    }
            //    db.SaveChanges();
            //    foreach (var dic in Dic.Where(z => z.option == WSCClientContextOption.SavetoDB))
            //    {
            //        WSCAPISession WSCse = new WSCAPISession();
            //        WSCse.WSCAPISessionID = GloAPISessionID;
            //        WSCse.APIKey = dic.Id;
            //        WSCse.CreationDate = DateTime.Now;
            //        WSCse.APIValue = dic.value;
            //        if (db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == GloAPISessionID && z.APIKey == dic.Id) == null)
            //        {
            //            db.WSCAPISession.Add(WSCse);
            //        }

            //    }
            //    db.SaveChanges();
            //}
            //-----------------Old Table-----------------------------
            //-----------------Neq Table-----------------------------

            //APISession Sessionobj = obj as APISession;
            using (WSCEntities db = new WSCEntities())
            {


                string APISessionId = GloAPISessionID;
                DicCollection Dic = ClientContext.GetInstancebyKey(APISessionId).GetWSCSession();
                var session = db.WSCSession.FirstOrDefault(z => z.WSCAPISessionID == APISessionId);
                if (session != null)
                {
                    foreach (var se in session.WSCSessionData.ToList())
                    {
                        db.WSCSessionData.Remove(se);
                    }
                    db.WSCSession.Remove(session);
                    db.SaveChanges();
                }

                WSCSession WSCse = new WSCSession();
                WSCse.WSCAPISessionID = GloAPISessionID;
                WSCse.CreationDate = DateTime.Now;
                db.WSCSession.Add(WSCse);
                foreach (var dic in Dic.Where(z => z.option == WSCClientContextOption.SavetoDB))
                {
                    WSCSessionData WSCseD = new WSCSessionData();


                    WSCseD.APIKey = dic.Id;

                    WSCseD.APIValue = dic.value;
                    WSCseD.SessionID = WSCse.ID;
                    if (db.WSCSessionData.FirstOrDefault(z => z.SessionID == WSCse.ID && z.APIKey == dic.Id) == null)
                    {
                        db.WSCSessionData.Add(WSCseD);
                    }

                }
                db.SaveChanges();
            }
            //-----------------Neq Table-----------------------------

        }

        private void UpdateLastAccess(object obj)
        {
            APISession Sessionobj = obj as APISession;
            using (WSCEntities db = new WSCEntities())
            {
                //--------------Old Table ----------------------------------
                //try
                //{
                //    string APISessionId = ClientContext.APISessionId();
                //    var session = db.WSCAPISession.Where(z => z.WSCAPISessionID == APISessionId && z.APIKey == "IsConnected").FirstOrDefault();
                //    if (session != null)
                //    {
                //        session.CreationDate = DateTime.Now;
                //        db.SaveChanges();
                //    }
                //}
                //catch
                //{
                //}
                //--------------New Table ----------------------------------
                try
                {
                    string APISessionId = ClientContext.APISessionId();
                    var session = db.WSCSession/*.Include("WSCSessionData")*/.Where(z => z.WSCAPISessionID == APISessionId).FirstOrDefault();/* && z.WSCSessionData.FirstOrDefault().APIKey == "IsConnected").FirstOrDefault();*/
                    if (session != null && session.WSCSessionData.FirstOrDefault(x=>x.APIKey== "IsConnected")!=null)
                    {
                        session.CreationDate = DateTime.Now;
                        db.SaveChanges();
                    }
                }
                catch
                {
                }
                //--------------New Table ----------------------------------
            }
        }
        internal bool IsLogin()
        {
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                return true;
            }
            else
                return false;
        }

    }
}
