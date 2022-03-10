using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using LP.Core.Utilities.DataAccess;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal partial class DBUser
    {
        private const string TableFieldName_CreatingUserName = "CreatingUserName";
        private const string TableFieldName_StatusName = "StatusName";


        private string _creatingUserName;
        private string _statusName;

        public string CreatingUserName
        {
            get { return _creatingUserName; }
            set { _creatingUserName = value; }
        }

        public string StatusName
        {
            get { return _statusName; }
            set { _statusName = value; }
        }

        public bool IsUserExist()
        {

            bool isExist = false;

            DataLayer.PrepareCommand("IsUserExist");

            DataLayer.AddInputParam(CommandParameterName_UserName, _userName, DbType.String);

            using (IDataReader reader = DataLayer.ExecuteReader(CommandBehavior.SingleRow))
            {
                if (reader.Read())
                {
                    FillEntity(reader, this);
                    isExist = true;
                }
            }

            return isExist;

        }
    }
}
