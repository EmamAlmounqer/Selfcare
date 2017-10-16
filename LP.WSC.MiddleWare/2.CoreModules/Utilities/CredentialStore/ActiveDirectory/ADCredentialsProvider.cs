using System;
using System.Collections.Generic;
using LP.Core.Utilities.CredentialStore.Base;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Configuration;


namespace LP.Core.Utilities.CredentialStore.ActiveDirectory
{
    internal class ADCredentialsProvider : ICredentialsProvider
    {
        #region PrivateDataMembers

        DirectoryEntry root;
        string ADUsername;
        string ADPassword;
        string ADBasePath;

        DirectorySearcher mainSearcher = new DirectorySearcher();
        DirectoryEntry searchRoot = new DirectoryEntry();

        #endregion

        public ADCredentialsProvider(string activeDirectoryPath)
        {
            ADUsername = ConfigurationManager.AppSettings["LP.Core.Utilities.CredentialStore.CredentialsProvider.ActiveDirectoryUsername"];
            ADPassword = ConfigurationManager.AppSettings["LP.Core.Utilities.CredentialStore.CredentialsProvider.ActiveDirectoryPassword"];
            ADBasePath = ConfigurationManager.AppSettings["LP.Core.Utilities.CredentialStore.CredentialsProvider.ActiveDirectoryBasePath"];

            root = new DirectoryEntry(activeDirectoryPath, ADUsername, ADPassword);

            searchRoot.Username = ADUsername;
            searchRoot.Password = ADPassword;
        }

        #region ICredentialsProvider Members

        public User GetUser(string userId)
        {
            searchRoot.Path = ADBasePath + "OU=Users,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
            searchRoot.RefreshCache(new string[] { "company", "whenCreated", "mail", "CN", "objectGUID", "whenChanged", "telephoneNumber", "samaccountname", "userPassword" });
            mainSearcher.SearchRoot = searchRoot;
            mainSearcher.Filter = "(objectGUID=" + ConvertGuidToOctectString(userId) + ")";
            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("company");
            mainSearcher.PropertiesToLoad.Add("whenCreated");
            mainSearcher.PropertiesToLoad.Add("mail");
            mainSearcher.PropertiesToLoad.Add("CN");
            mainSearcher.PropertiesToLoad.Add("objectGUID");
            mainSearcher.PropertiesToLoad.Add("whenChanged");
            mainSearcher.PropertiesToLoad.Add("telephoneNumber");
            mainSearcher.PropertiesToLoad.Add("samaccountname");
            mainSearcher.PropertiesToLoad.Add("userPassword");

            SearchResult result = mainSearcher.FindOne();
            if (result != null)
                return SearchResultToUser(result);
            else
                return null;
        }

        public Role GetRole(string roleId)
        {
            DirectoryEntry searchRoot = new DirectoryEntry(ADBasePath + "  OU=Security Groups,OU=MyBusiness,DC=FRiENDiJordan,DC=local", ADUsername, ADPassword);
            searchRoot.RefreshCache(new string[] { "whenCreated", "description", "CN", "objectGUID", "whenChanged" });
            mainSearcher.SearchRoot = searchRoot;
            mainSearcher.Filter = "(objectGUID=" + ConvertGuidToOctectString(roleId) + ")";
            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("description");
            mainSearcher.PropertiesToLoad.Add("whenCreated");
            mainSearcher.PropertiesToLoad.Add("CN");
            mainSearcher.PropertiesToLoad.Add("objectGUID");
            mainSearcher.PropertiesToLoad.Add("whenChanged");

            SearchResult result = mainSearcher.FindOne();
            if (result != null)
                return SearchResultToRole(result);
            else
                return null;
        }

        public User IsUserExist(string userName)
        {
            if (userName.Contains("@"))
            {
                userName = userName.Split("@".ToCharArray())[0];
            }
            else if (userName.Contains("\\"))
            {
                userName = userName.Split("\\".ToCharArray())[1];
            }
            searchRoot.Path = ADBasePath + "OU=Users,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
            searchRoot.RefreshCache(new string[] { "company", "whenCreated", "mail", "CN", "objectGUID", "whenChanged", "telephoneNumber", "samaccountname", "userPassword" });

            mainSearcher.SearchRoot = searchRoot;
            mainSearcher.Filter = "(&(objectCategory=user)(sAMAccountName=" + userName + "))";
            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("company");
            mainSearcher.PropertiesToLoad.Add("whenCreated");
            mainSearcher.PropertiesToLoad.Add("mail");
            mainSearcher.PropertiesToLoad.Add("CN");
            mainSearcher.PropertiesToLoad.Add("objectGUID");
            mainSearcher.PropertiesToLoad.Add("whenChanged");
            mainSearcher.PropertiesToLoad.Add("telephoneNumber");
            mainSearcher.PropertiesToLoad.Add("samaccountname");
            mainSearcher.PropertiesToLoad.Add("userPassword");

            SearchResult result = mainSearcher.FindOne();

            if (result != null)
            {
                return SearchResultToUser(result);

            }
            else
                return null;
        }

        public Role IsRoleExist(string roleName)
        {
            searchRoot.Path = ADBasePath + "OU=Security Groups,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
            searchRoot.RefreshCache(new string[] { "whenCreated", "description", "CN", "objectGUID", "whenChanged" });

            mainSearcher.SearchRoot = searchRoot;

            mainSearcher.Filter = "(&(objectCategory=group)(CN=" + roleName + "))";
            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("description");
            mainSearcher.PropertiesToLoad.Add("whenCreated");
            mainSearcher.PropertiesToLoad.Add("CN");
            mainSearcher.PropertiesToLoad.Add("objectGUID");
            mainSearcher.PropertiesToLoad.Add("whenChanged");

            SearchResult result = mainSearcher.FindOne();

            if (result != null)
            {
                return SearchResultToRole(result);
            }
            else
                return null;
        }

        public User GetUserByUserName(string userName)
        {
            try
            {
                if (userName.Contains("@"))
                {
                    userName = userName.Split("@".ToCharArray())[0];
                }
                else if (userName.Contains("\\"))
                {
                    userName = userName.Split("\\".ToCharArray())[1];
                }
                searchRoot.Path = ADBasePath + "OU=Users,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
                searchRoot.RefreshCache(new string[] { "company", "whenCreated", "mail", "CN", "objectGUID", "whenChanged", "telephoneNumber", "samaccountname", "userPassword" });

                mainSearcher.SearchRoot = searchRoot;

                mainSearcher.Filter = "(&(objectCategory=user)(sAMAccountName=" + userName + "))";
                mainSearcher.PropertiesToLoad.Clear();
                mainSearcher.PropertiesToLoad.Add("company");
                mainSearcher.PropertiesToLoad.Add("whenCreated");
                mainSearcher.PropertiesToLoad.Add("mail");
                mainSearcher.PropertiesToLoad.Add("CN");
                mainSearcher.PropertiesToLoad.Add("objectGUID");
                mainSearcher.PropertiesToLoad.Add("whenChanged");
                mainSearcher.PropertiesToLoad.Add("telephoneNumber");
                mainSearcher.PropertiesToLoad.Add("samaccountname");
                mainSearcher.PropertiesToLoad.Add("userPassword");

                SearchResult result = mainSearcher.FindOne();

                if (result != null)
                {
                    return SearchResultToUser(result);

                }
                else
                    return null;
            }
            catch { return null; }
        }

        public List<User> GetUsers()
        {
            searchRoot.Path = ADBasePath + "OU=Users,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
            searchRoot.RefreshCache(new string[] { "company", "whenCreated", "mail", "CN", "objectGUID", "whenChanged", "telephoneNumber", "samaccountname", "userPassword" });

            mainSearcher.SearchRoot = searchRoot;

            mainSearcher.Filter = "(objectCategory=user)";

            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("company");
            mainSearcher.PropertiesToLoad.Add("whenCreated");
            mainSearcher.PropertiesToLoad.Add("mail");
            mainSearcher.PropertiesToLoad.Add("CN");
            mainSearcher.PropertiesToLoad.Add("objectGUID");
            mainSearcher.PropertiesToLoad.Add("whenChanged");
            mainSearcher.PropertiesToLoad.Add("telephoneNumber");
            mainSearcher.PropertiesToLoad.Add("samaccountname");
            mainSearcher.PropertiesToLoad.Add("userPassword");

            List<User> AllUsers = new List<User>();
            //Get All Group directory entries and convert to roles
            foreach (SearchResult result in mainSearcher.FindAll())
            {
                AllUsers.Add(SearchResultToUser(result));

            }

            return AllUsers;
        }

        public List<Role> GetRoles()
        {
            searchRoot.Path = ADBasePath + "OU=Security Groups,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
            searchRoot.RefreshCache(new string[] { "whenCreated", "description", "CN", "objectGUID", "whenChanged" });

            mainSearcher.SearchRoot = searchRoot;
            mainSearcher.Filter = "(objectCategory=group)";

            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("description");
            mainSearcher.PropertiesToLoad.Add("whenCreated");
            mainSearcher.PropertiesToLoad.Add("CN");
            mainSearcher.PropertiesToLoad.Add("objectGUID");
            mainSearcher.PropertiesToLoad.Add("whenChanged");

            List<Role> AllRoles = new List<Role>();
            //Get All Group directory entries and convert to roles
            foreach (SearchResult result in mainSearcher.FindAll())
            {
                AllRoles.Add(SearchResultToRole(result));

            }

            return AllRoles;
        }

        public List<User> GetRoleUsers(string roleId)
        {
            searchRoot.Path = ADBasePath + "OU=Security Groups,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
            searchRoot.RefreshCache(new string[] { "whenCreated", "description", "CN", "objectGUID", "whenChanged" });

            mainSearcher.SearchRoot = searchRoot;
            mainSearcher.Filter = "(objectGUID=" + ConvertGuidToOctectString(roleId) + ")";

            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("member");
            SearchResult groupToSearch = mainSearcher.FindOne();

            List<User> AllGroupUsers = new List<User>();
            if (groupToSearch != null)
            {
                if (groupToSearch.Properties["member"].Count != 0)
                {
                    //Check if there is more than one user
                    if (groupToSearch.Properties["member"].Count > 1)
                    {
                        for (int i = 0; i < groupToSearch.Properties["member"].Count; i++)
                        {
                            AllGroupUsers.Add(DirectoryEntryToUser(new DirectoryEntry(ADBasePath + groupToSearch.Properties["member"][i].ToString(), ADUsername, ADPassword)));

                        }
                    }
                    else
                    {
                        AllGroupUsers.Add(DirectoryEntryToUser(new DirectoryEntry(ADBasePath + groupToSearch.Properties["member"][0].ToString(), ADUsername, ADPassword)));
                    }
                }
            }
            return AllGroupUsers;

        }

        public List<Role> GetUserRoles(string userId)
        {
            searchRoot.Path = ADBasePath + "OU=Users,OU=MyBusiness,DC=FRiENDiJordan,DC=local";
            searchRoot.RefreshCache(new string[] { "company", "whenCreated", "mail", "CN", "objectGUID", "whenChanged", "telephoneNumber", "samaccountname", "userPassword" });


            mainSearcher.SearchRoot = searchRoot;
            mainSearcher.Filter = "(objectGUID=" + ConvertGuidToOctectString(userId) + ")";

            mainSearcher.PropertiesToLoad.Clear();
            mainSearcher.PropertiesToLoad.Add("memberof");

            SearchResult userToSearch = mainSearcher.FindOne();

            List<Role> AllUserGroups = new List<Role>();
            if (userToSearch != null)
            {
                if (userToSearch.Properties["memberof"].Count != 0)
                {
                    //Check if there is more than one group
                    if (userToSearch.Properties["memberof"].Count > 1)
                    {
                        for (int i = 0; i < userToSearch.Properties["memberof"].Count; i++)
                        {
                            DirectoryEntry userRole = new DirectoryEntry(ADBasePath + userToSearch.Properties["memberof"][i].ToString(), ADUsername, ADPassword);
                            AllUserGroups.Add(DirectoryEntryToRole(userRole));

                            if (userRole.Properties["memberof"].Count > 1)
                                foreach (string DN in (string[])userRole.Properties["memberof"].Value)
                                {
                                    DirectoryEntry roleMember = new DirectoryEntry(ADBasePath + DN, ADUsername, ADPassword);
                                    AllUserGroups.Add(DirectoryEntryToRole(roleMember));
                                }
                            else if (userRole.Properties["memberof"].Count == 1)
                            {
                                DirectoryEntry roleMember = new DirectoryEntry(ADBasePath + userRole.Properties["memberof"].Value.ToString(), ADUsername, ADPassword);
                                AllUserGroups.Add(DirectoryEntryToRole(roleMember));
                            }


                        }

                    }
                    else
                    {
                        AllUserGroups.Add(DirectoryEntryToRole(new DirectoryEntry(ADBasePath + userToSearch.Properties["memberof"][0].ToString(), ADUsername, ADPassword)));

                    }
                }
            }
            return AllUserGroups;


        }

        public void InsertUser(User user)
        {
            throw new NotImplementedException();
        }

        public void UpdateUser(User user)
        {
            throw new NotImplementedException();
        }

        public void DeleteUser(string userId)
        {
            throw new NotImplementedException();
        }

        public void InsertRole(Role role)
        {
            throw new NotImplementedException();
        }

        public void UpdateRole(Role role)
        {
            throw new NotImplementedException();
        }

        public void DeleteRole(string roleId)
        {
            throw new NotImplementedException();
        }

        public Status GetStatus(int statusId)
        {
            throw new NotImplementedException();
            //LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider dbCredentialProvider = new LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider();
            //return dbCredentialProvider.GetStatus(statusId);
        }

        public List<Status> GetStatuses()
        {
            throw new NotImplementedException();
            //LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider dbCredentialProvider = new LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider();
            //return dbCredentialProvider.GetStatuses();
        }

        public List<Privilage> GetPrivilages()
        {
            LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider dbCredentialProvider = new LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider();
            return dbCredentialProvider.GetPrivilages();
        }

        public List<Privilage> GetRolePrivilages(string roleId)
        {
            LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider dbCredentialProvider = new LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider();
            return dbCredentialProvider.GetRolePrivilages(roleId);
        }

        public void InsertUserRole(string userId, string roleId)
        {
            throw new NotImplementedException();
        }

        public void DeleteUserRoles(string userId)
        {
            throw new NotImplementedException();
        }

        public void DeleteRoleUsers(string roleId)
        {
            throw new NotImplementedException();
        }

        public void InsertRolePrivilage(string roleId, int privilageId)
        {
            LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider dbCredentialProvider = new LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider();
            dbCredentialProvider.InsertRolePrivilage(roleId, privilageId);
        }

        public void DeleteRolePrivilages(string roleId)
        {
            LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider dbCredentialProvider = new LP.Core.Utilities.CredentialStore.Database.DBCredentialsProvider();
            dbCredentialProvider.DeleteRolePrivilages(roleId);
        }

        #endregion

        #region PrivateMethods

        /// <summary>
        /// This method convert a directory entry to a Role by enumerating the entries properties
        /// </summary>
        /// <param name="entry">The entry to convert</param>
        /// <returns>The converted role</returns>
        private Role DirectoryEntryToRole(DirectoryEntry entry)
        {

            Role role = new Role();

            //Get the role ID
            Guid guid = new Guid((byte[])entry.Properties["objectGUID"].Value);
            role.Id = guid.ToString();

            //Get the role name --> There are many names, what name to return ?
            role.Name = entry.Properties["CN"].Value.ToString();


            //Get the role creation date
            DateTime creationDate = new DateTime();
            if (DateTime.TryParse(entry.Properties["whenCreated"].Value.ToString(), out creationDate))
            {
                role.CreationDateTime = creationDate;
            }
            else
            {
                role.CreationDateTime = DateTime.MinValue;
            }


            //Get the role last updated
            DateTime lastUpdateDate = new DateTime();
            if (DateTime.TryParse(entry.Properties["whenChanged"].Value.ToString(), out lastUpdateDate))
            {
                role.LastUpdate = lastUpdateDate;
            }
            else
            {
                role.LastUpdate = DateTime.MinValue;
            }

            //Get the role description
            if (entry.Properties["description"].Value != null)
                role.Description = entry.Properties["description"].Value.ToString();

            return role;

        }

        /// <summary>
        /// This methods converts a directory entry to a user
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private User DirectoryEntryToUser(DirectoryEntry entry)
        {
            User user = new User();

            if (entry.Properties["company"].Value != null)
                user.CompanyName = entry.Properties["company"].Value.ToString();

            DateTime creationDate = DateTime.MinValue;
            if (entry.Properties["whenCreated"].Value != null)
            {
                if (DateTime.TryParse(entry.Properties["whenCreated"].Value.ToString(), out creationDate))
                {
                    user.CreationDateTime = creationDate;
                }
                else
                {
                    user.CreationDateTime = DateTime.MinValue;
                }
            }

            if (entry.Properties["mail"].Value != null)
                user.Email = entry.Properties["mail"].Value.ToString();
            if (entry.Properties["CN"].Value != null)
                user.FullName = entry.Properties["CN"].Value.ToString();

            Guid guid = new Guid((byte[])entry.Properties["objectGUID"].Value);
            user.Id = guid.ToString();

            DateTime lastUpdateDate = DateTime.MinValue;
            if (entry.Properties["whenChanged"].Value != null)
            {
                if (DateTime.TryParse(entry.Properties["whenChanged"].Value.ToString(), out lastUpdateDate))
                {
                    user.LastUpdate = lastUpdateDate;
                }
                else
                {
                    user.LastUpdate = DateTime.MinValue;
                }
            }

            if (entry.Properties["telephoneNumber"].Value != null)
                user.PhoneNumber = entry.Properties["telephoneNumber"].Value.ToString();
            if (entry.Properties["sAMAccountName"].Value != null)
                user.UserName = entry.Properties["sAMAccountName"].Value.ToString();
            if (entry.Properties["userPassword"].Value != null)
                user.Password = entry.Properties["userPassword"].Value.ToString();


            return user;
        }

        /// <summary>
        /// Translates a search reslut object to a data contract User
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        private User SearchResultToUser(SearchResult result)
        {
            User user = new User();

            if (result.Properties["company"].Count != 0)
                user.CompanyName = result.Properties["company"][0].ToString();

            DateTime creationDate = DateTime.MinValue;
            if (result.Properties["whenCreated"].Count != 0)
            {
                if (DateTime.TryParse(result.Properties["whenCreated"][0].ToString(), out creationDate))
                {
                    user.CreationDateTime = creationDate;
                }
                else
                {
                    user.CreationDateTime = DateTime.MinValue;
                }
            }

            if (result.Properties["mail"].Count != 0)
                user.Email = result.Properties["mail"][0].ToString();
            if (result.Properties["CN"].Count != 0)
                user.FullName = result.Properties["CN"][0].ToString();

            Guid guid = new Guid((byte[])result.Properties["objectGUID"][0]);
            user.Id = guid.ToString();

            DateTime lastUpdateDate = DateTime.MinValue;
            if (result.Properties["whenChanged"].Count != 0)
            {
                if (DateTime.TryParse(result.Properties["whenChanged"][0].ToString(), out lastUpdateDate))
                {
                    user.LastUpdate = lastUpdateDate;
                }
                else
                {
                    user.LastUpdate = DateTime.MinValue;
                }
            }

            if (result.Properties["telephoneNumber"].Count != 0)
                user.PhoneNumber = result.Properties["telephoneNumber"][0].ToString();
            if (result.Properties["sAMAccountName"].Count != 0)
                user.UserName = result.Properties["sAMAccountName"][0].ToString();
            if (result.Properties["userPassword"].Count != 0)
                user.Password = result.Properties["userPassword"][0].ToString();


            return user;
        }

        /// <summary>
        /// Translates a search reslut object into a data contract role
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        private Role SearchResultToRole(SearchResult result)
        {
            Role role = new Role();

            //Get the role ID
            Guid guid = new Guid((byte[])result.Properties["objectGUID"][0]);
            role.Id = guid.ToString();

            //Get the role name --> There are many names, what name to return ?
            role.Name = result.Properties["CN"][0].ToString();


            //Get the role creation date
            DateTime creationDate = new DateTime();
            if (DateTime.TryParse(result.Properties["whenCreated"][0].ToString(), out creationDate))
            {
                role.CreationDateTime = creationDate;
            }
            else
            {
                role.CreationDateTime = DateTime.MinValue;
            }


            //Get the role last updated
            DateTime lastUpdateDate = new DateTime();
            if (DateTime.TryParse(result.Properties["whenChanged"][0].ToString(), out lastUpdateDate))
            {
                role.LastUpdate = lastUpdateDate;
            }
            else
            {
                role.LastUpdate = DateTime.MinValue;
            }

            //Get the role description
            if (result.Properties["description"].Count != 0)
                role.Description = result.Properties["description"][0].ToString();

            return role;
        }


        /// <summary>
        /// This methods converts the GUID into a queriable GUID
        /// </summary>
        /// <param name="objectGuid"></param>
        /// <returns></returns>
        private string ConvertGuidToOctectString(string objectGuid)
        {
            System.Guid guid = new Guid(objectGuid);
            byte[] byteGuid = guid.ToByteArray();
            string queryGuid = "";
            foreach (byte b in byteGuid)
            {
                queryGuid += @"\" + b.ToString("x2");
            }
            return queryGuid;
        }

        #endregion
    }
}