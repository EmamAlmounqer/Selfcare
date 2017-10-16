using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Text;
using LP.Core.Utilities.CredentialStore.ActiveDirectory;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ServicesContracts;
using LP.WSC.DataContracts.ServicesContracts.Restful;



namespace SCAPI.Rest
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "AccountManagementAPI" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select AccountManagementAPI.svc or AccountManagementAPI.svc.cs at the Solution Explorer and start debugging.
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class AccountManagementAPI : IAccountManagmentREST
    {
        private Service<IAccountManagment> service;
        public AccountManagementAPI()
        {
            service = new Service<IAccountManagment>();
        }
        public UserAccountHistoryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string quantity, string MSISDN)
        {
            UserAccountHistoryResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAccountHistoryByType(fromDate, toDate, eventType, quantity, MSISDN);
            });

            return returnData;

        }



        //public UserAccountHistoryResponse GetAccumulativeAccountHistoryByType(string fromDate, string toDate, string eventType)
        //{
        //    UserAccountHistoryResponse returnData = null;
        //    Service<IWCFWSCAPI>.Use(client =>
        //    {
        //        returnData = client.GetAccumulativeAccountHistoryByType(fromDate, toDate, eventType);
        //    });

        //    return returnData;

        //}


        public Stream PrintAccountHistoryByType(string fromDate, string toDate, string eventType, string MSISDN,string Lang)
        {

            Stream userAccountStream = null;

            service.Use(client =>
            {
                userAccountStream = client.PrintAccountHistoryByType(fromDate, toDate, eventType, MSISDN, Lang);

            });

            return userAccountStream;
        }

        public GetRelatedMSISDNsResponse GetRelatedMSISDNs()
        {

            GetRelatedMSISDNsResponse GetRelatedMSISDNsResponse = null;

            service.Use(client =>
            {
                GetRelatedMSISDNsResponse = client.GetRelatedMSISDNs();

            });

            return GetRelatedMSISDNsResponse;
        }

        public UserAccountHistoryResponse GetPaymentAccountHistory(string fromDate, string toDate)
        {

            UserAccountHistoryResponse PaymentAccountHistoryObj = null;

            service.Use(client =>
            {
                PaymentAccountHistoryObj = client.GetPaymentAccountHistory(fromDate, toDate);

            });

            return PaymentAccountHistoryObj;
        }

        public Stream PrintPaymentAccountHistory(string fromDate, string toDate)
        {

            Stream userAccountStream = null;

            service.Use(client =>
            {
                userAccountStream = client.PrintPaymentAccountHistory(fromDate, toDate);

            });

            return userAccountStream;
        }

        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }
    }
}
