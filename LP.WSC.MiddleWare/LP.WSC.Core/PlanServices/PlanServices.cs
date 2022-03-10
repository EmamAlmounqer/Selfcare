using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.PlanServices
{
   public class PlanServices : IDisposable
    {
        public ResultCode GetAvailableServices(List<int> serviceTypeIdList, out List<Service> Services)
        {
            ResultCode resultCode = new ResultCode();
            List<Service> availableServices = new List<Service>();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetAvailableServices(serviceTypeIdList, null,out availableServices);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAvailableServices", "", ex);
            }
            Services = availableServices;
            return resultCode;
        }

        public ResultCode GetEnabledServices(List<int> serviceTypeIdList, string vanityLevel, out List<Service> Services)
        {
            ResultCode resultCode = new ResultCode();
            List<Service> availableServices = new List<Service>();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetEnabledServices(serviceTypeIdList,vanityLevel, out availableServices);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetEnabledServices", "", ex);
            }
            Services = availableServices;
            return resultCode;
        }

        public ResultCode GetCustomerSubscriptions(string msisdn, out List<CustomerService> Services)
        {
            ResultCode resultCode = new ResultCode();
            List<CustomerService> customerService = new List<CustomerService>();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetCustomerSubscriptions(msisdn, out customerService);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptions", "", ex);
            }
            Services = customerService;
            return resultCode;
        }

        public ResultCode GetCustomerSubscriptionsV2(string msisdn, out CustomerSubscription Services)
        {
            ResultCode resultCode = new ResultCode();
            CustomerSubscription customerService = new CustomerSubscription();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetSubscriptionPlans(msisdn, out customerService);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptionsV2", "", ex);
            }
            Services = customerService;
            return resultCode;
        }

        public ResultCode GetNextPlanRenewalV2(string MSISDN, out DateTime renewalDate, out bool lastRenewalFailed, out bool hibernate)
        {
            
            ResultCode resultcode = new ResultCode();
            DateTime nextRenewalDate=new DateTime();
            bool IsLastRenewalFailed=false;
            bool IsHibernate=false;
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultcode = client.GetNextRenewalDateV2(MSISDN, out IsLastRenewalFailed, out nextRenewalDate, out IsHibernate);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("GetNextPlanRenewalV2", " ex: " + ex);
            }
            renewalDate = nextRenewalDate;
            lastRenewalFailed = IsLastRenewalFailed;
            hibernate=IsHibernate;
            return resultcode;
        }

        public ResultCode ApplyCustomerPlansScheduleStatus(string msisdn, eScheduledActions eScheduledActions)
        {
            ResultCode resultCode = new ResultCode();
            CustomerSubscription customerService = new CustomerSubscription();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.ApplyCustomerPlansScheduleStatus(msisdn,eScheduledActions);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ApplyCustomerPlansScheduleStatus", "", ex);
            }
            return resultCode;
        }

        public ResultCode ApplyCustomerPlansScheduleStatusWithAutoCancel(string msisdn,DateTime autoCancelDate, eScheduledActions eScheduledActions)
        {
            ResultCode resultCode = new ResultCode();
            CustomerSubscription customerService = new CustomerSubscription();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.ApplyCustomerPlansScheduleStatusWithAutoCancel(msisdn,eScheduledActions,autoCancelDate);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ApplyCustomerPlansScheduleStatusWithAutoCancel", "", ex);
            }
            return resultCode;
        }

        public ResultCode CancleCustomerPlansScheduleStatus(string msisdn, eScheduledActions eScheduledActions)
        {
            ResultCode resultCode = new ResultCode();
            CustomerSubscription customerService = new CustomerSubscription();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.CancleCustomerPlansScheduleStatus(msisdn, eScheduledActions);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CancleCustomerPlansScheduleStatus", "", ex);
            }
            return resultCode;
        }

        public ResultCode GetBoosters(string msisdn, eServiceType eServiceType, out List<Service> services)
        {
            ResultCode resultCode = new ResultCode();
            List<Service> availableServices = new List<Service>();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetBoosters(msisdn, eServiceType, null,out availableServices);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetBoosters", "", ex);
            }
            services = availableServices;
            return resultCode;
        }

        public ResultCode GetLowBalanceFlags(string msisdn, out List<LowBalanceService> lowbalanceservicelist)
        {
            ResultCode resultCode = new ResultCode();
            List<LowBalanceService> lowbalanceservice =new  List<LowBalanceService>();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetLowBalanceFlags(msisdn, out lowbalanceservice);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetLowBalanceFlags", "", ex);
            }
            lowbalanceservicelist = lowbalanceservice;
            return resultCode;
        }

        public ResultCode GetRecommendedBooster(string msisdn,eServiceType eServiceType, out Service recommendedServices)
        {
            ResultCode resultCode = new ResultCode();
            Service recommendedService = new Service();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetRecommendedBooster(msisdn, eServiceType,null, out recommendedService);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetRecommendedBooster", "", ex);
            }
            recommendedServices = recommendedService;
            return resultCode;
        }

        public ResultCode GetNextRenewablePlansPrice(string msisdn, out PackagePrice opackageprice)
        {
            ResultCode resultCode = new ResultCode();
            PackagePrice packageprice = new PackagePrice();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetNextRenewablePlansPrice(msisdn, out packageprice);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPrice", "", ex);
            }
            opackageprice = packageprice;
            return resultCode;
        }


        public VMSA.Common.ErrorHandling.ResultCode GetPlanPrice(List<int> planIds, PricingServices.Promotion promotion ,out decimal netCost)
        {
            VMSA.Common.ErrorHandling.ResultCode resultCode = new VMSA.Common.ErrorHandling.ResultCode();
            PricingServices.PlanPrice planprice = null;
            try
            {
                using (PricingServices.PricingServiceClient client = new PricingServices.PricingServiceClient())
                {
                    resultCode = client.GetPlanPrice(planIds,promotion,out planprice);
                    netCost = planprice.NetCost;
                    return resultCode;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice", "", ex);
            }
            netCost = 0;
            return resultCode;
        }



        public ResultCode GetPromotionEquation(int equationID, out PromotionEquation promotionEquation)
        {
            ResultCode resultCode = new ResultCode();
            PromotionEquation promotionEquationResult = new PromotionEquation();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultCode = client.GetPromotionEquation(equationID,out promotionEquationResult);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "", ex);
            }
            promotionEquation=promotionEquationResult;
            return resultCode;
        }


        public void UpdateCustomerCreditCardId(string msisdn, int cardId)
        {
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                     client.UpdateCustomerCreditCardIdAsync(msisdn, cardId,string.Empty);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("Renewal-GetPromotionEquation", string.Empty, ex);
            }
        }


        public void ForceRetryActivateServices(string msisdn, int cardId)
        {
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    client.ForceRetryActivateServicesAsync(msisdn, cardId);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("Renewal-GetPromotionEquation", string.Empty, ex);
            }
        }



        public void NotifyOnlinePaymentSREProcessStart(string msisdn, int serviceTypes)
        {
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    client.NotifyOnlinePaymentSREProcessStartAsync(msisdn, (eServiceTypes)serviceTypes);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("Renewal-NotifyOnlinePaymentSREProcessStart", string.Empty, ex);
            }
        }


        public ResultCode CheckAbilityToPurchaseService(string msisdn, int serviceTypes,string data)
        {
            ResultCode resultcode = new ResultCode();
            try
            {
                using (PlanServicesClient client = new PlanServicesClient())
                {
                    resultcode = client.CheckAbilityToPurchaseService(msisdn, (eServiceTypes)serviceTypes,data);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("Renewal-CheckAbilityToPurchaseService", string.Empty, ex);
            }
            return resultcode;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

    }
    public enum PlanServicesResponse
    {

    }
}
