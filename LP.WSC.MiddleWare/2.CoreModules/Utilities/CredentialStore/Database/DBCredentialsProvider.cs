using System.Collections.Generic;
using LP.Core.Utilities.CredentialStore.Base;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal class DBCredentialsProvider : ICredentialsProvider
    {
        #region ICredentialsProvider Members

        public User GetUser(string userId)
        {
            DBUser dbUser = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbUser = new DBUser(credentialStoreDataLayer);
                dbUser.ID = userId;
                dbUser.Populate();
            }

            return TranslateDBUserToUser(dbUser);
        }

      

        public Role GetRole(string roleId)
        {
            DBRole dbRole = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbRole = new DBRole(credentialStoreDataLayer);
                dbRole.Id = roleId;
                dbRole.Populate();
            }

            return TranslateDBRoleToRole(dbRole);
        }

        public User IsUserExist(string userName)
        {
            DBUser dbUser = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbUser = new DBUser(credentialStoreDataLayer);
                dbUser.UserName = userName;
                dbUser.IsUserExist();
            }

            return TranslateDBUserToUser(dbUser);
        }

        public Role IsRoleExist(string roleName)
        {
            DBRole dbRole = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbRole = new DBRole(credentialStoreDataLayer);
                dbRole.Name = roleName;
                dbRole.IsRoleExist();
            }

            return TranslateDBRoleToRole(dbRole);
        }


        public List<User> GetUsers()
        {
            List<DBUser> dbUsers = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbUsers = DBUser.GetList(credentialStoreDataLayer);
            }

            List<User> users = new List<User>(dbUsers.Count);

            foreach (DBUser dbUser in dbUsers)
            {
                users.Add(TranslateDBUserToUser(dbUser));
            }

            return users;
        }

        public List<Role> GetRoles()
        {
            List<DBRole> dbRoles = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbRoles = DBRole.GetList(credentialStoreDataLayer);
            }

            List<Role> roles = new List<Role>(dbRoles.Count);

            foreach (DBRole dbRole in dbRoles)
            {
                roles.Add(TranslateDBRoleToRole(dbRole));
            }

            return roles;
        }

        public List<User> GetRoleUsers(string roleId)
        {
            List<DBUser> dbUsers = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbUsers = DBRoleUser.GetRoleUsers(credentialStoreDataLayer, roleId);
            }

            List<User> users = new List<User>(dbUsers.Count);

            foreach (DBUser dbUser in dbUsers)
            {
                users.Add(TranslateDBUserToUser(dbUser));
            }

            return users;
        }

        public List<Role> GetUserRoles(string userId)
        {
            List<DBRole> dbRoles = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbRoles = DBRoleUser.GetUserRoles(credentialStoreDataLayer, userId);
            }

            List<Role> roles = new List<Role>(dbRoles.Count);

            foreach (DBRole dbRole in dbRoles)
            {
                roles.Add(TranslateDBRoleToRole(dbRole));
            }

            return roles;
        }

        public void InsertUser(User user)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                user.StatusID = (int)UserStatusEnum.Active;
                DBUser dbUser = TranslateUserToDBUser(user, credentialStoreDataLayer);
                dbUser.Insert();

                //update the identity...
                user.Id = dbUser.ID;
            }
        }

        public void UpdateUser(User user)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBUser dbUser = TranslateUserToDBUser(user, credentialStoreDataLayer);
                dbUser.Update();
            }
        }

        public void DeleteUser(string userId)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBUser dbUser = new DBUser(credentialStoreDataLayer);
                dbUser.ID = userId;
                dbUser.Delete();
            }
        }

        public void InsertRole(Role role)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRole dbRole = TranslateRoleToDBRole(role, credentialStoreDataLayer);
                dbRole.Insert();

                //update the identity...
                role.Id = dbRole.Id;
            }
        }

        public void UpdateRole(Role role)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRole dbRole = TranslateRoleToDBRole(role, credentialStoreDataLayer);
                dbRole.Update();
            }
        }

        public void DeleteRole(string roleId)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRole dbRole = new DBRole(credentialStoreDataLayer);
                dbRole.Id = roleId;
                dbRole.Delete();
            }
        }

        public Status GetStatus(int statusId)
        {
            DBStatus dbStatus = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbStatus = new DBStatus(credentialStoreDataLayer);
                dbStatus.ID = statusId;
                dbStatus.Populate();
            }

            return TranslateDBStatusToStatus(dbStatus);
        }

        public List<Status> GetStatuses()
        {
            List<DBStatus> dbStatuses = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbStatuses = DBStatus.GetList(credentialStoreDataLayer);
            }

            List<Status> statuses = new List<Status>(dbStatuses.Count);

            foreach (DBStatus dbStatus in dbStatuses)
            {
                statuses.Add(TranslateDBStatusToStatus(dbStatus));
            }

            return statuses;
        }

        public List<Privilage> GetPrivilages()
        {
            List<DBPrivilage> dbPrivilages = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbPrivilages = DBPrivilage.GetList(credentialStoreDataLayer);
            }

            List<Privilage> privilages = new List<Privilage>(dbPrivilages.Count);

            foreach (DBPrivilage dbPrivilage in dbPrivilages)
            {
                privilages.Add(TranslateDBPrivilageToPrivilage(dbPrivilage));
            }

            return privilages;
        }

        public List<Privilage> GetRolePrivilages(string roleId)
        {
            List<DBPrivilage> dbPrivilages = null;
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                dbPrivilages = DBRolePrivilages.GetRolePrivilages(credentialStoreDataLayer, roleId);
            }

            List<Privilage> privilages = new List<Privilage>(dbPrivilages.Count);

            foreach (DBPrivilage dbPrivilage in dbPrivilages)
            {
                privilages.Add(TranslateDBPrivilageToPrivilage(dbPrivilage));
            }

            return privilages;
        }

        public void InsertUserRole(string userId, string roleId)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRoleUser dbRoleUser = new DBRoleUser(credentialStoreDataLayer);
                dbRoleUser.UserID = userId;
                dbRoleUser.RoleID = roleId;

                dbRoleUser.Insert();
            }
        }

        public void DeleteUserRoles(string userId)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRoleUser dbRoleUser = new DBRoleUser(credentialStoreDataLayer);
                dbRoleUser.UserID = userId;

                dbRoleUser.DeleteUserRoles();
            }
        }

        public void DeleteRoleUsers(string roleId)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRoleUser dbRoleUser = new DBRoleUser(credentialStoreDataLayer);
                dbRoleUser.RoleID = roleId;

                dbRoleUser.DeleteRoleUsers();
            }
        }

        public void InsertRolePrivilage(string roleId, int privilageId)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRolePrivilages dbRolePrivilages = new DBRolePrivilages(credentialStoreDataLayer);
                dbRolePrivilages.RoleID = roleId;
                dbRolePrivilages.PrivilageID = privilageId;

                dbRolePrivilages.Insert();
            }
        }

        public void DeleteRolePrivilages(string roleId)
        {
            using (DAProvider<CredentialStore> credentialStoreDataLayer = new DAProvider<CredentialStore>())
            {
                DBRolePrivilages dbRolePrivilages = new DBRolePrivilages(credentialStoreDataLayer);
                dbRolePrivilages.RoleID = roleId;

                dbRolePrivilages.DeleteRolePrivilages();
            }
        }

        #endregion

        #region Private Methods

        private User TranslateDBUserToUser(DBUser dbUser)
        {
            if(dbUser == null)
            {
                return null;
            }

            User user = new User();
            user.Id = dbUser.ID;
            user.UserName = dbUser.UserName;
            user.Password = dbUser.Password;
            user.FullName = dbUser.FullName;
            user.CompanyName = dbUser.CompanyName;
            user.PhoneNumber = dbUser.PhoneNumber;
            user.Email = dbUser.Email;
            user.StatusID = dbUser.StatusID;
            user.CreatingUserID = dbUser.CreatingUserID;
            user.CreationDateTime = dbUser.CreationDateTime;
            user.LastUpdate = dbUser.LastUpdate;
            user.CreatingUserName = dbUser.CreatingUserName;
            user.StatusName = dbUser.StatusName;

            return user;
        }

        private Role TranslateDBRoleToRole(DBRole dbRole)
        {
            if (dbRole == null)
            {
                return null;
            }

            Role role = new Role();
            role.Id = dbRole.Id;
            role.Name = dbRole.Name;
            role.Description = dbRole.Description;
            role.CreatingUserID = dbRole.CreatingUserID;
            role.CreationDateTime = dbRole.CreationDateTime;
            role.LastUpdate = dbRole.LastUpdate;
            role.CreatingUserName = dbRole.CreatingUserName;
            role.StatusID = dbRole.StatusID;
            role.StatusName = dbRole.StatusName;

            return role;
        }

        private Status TranslateDBStatusToStatus(DBStatus dbStatus)
        {
            if (dbStatus == null)
            {
                return null;
            }

            Status status = new Status();
            status.Id = dbStatus.ID;
            status.Name = dbStatus.Name;
            status.ForeignName = dbStatus.ForeignName;

            return status;
        }

        private Privilage TranslateDBPrivilageToPrivilage(DBPrivilage dbPrivilage)
        {
            if (dbPrivilage == null)
            {
                return null;
            }

            Privilage privilage = new Privilage();
            privilage.Id = dbPrivilage.ID;
            privilage.Name = dbPrivilage.Name;
            privilage.Description = dbPrivilage.Description;

            return privilage;
        }

        private DBUser TranslateUserToDBUser(User user, DAProvider<CredentialStore> credentialStoreDataLayer)
        {
            if (user == null)
            {
                return null;
            }

            DBUser dbUser = new DBUser(credentialStoreDataLayer);
            dbUser.ID = user.Id;
            dbUser.UserName = user.UserName;
            dbUser.Password = user.Password;
            dbUser.FullName = user.FullName;
            dbUser.CompanyName = user.CompanyName;
            dbUser.PhoneNumber = user.PhoneNumber;
            dbUser.Email = user.Email;
            dbUser.StatusID = user.StatusID;
            dbUser.CreatingUserID = user.CreatingUserID;
            dbUser.CreationDateTime = user.CreationDateTime;
            dbUser.LastUpdate = user.LastUpdate;
            dbUser.CreatingUserName = user.CreatingUserName;
            dbUser.StatusName = user.StatusName;

            return dbUser;
        }

        private DBRole TranslateRoleToDBRole(Role role, DAProvider<CredentialStore> credentialStoreDataLayer)
        {
            if (role == null)
            {
                return null;
            }

            DBRole dbRole = new DBRole(credentialStoreDataLayer);
            dbRole.Id = role.Id;
            dbRole.Name = role.Name;
            dbRole.Description = role.Description;
            dbRole.CreatingUserID = role.CreatingUserID;
            dbRole.CreationDateTime = role.CreationDateTime;
            dbRole.LastUpdate = role.LastUpdate;
            dbRole.CreatingUserName = role.CreatingUserName;
            dbRole.StatusID = role.StatusID;
            dbRole.StatusName = role.StatusName;

            return dbRole;
        }

        private DBStatus TranslateStatusToDBStatus(Status status, DAProvider<CredentialStore> credentialStoreDataLayer)
        {
            if (status == null)
            {
                return null;
            }

            DBStatus dbStatus = new DBStatus(credentialStoreDataLayer);
            dbStatus.ID = status.Id;
            dbStatus.Name = status.Name;

            return dbStatus;
        }

        private DBPrivilage TranslatePrivilageToDBPrivilage(Privilage privilage, DAProvider<CredentialStore> credentialStoreDataLayer)
        {
            if (privilage == null)
            {
                return null;
            }

            DBPrivilage dbPrivilage = new DBPrivilage(credentialStoreDataLayer);
            dbPrivilage.ID = privilage.Id;
            dbPrivilage.Name = privilage.Name;
            dbPrivilage.Description = privilage.Description;

            return dbPrivilage;
        }

        #endregion
    }

    public enum CredentialStore
    {
    }
}