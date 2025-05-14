using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;
using LP.WSC.DataAccess;
using LP.WSC.Core.General;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using System.Configuration;
using LP.Core.Utilities.Logging;
using RestSharp;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;

namespace LP.WSC.Micro.AutoRechargeDetails.API.V5
{
    public class AutoRechargeDetails
    {
        private int DefaultProduct = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string adjustmentReason = System.Configuration.ConfigurationManager.AppSettings["ThresholdAdjustmentReason"];
        private int CounterID = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["ThresholdCounterID"]);
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private int MinimumRechargeBalance = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["MinimumRechargeBalance"]);
        private int MaximumAllowedWalletAmount = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAllowedWalletAmount"]);
        private int _maximumAmountAllowedForOfflinePayment = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAmountAllowedForOfflinePayment"] ?? "200");
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
        private bool SwitchOffWalletPromation = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["Switch-OffWalletPromation"]);
        private DateTime WalletPromotionStartDate = Convert.ToDateTime(System.Configuration.ConfigurationManager.AppSettings["WalletPromotionStartDate"]);
        private decimal AutoTopUpBonusPercentage = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["AutoTop-upBonusPercentage"]);
        private string ThresholdsAutoTopUpValue = System.Configuration.ConfigurationManager.AppSettings["ThresholdsAutoTopUpValue"];
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private bool EnableVatForPostPaid = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableVatForPostPaid"));
        





        private string period = System.Configuration.ConfigurationManager.AppSettings["period"];
        /// <summary>
        /// Get Auto Recharge Details
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>


        public AvailableTopupDenominationsResponseV2 AvailableTopupDenominations(string MSISDN, out Core.General.ResponseResult ListResult)
        {
            bool IsPostPaid = false;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            AvailableTopupDenominationsResponseV2 Results = new AvailableTopupDenominationsResponseV2();
            if (regId == 0)
            {
                ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

            Results.DenominationsTopUp = new List<denominationV2>();
            Results.DenominationsAutoTopUp = new List<denominationV2>();
            bool IsInPeriod = true;
            List<PromotionDenominations> Denominations = new List<PromotionDenominations>();


            denominationV2 OneOffDenomination = new denominationV2();
            denominationV2 AutoTopUpListDenomination = new denominationV2();
            LP.WSC.Micro.AutoRechargeDetails.API.V5.PromotionService.PromotionBenefit _evaluatePromotionAutoTopup = new PromotionService.PromotionBenefit();
            LP.WSC.Micro.AutoRechargeDetails.API.V5.PromotionService.PromotionBenefit _evaluatePromotionOneOff = new PromotionService.PromotionBenefit();


            //OneOffTopUp.Denominations = new DataContract.AutoRechargeDetails.Denominations();
            //OneOffTopUp.DenominationsTopUp = new List<denomination>();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }


            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (postpaidproducts.Contains(NumberDetails.ProductCode) && EnableVatForPostPaid)
                {
                    IsPostPaid = true;
                }

                    if (NumberDetails == null)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }

                using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
                {
                    _evaluatePromotionAutoTopup = client.EvaluatePromotion(int.Parse(NumberDetails.ProductCode), 3, PromotionPluginCode.auto_topup.ToString(), MSISDN, null);
                    _evaluatePromotionOneOff = client.EvaluatePromotion(int.Parse(NumberDetails.ProductCode), 3, PromotionPluginCode.manual_recharge.ToString(), MSISDN, null);
                };

                string brand = HttpClientContext.Get("Virgin-Brand");
                if (brand != null && brand.ToLower() == "friendi")
                    Denominations = db.PromotionDenominations.Where(x => x.Brand == "FRiENDi").ToList();
                else
                {
                    Denominations = db.PromotionDenominations.Where(x => x.Brand != "FRiENDi").ToList();
                }

                foreach (var PromotionDenomination in Denominations)
                {
                    OneOffDenomination = new denominationV2()
                    {
                        Value = PromotionDenomination.Value ?? 0,
                        BonusPercentage = PromotionDenomination.OneOffTopUpInPeriodPromotion ?? 0,
                        BonusTopup = (Convert.ToDecimal(PromotionDenomination.Value) * Convert.ToDecimal(PromotionDenomination.OneOffTopUpInPeriodPromotion ?? 0)),
                        actualValue = IsPostPaid == true ? CalculateNetSalary(Convert.ToDecimal(PromotionDenomination.Value)) : Convert.ToDecimal(PromotionDenomination.Value)
                    };
                    Results.DenominationsTopUp.Add(OneOffDenomination);


                    AutoTopUpListDenomination = new denominationV2
                    {
                        Value = PromotionDenomination.Value ?? 0,
                        BonusPercentage = PromotionDenomination.AutoTopUpInPeriodPromotion ?? 0,
                        BonusTopup = (Convert.ToDecimal(PromotionDenomination.Value) * Convert.ToDecimal(PromotionDenomination.AutoTopUpInPeriodPromotion ?? 0)),

                        actualValue = IsPostPaid == true ? CalculateNetSalary(Convert.ToDecimal(PromotionDenomination.Value)) : Convert.ToDecimal(PromotionDenomination.Value)

                    };

                    Results.DenominationsAutoTopUp.Add(AutoTopUpListDenomination);


                }

                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
        }

        public  decimal CalculateNetSalary(decimal Amount)
        {
            // Calculate the VAT amount
            decimal vatAmount = (Amount * VATAmount) / 100;

            // Subtract the VAT amount from the salary
            decimal netSalary = Amount - vatAmount;

            return netSalary;
        }

        public int GetProductCodeByMSISDN(int regId, string MSISDN)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (BookedNumberDetails != null && BookedNumberDetails.ProductCode != null)
                    return Convert.ToInt32(BookedNumberDetails.ProductCode);
                else
                    return DefaultProduct;
            }
        }

        [Serializable]
        public enum Services
        {
            BookingNumber = 1,
            OneTimeRecharge = 2,
            RecurrentRecharge = 3,
            ThresholdRecharge = 4,
            subscribBilling = 5,
            PayPostPaidBill = 6,
            IncreaseCreditLimit = 7,
            VerifyCC = 8,
            ExchangePP = 9,
            TopUpForSubAccount = 10

        }
    }
}