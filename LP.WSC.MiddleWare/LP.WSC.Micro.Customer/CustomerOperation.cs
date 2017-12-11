using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Customer;

namespace LP.WSC.Micro.Customer
{
    public class CustomerOperation : OperationBase
    {


        public SaveVATDetailsResponse SaveVATDetails(string companyName, string companyAddress, string taxRegistrationNumber)
        {
            SaveVATDetailsResponse Response = new SaveVATDetailsResponse();
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }
    }
}