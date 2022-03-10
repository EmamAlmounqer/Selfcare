using System.Collections.Generic;
using System.Data;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal class DBRoleUser : EntityBase<CredentialStore>
    {
        #region Table Field Names

        private const string TableFieldName_RoleID = "RoleID";
        private const string TableFieldName_UserID = "UserID";

        #endregion

        #region Command Parameter Names

        private static readonly string CommandParameterName_RoleID = _providerParameterPrefix + TableFieldName_RoleID;
        private static readonly string CommandParameterName_UserID = _providerParameterPrefix + TableFieldName_UserID;

        #endregion

        #region Entity Private Fields

        private string _roleID = string.Empty;
        private string _userID = string.Empty;

        #endregion

        #region Entity Public Fields

        public string RoleID
        {
            get { return _roleID; }
            set { _roleID = value; }
        }

        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        #endregion

        #region Constructors

        public DBRoleUser(DAProvider<CredentialStore> dataLayer)
            : base(dataLayer)
        {
        }

        #endregion

        #region Public Methods

        public void Insert()
        {
            _dataLayer.PrepareCommand("InsertUserRoles");

            _dataLayer.AddInputParam(CommandParameterName_RoleID, _roleID, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_UserID, _userID, DbType.String);


            _dataLayer.ExecuteNonQuery();

        }

        public void DeleteUserRoles()
        {
            DataLayer.PrepareCommand("DeleteUserRoles");

            DataLayer.AddInputParam(CommandParameterName_UserID, _userID, DbType.String);

            DataLayer.ExecuteNonQuery();
        }

        public void DeleteRoleUsers()
        {
            DataLayer.PrepareCommand("DeleteRoleUsers");

            DataLayer.AddInputParam(CommandParameterName_RoleID, _roleID, DbType.String);

            DataLayer.ExecuteNonQuery();
        }

        public static List<DBUser> GetRoleUsers(DAProvider<CredentialStore> dataLayer, string roleId)
        {
            List<DBUser> dbUsers = new List<DBUser>();

            dataLayer.PrepareCommand("GetRoleUsers");

            dataLayer.AddInputParam(CommandParameterName_RoleID, roleId, DbType.String);

            using (IDataReader reader = dataLayer.ExecuteReader())
            {
                while (reader.Read())
                {
                    DBUser dbUser = new DBUser(dataLayer);

                    DBUser.FillEntity(reader, dbUser);

                    dbUsers.Add(dbUser);
                }
            }

            return dbUsers;
        }

        public static List<DBRole> GetUserRoles(DAProvider<CredentialStore> dataLayer, string userId)
        {
            List<DBRole> dbRoles = new List<DBRole>();

            dataLayer.PrepareCommand("GetUserRoles");

            dataLayer.AddInputParam(CommandParameterName_UserID, userId, DbType.String);

            using (IDataReader reader = dataLayer.ExecuteReader())
            {
                while (reader.Read())
                {
                    DBRole dbRole = new DBRole(dataLayer);

                    DBRole.FillEntity(reader, dbRole);

                    dbRoles.Add(dbRole);
                }
            }

            return dbRoles;
        }

        #endregion
    }
}