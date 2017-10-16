using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.DataContracts;

namespace LP.WSC.Micro.PasswordMGMT
{
    public partial class SCPassword
    {
        public ResponseResult ChangePassword(string newPassword, string oldPassword)
        {

            using (var db = new WSCEntities())
            {
                string Email = string.Empty;
                if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                {
                    Email = ClientContext.Instance["Email"].Trim();

                }
                var user = db.Registration.FirstOrDefault(z => z.Email.Equals(Email, StringComparison.OrdinalIgnoreCase) && z.IsActive);
                if (user != null)
                {
                    if (CommonSecurity.DecryptPassword(user.Password) == oldPassword)
                    {
                        user.Password = CommonSecurity.EncryptPassword(newPassword);
                        db.SaveChanges();
                      CommonSession.ClearSessionsDBbyEmail(Email);
                    }
                    else return (new ValidationMsg())[ResponseCode.OldPasswordInvalid].Result;
                }
                else return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;

            }
            return (new ValidationMsg())[ResponseCode.Success].Result; ;
        }
    }
}