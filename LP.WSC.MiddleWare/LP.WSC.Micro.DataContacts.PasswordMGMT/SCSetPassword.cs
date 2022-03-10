using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.DataContracts;
using LP.Core.Utilities.Common;
using System.Configuration;
using LP.WSC.Core.Utilites;


namespace LP.WSC.Micro.PasswordMGMT
{
    public partial class SCPassword
    {
        public ResponseResult SetPassword(string email, string code, string newPassword, string lang)
        {
            //int regId = 0;
            using (var db = new WSCEntities())
            {
                
              var   regTbl = db.Registration.FirstOrDefault(x => x.Email == email);

                if (regTbl != null)
                {
                    var verficationTbl = db.Verification.FirstOrDefault(x => x.RegID == regTbl.ID && x.Code == code);

                    //CHECK EXPIRY DATE OF VERFICATION CODE
                    if (verficationTbl.ExpiryDate > DateTime.Now)
                    {
                        if (verficationTbl != null)//Valid Code
                        {
                            //string Password = CommonSecurity.EncryptPassword(newPassword);
                            regTbl.Password = CommonSecurity.EncryptPassword(newPassword);
                            db.SaveChanges();
                        }
                        else {//INVALID CODE
                            return (new ValidationMsg())[ResponseCode.InvalidCode].Result;
                        }
                    }
                    else
                    {//CODE IS EXPIRED
                             return (new ValidationMsg())[ResponseCode.ExpiredReservationCode].Result;
                    }
                }
                else {//INVALID EMAIL

                    return(new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
            }
            return (new ValidationMsg())[ResponseCode.Success].Result;
        }
    }
}