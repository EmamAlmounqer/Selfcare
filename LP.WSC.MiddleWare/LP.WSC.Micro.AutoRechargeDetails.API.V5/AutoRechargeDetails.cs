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






        private string period = System.Configuration.ConfigurationManager.AppSettings["period"];
        /// <summary>
        /// Get Auto Recharge Details
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
   

        public AvailableTopupDenominationsResponse AvailableTopupDenominations(string MSISDN, out Core.General.ResponseResult ListResult)
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            AvailableTopupDenominationsResponse Results = new AvailableTopupDenominationsResponse();
            if (regId == 0)
            {
                ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            Results.DenominationsAutoTopUp = new List<denomination>();
            Results.DenominationsTopUp = new List<denomination>();
            bool IsInPeriod = true;
            List<PromotionDenominations> Denominations = new List<PromotionDenominations>();
            //AvailableTopupDenominationsResponse AutoTopUpList = new AvailableTopupDenominationsResponse();
            denomination AutoTopUpListDenomination = new denomination();
            denomination OneOffDenomination = new denomination();
            LP.WSC.Micro.AutoRechargeDetails.API.V5.PromotionService.PromotionBenefit _evaluatePromotionAutoTopup = new PromotionService.PromotionBenefit();
            LP.WSC.Micro.AutoRechargeDetails.API.V5.PromotionService.PromotionBenefit _evaluatePromotionOneOff = new PromotionService.PromotionBenefit();
            // AvailableTopupDenominationsResponse OneOffTopUp = new AvailableTopupDenominationsResponse();
            //AutoTopUpList. = new DataContract.AutoRechargeDetails.Denominations();
            //AutoTopUpList.DenominationsAutoTopUp = new List<denomination>();

            //OneOffTopUp.Denominations = new DataContract.AutoRechargeDetails.Denominations();
            //OneOffTopUp.DenominationsTopUp = new List<denomination>();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
            {
                _evaluatePromotionAutoTopup = client.EvaluatePromotion(GetProductCodeByMSISDN(regId, MSISDN), 3, PromotionPluginCode.auto_topup.ToString(), MSISDN, null);
                _evaluatePromotionOneOff = client.EvaluatePromotion(GetProductCodeByMSISDN(regId, MSISDN), 3, PromotionPluginCode.manual_recharge.ToString(), MSISDN, null);
            };
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (NumberDetails == null)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }
                Denominations = db.PromotionDenominations.ToList();
                foreach (var PromotionDenomination in Denominations)
                {
                    if (PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value && PromotionDenomination.EnableMinimumThresholdBalance == true)
                    {
                        if (PromotionDenomination.Value > 50)
                        {

                            AutoTopUpListDenomination =

                                new denomination
                                {
                                    Value = PromotionDenomination.Value ?? 0,
                                    BonusPercentage = _evaluatePromotionAutoTopup.BonusPercentage,

                                    WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0




                                };


                            Results.DenominationsAutoTopUp.Add(AutoTopUpListDenomination);
                        }


                        OneOffDenomination =
                            new denomination
                            {
                                Value = PromotionDenomination.Value ?? 0,
                                BonusPercentage = _evaluatePromotionOneOff.BonusPercentage,
                                WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0
                            };

                        Results.DenominationsTopUp.Add(OneOffDenomination);


                    }
                    else
                    {
                        if (PromotionDenomination.Value > 50)
                        {
                            AutoTopUpListDenomination =

                                    new denomination
                                    {
                                        Value = PromotionDenomination.Value ?? 0,
                                        BonusPercentage = 0,
                                        WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0
                                    };

                            Results.DenominationsAutoTopUp.Add(AutoTopUpListDenomination);
                        }

                        OneOffDenomination =
                            new denomination
                            {
                                Value = PromotionDenomination.Value ?? 0,
                                BonusPercentage = 0,
                                WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0
                            };

                        Results.DenominationsTopUp.Add(OneOffDenomination);
                    }
                }

                //Results.Add(AutoTopUpList);
                //Results.Add(OneOffTopUp);
                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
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