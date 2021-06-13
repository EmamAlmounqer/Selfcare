using System;
using System.Collections.Generic;
using System.Data;
using LP.Core.Utilities.CredentialStore.Base;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal partial class DBPrivilage : EntityBase<CredentialStore>
	{
        #region Table Field Names
		private const string TableFieldName_ID = "ID";
		private const string TableFieldName_Name = "Name";
		private const string TableFieldName_Description = "Description";
        #endregion

        #region Command Parameter Names
		private static readonly string CommandParameterName_ID = _providerParameterPrefix + TableFieldName_ID;
		private static readonly string CommandParameterName_Name = _providerParameterPrefix + TableFieldName_Name;
		private static readonly string CommandParameterName_Description = _providerParameterPrefix + TableFieldName_Description;
        #endregion

        #region Entity Private Fields
		private System.Int32 _iD;
		private System.String _name;
		private System.String _description;
        #endregion

        #region Entity Public Fields
		public System.Int32 ID
		{
			get { return _iD; }
			set { _iD = value; }
		}
		public System.String Name
		{
			get { return _name; }
			set { _name = value; }
		}
		public System.String Description
		{
			get { return _description; }
			set { _description = value; }
		}
        #endregion
        
        #region Constructors
        public DBPrivilage(DAProvider<CredentialStore> dataLayer)
            : base(dataLayer)
        { }
        #endregion        

        #region Public Methods
        public void Insert()
        {
            _dataLayer.PrepareCommand("InsertPrivilage");

            _dataLayer.AddInputParam(CommandParameterName_Name, _name, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Description, _description, DbType.String);

            _dataLayer.AddOutputParam(CommandParameterName_ID, DbType.Int32);

            _dataLayer.ExecuteNonQuery();

            _iD = (System.Int32)_dataLayer.GetOutputParamValue(CommandParameterName_ID);
        }

        public void Update()
        {
            DataLayer.PrepareCommand("UpdatePrivilage");

            _dataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.Int32);
            _dataLayer.AddInputParam(CommandParameterName_Name, _name, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Description, _description, DbType.String);

            DataLayer.ExecuteNonQuery();
        }

        public void Delete()
        {
            DataLayer.PrepareCommand("DeletePrivilage");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.Int32);

            DataLayer.ExecuteNonQuery();
        }

        public void Populate()
        {
            DataLayer.PrepareCommand("GetPrivilage");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.Int32);

            using (IDataReader reader = DataLayer.ExecuteReader(CommandBehavior.SingleRow))
            {
				if (reader.Read())
				{
						_iD = (System.Int32)reader[TableFieldName_ID];
						_name = (System.String)reader[TableFieldName_Name];
						_description = (System.String)reader[TableFieldName_Description];
				}
            }
        }  
        
        static public List<DBPrivilage> GetList(DAProvider<CredentialStore> dataLayer)
        {
            List<DBPrivilage> privilageList = new List<DBPrivilage>();

            dataLayer.PrepareCommand("GetPrivilageList");

            using (IDataReader reader = dataLayer.ExecuteReader())
            {
				DBPrivilage privilageItem;
				
                while (reader.Read())
                {
                    privilageItem = new DBPrivilage(dataLayer);

                    privilageItem._iD = (System.Int32)reader[TableFieldName_ID];
                    privilageItem._name = (System.String)reader[TableFieldName_Name];
                    privilageItem._description = (System.String)reader[TableFieldName_Description];

                    privilageList.Add(privilageItem);
                }
            }

            return privilageList;
        }

        static public void FillEntity(IDataReader reader, DBPrivilage privilageObj)
        {
            privilageObj._iD = (System.Int32)reader[TableFieldName_ID];
            privilageObj._name = (System.String)reader[TableFieldName_Name];
            privilageObj._description = (System.String)reader[TableFieldName_Description];
        }
        #endregion  

	}
}

