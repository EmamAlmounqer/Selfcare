using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.SubscribePlans;

namespace LP.WSC.ServiceAPIHost.RestWrapper.SubscribePlans
{
    public class _Subscribe : ISubscribe
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ISubscribe";

        private Service<ISubscribePlans> service;
        public _Subscribe()
        {
            service = new Service<ISubscribePlans>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public ChangePlanResponse ChangePlan(string MSISDN, int newID)
        {
            ChangePlanResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ChangePlan(MSISDN,newID);
            });
            return returnData;
        }

        public booleanResult Unsubscribe(string MSISDN, string ID)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.Unsubscribe(MSISDN, ID);
            });
            return returnData;
        }

        SubscribeResponse ISubscribe.Subscribe(string MSISDN, string ID)
        {
            SubscribeResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.Subscribe(MSISDN, ID);
            });
            return returnData;
        }




      

        
    }

    public class _SubscribeV2 : ISubscribeV2
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ISubscribeV2";

        private Service<ISubscribePlans> service;
        public _SubscribeV2()
        {
            service = new Service<ISubscribePlans>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public ChangePlanResponse ChangePlan(string MSISDN, int newID)
        {
            ChangePlanResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ChangePlan(MSISDN, newID);
            });
            return returnData;
        }

        public booleanResult Unsubscribe(string MSISDN, string ID)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.Unsubscribe(MSISDN, ID);
            });
            return returnData;
        }

        SubscribeResponse ISubscribeV2.Subscribe(string MSISDN, string ID)
        {
            SubscribeResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.Subscribe(MSISDN, ID);
            });
            return returnData;
        }
    }

}