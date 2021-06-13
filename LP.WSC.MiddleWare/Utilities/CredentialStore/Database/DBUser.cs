using System;
using System.Collections.Generic;
using System.Data;
using System.Configuration;
using LP.Core.Utilities.CredentialStore.Base;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal partial class DBUser : EntityBase<CredentialStore>
    {
        #region Table Field Names
        private const string TableFieldName_ID = "ID";
        private const string TableFieldName_UserName = "UserName";
        private const string TableFieldName_Password = "Password";
        private const string TableFieldName_FullName = "FullName";
        private const string TableFieldName_CompanyName = "CompanyName";
        private const string TableFieldName_PhoneNumber = "PhoneNumber";
        private const string TableFieldName_Email = "Email";
        private const string TableFieldName_StatusID = "StatusID";
        private const string TableFieldName_CreatingUserID = "CreatingUserID";
        private const string TableFieldName_CreationDateTime = "CreationDateTime";
        private const string TableFieldName_LastUpdate = "LastUpdate";
        #endregion

        #region Command Parameter Names
        private static readonly string CommandParameterName_ID = _providerParameterPrefix + TableFieldName_ID;
        private static readonly string CommandParameterName_UserName = _providerParameterPrefix + TableFieldName_UserName;
        private static readonly string CommandParameterName_Password = _providerParameterPrefix + TableFieldName_Password;
        private static readonly string CommandParameterName_FullName = _providerParameterPrefix + TableFieldName_FullName;
        private static readonly string CommandParameterName_CompanyName = _providerParameterPrefix + TableFieldName_CompanyName;
        private static readonly string CommandParameterName_PhoneNumber = _providerParameterPrefix + TableFieldName_PhoneNumber;
        private static readonly string CommandParameterName_Email = _providerParameterPrefix + TableFieldName_Email;
        private static readonly string CommandParameterName_StatusID = _providerParameterPrefix + TableFieldName_StatusID;
        private static readonly string CommandParameterName_CreatingUserID = _providerParameterPrefix + TableFieldName_CreatingUserID;
        private static readonly string CommandParameterName_CreationDateTime = _providerParameterPrefix + TableFieldName_CreationDateTime;
        private static readonly string CommandParameterName_LastUpdate = _providerParameterPrefix + TableFieldName_LastUpdate;
        #endregion

        #region Entity Private Fields
        private System.String _iD;
        private System.String _userName;
        private System.String _password;
        private System.String _fullName;
        private System.String _companyName;
        private System.String _phoneNumber;
        private System.String _email;
        private System.Int32 _statusID;
        private System.String _creatingUserID;
        private System.DateTime _creationDateTime;
        private System.DateTime _lastUpdate;
        #endregion

        #region Entity Public Fields
        public System.String ID
        {
            get { return _iD; }
            set { _iD = value; }
        }
        public System.String UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }
        public System.String Password
        {
            get { return _password; }
            set { _password = value; }
        }
        public System.String FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }
        public System.String CompanyName
        {
            get { return _companyName; }
            set { _companyName = value; }
        }
        public System.String PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }
        public System.String Email
        {
            get { return _email; }
            set { _email = value; }
        }
        public System.Int32 StatusID
        {
            get { return _statusID; }
            set { _statusID = value; }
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
        #endregion

        #region Constructors
        public DBUser(DAProvider<CredentialStore> dataLayer)
            : base(dataLayer)
        { }
        #endregion

        #region Public Methods
        public void Insert()
        {
            //Create a new ID for the new user...
            _iD = Guid.NewGuid().ToString();

            //Get the default password from configuration
            string defaultPassword = ConfigurationManager.AppSettings["LP.Core.Utilities.CredentialStore.Database.DBUser.DefaultPassword"];


            _dataLayer.PrepareCommand("InsertUser");

            _dataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_UserName, _userName, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Password, defaultPassword, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_FullName, _fullName, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_CompanyName, _companyName, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_PhoneNumber, _phoneNumber, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Email, _email, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_StatusID, _statusID, DbType.Int32);
            _dataLayer.AddInputParam(CommandParameterName_CreatingUserID, _creatingUserID, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_CreationDateTime, DateTime.Now, DbType.DateTime);
            _dataLayer.AddInputParam(CommandParameterName_LastUpdate, DateTime.Now, DbType.DateTime);

            _dataLayer.ExecuteNonQuery();
        }

        public void Update()
        {
            DataLayer.PrepareCommand("UpdateUser");

            _dataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_UserName, _userName, DbType.String);
            //_dataLayer.AddInputParam(CommandParameterName_Password, _password, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_FullName, _fullName, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_CompanyName, _companyName, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_PhoneNumber, _phoneNumber, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_Email, _email, DbType.String);
            _dataLayer.AddInputParam(CommandParameterName_StatusID, _statusID, DbType.Int32);
            //_dataLayer.AddInputParam(CommandParameterName_CreatingUserID, _creatingUserID, DbType.String);
            //_dataLayer.AddInputParam(CommandParameterName_CreationDateTime, _creationDateTime, DbType.DateTime);
            _dataLayer.AddInputParam(CommandParameterName_LastUpdate, DateTime.Now, DbType.DateTime);

            DataLayer.ExecuteNonQuery();
        }

        public void Delete()
        {
            DataLayer.PrepareCommand("DeleteUser");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);

            DataLayer.ExecuteNonQuery();
        }

        public void Populate()
        {
            DataLayer.PrepareCommand("GetUser");

            DataLayer.AddInputParam(CommandParameterName_ID, _iD, DbType.String);

            using (IDataReader reader = DataLayer.ExecuteReader(CommandBehavior.SingleRow))
            {
                if (reader.Read())
                {
                    FillEntity(reader, this);
                }
            }
        }

        static public void FillEntity(IDataReader reader, DBUser userObj)
        {
            userObj._iD                 = (System.String)reader[TableFieldName_ID];
            userObj._userName           = (System.String)reader[TableFieldName_UserName];
            userObj._password           = (System.String)reader[TableFieldName_Password];
            userObj._fullName           = (System.String)reader[TableFieldName_FullName];
            userObj._companyName        = (reader[TableFieldName_CompanyName]== null)   ? string.Empty :(System.String)reader[TableFieldName_CompanyName];
            userObj._phoneNumber        = (reader[TableFieldName_PhoneNumber] == null)  ? string.Empty : (System.String)reader[TableFieldName_PhoneNumber];
            userObj._email              = (reader[TableFieldName_Email] == null)        ? string.Empty : (System.String)reader[TableFieldName_Email];
            userObj._statusID           = (System.Int32)reader[TableFieldName_StatusID];
            userObj._creatingUserID     = (System.String)reader[TableFieldName_CreatingUserID];
            userObj._creationDateTime   = (System.DateTime)reader[TableFieldName_CreationDateTime];
            userObj._lastUpdate         = (System.DateTime)reader[TableFieldName_LastUpdate];
            userObj._creatingUserName   = (System.String)reader[TableFieldName_CreatingUserName];
            userObj._statusName         = (System.String)reader[TableFieldName_StatusName];
        }

        static public List<DBUser> GetList(DAProvider<CredentialStore> dataLayer)
        {
            List<DBUser> userList = new List<DBUser>();

            dataLayer.PrepareCommand("GetUserList");

            using (IDataReader reader = dataLayer.ExecuteReader())
            {
                while (reader.Read())
                {
                    DBUser userItem = new DBUser(dataLayer);

                    FillEntity(reader, userItem);

                    userList.Add(userItem);
                }
            }

            return userList;
        }

         public void PopulatebyUserName()
        {
            DataLayer.PrepareCommand("GetUserByUserName");

            DataLayer.AddInputParam(CommandParameterName_UserName, _userName, DbType.String);

            using (IDataReader reader = DataLayer.ExecuteReader(CommandBehavior.SingleRow))
            {
                reader.Read();

                FillEntity(reader, this);
            }
        }

        #endregion
    }
}
