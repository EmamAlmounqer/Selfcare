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

namespace LP.WSC.Micro.ChangePlans.API.V3
{
    public class ChangePlans
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private List<int> productcategoryfor5G = (System.Configuration.ConfigurationManager.AppSettings["productcategoryfor5G"]).ToIntegerList() ?? null;
        public PlanUpgradeCostResponse PlanUpgradeCost(string MSISDN, string DistinationPlanIds, int productCode, int regId, out Core.POPlanServices.ResultCode result, out int code)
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
                planPrice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = MSISDN }, ProcessAction = eProcessAction.Renew }, true, out resultCode);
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

        public booleanResult IsUpgradePlan(string MSISDN, string DistinationPlanIds, string ProductCode, out Core.POPlanServices.ResultCode result, out int code)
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
                IsUpgradePlanResult = Client.IsPlanUpgrade(MSISDN, DistinationPlanIds.ToIntegerList(), ProductCode, out resultCode);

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

        public PlanUpgrade UpgradePlan(string MSISDN, string DistinationPlanIds, string PromotionCodes, int productCode, int regId, out Core.POPlanServices.ResultCode result, out int code)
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

                   
                        Client.ChangePlanNowWithRefund(MSISDN, ListIDs, productCode, promotionRequest, out resultCode);
                    //}


                   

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

        public List<PaymentMethod> ChangePlan(string MSISDN, string newID, string PromotionCodes, int regID, string ProductCode, out Core.POPlanServices.ResultCode result, out int code)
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

            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj;
            using (WSCEntities db = new WSCEntities())
            {

                var bookedNumber = db.Booked_Numbers.Where(b => b.BookedNumber == MSISDN && b.RegId == regID && b.BookingStatus == 1).FirstOrDefault();

                using (POPlanServices Client = new POPlanServices())
                {
                    List<PromotionRequest> promotionRequest = new List<PromotionRequest>();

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
                            if (PromoDetailsList.Count > 1)
                                promoRequest.PluginCode = PromoDetailsList[1];
                            promotionRequest.Add(promoRequest);
                        }

                    }



                    //----------- commeted in 2/21/2023 by po team request  

                    //List<Service> services = Client.GetServices(new ServiceRequest { ProductCode = int.Parse(ProductCode), ServiceTypes = new List<int> { (int)eServiceType.SERVICE_CHARGE } }, out resultCode);
                    //foreach (Service service in services)
                    //{
                    //    servicesList.Add(service.Id);
                    //}
                    //----------- --------------------------------------



                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    customerPlanInfo = Client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                    var CustomerServices = customerPlanInfo.CustomerServices.Where(x => x.ServiceType == eServiceType.VOICE_LCL || x.ServiceType == eServiceType.DATA);

                    if ((CustomerServices.Count() > 1 && CustomerServices.FirstOrDefault(x => x.ServiceType == eServiceType.DATA).ServiceChargingType == eServiceChargingType.PAYG || (CustomerServices.FirstOrDefault(x => x.ServiceType == eServiceType.VOICE_LCL)?.ServiceChargingType == eServiceChargingType.PAYG && CustomerServices.FirstOrDefault(x => x.ServiceType == eServiceType.DATA)?.ServiceChargingType == eServiceChargingType.PAYG)) )
                    {
                        Client.Subscribe(new SubscribeRequest { ProcessAction = eProcessAction.Subscribe, CustomerInfo = new SRECustomerInfo { Email = bookedNumber.Registration.Email, CardId = 0, MSISDN = MSISDN, ProductCode = Convert.ToInt32(ProductCode) }, ServiceIds = servicesList, Promotions = promotionRequest ?? new List<PromotionRequest>() }, out resultCode);
                    }
                    else
                    {
                        //var lstCustomerServices = customerPlanInfo.CustomerServices.Where(x => x.ServiceStatus == eSubscriptionStatus.InActive).ToList();
                        //foreach (CustomerService item in lstCustomerServices)
                        //{
                        //    if (!servicesList.Any(x => x == item.CurrentServiceID))
                        //        servicesList.Add(item.CurrentServiceID);
                        //}
                        Client.ChangeNextPlans(MSISDN, servicesList, null, Convert.ToInt32(ProductCode), 0, promotionRequest, out resultCode);
                    }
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
            }
        }



    }
}