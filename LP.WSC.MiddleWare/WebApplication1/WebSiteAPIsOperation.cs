using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using DataContract.WebSiteAPIs;

namespace WSC.Micro.SCWebSiteAPIs
{
    public class WebSiteAPIsOperation : OperationBase
    {
        public GetPlansAndPricingTableResponse GetPlansAndPricingTable()
        {

            GetPlansAndPricingTableResponse result = new GetPlansAndPricingTableResponse();

            WebSiteAPI webSiteAPIs = new WebSiteAPI();
            bool response = false; 
            result = webSiteAPIs.GetPlansAndPricingTable(out response);

            if (response == true)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return result;
            }

        }

        public booleanResult SendDirectLink(string phoneNumber, string email)
        {
            booleanResult booleanResultobj = new booleanResult();
            WebSiteAPI webSiteAPIs = new WebSiteAPI();
            bool result;
            int code = 0;
            result = webSiteAPIs.SendDirectLink(phoneNumber, email, out code);
            if (result && code == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (code == 1)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhonNumberEmpty].Result;
            }
            else if (code == 2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


    }
}