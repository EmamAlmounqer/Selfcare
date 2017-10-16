using LP.WSC.Micro.DataContract.GetStarterPlan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;

namespace LP.WSC.ServiceAPIHost.RestWrapper.AutoRechargeDetails
{
    public class _AutoRechargeDetails : IAutoRechargeDetails
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IAutoRechargeDetails";

        private Service<ISCAutoRechargeDetails> service;
        public _AutoRechargeDetails()
        {
            service = new Service<ISCAutoRechargeDetails>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetAutoRechargeDetailsResponse GetAutoRechargeDetails(string MSISDN)
        {
            GetAutoRechargeDetailsResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAutoRechargeDetails(MSISDN);
            });
            return returnData;
        }
        public SetAutoRechargeDetailsResponse SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool autoRechargeStatus)
        {
            SetAutoRechargeDetailsResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.SetAutoRechargeDetails(MSISDN,minimumRechargeBalance,Amount,autoRechargeStatus);
            });
            return returnData;
        }

        public ConfirmRechargeResponse ConfirmRecharge(int transactionNumber)
        {
            ConfirmRechargeResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmRecharge(transactionNumber);
            });
            return returnData;
        }

        public AutomaticRechargeFromCardResponse AutomaticRechargeFromCard(string MSISDN)
        {
            AutomaticRechargeFromCardResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.AutomaticRechargeFromCard(MSISDN);
            });
            return returnData;
        }
    }


    public class _AutoRechargeDetailsV2 : IAutoRechargeDetailsV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IAutoRechargeDetailsV2";

        private Service<ISCAutoRechargeDetails> service;
        public _AutoRechargeDetailsV2()
        {
            service = new Service<ISCAutoRechargeDetails>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetAutoRechargeDetailsResponse GetAutoRechargeDetails(string MSISDN)
        {
            GetAutoRechargeDetailsResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAutoRechargeDetails(MSISDN);
            });
            return returnData;
        }
        public SetAutoRechargeDetailsResponse SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool autoRechargeStatus)
        {
            SetAutoRechargeDetailsResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.SetAutoRechargeDetails(MSISDN, minimumRechargeBalance, Amount, autoRechargeStatus);
            });
            return returnData;
        }

        public ConfirmRechargeResponse ConfirmRecharge(int transactionNumber)
        {
            ConfirmRechargeResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmRecharge(transactionNumber);
            });
            return returnData;
        }

        public AutomaticRechargeFromCardResponse AutomaticRechargeFromCard(string MSISDN)
        {
            AutomaticRechargeFromCardResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.AutomaticRechargeFromCard(MSISDN);
            });
            return returnData;
        }
    }
}