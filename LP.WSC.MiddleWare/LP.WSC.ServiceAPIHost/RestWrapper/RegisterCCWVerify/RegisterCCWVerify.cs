using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;


namespace LP.WSC.ServiceAPIHost.RestWrapper.RegisterCCWVerify
{
    public class _RegisterCCWVerify : IRegisterCCWVerify
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRegisterCCWVerify";

        private Service<ISCRegisterCCWVerify> service;
        public _RegisterCCWVerify()
        {
            service = new Service<ISCRegisterCCWVerify>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        RegisterCreditCardWithVerificationResults IRegisterCCWVerify.RegisterCCWVerifyPayFort(string ALIAS, string customerName)
        {
            RegisterCreditCardWithVerificationResults returnData = null;
            service.Use(client =>
            {
                returnData = client.RegisterCCWVerifyPayFort( ALIAS,  customerName);
            });
            return returnData;

        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status)
        {
            ConfirmRegisterCreditCardWithVerificationResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmRegisterCCWVerifyPayFort(orderId, status);
            });
            return returnData;
        }

        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayPal(bool addNewCreditCard)
        {
            RegisterCreditCardWithVerificationResults returnData = null;
            service.Use(client =>
            {
                returnData = client.RegisterCCWVerifyPayPal(addNewCreditCard);
            });
            return returnData;
        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayPal(string payerID)
        {
            ConfirmRegisterCreditCardWithVerificationResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmRegisterCCWVerifyPayPal(payerID);
            });
            return returnData;
        }

        public CreditCardInfo GetCreditCardInfo()
        {
            CreditCardInfo returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCreditCardInfo();
            });
            return returnData;
        }

        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse)
        {

            CheckCCEligibilityResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CheckCCEligibility(ALIAS, fortResponse);
            });
            return returnData;
        }
    }

    //public class _RegisterCCWVerify_v2 : IRegisterCCWVerify_v2
    //{
    //    private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRegisterCCWVerify_v2";

    //    private Service<ISCRegisterCCWVerify_v2> service;
    //    public _RegisterCCWVerify_v2()
    //    {
    //        service = new Service<ISCRegisterCCWVerify_v2>();
    //        service.ServiceEndPoint = SERVICE_ENDPOINT;
    //    }


    //    public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string fortResponse)
    //    {
    //        RegisterCreditCardWithVerificationResults returnData = null;
    //        service.Use(client =>
    //        {
    //            returnData = client.RegisterCCWVerifyPayFort(ALIAS,fortResponse);
    //        });
    //        return returnData;
    //    }

    //    public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status, string fortResponse)
    //    {

    //        ConfirmRegisterCreditCardWithVerificationResult returnData = null;
    //        service.Use(client =>
    //        {
    //            returnData = client.ConfirmRegisterCCWVerifyPayFort(orderId, status,fortResponse);
    //        });
    //        return returnData;
    //    }

    //    public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse)
    //    {

    //        CheckCCEligibilityResult returnData = null;
    //        service.Use(client =>
    //        {
    //            returnData = client.CheckCCEligibility(ALIAS, fortResponse);
    //        });
    //        return returnData;
    //    }
    //}

}