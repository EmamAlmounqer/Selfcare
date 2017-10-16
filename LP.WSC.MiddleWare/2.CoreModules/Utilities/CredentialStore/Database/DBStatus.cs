using System;
using System.Collections.Generic;
using System.Data;
using LP.Core.Utilities.CredentialStore.Base;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal partial class DBStatus : EntityBase<CredentialStore>
	{
        #region Table Field Names
		private const string TableFieldName_ID = "ID";
		private const string TableFieldName_Name = "Name";
        private const string TableFieldName_ForeignName = "ForeignName";
        #endregion

        #region Command Parameter Names
		private static readonly string CommandParameterName_ID = _providerParameterPrefix + TableFieldName_ID;
		private static readonly string CommandParameterName_Name = _providerParameterPrefix + TableFieldName_Name;
        private static readonly string CommandParameterName_ForeignName = _providerParameterPrefix +
                                                                  TableFieldName_ForeignName;
        #endregion

        #region Entity Private Fields
		private System.Int32 _iD;
		private System.String _name;
        private System.String _ForeignName;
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
        public System.String ForeignName
        {
            get { return _ForeignName; }
            set { _ForeignName = value; }
        }        
        #endregion
        
        #region Constructors
        public DBStatus(DAProvider<CredentialStore> dataLayer)
            : base(dataLayer)
        { }
        #endregion        

        #region Public Methods
        public void Insert()
        {
            _dataLayer.PrepareCommand("InsertStatus");

            _dataLayer.AddInputParam(CommandParameterName_Name, _name, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_ForeignName, _ForeignName, DbType.String);

            _dataLayer.AddOutputParam(CommandParameterName_ID, DbType.Int32);

            _dataLayer.ExecuteNonQuery();

            _iD = (System.Int32)_dataLayer.GetOutputParamValue(CommandParameterName_ID);
        }

        public void Update()
        {
            DataLayer.PrepareCommand("UpdateStatus");

            _dataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.Int32);
            _dataLayer.AddInputParam(CommandParameterName_Name, _name, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_ForeignName, _ForeignName, DbType.String);

            DataLayer.ExecuteNonQuery();
        }

        public void Delete()
        {
            DataLayer.PrepareCommand("DeleteStatus");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.Int32);

            DataLayer.ExecuteNonQuery();
        }

        public void Populate()
        {
            DataLayer.PrepareCommand("GetStatus");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.Int32);

            using (IDataReader reader = DataLayer.ExecuteReader(CommandBehavior.SingleRow))
            {
				if (reader.Read())
				{
						_iD = (System.Int32)reader[TableFieldName_ID];
						_name = (System.String)reader[TableFieldName_Name];
                        _ForeignName = (System.String)reader[TableFieldName_ForeignName];
                }
            }
        }  
        
        static public List<DBStatus> GetList(DAProvider<CredentialStore> dataLayer)
        {
            List<DBStatus> statusList = new List<DBStatus>();

            dataLayer.PrepareCommand("GetStatusList");

            using (IDataReader reader = dataLayer.ExecuteReader())
            {
				DBStatus statusItem;
				
                while (reader.Read())
                {
                    statusItem = new DBStatus(dataLayer);

                    statusItem._iD = (System.Int32)reader[TableFieldName_ID];
                    statusItem._name = (System.String)reader[TableFieldName_Name];
                    statusItem._ForeignName = (System.String)reader[TableFieldName_ForeignName];

                    statusList.Add(statusItem);
                }
            }

            return statusList;
        }
        #endregion  
	}
}

