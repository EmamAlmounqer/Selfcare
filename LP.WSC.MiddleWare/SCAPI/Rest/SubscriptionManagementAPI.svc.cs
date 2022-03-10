using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Text;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ResponseDataContract;

namespace SCAPI.Rest
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "SubsciptionManagementAPI" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select SubsciptionManagementAPI.svc or SubsciptionManagementAPI.svc.cs at the Solution Explorer and start debugging.
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class SubscriptionManagementAPI : LP.WSC.DataContracts.ServicesContracts.Restful.IRestSubscriptionManagement
    {
        private Service<LP.WSC.DataContracts.ServicesContracts.ISubscriptionManagement> service;
        public SubscriptionManagementAPI()
        {
            service = new Service<LP.WSC.DataContracts.ServicesContracts.ISubscriptionManagement>();
        }
        public booleanResult SIMReplacement(string OldMSISDN, string NewMSISDN, string OldSimPUK)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SIMReplacement(OldMSISDN, NewMSISDN, OldSimPUK);
            });
            return returnData;
        }

        public ChangeNumberResponse ChangeNumber(string BookingCode)
        {
            ChangeNumberResponse returnData = null;
            service.Use(client =>
            {

                returnData = client.ChangeNumber(BookingCode);
            });
            return returnData;
        }

        public ViewPUKcodeResponse ViewPUKCode()
        {
            ViewPUKcodeResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ViewPUKCode();
            });
            return returnData;

        }

        //public ResponseResult MigratePostToPre(string PPLCode)
        //{

        //    ResponseResult returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.MigratePostToPre( PPLCode);
        //    });
        //    return returnData;
        //}

        public booleanResult MigratePreToPost(string PPLcode)
          {
              booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.MigratePreToPost(PPLcode);
            });
            return returnData;
           }

        public ExchangePricePlanResults ExchangePricePlan(string PPLcode, string alias, string Amount, bool useSavedCard)
        {
            ExchangePricePlanResults returnData = null;
            service.Use(client =>
            {
                returnData = client.ExchangePricePlan(PPLcode, alias, Amount, useSavedCard);
            });
            return returnData;
        }


        public booleanResult ConfirmExchangePricePlan(string orderID, string status)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmExchangePricePlan(orderID,status);
            });
            return returnData;
        }


        public strandedToPremiumUpgradeFeeResponse GetstrandedToPremiumUpgradeFee()
       {
           strandedToPremiumUpgradeFeeResponse returnData = null;
           service.Use(client =>
           {
               returnData = client.GetstrandedToPremiumUpgradeFee();
           });
           return returnData;
       }



        public MigratePreToPostPricePlansResponse GetPostPaidPricePlans(string lang)
        {
            MigratePreToPostPricePlansResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPostPaidPricePlans(lang);
            });
            return returnData;

        }

        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }






    }
}
