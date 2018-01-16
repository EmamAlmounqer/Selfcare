using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.POPlanServices
{
    public class POPlanServices : IDisposable
    {
        public List<PredefinedPlan> GetPredefinedPlans(ServiceRequest serviceRequest, out ResultCode resultCode)
        {
            resultCode = new ResultCode();
            List<PredefinedPlan> predefinedPlan = new List<PredefinedPlan>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    predefinedPlan = client.GetPredefinedPlans(serviceRequest);
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPredefinedPlans", serviceRequest?.MSISDN, ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPredefinedPlans", "", ex);
            }
            return predefinedPlan;
        }

        public List<Service> GetServices(ServiceRequest serviceRequest, out ResultCode resultCode)
        {
            resultCode = new ResultCode();
            List<Service> availableServices = new List<Service>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    availableServices = client.GetServices(serviceRequest);
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetServices", serviceRequest?.MSISDN, ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetServices", "", ex);
            }
            return availableServices;
        }

        public List<LowBalanceService> GetLowBalanceFlags(string msisdn, out ResultCode resultCode)
        {
            resultCode = new ResultCode();
            List<LowBalanceService> lowBalanceService = new List<LowBalanceService>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    lowBalanceService = client.GetLowBalanceFlags(msisdn);
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetLowBalanceFlags", msisdn, ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetLowBalanceFlags", msisdn, ex);
            }
            return lowBalanceService;
        }


        public NextRenewalDetails GetNextRenewablePlansPrice(string msisdn, out ResultCode resultCode)
        {
            resultCode = new ResultCode();
            NextRenewalDetails nextRenewalDetails = new NextRenewalDetails();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    nextRenewalDetails = client.GetNextRenewablePlansPrice(msisdn);
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPrice", msisdn, ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPrice", msisdn, ex);
            }
            return nextRenewalDetails;
        }


        public SubscriptionRecommendedPlans GetSubscriptionRecommendedPlans(string msisdn, out ResultCode resultCode)
        {
            resultCode = new ResultCode();
            SubscriptionRecommendedPlans subscriptionRecommendedPlans = new SubscriptionRecommendedPlans();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    subscriptionRecommendedPlans = client.GetSubscriptionRecommendedPlans(msisdn);
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetSubscriptionRecommendedPlans", msisdn, ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetSubscriptionRecommendedPlans", msisdn, ex);
            }
            return subscriptionRecommendedPlans;
        }


        public void GetNextRenewablePlansPrice(string msisdn, bool isTesting, out ResultCode resultCode)
        {
            resultCode = new ResultCode();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    client.CalculateAndNotifyPlanRecommendation(msisdn, isTesting);
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CalculateAndNotifyPlanRecommendation", msisdn, ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CalculateAndNotifyPlanRecommendation", "", ex);
            }

        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    

    }

}
