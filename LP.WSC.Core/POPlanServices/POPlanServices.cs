using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.SessionsManagement;
using System.ServiceModel.Channels;
using Newtonsoft.Json;

namespace LP.WSC.Core.POPlanServices
{
    public class POPlanServices : IDisposable
    {
        private int DefaultProduct = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private List<int> exceptPaymentId = (ConfigurationManager.AppSettings.Get("exceptPaymentId") ?? "6").ToIntegerList();
        private List<string> ProcessRestrictionExcludedList = ConfigurationManager.AppSettings.Get("ProcessRestrictionExcludedList").ToStringList() ?? new List<string>();
        private ResultCode _resultCode = new ResultCode
        {
            ErrorCode = "000",
            MessageDetails = "Success"

        };

        private static List<ExternalProductAPIs.Product> _products;
        static POPlanServices()
        {
            _products = new List<ExternalProductAPIs.Product>();
        }

        public List<PredefinedPlan> GetPredefinedPlans(ServiceRequest serviceRequest, out ResultCode resultCode)
        {

            resultCode = _resultCode;
            List<PredefinedPlan> predefinedPlan = new List<PredefinedPlan>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {

                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        predefinedPlan = client.GetPredefinedPlans(serviceRequest);
                    }


                }

            }

            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPredefinedPlans", serviceRequest?.MSISDN, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPredefinedPlans", "", ex);
            }
            return predefinedPlan;
        }


        public PredefinedPlan GetPredefinedPlanById(int productCode, int id , out ResultCode resultCode)
        {

            resultCode = _resultCode;
            PredefinedPlan predefinedPlan = new PredefinedPlan();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {

                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        predefinedPlan = client.GetPredefinedPlanById(productCode,id);
                    }


                }

            }

            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPredefinedPlanById", id.ToString(), ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPredefinedPlanById", "", ex);
            }
            return predefinedPlan;
        }

        public List<Service> GetServices(ServiceRequest serviceRequest, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<Service> availableServices = new List<Service>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        availableServices = client.GetServices(serviceRequest);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetServices", serviceRequest?.MSISDN, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetServices", "", ex);
            }
            return availableServices;
        }

        public List<LowBalanceService> GetLowBalanceFlags(string msisdn, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<LowBalanceService> lowBalanceService = new List<LowBalanceService>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        lowBalanceService = client.GetLowBalanceFlags(msisdn);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetLowBalanceFlags", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetLowBalanceFlags", msisdn, ex);
            }
            return lowBalanceService;
        }

        public PlanPrice GetNextRenewablePlansPrice(string msisdn, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            PlanPrice planPrice = new PlanPrice();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetNextRenewablePlansPrice(msisdn);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPrice", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPrice", msisdn, ex);
            }
            return planPrice;
        }

        public SubscriptionRecommendedPlans GetSubscriptionRecommendedPlans(string msisdn, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            SubscriptionRecommendedPlans subscriptionRecommendedPlans = new SubscriptionRecommendedPlans();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        subscriptionRecommendedPlans = client.GetSubscriptionRecommendedPlans(msisdn);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetSubscriptionRecommendedPlans", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetSubscriptionRecommendedPlans", msisdn, ex);
            }
            return subscriptionRecommendedPlans;
        }

        public void CalculateAndNotifyPlanRecommendation(string msisdn, bool isTesting, out ResultCode resultCode)
        {
            resultCode = _resultCode;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    //  client.CalculateAndNotifyPlanRecommendationTesting(msisdn, isTesting);
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CalculateAndNotifyPlanRecommendation", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CalculateAndNotifyPlanRecommendation", "", ex);
            }

        }

        public void ApplyCustomerPlansScheduleStatus(string msisdn, eAutoRenewalScheduledActions RenewalScheduledActions, DateTime? effectiveDate, int subscriptionId, out ResultCode resultCode)
        {
            resultCode = _resultCode;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.ApplyCustomerPlansScheduleStatus(msisdn, RenewalScheduledActions, effectiveDate, subscriptionId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ApplyCustomerPlansScheduleStatus", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ApplyCustomerPlansScheduleStatus", "", ex);
            }

        }

        public CustomerSubscriptionInfo GetCustomerSubscriptionInfo(string msisdn, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            CustomerSubscriptionInfo customerSubscriptionInfo = new CustomerSubscriptionInfo();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        customerSubscriptionInfo = client.GetCustomerSubscriptionInfo(msisdn);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptionInfo", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptionInfo", msisdn, ex);
            }
            return customerSubscriptionInfo;
        }

        public System.Nullable<System.DateTime> GetNextBoosterValidty(string msisdn, int boosterId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            System.Nullable<System.DateTime> customerSubscriptionInfo = new System.Nullable<System.DateTime>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        customerSubscriptionInfo = client.GetNextBoosterValidty(msisdn, boosterId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptionInfo", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptionInfo", msisdn, ex);
            }
            return customerSubscriptionInfo;
        }

        public PlanPrice GetPackagePrice(SubscribeRequest subscribeRequest, bool isIncludePromotion, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            PlanPrice planPrice = new PlanPrice();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetPackagePrice(subscribeRequest, isIncludePromotion);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                planPrice.NetCost = -1;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePrice", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                planPrice.NetCost = -1;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePrice", "", ex);
            }
            return planPrice;
        }

        public NextRenewalDetails GetNextRenewalDetails(string MSISDN, int subscriptionId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            NextRenewalDetails nextRenewalDetails = new NextRenewalDetails();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        nextRenewalDetails = client.GetNextRenewalDetails(MSISDN, subscriptionId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewalDetails", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewalDetails", "", ex);
            }
            return nextRenewalDetails;
        }

        public List<PaymentHistory> Subscribe(SubscribeRequest subscribeRequest, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PaymentHistory> paymentHistory = new List<PaymentHistory>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        paymentHistory = client.Subscribe(subscribeRequest);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-Subscribe", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                // PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_RoamingDataPlans, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-Subscribe", "", ex);
            }
            return paymentHistory;
        }

        public List<PlanPrice> GetPackagePriceList(int ProductCode, bool isIncludePromotion, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PlanPrice> planPrice = new List<PlanPrice>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetPackagePriceList(ProductCode, isIncludePromotion);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return planPrice;
        }

        public void Subscribe(PlanServices.SubscribeRequest subscribeRequest, out object resultCode)
        {
            throw new NotImplementedException();
        }

        public void ChangeNextPlans(string MSISDN, List<int> serviceIds, DateTime? changeDate, int productCode, int packageTypeId, List<PromotionRequest> promotions, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PlanPrice> planPrice = new List<PlanPrice>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.ChangeNextPlans(MSISDN, serviceIds, changeDate, productCode, packageTypeId, promotions);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeNextPlans", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeNextPlans", "", ex);
            }

        }

        public PlanRefund GetPlanRefund(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            PlanRefund _PlanRefund = new PlanRefund();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        _PlanRefund = client.GetPlanRefund(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                _resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("PlanRefund", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("PlanRefund", "", ex);
            }
            return _PlanRefund;
        }

        public Service GetRecommendedBooster(string MSISDN, eServiceType serviceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            Service service = new Service();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        service = client.GetRecommendedBooster(MSISDN, serviceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetRecommendedBooster", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetRecommendedBooster", "", ex);
            }
            return service;
        }

        public List<SubscriptionActionHistory> GetSubscriptionActionHistory(string msisdn, DateTime fromDate, DateTime toDate, bool includePaymentHistory, bool includeServices, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<SubscriptionActionHistory> SubscriptionsActionHistory = new List<SubscriptionActionHistory>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        SubscriptionsActionHistory = client.GetSubscriptionActionHistory(msisdn, fromDate, toDate, includePaymentHistory, includeServices);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetSubscriptionActionHistory", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetSubscriptionActionHistory", "", ex);
            }
            return SubscriptionsActionHistory;
        }

        public bool CheckAbilityToPurchaseService(string MSISDN, int serviceType, List<int> planIDs, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            Service service = new Service();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        return client.CheckAbilityToPurchaseService(MSISDN, serviceType, planIDs, false);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CheckAbilityToPurchaseService", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CheckAbilityToPurchaseService", "", ex);
            }
            return true;
        }

        public void NotifyOnlinePaymentSREProcessStartAsync(string MSISDN, int serviceType, List<int> ServiceIds, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.NotifyOnlinePaymentSREProcessStartAsync(MSISDN, serviceType, ServiceIds);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-NotifyOnlinePaymentSREProcessStartAsync", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-NotifyOnlinePaymentSREProcessStartAsync", "", ex);
            }
        }

        public List<PaymentHistory> PayForEvent(SRECustomerInfo customerInfo, int eventId, string paymentComment, int serviceType, out ResultCode resultCode)
        {
            List<PaymentHistory> paymentHistory = new List<PaymentHistory>();
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        paymentHistory = client.PayForEvent(customerInfo, eventId, paymentComment, serviceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-PayForEvent", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-PayForEvent", "", ex);
            }
            return paymentHistory;
        }

        public EventCharging GetEventChargingDetails(int eventId, out ResultCode resultCode)
        {
            EventCharging eventCharging = new EventCharging();
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        eventCharging = client.GetEventChargingDetails(eventId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetEventChargingDetails", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetEventChargingDetails", "", ex);
            }
            return eventCharging;
        }

        public void UpdateCustomerInfo(SRECustomerInfo customerInfo, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.UpdateCustomerInfo(customerInfo);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("Renewal-UpdateCustomerInfo", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("Renewal-UpdateCustomerInfo", "", ex);
            }
        }

        public PromotionBenefit CheckAbilityForPromotion(int productCode, int PromotionId, string MSISDN, List<int> ServiceIds, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            PromotionBenefit promotionBenefit = new PromotionBenefit();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        promotionBenefit = client.CheckAbilityForPromotion(productCode, PromotionId, MSISDN, ServiceIds);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CheckAbilityForPromotion", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CheckAbilityForPromotion", "", ex);
            }
            return promotionBenefit;
        }

        public void ForceRetrySubsription(SRECustomerInfo customerInfo)
        {
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.ForceRetrySubsriptionAsync(customerInfo);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ForceRetrySubsriptionAsync", "", ex);
            }
            catch (Exception ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ForceRetrySubsriptionAsync", "", ex);
            }

        }

        public List<PromotionBenefit> GetScheduledCustomerPromotion(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PromotionBenefit> lPromotionBenefit = new List<PromotionBenefit>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        lPromotionBenefit = client.GetScheduledCustomerPromotion(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetScheduledCustomerPromotion", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetScheduledCustomerPromotion", "", ex);
            }
            return lPromotionBenefit;
        }

        public List<ExternalProductAPIs.Country> GetCountries(string lang,int? productCode, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<ExternalProductAPIs.Country> countriesList = new List<ExternalProductAPIs.Country>();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        countriesList = client.GetCountries(lang, productCode);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetCountries", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "ExternalProductAPIs-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetCountries", "", ex);
            }
            return countriesList;
        }

        public List<ExternalProductAPIs.Country> GetCountriesWithOperators(ExternalProductAPIs.eServiceType serviceType,int? productCode, out ResultCode resultCode,  string lang = "en")
        {
            resultCode = _resultCode;
            List<ExternalProductAPIs.Country> countriesList = new List<ExternalProductAPIs.Country>();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        countriesList = client.GetCountriesWithOperators(serviceType, lang, productCode);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetCountriesWithOperators", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "ExternalProductAPIs-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetCountriesWithOperators", "", ex);
            }
            return countriesList;
        }

        public ExternalProductAPIs.Product GetProductByCode(int productCode, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        product = client.GetProductByCode(productCode);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductByCode", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "ExternalProductAPIs-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductByCode", "", ex);
            }
            return product;
        }

        public ExternalProductAPIs.Product GetProductByCodeWithHandlingProcessRestriction(Registration registration, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    product = client.GetProductByCode(Convert.ToInt32(registration?.ProductCode));
                    int commitmentPeriod = Convert.ToInt32(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value);
                    if (commitmentPeriod > 1)
                    {
                        using (PlanServiceClient planClient = new PlanServiceClient())
                        {
                            using (new OperationContextScope(client.InnerChannel))
                            {
                                OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                var nextRenewalDetails = planClient.GetNextRenewalDetails(registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)?.BookedNumber, 0);
                                if (nextRenewalDetails.ContractRemainingRenewal == 0)
                                {
                                    product.ProcessRestriction.RemoveAll(x => ProcessRestrictionExcludedList.Contains(x));
                                }
                            }
                        }
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductByCodeWithHandlingProcessRestriction", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "ExternalProductAPIs-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductByCodeWithHandlingProcessRestriction", "", ex);
            }
            return product;
        }

        public ExternalProductAPIs.Product GetProductById(int productId)
        {

            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        product = client.GetProductById(productId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductById", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductById", "", ex);
            }
            return product;
        }

        public void RetryRenewal(string msisdn)
        {

            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.RetrySubsription(new SubscribeRequest() { CustomerInfo = new SRECustomerInfo() { MSISDN = msisdn }, ProcessAction = eProcessAction.AutoRenew }, 0);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-RetryRenewal", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-RetryRenewal", "", ex);
            }
        }


        public void RetrySubsriptionAsync(string msisdn)
        {

            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.RetrySubsriptionAsync(new SubscribeRequest() { CustomerInfo = new SRECustomerInfo() { MSISDN = msisdn }, ProcessAction = eProcessAction.AutoRenew }, 0);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductById", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductById", "", ex);
            }
        }

        public void RetrySubsriptionSync(string msisdn)
        {

            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.RetrySubsriptionSync(new SubscribeRequest() { CustomerInfo = new SRECustomerInfo() { MSISDN = msisdn }, ProcessAction = eProcessAction.AutoRenew }, 0);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductById", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductById", "", ex);
            }
        }



        public List<ExternalProductAPIs.Product> GetProducts(CustomerParameters CustomerParameters)
        {

            List<ExternalProductAPIs.Product> product = new List<ExternalProductAPIs.Product>();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        product = client.GetProducts(CustomerParameters);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProducts", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProducts", "", ex);
            }
            return product;
        }

        public bool IsPlanUpgrade(string MSISDN, List<int> serviceIds, string ProductCode, out ResultCode resultCode)
        {
            resultCode = _resultCode;

            try
            {

                int productCode = Convert.ToInt16(ProductCode);
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        return client.IsPlanUpgrade(MSISDN, serviceIds, productCode);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-IsPlanUpgrade", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-IsPlanUpgrade", "", ex);
            }
            return false;
        }
        public void ChangePlanNowWithRefund(string MSISDN, List<int> serviceIds, int productCode, List<PromotionRequest> promotions, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.ChangePlanNowWithRefund(MSISDN, serviceIds, productCode, promotions);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangePlanNowWithRefund", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangePlanNowWithRefund", "", ex);
            }
        }


        public List<ExternalProductAPIs.Product> SelectProducts(CustomerParameters CustomerParameters)
        {

            List<ExternalProductAPIs.Product> product = new List<ExternalProductAPIs.Product>();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        if (CustomerParameters.ExtraData != null)
                            CustomerParameters.ExtraData["DeviceID"] = (string)SessionsManagement.HttpClientContext.Get("Virgin-Device-Id"); //(string)SessionsManagement.HttpClientContext.Get("Virgin-Device-Id");
                        else
                        {
                            CustomerParameters.ExtraData = new Dictionary<string, string>();
                            CustomerParameters.ExtraData["DeviceID"] = (string)SessionsManagement.HttpClientContext.Get("Virgin-Device-Id");
                        }

                        product = client.SelectProducts(CustomerParameters);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-SelectProducts", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-SelectProducts", "", ex);
            }
            return product;
        }

        public List<ExternalProductAPIs.ProductPaymentMethods> GetPaymentPriority(int productCode)
        {

            List<ExternalProductAPIs.ProductPaymentMethods> productPaymentMethods = new List<ExternalProductAPIs.ProductPaymentMethods>();
            try
            {
                if (_products == null || _products.Count() == 0)
                {
                    using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                    {
                        using (new OperationContextScope(client.InnerChannel))
                        {
                            OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                            _products = client.GetProducts(new ExternalProductAPIs.CustomerParameters { });
                        }
                    }
                    productPaymentMethods = _products.FirstOrDefault(x => x.ProductCode == productCode)?.ProductPaymentMethods;
                }
                else
                {
                    productPaymentMethods = _products.FirstOrDefault(x => x.ProductCode == productCode)?.ProductPaymentMethods;
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProducts-GetPaymentPriority", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProducts-GetPaymentPriority", "", ex);
            }
            return productPaymentMethods;
        }

        public List<ExternalProductAPIs.Product> GetProductsByCategory(string productCategory)
        {

            List<ExternalProductAPIs.Product> product = new List<ExternalProductAPIs.Product>();
            try
            {
                if (_products == null || _products.Count() == 0)
                {
                    using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                    {
                        using (new OperationContextScope(client.InnerChannel))
                        {
                            OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                            _products = client.GetActiveProducts();
                        }
                    }
                    product = _products.Where(x => x.ProductAttributes.FirstOrDefault(p => p.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value.ToLower() == productCategory.ToLower()).ToList();
                }
                else
                {
                    product = _products.Where(x => x.ProductAttributes.FirstOrDefault(p => p.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value.ToLower() == productCategory.ToLower()).ToList();
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetActiveProducts-GetProductsByCategory", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetActiveProducts-GetProductsByCategory", "", ex);
            }
            return product;
        }

        public string GetProductCategory(int productCode)
        {
            string productCategory = POPlanServicesDataContract.eProductCategory.NotSet.ToString();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        productCategory = client.GetProductByCode(productCode).ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.ProductCategory.ToString().ToLower())?.Value;
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProducts-GetProductCategory", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProducts-GetProductCategory", "", ex);
            }
            return productCategory;
        }

        public bool IsCardPriority(int productCode)
        {
            var paymentsPriority = GetPaymentPriority(productCode);
            if (Convert.ToInt32(paymentsPriority?.OrderBy(x => x.Priority)?.Where(p => !exceptPaymentId.Contains((int)p.PaymentMethodId) && p.OverrideSREAction == 0)?.FirstOrDefault()?.PaymentMethodId) == (int)POPlanServicesDataContract.POPaymentMethods.CreditCard)
            {
                return true;
            }
            return false;
        }

        public bool IsCustomerSubscribedToPlan(string msisdn, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        return client.IsCustomerSubscribedToPlan(msisdn, null);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetCountriesWithOperators", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "ExternalProductAPIs-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetCountriesWithOperators", "", ex);
            }
            return false;
        }

        private static void PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel channel, SendEmailPRTGAndCriticalError.IntegrationAPIName APIName, SendEmailPRTGAndCriticalError.Type Type, string exception, string code, string message, int regId)
        {
            using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient Client = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
            {
                Client.RaiseAlarmAsync(channel, APIName, Type, exception, code, message, regId);
            }
        }

        public int GetProductCode(int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (registration != null && registration.ProductCode != null)
                    return Convert.ToInt32(registration.ProductCode);
                else
                    return DefaultProduct;
            }
        }

        public int GetProductCodeByMSISDN(int regId, string MSISDN)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == 10 || x.ReservationStatus == 15));
                if (BookedNumberDetails != null && BookedNumberDetails.ProductCode != null)
                    return Convert.ToInt32(BookedNumberDetails.ProductCode);
                else
                    return DefaultProduct;
            }
        }

        public int GetProductCode(Registration user)
        {
            if (user != null && user.ProductCode != null)
                return Convert.ToInt32(user.ProductCode);
            else
                return DefaultProduct;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public bool CanBoost(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        return client.CanBoost(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CanBoost", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CanBoost", "", ex);
            }
            return false;
        }

        public System.Collections.Generic.Dictionary<int, bool> CanBoostForServiceTypes(string MSISDN, List<int> serviceIds, out ResultCode resultCode)
        {
            System.Collections.Generic.Dictionary<int, bool> Results = new Dictionary<int, bool>();
            resultCode = _resultCode;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        Results = client.CanBoostForServiceTypes(MSISDN, serviceIds);
                        return Results;
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CanBoostForServiceTypes", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CanBoost", "", ex);
            }
            return Results;
        }

        public bool ManageSubscription(ManageSubscriptionRequest request, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        client.ManageSubscription(request);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ManageSubscription", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ManageSubscription", "", ex);
            }
            return false;
        }

        //public bool ManageAllOrSpecificSubscriptions(ManageSubscriptionsRequest request, out ResultCode resultCode)
        //{
        //    resultCode = _resultCode;
        //    try
        //    {
        //        using (PlanServiceClient client = new PlanServiceClient())
        //        {
        //            using (new OperationContextScope(client.InnerChannel))
        //            {
        //                OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
        //                client.ManageAllOrSpecificSubscriptions(request);
        //            }
        //        }
        //    }
        //    catch (FaultException<ResultCode> ex)
        //    {
        //        resultCode = ex.Detail;
        //        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ManageSubscription", "", ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        resultCode.ErrorCode = "-999";
        //        resultCode.MessageDetails = "Renewal-GeneralError";
        //        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ManageSubscription", "", ex);
        //    }
        //    return false;
        //}


        public PromotionBenefit EvalutePromotion(int ProductCode, int PromotionId, string pluginCode, string MSISDN, List<int> ServiceIds, out ResultCode resultCode)
        {
            PromotionBenefit _promotionBenefit = new PromotionBenefit();
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        _promotionBenefit = client.EvaluatePromotion(ProductCode, PromotionId, pluginCode, MSISDN, ServiceIds);
                        return _promotionBenefit;
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-EvalutePromotion", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-EvalutePromotion", "", ex);
            }
            return _promotionBenefit;
        }


        public PromotionBenefit RedeemPromotion(int ProductCode, int PromotionId, string pluginCode, string MSISDN, List<int> ServiceIds, out ResultCode resultCode)
        {
            PromotionBenefit _promotionBenefit = new PromotionBenefit();
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        _promotionBenefit = client.RedeemPromotion(ProductCode, PromotionId, pluginCode, MSISDN, ServiceIds);
                        return _promotionBenefit;
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RedeemPromotion", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RedeemPromotion", "", ex);
            }
            return _promotionBenefit;
        }

        public PromotionDetails GetPromotionDetails(int ProductCode, int PromotionId, string pluginCode, out ResultCode resultCode)
        {
            PromotionDetails _promotionDetails = new PromotionDetails();
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        _promotionDetails = client.GetPromotionDetails(ProductCode, PromotionId, pluginCode);
                        return _promotionDetails;
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RedeemPromotion", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RedeemPromotion", "", ex);
            }
            return _promotionDetails;
        }
        //public int AddCustomerPromotion(string MSISDN, string AccountNumber, string Email, LP.WSC.Core.POPlanServices.eChannel SourceChannel, int PluginInstanceId, System.Nullable<int> ReferencePromotionId, LP.WSC.Core.POPlanServices.PromotionBenefit PromotionBenefit, out ResultCode resultCode)
        //{
        //    resultCode = _resultCode;
        //    int _addCustomerPromotion = 0;
        //    try
        //    {
        //        using (PlanServiceClient client = new PlanServiceClient())
        //        {
        //            using (new OperationContextScope(client.InnerChannel))
        //            {
        //                OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
        //                _addCustomerPromotion = client.AddCustomerPromotion(new AddCustomerPromotionRequest() { MSISDN = MSISDN, AccountNumber = AccountNumber, Email = Email, SourceChannel = SourceChannel, PluginId = PluginInstanceId, PromotionBenefit = PromotionBenefit });

        //                //MSISDN, AccountNumber, Email, SourceChannel, PluginInstanceId, ReferencePromotionId, PromotionBenefit
        //                return _addCustomerPromotion;
        //            }
        //        }
        //    }
        //    catch (FaultException<ResultCode> ex)
        //    {
        //        resultCode = ex.Detail;
        //        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-AddCustomerPromotion", "", ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        resultCode.ErrorCode = "-999";
        //        resultCode.MessageDetails = "Renewal-GeneralError";
        //        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-AddCustomerPromotion", "", ex);
        //    }
        //    return _addCustomerPromotion;
        //}

        public System.Collections.Generic.List<LP.WSC.Core.POPlanServices.PaymentHistory> EarlyRenew(string MSISDN, int TransactionId, int SubscriptionId, string PayID, List<PromotionRequest> POPromotions, bool SkipRecurringLogic, out ResultCode resultCode)
        {
            System.Collections.Generic.List<LP.WSC.Core.POPlanServices.PaymentHistory> _earlyRenew = new System.Collections.Generic.List<LP.WSC.Core.POPlanServices.PaymentHistory>();
            resultCode = _resultCode;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        _earlyRenew = client.EarlyRenew(MSISDN, TransactionId, SubscriptionId, PayID, POPromotions, SkipRecurringLogic);
                        return _earlyRenew;
                    }
                }
            }

            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-EarlyRenew", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-EarlyRenew", "", ex);
            }
            return _earlyRenew;
        }

        public List<PlanPrice> GetPackagePriceListByCustomer(int ProductCode, string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PlanPrice> planPrice = new List<PlanPrice>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetPackagePriceListByCustomer(ProductCode, MSISDN, true);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceListByCustomer", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceListByCustomer", "", ex);
            }
            return planPrice;
        }

        public ExternalProductAPIs.Product SelectProduct(CustomerParameters CustomerParameters)
        {

            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        if (CustomerParameters.ExtraData != null)
                            CustomerParameters.ExtraData["DeviceID"] = (string)SessionsManagement.HttpClientContext.Get("Virgin-Device-Id");
                        else
                        {
                            CustomerParameters.ExtraData = new Dictionary<string, string>();
                            CustomerParameters.ExtraData["DeviceID"] = (string)SessionsManagement.HttpClientContext.Get("Virgin-Device-Id");
                        }
                        product = client.SelectProduct(CustomerParameters);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-SelectProducts", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-SelectProducts", "", ex);
            }
            return product;
        }

        public LP.WSC.Core.POPlanServices.ContentSubscriptionStatus GetContentSubscriptionStatus(string msisdn, LP.WSC.Core.POPlanServices.eServiceType serviceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.ContentSubscriptionStatus results = new ContentSubscriptionStatus();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetContentSubscriptionStatus(msisdn, serviceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ManageSubscription", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ManageSubscription", "", ex);
            }
            return results;
        }

        public System.Collections.Generic.List<LP.WSC.Core.POPlanServices.TransferDenominiation> GetPlanTransferDenominiations(string MSISDN, LP.WSC.Core.POPlanServices.eServiceType serviceType, bool includeEnoughBalanceCheck, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            System.Collections.Generic.List<LP.WSC.Core.POPlanServices.TransferDenominiation> results = new System.Collections.Generic.List<LP.WSC.Core.POPlanServices.TransferDenominiation>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetPlanTransferDenominiations(MSISDN, serviceType, includeEnoughBalanceCheck);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-TransferDenominiation", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "DataTransfer-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-TransferDenominiation", "", ex);
            }
            return results;
        }

        public System.Collections.Generic.List<LP.WSC.Core.POPlanServices.TransferDenominiationHistory> GetPlanTransferDenominiationHistorys(string MSISDN, LP.WSC.Core.POPlanServices.eServiceType serviceType, System.Nullable<System.DateTime> historyFrom, System.Nullable<System.DateTime> historyTo, string transferDirection, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            System.Collections.Generic.List<LP.WSC.Core.POPlanServices.TransferDenominiationHistory> results = new System.Collections.Generic.List<LP.WSC.Core.POPlanServices.TransferDenominiationHistory>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetPlanTransferDenominiationHistory(MSISDN, serviceType, historyFrom, historyTo, transferDirection);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-TransferDenominiationHistory", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "DataTransfer-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-TransferDenominiationHistory", "", ex);
            }
            return results;
        }

        //public bool CanTransferPlanBalance(string MSISDN, int transferDenominationId, out ResultCode resultCode)
        //{
        //    resultCode = _resultCode;

        //    try
        //    {
        //        using (PlanServiceClient client = new PlanServiceClient())
        //        {
        //            using (new OperationContextScope(client.InnerChannel))
        //            {
        //                OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
        //                return client.CanTransferPlanBalance(MSISDN, transferDenominationId);
        //            }
        //        }
        //    }
        //    catch (FaultException<ResultCode> ex)
        //    {
        //        resultCode = ex.Detail;
        //        LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-CanTransferPlanBalance", "", ex);
        //        return false;
        //    }
        //    catch (Exception ex)
        //    {
        //        resultCode.ErrorCode = "-999";
        //        resultCode.MessageDetails = "DataTransfer-GeneralError";
        //        LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-CanTransferPlanBalance", "", ex);
        //        return false;
        //    }

        //}

        public bool TransferPlanBalance(string MSISDN, string transferToMSISDN, int transferDenominationId, out ResultCode resultCode)
        {
            resultCode = _resultCode;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        return client.TransferPlanBalance(MSISDN, transferToMSISDN, transferDenominationId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-TransferPlanBalance", "", ex);
                return false;
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "DataTransfer-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("DataTransfer-TransferPlanBalance", "", ex);
                return false;
            }

        }


        public LP.WSC.Core.POPlanServices.PlanPrice GetNextRenewablePlansPriceWithExpiredPromotions(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.PlanPrice results = new LP.WSC.Core.POPlanServices.PlanPrice();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetNextRenewablePlansPriceWithExpiredPromotions(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPriceWithExpiredPromotions", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPriceWithExpiredPromotions", "", ex);
            }
            return results;
        }

        public LP.WSC.Core.POPlanServices.PlanPrice GetNextRenewablePlansPriceWithOptions(string MSISDN, bool includeExpiredPromotions, bool includeInActivePromotions, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.PlanPrice results = new LP.WSC.Core.POPlanServices.PlanPrice();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetNextRenewablePlansPriceWithOptions(MSISDN, includeExpiredPromotions, includeInActivePromotions);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPriceWithExpiredPromotions", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewablePlansPriceWithExpiredPromotions", "", ex);
            }
            return results;
        }


        public System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> GetProductFeaturesTree(int ProductCode)
        {

            System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> ProductFeaturesTree = new System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature>();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        ProductFeaturesTree = client.GetProductFeaturesTree(ProductCode);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductFeaturesTree", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductFeaturesTree", "", ex);
            }
            return ProductFeaturesTree;
        }




        public LP.WSC.Core.POPlanServices.PlanSharingSummaryResponse GetPlanSharingSummaryForConsumers(string MSISDN, List<string> Consumer, eServiceType ServiceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.PlanSharingSummaryResponse results = new LP.WSC.Core.POPlanServices.PlanSharingSummaryResponse();
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetPlanSharingSummaryForConsumers(MSISDN, Consumer, ServiceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanSharingSummaryForConsumers", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanSharingSummaryForConsumers", "", ex);
            }
            return results;
        }

        public LP.WSC.Core.POPlanServices.PlanSharingEligibilityDetails CheckAbilityToSharePlan(string MSISDN, eServiceType ServiceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.PlanSharingEligibilityDetails results = new LP.WSC.Core.POPlanServices.PlanSharingEligibilityDetails();
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.CheckAbilityToSharePlan(MSISDN, ServiceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CheckAbilityToSharePlan", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-CheckAbilityToSharePlan", "", ex);
            }
            return results;
        }

        public bool RemoveAllPlanSharings(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool results = false;
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.RemoveAllPlanSharings(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RemoveAllPlanSharings", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RemoveAllPlanSharings", "", ex);
            }
            return results;
        }

        public bool RemovePlanSharings(string MSISDN, System.Collections.Generic.List<int> planSharingsIDs, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool results = false;
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.RemovePlanSharings(MSISDN, planSharingsIDs);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RemovePlanSharings", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RemovePlanSharings", "", ex);
            }
            return results;
        }

        public LP.WSC.Core.POPlanServices.PlanSharingSummaryDetailsWithEligibility GetPlanSharingSummaryWithEligiblity(string MSISDN, List<string> Consumer, eServiceType ServiceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.PlanSharingSummaryDetailsWithEligibility results = new LP.WSC.Core.POPlanServices.PlanSharingSummaryDetailsWithEligibility();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetPlanSharingSummaryWithEligiblity(MSISDN, Consumer, ServiceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RemovePlanSharings", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RemovePlanSharings", "", ex);
            }
            return results;
        }

        public LP.WSC.Core.POPlanServices.PlanSharingSummaryResponse GetPlanSharingSummary(string MSISDN, eServiceType ServiceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.PlanSharingSummaryResponse results = new LP.WSC.Core.POPlanServices.PlanSharingSummaryResponse();

            try

            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetPlanSharingSummary(MSISDN, ServiceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanSharingSummary", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanSharingSummary", "", ex);
            }
            return results;
        }

        public bool AssignPlanSharings(string MSISDN, System.Collections.Generic.List<LP.WSC.Core.POPlanServices.PlanSharingRequest> requests, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool results = false;
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.AssignPlanSharings(MSISDN, requests);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-AssignPlanSharings", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-AssignPlanSharings", "", ex);
            }
            return results;
        }


        public System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> GetProductFeaturesList(int ProductCode)
        {

            System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> ProductFeaturesTree = new System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature>();
            try
            {
                using (ExternalProductAPIs.ExternalProductAPIsClient client = new ExternalProductAPIs.ExternalProductAPIsClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        ProductFeaturesTree = client.GetProductFeaturesList(ProductCode);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductFeaturesTree", "", ex);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ExternalProductAPIs-GetProductFeaturesTree", "", ex);
            }
            return ProductFeaturesTree;
        }


        public LP.WSC.Core.POPlanServices.SharedPlanDetails GetConsumerDetails(string MSISDN, eServiceType ServiceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.SharedPlanDetails results = new LP.WSC.Core.POPlanServices.SharedPlanDetails();
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetConsumerDetails(MSISDN, ServiceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetConsumerDetails", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetConsumerDetails", "", ex);
            }
            return results;
        }


        public LP.WSC.Core.POPlanServices.SharerStatus GetSharerStatus(string MSISDN, eServiceType ServiceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.SharerStatus results = new LP.WSC.Core.POPlanServices.SharerStatus();
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.GetSharerStatus(MSISDN, ServiceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetConsumerDetails", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetConsumerDetails", "", ex);
            }
            return results;
        }


        public bool SuspendPlanSharing(string MSISDN, List<int> sharedPlanIds, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool results = false;
            ExternalProductAPIs.Product product = new ExternalProductAPIs.Product();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        results = client.SuspendPlanSharing(MSISDN, sharedPlanIds);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetConsumerDetails", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetConsumerDetails", "", ex);
            }
            return results;
        }


        public List<PlanPrice> GetPackagePriceListV2(ServiceRequest subscribeRequest, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PlanPrice> planPrice = new List<PlanPrice>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetPackagePriceListV2(subscribeRequest);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return planPrice;
        }

        public MGMDetails GetActiveMGMReferees(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            MGMDetails activeMGMReferees = new MGMDetails();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        activeMGMReferees = client.GetActiveMGMReferees(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return activeMGMReferees;
        }

        public MGMConfigurations GetMGMConfigurations(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            MGMConfigurations MGMConfigurations = new MGMConfigurations();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        MGMConfigurations = client.GetMGMConfigurations(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return MGMConfigurations;
        }

        public MGMDetails GetRecentMGMReferees(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            MGMDetails recentMGMReferees = new MGMDetails();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        recentMGMReferees = client.GetRecentMGMReferees(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return recentMGMReferees;
        }

        public string GetCustomerSurchargeStatus(string MSISDN, int surchargeId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            string Status = "";

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        Status = client.GetCustomerSurchargeStatus(MSISDN, surchargeId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return Status;
        }

        public bool EnableCustomerSurcharge(string MSISDN, int surchargeId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.EnableCustomerSurcharge(MSISDN, surchargeId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return IsSuccess;
        }
        public bool DisableCustomerSurcharge(string MSISDN, int surchargeId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.DisableCustomerSurcharge(MSISDN, surchargeId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return IsSuccess;
        }


        public List<PlanPricePerProduct> CheckAbilityToUpdatePlan(List<int> ProductCodes, bool includeOptionalPromotions, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PlanPricePerProduct> planPrice = new List<PlanPricePerProduct>();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetPackagePriceListByProductCodes(ProductCodes, includeOptionalPromotions);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceListByProductCodes", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceListByProductCodes", "", ex);
            }
            return planPrice;
        }

        public bool CheckAbilityToChangePlan(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.CheckAbilityToChangePlan(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckAbilityToChangePlan", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckAbilityToChangePlan", "", ex);
            }
            return IsSuccess;
        }


        public List<PlanPricePerProduct> GetPackagePriceListByProductCodes(List<int> ProductCodes, bool includeOptionalPromotions, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PlanPricePerProduct> planPrice = new List<PlanPricePerProduct>();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetPackagePriceListByProductCodes(ProductCodes, includeOptionalPromotions);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceListByProductCodes", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceListByProductCodes", "", ex);
            }
            return planPrice;
        }




        public bool SuspendCustomerPlan(string MSISDN, int SubscriptionId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.SuspendCustomerPlan(MSISDN, SubscriptionId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return IsSuccess;
        }

        public bool ExtendCurrentSuspension(string MSISDN, int SubscriptionId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.ExtendCurrentSuspension(MSISDN, SubscriptionId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return IsSuccess;
        }

        public bool CancelScheduledPlanSuspension(string MSISDN, int SubscriptionId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.CancelScheduledPlanSuspension(MSISDN, SubscriptionId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return IsSuccess;
        }



        public bool ResumeSuspendedSubscription(string MSISDN, int SubscriptionId, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.ResumeSuspendedSubscription(MSISDN, SubscriptionId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return IsSuccess;
        }

        public LP.WSC.Core.POPlanServices.PlanSuspensionDetails GetPlanSuspensionDetails(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            LP.WSC.Core.POPlanServices.PlanSuspensionDetails Results = new PlanSuspensionDetails();

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        Results = client.GetPlanSuspensionDetails(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return Results;
        }

        public System.Collections.Generic.List<LP.WSC.Core.POPlanServices.EligibileContentServices> GetEligibileContentServicesForSwitch(string MSISDN, List<int> serviceIds, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            System.Collections.Generic.List<LP.WSC.Core.POPlanServices.EligibileContentServices> Results = new System.Collections.Generic.List<LP.WSC.Core.POPlanServices.EligibileContentServices>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        Results = client.GetEligibileContentServicesForSwitch(MSISDN, serviceIds);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return Results;
        }


        public List<LP.WSC.Core.POPlanServices.RetryRenewSubscription> RetryRenew(string MSISDN, List<int> SubscriptionIds, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<LP.WSC.Core.POPlanServices.RetryRenewSubscription> Results = new List<LP.WSC.Core.POPlanServices.RetryRenewSubscription>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        Results = client.RetryRenew(MSISDN, SubscriptionIds);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return Results;
        }


        public bool SwitchContentService(string MSISDN, int fromServiceId, int toServiceId, int PromotionId, string PluginCode, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool bIsSuccsess = false;
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        bIsSuccsess = client.SwitchContentService(MSISDN, fromServiceId, toServiceId, PluginCode, PromotionId);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                bIsSuccsess = false;
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                bIsSuccsess = false;
                //resultCode.MessageDetails = "Renewal-GeneralError";
                //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
            }
            return bIsSuccsess;
        }


        public PredefinedPlan GetCustomerUpsellPredefinedPlan(string MSISDN, out ResultCode resultCode)
        {

            resultCode = _resultCode;
            PredefinedPlan predefinedPlan = new PredefinedPlan();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {

                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        predefinedPlan = client.GetCustomerUpsellPredefinedPlan(MSISDN);
                    }


                }

            }

            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerUpsellPredefinedPlan", MSISDN, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerUpsellPredefinedPlan", "", ex);
            }
            return predefinedPlan;
        }



        public CustomerSubscriptionInfo GetCustomerSubscriptionInfoSREOnly(string msisdn, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            CustomerSubscriptionInfo customerSubscriptionInfo = new CustomerSubscriptionInfo();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        customerSubscriptionInfo = client.GetCustomerSubscriptionInfoSREOnly(msisdn);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptionInfo", msisdn, ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptionInfo", msisdn, ex);
            }
            return customerSubscriptionInfo;
        }

        public bool ActivateInactiveSubscriptionService(string MSISDN, int subscriptionId, int serviceID, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.ActivateInactiveSubscriptionService(MSISDN, subscriptionId, serviceID);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("ActivateInactiveSubscriptionService", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("ActivateInactiveSubscriptionService", "", ex);
            }
            return IsSuccess;
        }


        public bool CustomerHasAttribute(string MSISDN, string Attribute, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.CustomerHasAttribute(MSISDN, Attribute);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("CustomerHasAttribute", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("CustomerHasAttribute", "", ex);
            }
            return IsSuccess;
        }

        public PlanPrice GetLastSubscriptionPackagePrice(SubscribeRequest subscribeRequest, bool isIncludePromotion, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            PlanPrice planPrice = new PlanPrice();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetLastSubscriptionPackagePrice(subscribeRequest, isIncludePromotion);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                planPrice.NetCost = -1;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetLastSubscriptionPackagePrice", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                planPrice.NetCost = -1;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetLastSubscriptionPackagePrice", "", ex);
            }
            return planPrice;
        }


        //public bool CheckAbilityToChangePlan(string MSISDN, out ResultCode resultCode)
        //{
        //    resultCode = _resultCode;
        //    bool IsSuccess = false;

        //    try
        //    {
        //        using (PlanServiceClient client = new PlanServiceClient())
        //        {
        //            using (new OperationContextScope(client.InnerChannel))
        //            {
        //                OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
        //                IsSuccess = client.CheckAbilityToChangePlan(MSISDN);
        //            }
        //        }
        //    }
        //    catch (FaultException<ResultCode> ex)
        //    {
        //        resultCode = ex.Detail;
        //        //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        resultCode.ErrorCode = "-999";
        //        //resultCode.MessageDetails = "Renewal-GeneralError";
        //        //LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPackagePriceList", "", ex);
        //    }
        //    return IsSuccess;
        //}


        public List<PlanPrice> GetAllPackagePriceListByCustomer(int ProductCode, bool isIncludePromotion, string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            List<PlanPrice> planPrice = new List<PlanPrice>();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetAllPackagePriceListByCustomer(ProductCode, isIncludePromotion, MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAllPackagePriceListByCustomer", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAllPackagePriceListByCustomer", "", ex);
            }
            return planPrice;
        }
        public bool OptInCustomer(string MSISDN, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.OptInCustomer(MSISDN);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("OptInCustomer", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "OptInCustomer-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("OptInCustomer", "", ex);
            }
            return IsSuccess;
        }
        public bool CheckAutoRenewAndIsEligibleUpfrontDiscount(string msisdn, List<int> serviceids, bool isEligibleUpfrontDiscount, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.CheckAutoRenewAndIsEligibleUpfrontDiscount(msisdn, serviceids, isEligibleUpfrontDiscount);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckAutoRenewAndIsEligibleUpfrontDiscount", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "CheckAutoRenewAndIsEligibleUpfrontDiscount-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckAutoRenewAndIsEligibleUpfrontDiscount", "", ex);
            }
            return IsSuccess;
        }
        public bool CheckAutoRenewForLastSubscribtion(string msisdn, List<int> serviceids, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            bool IsSuccess = false;

            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        IsSuccess = client.CheckAutoRenewForLastSubscribtion(msisdn, serviceids);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckAutoRenewForLastSubscribtion", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "CheckAutoRenewForLastSubscribtion-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckAutoRenewForLastSubscribtion", "", ex);
            }
            return IsSuccess;
        }
        public PlanPrice GetSubscriptionPackagePriceById(string msisdn, int subscriptionId, bool includeOptionalPromotions,out ResultCode resultCode)
        {
            resultCode = _resultCode;
           PlanPrice planPrice = new PlanPrice();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        planPrice = client.GetSubscriptionPackagePriceById(msisdn, subscriptionId, includeOptionalPromotions);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAllPackagePriceListByCustomer", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "Renewal-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAllPackagePriceListByCustomer", "", ex);
            }
            return planPrice;
        }
        public AddOnEligibility IsEligibleToPurchaseAddOnService(string MSISDN, eServiceType eServiceType, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            AddOnEligibility oAddOnEligibility = new AddOnEligibility();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        oAddOnEligibility = client.IsEligibleToPurchaseAddOnService(MSISDN, eServiceType);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("IsEligibleToPurchaseAddOnService", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "IsEligibleToPurchaseAddOnService-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("IsEligibleToPurchaseAddOnService", "", ex);
            }
            return oAddOnEligibility;
        }
        public bool CheckSubscriptionThresholdEligibility(string MSISDN,List<int> serviceids, out ResultCode resultCode)
        {
            resultCode = _resultCode;
            AddOnEligibility oAddOnEligibility = new AddOnEligibility();
            try
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    using (new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                        return client.CheckSubscriptionThresholdEligibility(MSISDN, serviceids);
                    }
                }
            }
            catch (FaultException<ResultCode> ex)
            {
                resultCode = ex.Detail;
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckSubscriptionThresholdEligibility", "", ex);
            }
            catch (Exception ex)
            {
                resultCode.ErrorCode = "-999";
                resultCode.MessageDetails = "CheckSubscriptionThresholdEligibility-GeneralError";
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckSubscriptionThresholdEligibility", "", ex);
            }
            return false;
        }
        

    }
}

