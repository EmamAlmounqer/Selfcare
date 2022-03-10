using LP.WSC.Micro.DataContact.RechargeAccountBalance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.RechargeAccountBalance
{
    public class _RechargeAccountBalance : IRechargeAccountBalance
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRechargeAccountBalance";

        private Service<ISCRechargeAccountBalance> service;
        public _RechargeAccountBalance()
        {
            service = new Service<ISCRechargeAccountBalance>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        booleanResult IRechargeAccountBalance.RechargeBalance(string MSISDN, decimal amount)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.RechargeBalance(MSISDN, amount);
            });
            return returnData;
        }

        spendingResponse IRechargeAccountBalance.GetSpendinglimit(string MSISDN)
        {
            spendingResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetSpendinglimit(MSISDN);
            });
            return returnData;
        }

        booleanResult IRechargeAccountBalance.SetSpendinglimit(string MSISDN,int Spendlimitvalue)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SetSpendinglimit(MSISDN,Spendlimitvalue);
            });
            return returnData;
        }
    }


    public class _RechargeAccountBalanceV2 : IRechargeAccountBalanceV2
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRechargeAccountBalanceV2";

        private Service<ISCRechargeAccountBalance> service;
        public _RechargeAccountBalanceV2()
        {
            service = new Service<ISCRechargeAccountBalance>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        booleanResult IRechargeAccountBalanceV2.RechargeBalance(string MSISDN, decimal amount)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.RechargeBalance(MSISDN, amount);
            });
            return returnData;
        }

        spendingResponse IRechargeAccountBalanceV2.GetSpendinglimit(string MSISDN)
        {
            spendingResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetSpendinglimit(MSISDN);
            });
            return returnData;
        }

        booleanResult IRechargeAccountBalanceV2.SetSpendinglimit(string MSISDN, int Spendlimitvalue)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SetSpendinglimit(MSISDN, Spendlimitvalue);
            });
            return returnData;
        }
    }
}