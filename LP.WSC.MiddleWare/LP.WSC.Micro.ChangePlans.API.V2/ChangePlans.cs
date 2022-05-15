using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.ChangePlans;
using System.Configuration;
using System.Text;
using System.Text.RegularExpressions;
using VMSA.Common.ErrorHandling;

using LP.WSC.Core.SessionsManagement;
using Newtonsoft.Json;

namespace LP.WSC.Micro.ChangePlans.API
{
    public class ChangePlans
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        /// <summary>
        /// ChangePlan
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="newID"></param>
        /// <param name="regID"></param>
        /// <param name="result"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<PaymentMethod> ChangePlan(string MSISDN, string newID, string PromotionCodes, int regID, out Core.POPlanServices.ResultCode result, out int code)
        {

            CustomerSubscriptionInfo customerPlanInfo = new CustomerSubscriptionInfo();
            if (string.IsNullOrEmpty(newID) || newID.StartsWith(",") || !(Regex.Match(newID.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(newID.Trim(), @"([0-9]){1}$").Success))
            {
                result = new Core.POPlanServices.ResultCode();
                code = -1;
                return new List<PaymentMethod>();
            }
            List<int> ListIDs = newID.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            ListIDs = ListIDs.Where(p => p != -1 && p != 0).ToList();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            //List<PlanServices.ChangePlan> lChangePlan = new List<PlanServices.ChangePlan>();
            //foreach (int item in ListIDs)
            //{
            //    lChangePlan.Add(new PlanServices.ChangePlan() { Action = PlanServices.eEditAction.Edit, ServiceId = item });
            //}
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj;
            using (WSCEntities db = new WSCEntities())
            {

                //var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive && x.PaymentType == 1);
                //if (usercrdit != null)
                //{
                var bookedNumber = db.Booked_Numbers.Where(b => b.BookedNumber == MSISDN && b.RegId == regID && b.BookingStatus == 1).FirstOrDefault();

                using (POPlanServices Client = new POPlanServices())
                {
                    List<PromotionRequest> promotionRequest = new List<PromotionRequest>();
                   
                    // code to fix IOT to be removed later -- Adham 
                    List<int> servicesList = newID.ToIntegerList();
                    List<int> promotionIDs = new List<int>();
                    if (PromotionCodes != null)
                    {
                        List<string> promolist = PromotionCodes.ToStringList();
                        foreach (string promo in promolist)
                        {
                            string[] strList = promo.Split('_');

                            List<string> PromoDetailsList = new List<string>();
                            for (int i = 0; i < strList.Length; i++)
                            {
                                PromoDetailsList.Add(strList[i].Trim());
                            }
                            PromotionRequest promoRequest = new PromotionRequest();
                            promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                            if(PromoDetailsList.Count>1)
                            promoRequest.PluginCode = PromoDetailsList[1];
                            promotionRequest.Add(promoRequest);
                        }

                    }



                    List<Service> services = Client.GetServices(new ServiceRequest { ProductCode = int.Parse(bookedNumber.ProductCode), ServiceTypes = new List<int> { (int)eServiceType.SERVICE_CHARGE } }, out resultCode);
                    foreach (Service service in services)
                    {
                        servicesList.Add(service.Id);
                    }
                    // end code to fix IOT to be removed later -- Adham 

                    //if (isEligibleChangePlan(usercrdit.CreditID, newID, MSISDN, regID))
                    //{
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    customerPlanInfo = Client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                    //if (customerPlanInfo.CustomerServices.Any(x => x.ServiceType == eServiceType.VOICE_LCL && x.ServiceType == eServiceType.DATA && x.ServiceChargingType == eServiceChargingType.PAYG))//DK-21854
                    var CustomerServices = customerPlanInfo.CustomerServices.Where(x => x.ServiceType == eServiceType.VOICE_LCL || x.ServiceType == eServiceType.DATA);
                    if (CustomerServices.FirstOrDefault(x => x.ServiceType == eServiceType.VOICE_LCL).ServiceChargingType == eServiceChargingType.PAYG && CustomerServices.FirstOrDefault(x => x.ServiceType == eServiceType.DATA).ServiceChargingType == eServiceChargingType.PAYG)
                    {
                        Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.Subscribe, CustomerInfo = new SRECustomerInfo { Email = bookedNumber.Registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCodeByMSISDN(regID, MSISDN) }, ServiceIds = servicesList, Promotions = promotionRequest ?? new List<PromotionRequest>() }, out resultCode);
                    }
                    else
                    {

                        Client.ChangeNextPlans(MSISDN, servicesList, null, Client.GetProductCodeByMSISDN(regID, MSISDN), 0, promotionRequest, out resultCode);
                    }



                    //Client.Subscribe(new SubscribeRequest() { ms})
                    //Client.ForceRetryActivateServicesAsync(MSISDN, usercrdit.CreditID);
                    //}
                    //else
                    //{

                    //    code = -6;
                    //    result = resultCode;
                    //    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    //}
                }
                result = resultCode;
                code = 0;
                if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    code = 0;
                    result = resultCode;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeCustomerSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + newID + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    code = -1;
                    result = resultCode;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }
                //}

                //else
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeCustomerSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + newID + ",Message= Saved credit card not found.");

                //    result = resultCode;
                //    code = 5;//Saved credit card not found.  
                //    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };

                //}
            }
        }
        /// <summary>
        /// is Eligible ChangePlan
        /// </summary>
        /// <param name="CreditID"></param>
        /// <param name="planId"></param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        public bool isEligibleChangePlan(int CreditID, string planId, string MSISDN, int regID)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            List<int> ListIDs = planId.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            ListIDs = ListIDs.OrderBy(p => p).ToList();
            List<Service> availableServices = null;
            LP.WSC.Core.wsPaymentGateWay.CardLimit cardLimit = null;
            List<PlanPrice> getPackagesPricing = new List<PlanPrice>();
            decimal planPrice = 0;
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            using (WSCEntities db = new WSCEntities())
            {
                using (POPlanServices client = new POPlanServices())
                {
                    System.Threading.Tasks.Parallel.Invoke(() => { cardLimit = paymentgateway.GetCardLimit(CreditID); },
                   () =>
                   {

                       availableServices = client.GetServices(new ServiceRequest { ProductCode = client.GetProductCodeByMSISDN(regID, MSISDN) }, out resultCode);
                       getPackagesPricing = GetPackagesPricing(regID);
                   });

                    foreach (var plan in getPackagesPricing)
                    {

                        List<int> PlanIds = plan.ServiceIds.OrderBy(p => p).ToList();
                        if (PlanIds.SequenceEqual(ListIDs) && ListIDs.Count > 0)
                        {
                            planPrice = plan.NetCost;
                            break;
                        }
                    }

                    if (planPrice <= 0)
                    {
                        availableServices = availableServices.Where(p => ListIDs.Contains(p.Id)).ToList();
                        foreach (Service item in availableServices)
                        {
                            if (ListIDs.Any(p => p == item.Id))
                            {
                                planPrice += item.Cost;
                            }

                        }
                    }

                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        if (cardLimit != null && cardLimit.Limit > 0)
                        {
                            int limt = Convert.ToInt32(cardLimit.Limit);

                            if (limt < planPrice)
                            {
                                return false;
                            }
                        }

                    }
                }
            }
            return true;
        }
        /// <summary>
        /// Get Packages Pricing
        /// </summary>
        /// <returns></returns>
        public List<PlanPrice> GetPackagesPricing(int regID)
        {
            using (POPlanServices client = new POPlanServices())
            {
                Core.POPlanServices.ResultCode Result;
                List<PlanPrice> packagePriceTables;

                packagePriceTables = client.GetPackagePriceList(client.GetProductCode(regID),true, out Result);
                if (Result.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    return packagePriceTables;
                }
                return null;
            }
        }

        public PlanUpgradeCostResponse PlanUpgradeCost(string MSISDN, string DistinationPlanIds, int regId, out Core.POPlanServices.ResultCode result, out int code)
        {
            if (string.IsNullOrEmpty(DistinationPlanIds) || DistinationPlanIds.StartsWith(",") || !(Regex.Match(DistinationPlanIds.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(DistinationPlanIds.Trim(), @"([0-9]){1}$").Success))
            {
                result = new Core.POPlanServices.ResultCode();
                code = -1;

            }
            List<int> ListIDs = DistinationPlanIds.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            ListIDs = ListIDs.Where(p => p != -1 && p != 0).ToList();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            PlanPrice planPrice = null;
            PlanRefund planRefund = null;
            PlanUpgradeCostResponse PlanUpgradeCost = new PlanUpgradeCostResponse();
            using (POPlanServices Client = new POPlanServices())
            {

                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                planPrice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { ProductCode = Client.GetProductCodeByMSISDN(regId, MSISDN) }, ProcessAction = eProcessAction.Renew },true, out resultCode);
                planRefund = Client.GetPlanRefund(MSISDN, out resultCode);
            }
            result = resultCode;
            code = 0;
            if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
            {
                PlanUpgradeCost.newPlanPrice = planPrice.NetCost;
                PlanUpgradeCost.RefundAmount = planRefund.RefundAmount;
                PlanUpgradeCost.WalletNeededBalance = (PlanUpgradeCost.newPlanPrice - PlanUpgradeCost.RefundAmount);
                code = 0;
                result = resultCode;
                return PlanUpgradeCost;
            }
            else
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-PlanUpgradeCost", "MSISDN=" + MSISDN + ",serviceTypes=" + DistinationPlanIds + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                code = -1;
                result = resultCode;
                return PlanUpgradeCost;
            }


        }

        public booleanResult IsUpgradePlan(string MSISDN, string DistinationPlanIds, out Core.POPlanServices.ResultCode result, out int code)
        {
            if (string.IsNullOrEmpty(DistinationPlanIds) || DistinationPlanIds.StartsWith(",") || !(Regex.Match(DistinationPlanIds.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(DistinationPlanIds.Trim(), @"([0-9]){1}$").Success))
            {
                result = new Core.POPlanServices.ResultCode();
                code = -1;

            }
            List<int> ListIDs = DistinationPlanIds.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            ListIDs = ListIDs.Where(p => p != -1 && p != 0).ToList();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            booleanResult booResult = new booleanResult();
            bool IsUpgradePlanResult;
            using (POPlanServices Client = new POPlanServices())
            {

                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                IsUpgradePlanResult = Client.IsPlanUpgrade(MSISDN, DistinationPlanIds.ToIntegerList(), out resultCode);

            }
            result = resultCode;
            code = 0;
            if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
            {
                code = 0;
                result = resultCode;
                booResult.IsUpgradePlan = IsUpgradePlanResult;

            }
            else
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeCustomerSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + DistinationPlanIds + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                code = -1;
                result = resultCode;

            }
            return booResult;
        }

        public PlanUpgrade UpgradePlan(string MSISDN, string DistinationPlanIds, string PromotionCodes, int regId, out Core.POPlanServices.ResultCode result, out int code)
        {
            PlanUpgrade result1 = new PlanUpgrade();


            if (string.IsNullOrEmpty(DistinationPlanIds) || DistinationPlanIds.StartsWith(",") || !(Regex.Match(DistinationPlanIds.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(DistinationPlanIds.Trim(), @"([0-9]){1}$").Success))
            {
                result = new Core.POPlanServices.ResultCode();
                code = -1;

            }
            List<int> ListIDs = DistinationPlanIds.ToIntegerList();
            List<PromotionRequest> promotionRequest = new List<PromotionRequest>();



            List<int> promotionIDs = new List<int>();
            if (PromotionCodes != null)
            {
                PromotionCodes.Trim();
                List<string> promolist = PromotionCodes.ToStringList();
                foreach (string promo in promolist)
                {
                    string[] strList = promo.Split('_');

                    List<string> PromoDetailsList = new List<string>();
                    for (int i = 0; i < strList.Length; i++)
                    {
                        PromoDetailsList.Add(strList[i].Trim());
                    }
                    PromotionRequest promoRequest = new PromotionRequest();
                    promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                    if (PromoDetailsList.Count > 1)
                        promoRequest.PluginCode = PromoDetailsList[1];
                    promotionRequest.Add(promoRequest);
                }

            }


            ListIDs = ListIDs.Distinct().ToList();
            ListIDs = ListIDs.Where(p => p != -1 && p != 0).ToList();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            {


                using (POPlanServices Client = new POPlanServices())
                {

                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                   
                    Client.ChangePlanNowWithRefund(MSISDN, ListIDs, Client.GetProductCodeByMSISDN(regId, MSISDN), promotionRequest, out resultCode);

                }
                result = resultCode;
                code = 0;
                if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    code = 0;
                    result = resultCode;
                    result1.Response.IsSuccess = true;

                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeCustomerSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + DistinationPlanIds + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    code = -1;
                    result = resultCode;
                    result1.Response.IsSuccess = false;

                }

                return result1;





            }

        }
    }
}