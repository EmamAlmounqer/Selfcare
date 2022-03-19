using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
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
namespace LP.WSC.Micro.SubscribePlansV2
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
        public List<PaymentMethod> Subscribe(string MSISDN, string ID, int regId, string email, out Core.POPlanServices.ResultCode result, out int code)
        {
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj = new List<PaymentMethod>();
            SubscribtionData subscribtionDetails = null;
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    result = resultCode;
                    code = -6;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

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
                    LP.WSC.Core.Logs.Logs.IntegrationError("SubscribeBooster-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                    code = -8;
                    result = resultCode;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);
                //if (usercrdit != null)
                //{
                using (POPlanServices Client = new POPlanServices())
                {
                    List<PaymentHistory> paymentHistory = Client.Subscribe(new SubscribeRequest { CustomerInfo = new SRECustomerInfo { Email = email, CardId = usercrdit?.CreditID ?? 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(regId) }, ServiceIds = ID.ToIntegerList(), ProcessAction = eProcessAction.DirectSubscribe }, out resultCode);
                    foreach (var item in paymentHistory)
                    {
                        if (item.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard)
                        {
                            PaymentMethodobj.Add(new PaymentMethod() { Amount = Convert.ToDouble(item.PaidAmount), Name = "CrditCard" });
                        }
                        else if (item.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet)
                        {
                            PaymentMethodobj.Add(new PaymentMethod() { Amount = Convert.ToDouble(item.PaidAmount), Name = "Balance" });
                        }
                    }
                    if (resultCode.ErrorCode == "000")
                    {
                        code = 0;
                        result = resultCode;
                        return PaymentMethodobj;
                    }
                    else
                    {
                        code = 0;
                        if (usercrdit == null && resultCode.ErrorCode == "015")
                            resultCode.ErrorCode = "086";
                        result = resultCode;
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
                //}
                //else
                //{
                //    result = resultCode;
                //    code = 5;//Saved credit card not found.
                //    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                //}
            }

        }
        /// <summary>
        /// Unsubscribe plan can't be uesd
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public bool Unsubscribe(string MSISDN, string ID, out VMSA.Common.ErrorHandling.ResultCode result)
        {
            result = new VMSA.Common.ErrorHandling.ResultCode(); 
            return true;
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
        public List<PaymentMethod> ChangePlan(string MSISDN, int newID, int regID, out VMSA.Common.ErrorHandling.ResultCode result, out int code)
        {
            result = new VMSA.Common.ErrorHandling.ResultCode();
            code = 0;
            return new List<PaymentMethod>();
        }

    }
}
                

  
