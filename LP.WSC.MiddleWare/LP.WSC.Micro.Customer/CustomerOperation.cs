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
        private static Customer _customerObj;

        static CustomerOperation()
        {
            _customerObj = new Customer();
        }

        public SaveVATDetailsResponse SaveVATDetails(string companyName, string companyAddress, string taxRegistrationNumber)
        {
            SaveVATDetailsResponse Response = new SaveVATDetailsResponse();
            string Email = string.Empty;
            ResponseCode responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                _customerObj.SaveVATDetails(companyName, companyAddress, taxRegistrationNumber, regId, out responseCode);
                Response.Response = (new ValidationMsg())[responseCode].Result;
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