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
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "BundleManagementAPI" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select BundleManagementAPI.svc or BundleManagementAPI.svc.cs at the Solution Explorer and start debugging.
       [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class BundleManagementAPI : LP.WSC.DataContracts.ServicesContracts.Restful.IRestBundleManagement
    {
           private Service<LP.WSC.DataContracts.ServicesContracts.IBundleManagement> service;
           public BundleManagementAPI()
        {
            service = new Service<LP.WSC.DataContracts.ServicesContracts.IBundleManagement>();
        }

           public AvailableBundlesResponse GetAvailableBundles()
           {
               AvailableBundlesResponse returnData = null;
               service.Use(client =>
               {
                   returnData = client.GetAvailableBundles();
               });
               return returnData;
           }

           public CurrentBundlesResponse GetCurrentBundles()
           {
               CurrentBundlesResponse returnData = null;
               service.Use(client =>
               {
                   returnData = client.GetCurrentBundles();
               });
               return returnData;
           }

          

           public booleanResult Subscribe(int subscriptionTypeID, string lang)
           {
               booleanResult returnData = null;
               service.Use(client =>
               {
                   returnData = client.Subscribe(subscriptionTypeID, lang);
               });
               return returnData;
           }

           public booleanResult StopService(int subscriptionID, string lang)//Unsubscribe
           {
               booleanResult returnData = null;
               service.Use(client =>
               {
                   returnData = client.StopService(subscriptionID, lang);
               });
               return returnData;
           }

           public booleanResult DowngradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang)
           {
               booleanResult returnData = null;
               service.Use(client =>
               {
                   returnData = client.DowngradeBundles(currentSubscriptionID, newSubscriptionTypeID, lang);
               });
               return returnData;
           }

           public booleanResult UpgradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang)
           {
               booleanResult returnData = null;
               service.Use(client =>
               {
                   returnData = client.UpgradeBundles(currentSubscriptionID, newSubscriptionTypeID, lang);
               });
               return returnData;
           }

           public WCF.Validation.Engine.ModelState ModelState
           {
               get
               {
                   throw new NotImplementedException();
               }
               set
               {
                   throw new NotImplementedException();
               }
           }
    }
}
