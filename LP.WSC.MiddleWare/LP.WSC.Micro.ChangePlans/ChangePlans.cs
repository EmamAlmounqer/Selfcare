using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.ChangePlans;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using VMSA.Common.ErrorHandling;

namespace LP.WSC.Micro.ChangePlans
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
        public List<PaymentMethod> ChangePlan(string MSISDN, string newID, int regID, out PlanServices.ResultCode result, out int code)
        {
            if (string.IsNullOrEmpty(newID) || newID.StartsWith(",") || !(Regex.Match(newID.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(newID.Trim(), @"([0-9]){1}$").Success))
            {
                result = new PlanServices.ResultCode();
                code = -1;
                return new List<PaymentMethod>();
            }
            List<int> ListIDs = newID.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            ListIDs = ListIDs.Where(p => p != -1 && p != 0).ToList();
            PlanServices.ResultCode resultCode = new PlanServices.ResultCode();
            List<PlanServices.ChangePlan> lChangePlan = new List<PlanServices.ChangePlan>();
            foreach (int item in ListIDs)
            {
                lChangePlan.Add(new PlanServices.ChangePlan() { Action = PlanServices.eEditAction.Edit, ServiceId = item });
            }
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj;
            using (WSCEntities db = new WSCEntities())
            {
                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive && x.PaymentType == 1);
                if (usercrdit != null)
                {
                    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                    {
                        if (isEligibleChangePlan(usercrdit.CreditID, newID, MSISDN))
                        {
                            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                            resultCode = Client.ChangeCustomerSubscriptionPlan(MSISDN, lChangePlan, usercrdit.CreditID, PlanServices.eLanguage.English, out CrditCard, out Balance);
                            Client.ForceRetryActivateServicesAsync(MSISDN, usercrdit.CreditID);
                        }
                        else
                        {

                            code = -6;
                            result = resultCode;
                            return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                        }
                    }
                    result = resultCode;
                    code = 0;
                    if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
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

                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ChangeCustomerSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + newID + ",Message= Saved credit card not found.");

                    result = resultCode;
                    code = 5;//Saved credit card not found.  
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };

                }
            }
        }
        /// <summary>
        /// is Eligible ChangePlan
        /// </summary>
        /// <param name="CreditID"></param>
        /// <param name="planId"></param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        public bool isEligibleChangePlan(int CreditID, string planId, string MSISDN)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            List<int> ListIDs = planId.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            ListIDs = ListIDs.OrderBy(p => p).ToList();
            List<PlanServices.PackagePrice> PackagePrices = null;
            List<PlanServices.Service> availableServices = null;
            LP.WSC.Core.wsPaymentGateWay.CardLimit cardLimit = null;
            List<PlanServices.PackagePrice> getPackagesPricing = new List<PlanServices.PackagePrice>();
            decimal planPrice = 0;
            PlanServices.ResultCode resultCode = new PlanServices.ResultCode();
            resultCode.ResultStatus = PlanServices.ResultCodeStatus.Failure;
            using (WSCEntities db = new WSCEntities())
            {
                using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                {
                    System.Threading.Tasks.Parallel.Invoke(() => { cardLimit = paymentgateway.GetCardLimit(CreditID); },
                   () =>
                   {
                       resultCode = client.GetPackagePrices(string.Empty, out PackagePrices);
                       resultCode = client.GetAvailableServices(new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 }, null, out availableServices);
                       getPackagesPricing = GetPackagesPricing();
                   });

                    foreach (var plan in getPackagesPricing)
                    {
                    
                        List<int> PlanIds = plan.PlanIds.OrderBy(p => p).ToList();
                        if (PlanIds.SequenceEqual(ListIDs) && ListIDs.Count > 0)
                        {
                            planPrice = plan.Price;
                            break;
                        }
                    }

                    if (planPrice <= 0)
                    {
                        availableServices= availableServices.Where(p => ListIDs.Contains(p.Id)).ToList();
                        foreach (PlanServices.Service item in availableServices)
                        {
                            if (ListIDs.Any(p => p == item.Id))
                            {
                                planPrice += item.Cost;
                            }

                        }
                    }

                    if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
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
        public List<PlanServices.PackagePrice> GetPackagesPricing()
        {
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                List<PlanServices.PackagePrice> packagePriceTables;
                PlanServices.ResultCode Result = client.GetPackagePrices(string.Empty, out packagePriceTables);
                if (Result.ResultStatus == PlanServices.ResultCodeStatus.Success)
                {
                    return packagePriceTables;
                }
                return null;
            }
        }
    }

}
                

  
