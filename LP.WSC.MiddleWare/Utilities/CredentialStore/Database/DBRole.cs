using System;
using System.Collections.Generic;
using System.Data;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal partial class DBRole : EntityBase<CredentialStore>
    {
       #region Table Field Names
        private const string TableFieldName_ID = "ID";
        private const string TableFieldName_Name = "Name";
        private const string TableFieldName_Description = "Description";
        private const string TableFieldName_CreatingUserID = "CreatingUserID";
        private const string TableFieldName_CreationDateTime = "CreationDateTime";
        private const string TableFieldName_LastUpdate = "LastUpdate";
        private const string TableFieldName_StatusID = "StatusID";

        #endregion

        #region Command Parameter Names
        private static readonly string CommandParameterName_ID = _providerParameterPrefix + TableFieldName_ID;
        private static readonly string CommandParameterName_Name = _providerParameterPrefix + TableFieldName_Name;
        private static readonly string CommandParameterName_Description = _providerParameterPrefix + TableFieldName_Description;
        private static readonly string CommandParameterName_CreatingUserID = _providerParameterPrefix + TableFieldName_CreatingUserID;
        private static readonly string CommandParameterName_CreationDateTime = _providerParameterPrefix + TableFieldName_CreationDateTime;
        private static readonly string CommandParameterName_LastUpdate = _providerParameterPrefix + TableFieldName_LastUpdate;
        private static readonly string CommandParameterName_StatusID = _providerParameterPrefix + TableFieldName_StatusID;

        #endregion

        #region Entity Private Fields
        private System.String _iD;
        private System.String _name;
        private System.String _description;
        private System.String _creatingUserID;
        private System.DateTime _creationDateTime;
        private System.DateTime _lastUpdate;
        private System.Int32 _statusID;
        #endregion

        #region Entity Public Fields
        public System.String Id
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
        public System.String CreatingUserID
        {
            get { return _creatingUserID; }
            set { _creatingUserID = value; }
        }
        public System.DateTime CreationDateTime
        {
            get { return _creationDateTime; }
            set { _creationDateTime = value; }
        }
        public System.DateTime LastUpdate
        {
            get { return _lastUpdate; }
            set { _lastUpdate = value; }
        }
        public System.Int32 StatusID
        {
            get { return _statusID; }
            set { _statusID = value; }
        }
        #endregion

        #region Constructors
        public DBRole(DAProvider<CredentialStore> dataLayer)
            : base(dataLayer)
        { }
        #endregion
        #region Public Methods

        public void Insert()
        {
            //Create a new ID for the new role...
            _iD = Guid.NewGuid().ToString();

            _dataLayer.PrepareCommand("InsertRole");

            _dataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Name, _name, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Description, _description, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_CreatingUserID, _creatingUserID, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_CreationDateTime, DateTime.Now, DbType.DateTime);
            _dataLayer.AddInputParam(CommandParameterName_LastUpdate, DateTime.Now, DbType.DateTime);
            _dataLayer.AddInputParam(CommandParameterName_StatusID, _statusID, DbType.Int32);

            _dataLayer.ExecuteNonQuery();
        }

        public void Update()
        {
            DataLayer.PrepareCommand("UpdateRole");

            _dataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Name, _name, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Description, _description, DbType.String);
            //_dataLayer.AddInputParam(CommandParameterName_CreatingUserID, _creatingUserID, DbType.String);
            //_dataLayer.AddInputParam(CommandParameterName_CreationDateTime, _creationDateTime, DbType.DateTime);
            _dataLayer.AddInputParam(CommandParameterName_LastUpdate, DateTime.Now, DbType.DateTime);
            _dataLayer.AddInputParam(CommandParameterName_StatusID, _statusID, DbType.Int32);

            DataLayer.ExecuteNonQuery();
        }

        public void Delete()
        {
            DataLayer.PrepareCommand("DeleteRole");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);

            DataLayer.ExecuteNonQuery();
        }

        public void Populate()
        {
            DataLayer.PrepareCommand("GetRole");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);

            using (IDataReader reader = DataLayer.ExecuteReader(CommandBehavior.SingleRow))
            {
                if (reader.Read())
                {
                    FillEntity(reader, this);
                }
            }
        }

        static public List<DBRole> GetList(DAProvider<CredentialStore> dataLayer)
        {
            List<DBRole> roleList = new List<DBRole>();

            dataLayer.PrepareCommand("GetRoleList");

            using (IDataReader reader = dataLayer.ExecuteReader())
            {
                while (reader.Read())
                {
                    DBRole roleItem = new DBRole(dataLayer);

                    FillEntity(reader, roleItem);

                    roleList.Add(roleItem);
                }
            }

            return roleList;
        }

        static public void FillEntity(IDataReader reader, DBRole roleObj)
        {
            roleObj._iD                 = (System.String)reader[TableFieldName_ID];
            roleObj._name               = (System.String)reader[TableFieldName_Name];
            roleObj._description        = (reader[TableFieldName_Description] == DBNull.Value) ? string.Empty : (System.String)reader[TableFieldName_Description];
            roleObj._creatingUserID     = (System.String)reader[TableFieldName_CreatingUserID];
            roleObj._creationDateTime   = (System.DateTime)reader[TableFieldName_CreationDateTime];
            roleObj._lastUpdate         = (System.DateTime)reader[TableFieldName_LastUpdate];
            roleObj._creatingUserName   = (System.String)reader[TableFieldName_CreatingUserName];
            roleObj._statusID           = (System.Int32)reader[TableFieldName_StatusID];
            roleObj._statusName         = (System.String)reader[TableFieldName_StatusName];
        }

        #endregion
    }
}