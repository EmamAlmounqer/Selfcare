using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.friendManagement.DataContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.friendManagement
{
    public class DataShareOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public booleanResult RequestMoreData(string MSISDN, string FriendMSISDN)
        {
            int regid;
            booleanResult Response = new booleanResult();
            regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            FriendMSISDN = FriendMSISDN.StartsWith(COUNTRY_CODE) ? FriendMSISDN : COUNTRY_CODE + FriendMSISDN;
            DataShare oDataShare = new DataShare();
            bool HaveBookedNumber = oDataShare.bFriendHaveBookedNumber(FriendMSISDN, regid);
            if (HaveBookedNumber)
            {
                oDataShare.GenerateOTP(MSISDN);
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (!HaveBookedNumber)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumber].Result;
                return Response;
            }
            return Response;
        }
    }
}