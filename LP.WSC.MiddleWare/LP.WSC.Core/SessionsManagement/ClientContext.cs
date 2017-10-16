using LP.Core.Utilities.Logging;
using System.Collections.Concurrent;
using System.Web;
using System.Collections.Generic;

namespace LP.WSC.Core.SessionsManagement
{
    public enum ContantType
    {
        Json,
        Xml
    }

    public class CommonSessionVar
    {
        public bool _FinishGetSession { get; set; }

        public ContantType _ContantType { get; set; }

        public string _InvokedMethodName { get; set; }

        public bool _IsDirty { get; set; }

        public bool _IsValidMSISDN { get; set; }

        public string _APISessionId { get; set; }

        public string _OSVersion { get; set; }

        public VMKSAAuthentication auth { get; set; }
    }

    public sealed class ClientContext
    {
        private static ConcurrentDictionary<string, APISession> _apiSession = new ConcurrentDictionary<string, APISession>();
        private static ConcurrentDictionary<string, CommonSessionVar> _Internal = new ConcurrentDictionary<string, CommonSessionVar>();

        //private List<string> PreLoginServicesNames = new List<string>();

        private ClientContext()
        {
        }

        public static void LocalClear()
        {
            _apiSession = new ConcurrentDictionary<string, APISession>();

            _Internal = new ConcurrentDictionary<string, CommonSessionVar>();
        }

        public static APISession GetInstancebyKey(string Key)
        {
            APISession retrievedValue;
            string searchKey = Key;
            if (_apiSession.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue;
            }
            else
            {
                return null;
            }
        }

        public static APISession Instance
        {
            get
            {
                string searchKey = string.Empty;
                APISession retrievedValue;
                if (HttpContext.Current.Items["APISessionId"] != null)
                    searchKey = HttpContext.Current.Items["APISessionId"].ToString();
                if (_apiSession.TryGetValue(searchKey, out retrievedValue))
                {
                    return retrievedValue;
                }
                else
                {
                    return null;
                }
            }
            set
            {
                _apiSession.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), value,
                                    (key, existingVal) =>
                                    {
                                        if (value == existingVal)
                                        {
                                            existingVal = value;
                                        }
                                        return existingVal;
                                    });
            }
        }

        public static void ClearSession(string APISessionId)
        {

       //     LPLogger.Information(string.Format("method name <<< ClearSession>>> ::: Session =<<<{0}>>> ****** Internal=<<<{1}>>> ", _apiSession.Count, _Internal.Count));
            APISession retrievedValue;
            CommonSessionVar CommonSessionRetrievedValue;
            _apiSession.TryRemove(APISessionId, out retrievedValue);
            _Internal.TryRemove(APISessionId, out CommonSessionRetrievedValue);
        }
        public static void ClearOnlySession(string APISessionId)
        {
            APISession retrievedValue;
            if (!string.IsNullOrEmpty(APISessionId))
            _apiSession.TryRemove(APISessionId, out retrievedValue);
        }

        public static string InvokedMethodName()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return null;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue._InvokedMethodName;
            }
            else
            {
                return null;
            }
        }

        public static bool Dirty()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return false;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue._IsDirty;
            }
            else
            {
                return false;
            }
        }

        public static bool IsValidMSISDN()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return false;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue._IsValidMSISDN;
            }
            else
            {
                return false;
            }
        }

        public static VMKSAAuthentication GetAuthInfo()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return null;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue.auth;
            }
            else
            {
                return null;
            }
        }

        public static ContantType ContantType()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return LP.WSC.Core.SessionsManagement.ContantType.Json;
            ;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue._ContantType;
            }
            else
            {
                return LP.WSC.Core.SessionsManagement.ContantType.Xml;
            }
        }

        public static bool FinishGetSession()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return true;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue._FinishGetSession;
            }
            else
            {
                return false;
            }
        }

        public static string OSVersion()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return null;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue._OSVersion;
            }
            else
            {
                return null;
            }
        }

        public static string APISessionId()
        {
            CommonSessionVar retrievedValue;
            if (HttpContext.Current.Items["APISessionId"] == null)
                return null;
            string searchKey = HttpContext.Current.Items["APISessionId"].ToString();
            if (_Internal.TryGetValue(searchKey, out retrievedValue))
            {
                return retrievedValue._APISessionId;
            }
            else
            {
                return null;
            }
        }

        public static void APISessionId(string value)
        {
            if (HttpContext.Current.Items["APISessionId"] != null)
            {
                _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { _APISessionId = value },
                    (key, existingVal) =>
                    {
                        if (value != existingVal._APISessionId)
                        {
                            existingVal._APISessionId = value;
                        }
                        return existingVal;
                    });
            }
        }

        public static void SetAuthInfo(VMKSAAuthentication value)
        {
            if (HttpContext.Current.Items["APISessionId"] != null)
            {
                _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { auth = value },
                    (key, existingVal) =>
                    {
                        existingVal.auth = value;

                        return existingVal;
                    });
            }
        }

        public static void OSVersion(string value)
        {
            if (HttpContext.Current.Items["APISessionId"] != null)
            {
                _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { _OSVersion = value },
                  (key, existingVal) =>
                  {
                      if (value != existingVal._OSVersion)
                      {
                          existingVal._OSVersion = value;
                      }
                      return existingVal;
                  });
            }
        }

        public static void FinishGetSession(bool value)
        {
            if (HttpContext.Current.Items["APISessionId"] != null)
            {
                _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { _FinishGetSession = value },
                (key, existingVal) =>
                {
                    if (value != existingVal._FinishGetSession)
                    {
                        existingVal._FinishGetSession = value;
                    }
                    return existingVal;
                });
            }
        }

        public static void InvokedMethodName(string value)
        {
            if (HttpContext.Current.Items["APISessionId"] != null)
            {
                _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { _InvokedMethodName = value },
               (key, existingVal) =>
               {
                   if (value != existingVal._InvokedMethodName)
                   {
                       existingVal._InvokedMethodName = value;
                   }
                   return existingVal;
               });
            }
        }

        public static void Dirty(bool value)
        {
            if (HttpContext.Current.Items["APISessionId"] == null)
                return;

            _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { _IsDirty = value },
      (key, existingVal) =>
      {
          if (value != existingVal._IsDirty)
          {
              existingVal._IsDirty = value;
          }
          return existingVal;
      });
        }

        public static void IsValidMSISDN(bool value)
        {
            if (HttpContext.Current.Items["APISessionId"] != null)
            {
                _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { _IsValidMSISDN = value },
     (key, existingVal) =>
     {
         if (value != existingVal._IsValidMSISDN)
         {
             existingVal._IsValidMSISDN = value;
         }
         return existingVal;
     });
            }
        }

        public static void ContantType(ContantType value)
        {
            if (HttpContext.Current.Items["APISessionId"] != null)
            {
                _Internal.AddOrUpdate(HttpContext.Current.Items["APISessionId"].ToString(), new CommonSessionVar() { _ContantType = value },
    (key, existingVal) =>
    {
        if (value != existingVal._ContantType)
        {
            existingVal._ContantType = value;
        }
        return existingVal;
    });
            }
        }
    }

    public static class HttpClientContext
    {
        public static void Add(string key, string value)
        {
            if (HttpContext.Current.Session[key] == null)
            {
                HttpContext.Current.Session.Add(key, value);
            }
            else
                HttpContext.Current.Session[key] = value;
           }
        public static string Get(string key)
        {
            return (HttpContext.Current.Session[key]??"").ToString();
        }

        public static Dictionary<string, string> GetAllKeys()
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            foreach (string key in HttpContext.Current.Session.Keys)
            {
                keys.Add(key, (HttpContext.Current.Session[key] ?? "").ToString());
            }
            return keys;
        }

    }
}