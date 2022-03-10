using System;

namespace LP.Core.Utilities.CredentialStore.Base
{
    public class Privilage
    {
        public Int32 Id;
        public String Name = String.Empty;
        public String Description = String.Empty;

        public Privilage() { }

        public Privilage(Int32 id, String name, String description)
        {
            Id = id;
            Name = name;
            Description = description;
        }

    }
}
