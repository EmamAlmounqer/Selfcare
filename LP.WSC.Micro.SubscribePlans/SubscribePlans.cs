using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.SubscribePlans;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;
using VMSA.Common.ErrorHandling;
namespace LP.WSC.Micro.SubscribePlans
{
    public class SubscribePlans
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        /// <summary>
        /// can be used if the user Subscribe Romaing
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID"></param>
        /// <param name="regID"></param>
        /// <param name="email"></param>
        /// <param name="result"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<PaymentMethod> Subscribe(string MSISDN, string ID, string regID, string email, out ResultCode result, out int code)
        {
            ResultCode resultCode = new ResultCode();
            bool IsSubscribePlan;
            bool addplan;
            ResultCode Messageaddplan;
            int RegID = Convert.ToInt32(regID);
            var listofID = ID.ToIntegerList();
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj = new List<PaymentMethod>();
            List<PaymentMethod> Paymentobj = new List<PaymentMethod>();
            SubscribtionData subscribtionDetails = null;
            using (WSCEntities db = new WSCEntities())
            {

                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
                    {
                        code = -7;
                        result = resultCode;
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Subscribe-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                    code = -8;
                    result = resultCode;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }
                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegID && x.IsActive && x.PaymentType == 1);
                if (usercrdit != null)
                {
                    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                    {
                        if (listofID.Count == 1)
                        {
                            if (IsRoaming(listofID[0]))
                            {
                                PaymentMethodobj = DirectSubscribeToServices(MSISDN, listofID[0].ToString(), RegID, usercrdit.CreditID, out resultCode);
                                code = 0;
                                result = resultCode;
                                return PaymentMethodobj;
                            }
                        }
                        Client.IsCustomerSubscribedToPlan(MSISDN, null, out IsSubscribePlan);
                        if (IsSubscribePlan == false)
                        {

                            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                            resultCode = Client.Subscribe(MSISDN, listofID, null, usercrdit.CreditID, PlanServices.ePaymentMethod.CREDIT_CARD, string.Empty, email, PlanServices.eLanguage.English, out CrditCard, out Balance);
                            code = 0;
                            result = resultCode;
                            return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };

                        }
                        else
                        {

                            int code2;
                            addplan = AddPlan(MSISDN, ID, RegID, out Messageaddplan, out code2, out CrditCard, out Balance);
                            if (Messageaddplan.ErrorCode == "014")
                            {

                                Paymentobj = ChangePlan(MSISDN, Convert.ToUInt16(ID), RegID, out Messageaddplan, out code2);
                                code = code2;
                                result = Messageaddplan;
                                return PaymentMethodobj = Paymentobj;
                            }
                            else
                            {
                                code = code2;
                                result = Messageaddplan;
                                return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                            }
                        }
                    }

                }
                else
                {
                    result = resultCode;
                    code = 5;//Saved credit card not found.
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }
            }

        }
        /// <summary>
        /// Unsubscribe plan can't be uesd
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool Unsubscribe(string MSISDN, string ID, out ResultCode result)
        {
            ResultCode resultCode;
            var listofID = ID.ToIntegerList();
            using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                resultCode = Client.Unsubscribe(MSISDN, listofID, PlanServices.eLanguage.English);
            }
            result = resultCode;

            if (resultCode.ResultStatus == ResultCodeStatus.Success)
                return true;
            else
                return false;

        }
        /// <summary>
        /// Change Plan can't be used
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="newID"></param>
        /// <param name="regID"></param>
        /// <param name="result"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<PaymentMethod> ChangePlan(string MSISDN, int newID, int regID, out ResultCode result, out int code)
        {

            ResultCode resultCode = new ResultCode();
            var paymentgateway = new PaymentGateWayAPIs();
            List<PlanServices.ChangePlan> lChangePlan = new List<PlanServices.ChangePlan>() { new PlanServices.ChangePlan() { Action = PlanServices.eEditAction.Edit, ServiceId = newID } };
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj;
            //var listofID = newID.ToString().ToIntegerList();
            using (WSCEntities db = new WSCEntities())
            {
                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive && x.PaymentType == 1);
                if (usercrdit != null)
                {
                    if (IsRoaming(newID))
                    {
                        PaymentMethodobj = DirectSubscribeToServices(MSISDN, newID.ToString(), regID, usercrdit.CreditID, out resultCode);
                        code = -1;
                        result = resultCode;
                        return PaymentMethodobj;
                    }
                    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                    {
                        if (isEligibleChangePlan(usercrdit.CreditID, newID))
                        {

                            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                            resultCode = Client.ChangeCustomerSubscription(MSISDN, lChangePlan, usercrdit.CreditID, PlanServices.eLanguage.English, out CrditCard, out Balance);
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
                    if (resultCode.ResultStatus == ResultCodeStatus.Success)
                    {
                        code = 0;
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                    else
                        code = -1;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                else
                {
                    result = resultCode;
                    code = 5;//Saved credit card not found.  
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };

                }
            }
        }
        public bool AddPlan(string MSISDN, string newID, int regID, out ResultCode result, out int code, out decimal CrditCard, out decimal Balance)
        {
            decimal AddCrditCard = 0;
            decimal AddBalance = 0;
            ResultCode resultCode = new ResultCode();
            var listofID = newID.ToIntegerList();
            List<PlanServices.ChangePlan> lChangePlan = new List<PlanServices.ChangePlan>();
            PlanServices.ChangePlan ChangePlanObj = new PlanServices.ChangePlan();
            foreach (int item in listofID)
            {
                ChangePlanObj = new PlanServices.ChangePlan()
                {
                    Action = PlanServices.eEditAction.Add,
                    ServiceId = item
                };
                lChangePlan.Add(ChangePlanObj);
            }

            using (WSCEntities db = new WSCEntities())
            {
                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regID && x.IsActive && x.PaymentType == 1);
                if (usercrdit != null)
                {
                    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        resultCode = Client.ChangeCustomerSubscription(MSISDN, lChangePlan, usercrdit.CreditID, PlanServices.eLanguage.English, out AddCrditCard, out AddBalance);
                    }
                    result = resultCode;
                    code = 0;
                    if (resultCode.ResultStatus == ResultCodeStatus.Success)
                    {
                        CrditCard = AddCrditCard;
                        Balance = AddBalance;
                        return true;
                    }
                    else
                        CrditCard = AddCrditCard;
                    Balance = AddBalance;
                    return false;
                }

                else
                {
                    code = 5;
                    result = resultCode; //Saved credit card not found. 
                    CrditCard = AddCrditCard;
                    Balance = AddBalance;
                    return false;
                }
            }
        }
        public bool isEligibleChangePlan(int CreditID, int planId)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            var CardLimit = paymentgateway.GetCardLimit(CreditID);
            List<int> ListIDs = new List<int>();
            ListIDs.Add(planId);
            List<PlanServices.PackagePrice> PackagePrices = null;
            List<PlanServices.Service> availableServices = null;
            decimal planPrice = 0;
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                {
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        resultCode = client.GetPackagePrices(string.Empty, out PackagePrices);
                        foreach (var plan in GetPackagesPricing())
                        {
                            ListIDs = ListIDs.OrderBy(p => p).ToList();
                            List<int> PlanIds = plan.PlanIds.OrderBy(p => p).ToList();
                            if (PlanIds.SequenceEqual(ListIDs) && ListIDs.Count > 0)
                            {
                                planPrice = plan.Price;
                                break;
                            }
                        }
                    }
                    else
                    {
                        resultCode = client.GetAvailableServices(ListIDs, out availableServices);
                        foreach (PlanServices.Service item in availableServices)
                        {
                            if (ListIDs.Any(p => p == item.Id))
                            {
                                planPrice += item.Cost;
                            }
                        }
                    }
                }
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    if (CardLimit != null && CardLimit.Limit > 0)
                    {
                        int limt = Convert.ToInt32(CardLimit.Limit) - Convert.ToInt32(CardLimit.CurrentSpendingPerPeriod);

                        if (limt < planPrice)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        public List<PlanServices.PackagePrice> GetPackagesPricing()
        {
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                List<PlanServices.PackagePrice> packagePriceTables;
                VMSA.Common.ErrorHandling.ResultCode Result = client.GetPackagePrices(string.Empty, out packagePriceTables);
                if (Result.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    return packagePriceTables;
                }
                return null;
            }
        }
        public List<PaymentMethod> DirectSubscribeToServices(string MSISDN, string planID, int regId, int CreditID, out ResultCode result)
        {
            ResultCode resultCode = new ResultCode();
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj;
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.DirectSubscribeToServices(MSISDN, planID.ToIntegerList(), CreditID, PlanServices.eLanguage.English, out CrditCard, out Balance);
                    if (resultCode.ErrorCode == "000")
                    {
                        result = resultCode;
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                    else
                    {
                        result = resultCode;
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-DirectSubscribeToServices", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
            }
        }
        /// <summary>
        /// IsRoaming: check if the plan id is roaming
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private bool IsRoaming(int id)
        {
            bool flag = false;
            ResultCode resultCode = new ResultCode();
            List<PlanServices.Service> available = new List<PlanServices.Service>();
            using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
            {
                resultCode = Client.GetAvailableServices(new List<int> { 6 }, out available);
                if (resultCode.ErrorCode == "000")
                {
                    flag = available.Any(x => x.Id == id);
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-IsRoaming", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                }
            }
            return flag;
        }
    }
}
                

  
