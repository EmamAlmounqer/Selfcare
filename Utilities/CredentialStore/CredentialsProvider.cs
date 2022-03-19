using System;
using System.Collections.Generic;
using System.Configuration;
using LP.Core.Utilities.CredentialStore.ActiveDirectory;
using LP.Core.Utilities.CredentialStore.Base;
using LP.Core.Utilities.CredentialStore.Database;
using System.Text;
using LP.Core.Utilities.Caching;
using LP.Core.Utilities.Caching.Expirations;
using System.Linq;

namespace LP.Core.Utilities.CredentialStore
{
    public static class CredentialsProvider
    {
        private static ICredentialsProvider _credentialsProvider = null;

        private const string _usersCacheKey = "LP.Core.Utilities.CredentialStore.CredentialsProvider.Users";
        private const string _rolesCacheKey = "LP.Core.Utilities.CredentialStore.CredentialsProvider.Roles";
        private const string _userRolesCacheKeyBase = "LP.Core.Utilities.CredentialStore.CredentialsProvider.UserRoles.";

        private static object _usersSynchObject = new object();
        private static object _rolesSynchObject = new object();
        private static object _userRolesSynchObject = new object();

        static CredentialsProvider()
        {
            //Get provider type from configuration file app settings section...
            bool useADProvider = false; //Default to DBProvider
            try
            {
                useADProvider =
                    bool.Parse(
                        ConfigurationManager.AppSettings[
                            "LP.Core.Utilities.CredentialStore.CredentialsProvider.UseActiveDirectory"]);
            }
            catch
            {
            }

            if (useADProvider)
            {
                string activeDirectoryPath = ConfigurationManager.AppSettings[
                        "LP.Core.Utilities.CredentialStore.CredentialsProvider.ActiveDirectoryPath"];

                bool useActiveDirectoryNewProvider = false;
                bool.TryParse(
                    ConfigurationManager.AppSettings["LP.Core.Utilities.CredentialStore.CredentialsProvider.UseActiveDirectoryNewProvider"],
                    out useActiveDirectoryNewProvider);

                if (useActiveDirectoryNewProvider)
                {
                    _credentialsProvider = new ADCredentialsProviderExchange2010(activeDirectoryPath);
                }
                else
                {
                    _credentialsProvider = new ADCredentialsProvider(activeDirectoryPath);
                }
            }
            else
            {
                _credentialsProvider = new DBCredentialsProvider();
            }
        }

        public static User GetUser(string userId, bool getFromCache)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            if (!getFromCache)
            {
                InvalidateUsersCache();
            }

            Dictionary<string, User> users = GetUsersFromCache();
            if (!users.ContainsKey(userId))
            {
                return null;
            }

            return users[userId];
        }

        public static User IsUserExist(string userName, bool getFromCache)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return null;
            }

            if (!getFromCache)
            {
                InvalidateUsersCache();
            }

            List<User> users = GetUsersFromCache().Values.ToList();

            return (from item in users where item.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase) select item).FirstOrDefault();
        }

        public static Role IsRoleExist(string roleName, bool getFromCache)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                return null;
            }

            if (!getFromCache)
            {
                InvalidateRolesCache();
            }

            List<Role> roles = GetRolesFromCache().Values.ToList();

            return (from item in roles where item.Name == roleName select item).FirstOrDefault();
        }

        public static Role GetRole(string roleId, bool getFromCache)
        {
            if (string.IsNullOrWhiteSpace(roleId))
            {
                return null;
            }

            if (!getFromCache)
            {
                InvalidateRolesCache();
            }

            Dictionary<string, Role> roles = GetRolesFromCache();
            if (!roles.ContainsKey(roleId))
            {
                return null;
            }

            return roles[roleId];
        }

        public static List<User> GetUsers(bool getFromCache)
        {
            if (!getFromCache)
            {
                InvalidateUsersCache();
            } 
            
            return GetUsersFromCache().Values.ToList();
        }

        public static List<Role> GetRoles(bool getFromCache)
        {
            if (!getFromCache)
            {
                InvalidateRolesCache();
            } 
            
            return GetRolesFromCache().Values.ToList();
        }

        public static List<Role> GetUserRoles(string userId, bool getFromCache)
        {
            if (!getFromCache)
            {
                InvalidateUserRolesCache(userId);
            } 
            
            return GetUserRolesFromCache(userId);
        }

        public static string GetUserRoles(string userId, string delimiter, bool getFromCache)
        {
            if (!getFromCache)
            {
                InvalidateUserRolesCache(userId);
            }

            List<Role> roles = GetUserRolesFromCache(userId);

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < roles.Count; i++)
            {
                if (i == 0)
                {
                    sb.Append(roles[i].Id);
                }
                else
                {
                    sb.AppendFormat("{0}" + roles[i].Id, delimiter);
                }
            }

            return sb.ToString();
        }

        public static List<User> GetRoleUsers(string roleId)
        {
            return _credentialsProvider.GetRoleUsers(roleId);
        }

        public static void InsertUser(User user)
        {
            _credentialsProvider.InsertUser(user);
        }

        public static void UpdateUser(User user)
        {
            _credentialsProvider.UpdateUser(user);
        }

        public static void DeleteUser(string userId)
        {
            _credentialsProvider.DeleteUser(userId);
        }

        public static void InsertRole(Role role)
        {
            _credentialsProvider.InsertRole(role);
        }

        public static void UpdateRole(Role role)
        {
            _credentialsProvider.UpdateRole(role);
        }

        public static void DeleteRole(string roleId)
        {
            _credentialsProvider.DeleteRole(roleId);
        }

        public static Status GetStatus(int statusId)
        {
            return _credentialsProvider.GetStatus(statusId);
        }

        public static List<Status> GetStatuses()
        {
            return _credentialsProvider.GetStatuses();
        }

        public static List<Privilage> GetPrivilages()
        {
            return _credentialsProvider.GetPrivilages();
        }

        public static void InsertUserRole(string userId, string roleId)
        {
            _credentialsProvider.InsertUserRole(userId, roleId);
        }

        public static void DeleteUserRoles(string userId)
        {
            _credentialsProvider.DeleteUserRoles(userId);
        }

        public static void DeleteRoleUsers(string roleId)
        {
            _credentialsProvider.DeleteRoleUsers(roleId);
        }

        public static void InsertRolePrivilage(string roleId, int privilageId)
        {
            _credentialsProvider.InsertRolePrivilage(roleId, privilageId);
        }

        public static void DeleteRolePrivilages(string roleId)
        {
            _credentialsProvider.DeleteRolePrivilages(roleId);
        }

        public static List<Privilage> GetRolePrivilages(string roleId)
        {
            return _credentialsProvider.GetRolePrivilages(roleId);
        }

        private static Dictionary<string, User> GetUsersFromCache()
        {
            object cachedObject = CacheManager.Instance[_usersCacheKey];
            if (cachedObject == null)
            {
                lock (_usersSynchObject)
                {
                    cachedObject = CacheManager.Instance[_usersCacheKey];
                    if (cachedObject == null)
                    {
                        List<User> usersList = _credentialsProvider.GetUsers();

                        Dictionary<string, User> usersDict = new Dictionary<string, User>();
                        foreach (User user in usersList)
                        {
                            usersDict[user.Id] = user;
                        }

                        CacheManager.Instance.Add(_usersCacheKey, usersDict, new AbsoluteTime(DateTime.Now.AddHours(1)));

                        return usersDict;
                    }
                }
            }

            return (Dictionary<string, User>)cachedObject;
        }

        private static void InvalidateUsersCache()
        {
            if (CacheManager.Instance.Contains(_usersCacheKey))
            {
                lock (_usersSynchObject)
                {
                    if (CacheManager.Instance.Contains(_usersCacheKey))
                    {
                        CacheManager.Instance.Remove(_usersCacheKey);
                    }
                }
            }
        }

        private static Dictionary<string, Role> GetRolesFromCache()
        {
            object cachedObject = CacheManager.Instance[_rolesCacheKey];
            if (cachedObject == null)
            {
                lock (_rolesSynchObject)
                {
                    cachedObject = CacheManager.Instance[_rolesCacheKey];
                    if (cachedObject == null)
                    {
                        List<Role> rolesList = _credentialsProvider.GetRoles();

                        Dictionary<string, Role> rolesDict = new Dictionary<string, Role>();
                        foreach (Role role in rolesList)
                        {
                            rolesDict[role.Id] = role;
                        }

                        CacheManager.Instance.Add(_rolesCacheKey, rolesDict, new AbsoluteTime(DateTime.Now.AddHours(1)));

                        return rolesDict;
                    }
                }
            }

            return (Dictionary<string, Role>)cachedObject;
        }

        private static void InvalidateRolesCache()
        {
            if (CacheManager.Instance.Contains(_rolesCacheKey))
            {
                lock (_rolesSynchObject)
                {
                    if (CacheManager.Instance.Contains(_rolesCacheKey))
                    {
                        CacheManager.Instance.Remove(_rolesCacheKey);
                    }
                }
            }
        }

        private static List<Role> GetUserRolesFromCache(string userId)
        {
            string cacheKey = _userRolesCacheKeyBase + userId;
            object cachedObject = CacheManager.Instance[cacheKey];
            if (cachedObject == null)
            {
                lock (_userRolesSynchObject)
                {
                    cachedObject = CacheManager.Instance[cacheKey];
                    if (cachedObject == null)
                    {
                        List<Role> rolesList = _credentialsProvider.GetUserRoles(userId);

                        CacheManager.Instance.Add(cacheKey, rolesList, new SlidingTime(TimeSpan.FromMinutes(15)));

                        return rolesList;
                    }
                }
            }

            return (List<Role>)cachedObject;
        }

        private static void InvalidateUserRolesCache(string userId)
        {
            string cacheKey = _userRolesCacheKeyBase + userId;
            if (CacheManager.Instance.Contains(cacheKey))
            {
                lock (_userRolesSynchObject)
                {
                    if (CacheManager.Instance.Contains(cacheKey))
                    {
                        CacheManager.Instance.Remove(cacheKey);
                    }
                }
            }
        }
    }
}