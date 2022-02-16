using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;


namespace LP.WSC.Micro.AutoRechargeDetails.API.V5
{
    public class AutoRechargeDetailsOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

     

        public AvailableTopupDenominationsResponseV2 AvailableTopupDenominations(string MSISDN, out Core.General.ResponseResult ListResult)
        {
            AvailableTopupDenominationsResponseV2 result = new AvailableTopupDenominationsResponseV2();
            int responseCode = -1;
            //ResponseResult ListResult = new ResponseResult();
            AutoRechargeDetails AvailableTopupDenominations = new AutoRechargeDetails();
            result = AvailableTopupDenominations.AvailableTopupDenominations(MSISDN, out ListResult);
            if( ListResult.IsSuccess == true && responseCode == 0)
            {
                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else
            {
                return result;
            }
            return result;
        }

    }
}