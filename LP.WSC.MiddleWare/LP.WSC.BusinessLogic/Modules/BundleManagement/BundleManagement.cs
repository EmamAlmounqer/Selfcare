using System;
using System.Collections.Generic;
using System.Configuration;
using LP.WSC.BusinessLogic.SubscriptionManagementService;
using LP.WSC.DataContracts.ResponseDataContract;
using System.Linq;
using LP.WSC.DataContracts;

namespace LP.WSC.BusinessLogic.Modules.BundleManagement
{
    public class BundleManagement
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string CURRENCY = ConfigurationManager.AppSettings.Get("Credit_Card_Currency");

        public List<AvailableBundles> GetAvailableBundles(string MSISDN)
        {
            ResultCode resultCode;
            SubscriptionManagementService.AvailableSubscriptions[] availables = null;
            SubscriptionManagementService.AvailableSubscriptions[] Cusstom = null;
            AvailableBundles bundle = new AvailableBundles();
            List<AvailableBundles> availablesList = new List<AvailableBundles>();

            eSubscriptionType subscriptionType = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetSubscriptionType(MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN);

            using (SubscriptionManagementService.SubscriptionManagementClient client = new SubscriptionManagementService.SubscriptionManagementClient())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                resultCode = client.GetAvailableSubscriptions(MSISDN, out availables);
            }
            availables = subscriptionType != eSubscriptionType.None ? availables.
                Where(x=>x.subscriptionBillingType.ToString().Trim().ToLower() == subscriptionType.ToString().Trim().ToLower() || x.subscriptionBillingType.ToString().Trim().ToLower() == "all").ToArray() : availables;

            if (resultCode.ResultStatus == ResultCodeStatus.Success)
            {
                foreach (SubscriptionManagementService.AvailableSubscriptions subscription in availables)
                    
                {
                    bundle = new AvailableBundles
                    {
                        ServiceID = subscription.ServiceID,
                        ServiceName = subscription.ServiceName,
                        ServiceName_ar = subscription.ServiceDescription_AR,
                        ServiceDescription = subscription.ServiceDescription,
                        ServiceDescription_AR = subscription.ServiceDescription_AR,
                        DurationDays = subscription.DurationDays,
                        Renewable = subscription.Renewable,
                        ServiceCost = subscription.ServiceCost,
                        Subscribe = subscription.Subscribe,
                        ServiceTypeid = subscription.ServiceTypeid,
                        expireDate = subscription.ExpireDate,
                        isSubscripe = subscription.IsSupscriped,
                        RemainingBalance = subscription.RemainingBalance,
                        costWithCurrency = subscription.ServiceCost +" "+ CURRENCY,
                        subscriptionDetails = subscription.subscriptionDetails,
                        subscriptionDetails_AR = subscription.subscriptionDetails_AR,
                        subscriptionBillingType = subscription.subscriptionBillingType.ToString()
                    };
                    availablesList.Add(bundle);
                }
            }
            return availablesList;
        }

        public List<CurrentBundles> GetCurrentBundles(string MSISDN)
        {
            ResultCode resultCode;
            SubscriptionManagementService.CurrentSubscriptions[] currents = null;
            CurrentBundles bundle = new CurrentBundles();
            List<CurrentBundles> currentList = new List<CurrentBundles>();
            using (SubscriptionManagementService.SubscriptionManagementClient client = new SubscriptionManagementService.SubscriptionManagementClient())
            {
                MSISDN=MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                resultCode = client.GetCurrentSubscriptions(MSISDN, out currents);
            }
            if (resultCode.ResultStatus == ResultCodeStatus.Success)
            {
                foreach (SubscriptionManagementService.CurrentSubscriptions subscription in currents)
                {
                    bundle = new CurrentBundles
                    {
                        ServiceID = subscription.ServiceID,
                        ServiceName = subscription.ServiceName,
                        ServiceName_ar = subscription.SubscriptionDescription_AR,
                        ServiceStatus = subscription.ServiceStatus,
                    //    CreationDate = subscription.CreationDate,
                        CreationDate = Convert.ToDateTime(subscription.CreationDate) == DateTime.MinValue ? string.Empty : String.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(subscription.CreationDate)),
                        LastRenewalDate = subscription.LastRenewalDate,
                    //    ExpiresOn = subscription.ExpiresOn,
                        ExpiresOn = Convert.ToDateTime(subscription.ExpiresOn) == DateTime.MinValue ? string.Empty : String.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(subscription.ExpiresOn)),
                        RenewStatus = subscription.RenewStatus,
                        RemainingBalance = subscription.RemainingBalance,
                        ServiceTypeid = subscription.ServiceTypeid,
                        subscriptionid = subscription.subscriptionid,
                        InitialBalance = subscription.initialBalance
                    };
                    currentList.Add(bundle);
                }
            }
            return currentList;
        }

        public bool Subscribe(string MSISDN, int subscriptionTypeID, string lang, out string errorMessage)
        {
            ResultCode resultCode;
            lang = lang.ToLower();
            SubscriptionManagementService.CurrentSubscriptions[] currents = null;
            LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage language = (LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage)Enum.Parse(typeof(LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage), lang);

            using (SubscriptionManagementService.SubscriptionManagementClient client = new SubscriptionManagementService.SubscriptionManagementClient())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                resultCode = client.subscribeService(MSISDN, subscriptionTypeID, eChannelType.WSC, language);//, ePaymentMethod.AccountBalance);
            }
            errorMessage = resultCode.Message;
            if (resultCode.ResultStatus == ResultCodeStatus.Success)
                return true;
            else
                return false;
        }

        public bool StopService(string MSISDN, int subscriptionID, string lang, out string errorMessage)//Unsubscribe
        {
            ResultCode resultCode;
            lang = lang.ToLower();
            SubscriptionManagementService.CurrentSubscriptions[] currents = null;
            LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage language = (LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage)Enum.Parse(typeof(LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage), lang);

            using (SubscriptionManagementService.SubscriptionManagementClient client = new SubscriptionManagementService.SubscriptionManagementClient())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                resultCode = client.StopService(MSISDN, subscriptionID, language);
            }
            errorMessage = resultCode.Message;
            if (resultCode.ResultStatus == ResultCodeStatus.Success)
                return true;
            else
                return false;
        }

        public bool DowngradeBundles(string MSISDN, int currentSubscriptionID, int newSubscriptionTypeID, string lang, out string errorMessage)
        {
            ResultCode resultCode;
            lang = lang.ToLower();
            SubscriptionManagementService.CurrentSubscriptions[] currents = null;
            LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage language = (LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage)Enum.Parse(typeof(LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage), lang);

            using (SubscriptionManagementService.SubscriptionManagementClient client = new SubscriptionManagementService.SubscriptionManagementClient())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                resultCode = client.ChangeService(MSISDN, currentSubscriptionID, newSubscriptionTypeID, language);//, ePaymentMethod.CreditCard);
            }
            errorMessage = resultCode.Message;

            if (resultCode.ResultStatus == ResultCodeStatus.Success)
                return true;
            else
                return false;
        }
    
        public bool UpgradeBundles(string MSISDN, int currentSubscriptionID, int newSubscriptionTypeID, string lang, out string errorMessage)
        {
            lang = lang.ToLower();
            ResultCode resultCode;
            SubscriptionManagementService.CurrentSubscriptions[] currents = null;
            LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage language = (LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage)Enum.Parse(typeof(LP.WSC.BusinessLogic.SubscriptionManagementService.eLanguage), lang);

            using (SubscriptionManagementService.SubscriptionManagementClient client = new SubscriptionManagementService.SubscriptionManagementClient())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                resultCode = client.ChangeService(MSISDN, currentSubscriptionID, newSubscriptionTypeID, language);//, ePaymentMethod.AccountBalance);
            }
            errorMessage = resultCode.Message;
            if (resultCode.ResultStatus == ResultCodeStatus.Success)
                return true;
            else
                return false;
        }
    }
}