using System.Collections.Generic;
using System.Data;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal class DBRolePrivilages : EntityBase<CredentialStore>
	{
        #region Table Field Names
		private const string TableFieldName_RoleID = "RoleID";
		private const string TableFieldName_PrivilageID = "PrivilageID";
        #endregion

        #region Command Parameter Names
		private static readonly string CommandParameterName_RoleID = _providerParameterPrefix + TableFieldName_RoleID;
		private static readonly string CommandParameterName_PrivilageID = _providerParameterPrefix + TableFieldName_PrivilageID;
        #endregion

        #region Entity Private Fields
		private System.String _roleID;
		private System.Int32 _privilageID;
        #endregion

        #region Entity Public Fields
		public System.String RoleID
		{
			get { return _roleID; }
			set { _roleID = value; }
		}
		public System.Int32 PrivilageID
		{
			get { return _privilageID; }
			set { _privilageID = value; }
		}
        #endregion
        
        #region Constructors
        public DBRolePrivilages(DAProvider<CredentialStore> dataLayer)
            : base(dataLayer)
        { }
        #endregion        

        #region Public Methods

        public void Insert()
        {
            _dataLayer.PrepareCommand("InsertRolePrivilages");

            _dataLayer.AddInputParam(CommandParameterName_RoleID, _roleID, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_PrivilageID, _privilageID, DbType.Int32);


            _dataLayer.ExecuteNonQuery();

        }

        public void DeleteRolePrivilages()
        {
            DataLayer.PrepareCommand("DeleteRolePrivilages");

            _dataLayer.AddInputParam(CommandParameterName_RoleID, _roleID, DbType.String);

            DataLayer.ExecuteNonQuery();
        }

        public static List<DBPrivilage> GetRolePrivilages(DAProvider<CredentialStore> dataLayer, string roleId)
        {
            List<DBPrivilage> dbPrivilages = new List<DBPrivilage>();

            dataLayer.PrepareCommand("GetRolePrivilages");

            dataLayer.AddInputParam(CommandParameterName_RoleID, roleId, DbType.String);

            using (IDataReader reader = dataLayer.ExecuteReader())
            {
                while (reader.Read())
                {
                    DBPrivilage dbPrivilage = new DBPrivilage(dataLayer);

                    DBPrivilage.FillEntity(reader, dbPrivilage);

                    dbPrivilages.Add(dbPrivilage);
                }
            }

            return dbPrivilages;
        }


        #endregion  
	}
}

