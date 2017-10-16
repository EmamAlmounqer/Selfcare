using System;

namespace LP.Core.Utilities.CredentialStore.Base
{
    public class Status
    {
        public Int32 Id;
        public String Name = String.Empty;
        public String ForeignName = String.Empty;

        public Status() { }

        public Status(Int32 id, String name, String foreignName)
        {
            Id = id;
            Name = name;
            ForeignName = foreignName;
        }
    }
}
