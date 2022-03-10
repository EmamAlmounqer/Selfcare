using System;

namespace LP.Core.Utilities.CredentialStore.Base
{
    public class User
    {
        public String Id = String.Empty;
        public String UserName = String.Empty;
        public String Password = String.Empty;
        public String FullName = String.Empty;
        public String CompanyName = String.Empty;
        public String PhoneNumber = String.Empty;
        public String Email = String.Empty;
        public Int32 StatusID;
        public String CreatingUserID = String.Empty;
        public DateTime CreationDateTime;
        public DateTime LastUpdate;
        public String CreatingUserName;
        public String StatusName;

        public User()
        {
        }

        public User(string id, string userName)
        {
            Id = id;
            UserName = userName;
        }
    }

    public enum UserStatusEnum
    {
        NotDetermined = 0,
        Active = 1,
        Deleted = 2,
        Disabled = 3
    }
}