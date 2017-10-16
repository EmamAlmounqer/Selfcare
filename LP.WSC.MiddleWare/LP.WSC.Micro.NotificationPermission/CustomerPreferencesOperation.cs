using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.CustomerPreferences;

namespace LP.WSC.Micro.CustomerPreferences
{
    public class CustomerPreferencesOperation : OperationBase
    {
        CustomerPreferences CustomerPreferencesObj = new CustomerPreferences();
        public UpdateCustomerPreferencesResult UpdateCustomerPreferences(string MSISDN, List<preferences> preferences)
        {
            UpdateCustomerPreferencesResult Response = new UpdateCustomerPreferencesResult();
            string Email = string.Empty;
            int regId = -1;
            int code = -1;
    
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                CustomerPreferencesObj.UpdateCustomerPreferences(MSISDN, regId, preferences, out code);
                if (code == 0)
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (code == -1)
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (code == -2)
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidPreferenceIDORValue].Result;
                
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
              
            }
            return Response;

        }


        public GetCustomerPreferencesResult GetCustomerPreferences(string MSISDN)
        {
            GetCustomerPreferencesResult Response = new GetCustomerPreferencesResult();
            string Email = string.Empty;
            int regId = -1;
            int code = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.Preferences= CustomerPreferencesObj.GetCustomerPreferences(MSISDN, regId, out code);
                if (code == 0)
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (code == -1)
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return Response;
        }

    }
}