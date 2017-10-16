using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LP.Core.Utilities.CredentialStore.Database
{
    internal partial class DBRole
    {
        private static readonly string CommandParameterName_CreatingUserName = _providerParameterPrefix + TableFieldName_CreatingUserName;
        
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

        public bool IsRoleExist()
        {
            bool isExist = false;

            DataLayer.PrepareCommand("IsRoleExist");

            _dataLayer.AddInputParam(CommandParameterName_Name, _name, DbType.String);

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
