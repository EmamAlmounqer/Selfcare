using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.UnFreeze;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.UnFreeze
{
    public class UnFreezeAccountOperation : OperationBase
    {

        public UnFreezeAccountResponse UnFreezeMyAccount(string MSISDN)
        {
            UnFreezeAccountResponse result = new UnFreezeAccountResponse();
            UnFreezeAccount UnFreezeAccountObj = new UnFreezeAccount();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                string Email = ClientContext.Instance["Email"];
                int code;
                result.Response.IsSuccess = UnFreezeAccountObj.UnFreezeMyAccount(MSISDN, regId, Email, out code);
                if (result.Response.IsSuccess && code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (code == 3)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SUBSCRIPTION_NOT_FOUND].Result;
                    return result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                  
                }

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
    }
}