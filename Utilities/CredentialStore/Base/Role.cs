using System;

namespace LP.Core.Utilities.CredentialStore.Base
{
    public class Role
    {
        public String Id = String.Empty;
        public String Name = String.Empty;
        public String Description = String.Empty;
        public String CreatingUserID = String.Empty;
        public DateTime CreationDateTime;
        public DateTime LastUpdate;
        public String CreatingUserName;
        public Int32 StatusID;
        public String StatusName;


        public Role()
        {
        }

        public Role(string id, string name)
        {
            Id = id;
            Name = name;
        }

        public Role(string id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }
}