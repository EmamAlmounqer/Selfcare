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
using System.Runtime.InteropServices;

namespace LP.WSC.Micro.AutoRechargeDetails.API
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

        private decimal BonusPercentageTopUp = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["BonusPercentageTopUp"]);
        private decimal BonusPercentageAutoTopUp = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["BonusPercentageAutoTopUp"]);


        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();


        private static string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";

        private string period = System.Configuration.ConfigurationManager.AppSettings["period"];
        /// <summary>
        /// Get Auto Recharge Details
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public GetAutoRechargeDetailsV2Response GetAutoRechargeDetails(string MSISDN, int regId, out int responseCode)
        {
            LP.WSC.Micro.AutoRechargeDetails.API.V3.PromotionService.PromotionBenefit _evaluatePromotion = new V3.PromotionService.PromotionBenefit();
            GetAutoRechargeDetailsV2Response GetAutoRechargeDetailsResponseObj = new GetAutoRechargeDetailsV2Response();
            NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
            PromotionDenominations PromoDetails = new PromotionDenominations();

            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN == null)
                {
                    responseCode = -3;
                    return GetAutoRechargeDetailsResponseObj;
                }

                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }
                var ThresholdValue = ThresholdsAutoTopUpValue.ToDoubleList();
                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (Booked_Numbers != null)
                {
                    using (V3.PromotionService.PromotionServiceClient client = new V3.PromotionService.PromotionServiceClient())
                    {
                        _evaluatePromotion = client.EvaluatePromotion(GetProductCodeByMSISDN(regId, MSISDN), 3, PromotionPluginCode.auto_topup.ToString(), MSISDN, null, null);
                    };
                    Threshold objThreshold = db.Threshold.FirstOrDefault(x => x.RegId == Booked_Numbers.RegId && x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 1 && x.IsActive == 1);
                    if (objThreshold != null && objThreshold.Amount > 0)
                        PromoDetails = db.PromotionDenominations.FirstOrDefault(x => x.Value == objThreshold.Amount);
                    else
                        PromoDetails = db.PromotionDenominations.FirstOrDefault();
                    if (objThreshold != null)
                    {

                        List<string> strList = WhiteListNumber.Split(',').ToList();
                        if (strList != null)
                        {
                            string items = strList.Find(item => item == MSISDN);
                            if (items == null)
                            {
                                if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                                {
                                    MSISDN = TestPhoneNumber;
                                }
                            }
                        }


                        //if (PromoDetails.Value >= PromoDetails.MinimumThresholdBalance || PromoDetails.EnableMinimumThresholdBalance == false)
                        //{

                        //}

                        // -----------------------------Promotion Rules And Calculation----------------------------------------
                        if (objThreshold.MinimumRechargeBalance > 0)
                        {
                            //string counterID = NobillCustomerDetailsObj.GetCounterValue(MSISDN, CounterID);
                            GetAutoRechargeDetailsResponseObj.MinimumRechargeBalance = Convert.ToDecimal(Convert.ToDouble(objThreshold.MinimumRechargeBalance));
                            GetAutoRechargeDetailsResponseObj.RechargeAmount = objThreshold.Amount;
                            GetAutoRechargeDetailsResponseObj.AutoRechargeStatus = objThreshold.IsActive == 1 ? true : false;
                            GetAutoRechargeDetailsResponseObj.TopUpPlanAmount = objThreshold.TopUpPlanAmount;
                            GetAutoRechargeDetailsResponseObj.PaymentMethodId = objThreshold.CardId ?? 0;
                            GetAutoRechargeDetailsResponseObj.Response.IsSuccess = true;
                            GetAutoRechargeDetailsResponseObj.BonusPercentage = BonusPercentageAutoTopUp;// _evaluatePromotion.BonusPercentage;
                            GetAutoRechargeDetailsResponseObj.BonusThresholdValue = PromoDetails.MinimumThresholdBalance ?? 0;
                            GetAutoRechargeDetailsResponseObj.isBonusSet = _evaluatePromotion.IsAllowed;
                            GetAutoRechargeDetailsResponseObj.ThresholdsAutoTopUp = ThresholdValue;

                        }
                        else
                        {
                            GetAutoRechargeDetailsResponseObj.MinimumRechargeBalance = Convert.ToDecimal(Convert.ToDouble(objThreshold.MinimumRechargeBalance));
                            GetAutoRechargeDetailsResponseObj.RechargeAmount = objThreshold.Amount;
                            GetAutoRechargeDetailsResponseObj.AutoRechargeStatus = objThreshold.IsActive == 1 ? true : false;
                            GetAutoRechargeDetailsResponseObj.TopUpPlanAmount = objThreshold.TopUpPlanAmount;
                            GetAutoRechargeDetailsResponseObj.PaymentMethodId = objThreshold.CardId ?? 0;
                            GetAutoRechargeDetailsResponseObj.Response.IsSuccess = true;
                            GetAutoRechargeDetailsResponseObj.BonusPercentage = BonusPercentageAutoTopUp;
                            GetAutoRechargeDetailsResponseObj.BonusThresholdValue = PromoDetails.MinimumThresholdBalance ?? 0;
                            GetAutoRechargeDetailsResponseObj.isBonusSet = false;
                            GetAutoRechargeDetailsResponseObj.ThresholdsAutoTopUp = ThresholdValue;
                        }
                    }
                    else
                    {
                        responseCode = 0;
                        GetAutoRechargeDetailsResponseObj.Response.IsSuccess = true;
                        GetAutoRechargeDetailsResponseObj.RechargeAmount = 0;
                        GetAutoRechargeDetailsResponseObj.MinimumRechargeBalance = 0;
                        GetAutoRechargeDetailsResponseObj.BonusPercentage = BonusPercentageAutoTopUp;//_evaluatePromotion.BonusPercentage;
                        GetAutoRechargeDetailsResponseObj.BonusThresholdValue = PromoDetails.MinimumThresholdBalance ?? 0;
                        GetAutoRechargeDetailsResponseObj.isBonusSet = false;
                        GetAutoRechargeDetailsResponseObj.ThresholdsAutoTopUp = ThresholdValue;
                        return GetAutoRechargeDetailsResponseObj;
                    }
                }
                else
                {
                    responseCode = -3;
                    return GetAutoRechargeDetailsResponseObj;

                }
            }
            responseCode = 0;
            return GetAutoRechargeDetailsResponseObj;
        }
        /// <summary>
        /// Set Auto Recharg eDetails
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="minimumRechargeBalance"></param>
        /// <param name="Amount"></param>
        /// <param name="AutoRechargeStatus"> true,false(off,on)</param>
        /// <param name="RegId"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public bool SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool AutoRechargeStatus, int RegId, bool TopUpPlanAmount, int PaymentMethodId, out int response)
        {
            string subscriptionType, brand = string.Empty;
            var paymentgateway = new PaymentGateWayAPIs();
            NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            Threshold objThreshold = new Threshold();
            bool resultFinal = false;
            decimal? ChangeminimumRechargeBalance = 0;
            if (!MSISDN.StartsWith(COUNTRY_CODE)) { MSISDN = COUNTRY_CODE + MSISDN; }
            using (WSCEntities db = new WSCEntities())
            {
                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.RegId == RegId);
                if (Booked_Numbers != null)
                {
                    response = -1;
                    List<string> strList = WhiteListNumber.Split(',').ToList();
                    if (strList != null)
                    {
                        string items = strList.Find(item => item == MSISDN);
                        if (items == null)
                        {
                            if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                            {
                                MSISDN = TestPhoneNumber;
                            }
                        }
                    }
                    //----------------------------get credit card by payment method id ---------------------------------------------------------------------------------
                    if (db.UserCreditCard.Any(x => x.RegID == Booked_Numbers.RegId && x.IsActive && /*x.PaymentType == 1 &&*/ x.CreditID == PaymentMethodId))
                    {
                        var userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == Booked_Numbers.RegId && x.IsActive /*&& x.PaymentType == 1*/ && x.CreditID == PaymentMethodId);


                        var ExpiredCreditCard = paymentGateWayAPIs.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID);
                        if (ExpiredCreditCard == 3)
                        {
                            Threshold CheckThreshold = db.Threshold.FirstOrDefault(x => x.RegId == Booked_Numbers.RegId && x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 1);
                            if (CheckThreshold == null)
                            {
                                if (Amount == 0)
                                {
                                    HttpClientContext.Add("ResponseCode", "9");
                                    response = 0;
                                    return true;
                                }
                                int AllowedRecurringPayment = userCreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(userCreditCard.CreditID) : 2;
                                if (AllowedRecurringPayment != 0)
                                {
                                    response = -15;
                                    return false;
                                }

                                PromotionDenominations PromoDetails = db.PromotionDenominations.FirstOrDefault(x => x.Value == Amount);
                                if (!SwitchOffWalletPromation)
                                {
                                    if (PromoDetails.Value >= PromoDetails.MinimumThresholdBalance || PromoDetails.EnableMinimumThresholdBalance == false)
                                    {
                                        using (V3.PromotionService.PromotionServiceClient client = new V3.PromotionService.PromotionServiceClient())
                                        {
                                            client.RedeemPromotion(GetProductCodeByMSISDN(RegId, MSISDN), 3, PromotionPluginCode.auto_topup.ToString(), MSISDN, null, null);
                                        };
                                    }
                                }

                                db.UserCreditCard.Where(x => x.IsActive == true && x.RegID == RegId).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                userCreditCard.SupportRecurringPayment = true;
                                userCreditCard.IsDefultforRecurringPayment = true;
                                objThreshold = new Threshold()
                                {
                                    RegId = RegId,
                                    Amount = Amount,
                                    MinimumRechargeBalance = Convert.ToDecimal(minimumRechargeBalance),
                                    IsActive = 1,
                                    LastUpdate = DateTime.Now,
                                    CardId = userCreditCard.CreditID,
                                    TypeID = 1,
                                    BookedNumberID = Booked_Numbers.ID,
                                    TopUpPlanAmount = TopUpPlanAmount,
                                    CreationDate = DateTime.Now


                                };
                                db.Threshold.Add(objThreshold);
                                db.SaveChanges();
                                response = 0;


                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);

                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                        brand = NotificationBrandVirgin;

                                    if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                        brand = NotificationBrandFriendi;
                                }

                                NotificationEngine notification = new NotificationEngine();
                                List<EventParam> parameterList = new List<EventParam>();
                                parameterList = new List<EventParam>();
                                parameterList.Add(new EventParam() { Name = "ThresholdValue", Value = PromoDetails.MinimumThresholdBalance.ToString() });
                                parameterList.Add(new EventParam() { Name = "NobillNotificationRechargeAmount", Value = Amount.ToString() });
                                notification.CallNotification("AutoRechargeDetails/SetAutoRechargeDetails", MSISDN, new PostEventData() { EventParam = parameterList }, "8", brand).GetAwaiter().GetResult();
                                return true;

                            }
                            else
                            {

                                if (AutoRechargeStatus == true && Amount != 0)
                                {
                                    int AllowedRecurringPayment = userCreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(userCreditCard.CreditID) : 2;
                                    if (AllowedRecurringPayment != 0)
                                    {
                                        response = -15;
                                        return false;
                                    }
                                    db.UserCreditCard.Where(x => x.IsActive == true && x.RegID == RegId).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                    userCreditCard.SupportRecurringPayment = true;
                                    userCreditCard.IsDefultforRecurringPayment = true;
                                    CheckThreshold.LastUpdate = DateTime.Now;
                                    CheckThreshold.Amount = Amount;
                                    CheckThreshold.IsActive = 1;
                                    CheckThreshold.CardId = userCreditCard.CreditID;
                                    CheckThreshold.MinimumRechargeBalance = Convert.ToDecimal(minimumRechargeBalance);
                                    CheckThreshold.TopUpPlanAmount = TopUpPlanAmount;
                                    db.SaveChanges();
                                    response = 0;
                                    resultFinal = true;
                                }
                                else
                                {
                                    CheckThreshold.LastUpdate = DateTime.Now;
                                    CheckThreshold.Amount = 0;
                                    //CheckThreshold.MinimumRechargeBalance = 0;
                                    CheckThreshold.IsActive = 0;
                                    CheckThreshold.TopUpPlanAmount = TopUpPlanAmount;
                                    db.UserCreditCard.FirstOrDefault(x => x.IsActive == true && x.RegID == RegId && x.CreditID == PaymentMethodId).IsDefultforRecurringPayment = false;
                                    HttpClientContext.Add("ResponseCode", "9");
                                    db.SaveChanges();
                                    response = 0;
                                    resultFinal = true;

                                }
                            }



                        }
                        else
                        {
                            response = -2;
                            resultFinal = false;
                        }
                    }
                    else
                    {
                        response = -3;
                        resultFinal = false;
                    }

                }
                else
                {
                    response = -5;
                    resultFinal = false;
                }
                return resultFinal;
            }
        }
        public bool SetScheduleRechargeDetails(string MSISDN, decimal amount, int PaymentMethodId, out int response)
        {
            NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
            //PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            Threshold objThreshold = new Threshold();
            bool resultFinal = false;
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {
                PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                UserCreditCard CreditCardInformation = new UserCreditCard();
                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1) || (x.BookedNumber == MSISDN && x.ReservationStatus == 1));
                int RegId = (int)RegIdForMSISDN.RegId;
                if (RegIdForMSISDN == null)
                {
                    response = -5;
                    resultFinal = false;
                }
                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1) || (x.BookedNumber == MSISDN && x.ReservationStatus == 1) && x.RegId == RegId);

                var checkMSISDNIfActive = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                var access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.RegID == FatherRegidInt && x.AccessTypeID == 1);
                if ((Booked_Numbers != null && access != null) || (Booked_Numbers != null && RegId == FatherRegidInt))
                {
                    response = -1;
                    List<string> strList = WhiteListNumber.Split(',').ToList();
                    if (strList != null)
                    {
                        string items = strList.Find(item => item == MSISDN);
                        if (items == null)
                        {
                            if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                            {
                                MSISDN = TestPhoneNumber;
                            }
                        }
                    }
                    if (PaymentMethodId != 0)
                    {
                        CreditCardInformation = db.UserCreditCard.FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsActive && x.CreditID == PaymentMethodId);
                        if (CreditCardInformation == null)
                        {
                            response = -3;
                            return false;
                        }
                        int AllowedRecurringPayment = CreditCardInformation.CreditID != 0 ? paymentGateWayAPIs.GetCardBlockingById(CreditCardInformation.CreditID) : 2;
                        if (AllowedRecurringPayment != 0)
                        {
                            response = -15;
                            return false;
                        }

                    }
                    else
                    {
                        CreditCardInformation = db.UserCreditCard.FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsActive /*&& x.IsDefultforRecurringPayment == true*/);
                    }


                    var CheckThreshold = db.Threshold.Where(x => x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 3);
                    if (CheckThreshold == null)
                    {
                        if (amount == 0)
                        {
                            HttpClientContext.Add("ResponseCode", "9");
                            response = 0;
                            return true;
                        }
                        objThreshold = new Threshold()
                        {
                            RegId = RegId,
                            Amount = amount,
                            MinimumRechargeBalance = 0,
                            IsActive = 1,
                            LastUpdate = DateTime.Now,
                            CardId = CreditCardInformation.CreditID,
                            TypeID = 3,
                            BookedNumberID = Booked_Numbers.ID
                        };
                        db.Threshold.Add(objThreshold);
                        db.SaveChanges();

                        using (V3.esbAddToQueue.CSesbAddToQueueClient client = new V3.esbAddToQueue.CSesbAddToQueueClient())
                        {
                            DateTime FromDateNew = DateTime.Now;
                            var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
                            DateTime FirstDataOftheNextMonth = firstDayOfMonth.AddMonths(1);
                            //int periodInt = Int32.Parse(period);
                            bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, FirstDataOftheNextMonth);
                        }
                        //using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                        //{
                        //    int periodInt = Int32.Parse(period);
                        //    bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, DateTime.Now.AddMinutes(periodInt)); //make the period configured based on the recharge type 
                        //                                                                                                      //TODO: log the response in the request context.
                        //}

                    }
                    else
                    {
                        foreach (Threshold oldThreshold in CheckThreshold) // if there any threshold value it deleted first then save the new value for the same user
                        {
                            oldThreshold.LastUpdate = DateTime.Now;
                            oldThreshold.IsActive = 0;
                        }
                        if (amount == 0)
                        {
                            var CheckThresholdLastOneActive = db.Threshold.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 3 && x.IsActive == 1);
                            if (CheckThresholdLastOneActive != null)
                            {
                                CheckThresholdLastOneActive.IsActive = 0;
                                CheckThresholdLastOneActive.LastUpdate = DateTime.Now;
                                db.SaveChanges();
                                //HttpClientContext.Add("ResponseCode", "9");

                            }
                            response = 0;
                            return true;
                        }
                        objThreshold = new Threshold()
                        {
                            RegId = RegId,
                            Amount = amount,
                            MinimumRechargeBalance = 0,
                            IsActive = 1,
                            LastUpdate = DateTime.Now,
                            CardId = CreditCardInformation.CreditID,
                            TypeID = 3,
                            BookedNumberID = Booked_Numbers.ID
                        };
                        db.Threshold.Add(objThreshold);
                        db.SaveChanges();

                        using (V3.esbAddToQueue.CSesbAddToQueueClient client = new V3.esbAddToQueue.CSesbAddToQueueClient())
                        {
                            DateTime FromDateNew = DateTime.Now;
                            var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
                            DateTime FromDate = firstDayOfMonth.AddMonths(-1);
                            DateTime FirstDataOftheNextMonth = firstDayOfMonth.AddMonths(1);
                            //int periodInt = Int32.Parse(period);
                            bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, FirstDataOftheNextMonth);
                        }
                        //using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                        //{
                        //    int periodInt = Int32.Parse(period);
                        //    bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, DateTime.Now.AddMinutes(periodInt)); //make the period configured based on the recharge type 
                        //                                                                                                      //TODO: log the response in the request context.
                        //}
                        if (checkMSISDNIfActive == null) // if the number is not active he will take ontime recharge
                        {
                            AutoRechargeDetails _oneTime = new AutoRechargeDetails();
                            _oneTime.OneTime(MSISDN, amount, out response);
                            if (response != 0)
                            {
                                response = -1;
                                resultFinal = false;
                            }

                        }

                        //if (amount > 0)
                        //{
                        //    CheckThreshold.Amount = amount;

                        //    db.SaveChanges();

                        //}
                        //else // disable recharge
                        //{
                        //    CheckThreshold.IsActive = 0;
                        //    db.SaveChanges();
                        //}
                        response = 0;
                        resultFinal = true;
                    }

                }
                //    else
                //    {
                //        response = -2;
                //        resultFinal = false;
                //    }
                //}
                //else
                //{
                //    response = -3;
                //    resultFinal = false;
                //}

                //}
                else
                {
                    response = -5;
                    resultFinal = false;
                }
                return resultFinal;
            }
        }
        public bool OneTime(string MSISDN, decimal amount, out int response)
        {
            // NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            Threshold objThreshold = new Threshold();
            bool resultFinal = false;
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {

                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3) && x.BookingStatus == 1 || (x.BookedNumber == MSISDN && x.ReservationStatus == 1));
                int RegId = (int)RegIdForMSISDN.RegId;
                if (RegIdForMSISDN == null)
                {
                    response = -5;
                    resultFinal = false;
                }
                // var checkMSISDNIfActive = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1) || (x.BookedNumber == MSISDN && x.ReservationStatus == 1) && x.RegId == RegId);
                var access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.RegID == FatherRegidInt && x.AccessTypeID == 1);
                if ((Booked_Numbers != null && access != null) || (Booked_Numbers != null && RegId == FatherRegidInt))
                {
                    response = -1;
                    List<string> strList = WhiteListNumber.Split(',').ToList();
                    if (strList != null)
                    {
                        string items = strList.Find(item => item == MSISDN);
                        if (items == null)
                        {
                            if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                            {
                                MSISDN = TestPhoneNumber;
                            }
                        }
                    }
                    //if (db.UserCreditCard.Any(x => x.RegID == FatherRegidInt && x.IsActive && x.PaymentType == 1))
                    //{
                    //    var userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsActive && x.PaymentType == 1); //option to link with parent card
                    //    var ExpiredCreditCard = paymentGateWayAPIs.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID);
                    //    if (ExpiredCreditCard == 3)
                    //    {

                    int regId = RegId;


                    // List the selected types


                    //Get the customer already selected add ons
                    var customerAddOns = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 2 && p.StatusId == 1 && p.BookedNumberId == Booked_Numbers.ID).OrderByDescending(p => p.CreationDate).FirstOrDefault();

                    //Remove the un selected Add ons in case it is not paid

                    if (customerAddOns != null /*&& customerAddOns.ServicePaymentId == null*/)
                    {
                        db.UserSelectedAddOnsDetails.RemoveRange(customerAddOns.UserSelectedAddOnsDetails);
                        db.UserSelectedAddOns.Remove(customerAddOns);
                    }


                    var userAddOn = new UserSelectedAddOns() { RegID = regId, CreationDate = DateTime.Now, ProcessID = 2, StatusId = 1, BookedNumberId = Booked_Numbers.ID };
                    userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                    userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                    {
                        AddOnID = 2,
                        Value = amount.ToString()
                    });
                    db.UserSelectedAddOns.Add(userAddOn);
                    db.SaveChanges();


                    response = 0;
                    resultFinal = true;
                    //}
                    //else
                    //{

                    //    response = -2;
                    //    resultFinal = false;
                    //}

                    //}
                    //else
                    //{
                    //    response = -3;
                    //    resultFinal = false;

                    //}
                }
                else
                {
                    response = -5;
                    resultFinal = false;
                }
                return resultFinal;
            }
        }
        /// <summary>
        /// can't be used now
        /// </summary>
        /// <param name="transactionNumber"></param>
        /// <returns></returns>
        public ConfirmRechargeResponse ConfirmRecharge(int transactionNumber)
        {
            return new ConfirmRechargeResponse();
        }
        /// <summary>
        /// if the user low balance customer (trigger from nobil)
        /// </summary>
        /// <param name="msisdn"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool AutomaticRechargeFromCard(string msisdn, out int responseCode)
        {
            AccountData accountDetails = null;
            // UserCreditCard userCreditCard=null;
            string ChannelID = "Web";
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }
            string emailAddresss = string.Empty;

            bool operationStatus = false;
            responseCode = 6;
            using (var db = new WSCEntities())
            {

                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1);


                if (Booked_Numbers != null)
                {
                    Registration user = db.Registration.FirstOrDefault(x => x.ID == Booked_Numbers.RegId && x.IsActive);
                    List<string> strList = WhiteListNumber.Split(',').ToList();
                    if (strList != null)
                    {
                        string items = strList.Find(item => item == msisdn);
                        if (items == null)
                        {
                            if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                            {
                                msisdn = TestPhoneNumber;
                            }
                        }
                    }
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)DataContact.RegisterCCWVerify.RechargService.Automatic_Recharge_From_Card);
                    const int WaitingpaymentconfirmationThresholdRecord = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.Waitingpaymentconfirmation;
                    // if(paymentTypeId == 3)
                    // {
                    //     var Access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID);
                    //     if (Access!=null)

                    //         {
                    //         userCreditCard = db.UserCreditCard.FirstOrDefault(ccr => ccr.RegID == Access.RegID && ccr.IsActive);
                    //         }
                    // }

                    //else
                    // {

                    //    userCreditCard = db.UserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive);
                    // }
                    UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive);
                    if (userCreditCard != null)
                    {
                        emailAddresss = user.Email;
                        Threshold itemThreshold = db.Threshold.FirstOrDefault(x => x.RegId == Booked_Numbers.RegId && x.BookedNumberID == Booked_Numbers.ID && x.IsActive == 1);
                        if (itemThreshold != null)
                        {
                            //Check Nobill Balance 
                            int finalData = NobillCustomerDetails.GetAccountData(Booked_Numbers.BookedNumber, out accountDetails);
                            if (finalData == 0)
                            {

                                if (!(decimal.Parse(accountDetails.Balance) >= MinimumRechargeBalance))
                                {
                                    itemThreshold.Status = WaitingpaymentconfirmationThresholdRecord;
                                    decimal VATPercent = decimal.Parse(ConfigurationManager.AppSettings["VATPercent"]);
                                    decimal? amount = itemThreshold.Amount + (itemThreshold.Amount * VATPercent);
                                    if (amount != 0)
                                    {
                                        var paymentgateway = new PaymentGateWayAPIs();
                                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                                        {
                                            responseCode = -15;
                                            HttpClientContext.Add("uniqueDeviceId", emailAddresss);
                                            HttpClientContext.Add("ResponseCode", "-7100");
                                            return false;
                                        }
                                        List<PaymentItem> lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = Convert.ToDecimal(amount), CallbackData = "", ServiceType = Core.wsPaymentGateWay.eServiceTypes.THRESHOLD_TOPUP } };
                                        PaymentClientResponse paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.THRESHOLD_TOPUP.ToString(), user.Email, -1, "", "", msisdn, "", "10.0.0.0", lstpayment.ToArray(), user.AccountNumber);
                                        if (paymentresponse.Status == "-11")
                                        {
                                            responseCode = -11;
                                            return false;
                                        }
                                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                                        {
                                            responseCode = -12;
                                            HttpClientContext.Add("ResponseCode", "-12");//INSUFFICIENTFUNDS
                                            return false;
                                        }
                                        else if (Convert.ToInt32(paymentresponse.Status) == 13)
                                        {
                                            responseCode = -7;
                                            HttpClientContext.Add("ResponseCode", "-7");//Spendlimitreached
                                            return false;
                                        }
                                        ThresholdTransaction thresholdTransaction = AddNewThresholdTransaction(itemThreshold.Id, paymentresponse.PaymentTransactionsId, db);
                                        var obj = new ServicePayment
                                        {
                                            ServiceId = (int)eServiceTypes.THRESHOLD_TOPUP,
                                            IsServiceDelivered = false,
                                            MSISDN = msisdn,
                                            PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                            Amount = amount,
                                            ChannelId = ChannelID,
                                            CreationDate = DateTime.Now,
                                            RegId = Booked_Numbers.RegId
                                        };
                                        db.ServicePayment.Add(obj);
                                        db.SaveChanges();

                                        if (paymentresponse.Status.Equals("9", StringComparison.OrdinalIgnoreCase))
                                        {
                                            var paymentsManagement = new PaymentsManagement();
                                            if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(paymentresponse.PaymentTransactionsId, db))
                                            {
                                                paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                                                var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                                string comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                                int accountAdjustment = responseCode = CreditManagementAPIs.AccountAdjustment(msisdn, Convert.ToDecimal(amount), paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                                if (accountAdjustment == 0 || accountAdjustment == 15)
                                                {
                                                    obj.IsServiceDelivered = true;
                                                    itemThreshold.Status = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.Confirmcharged;
                                                    thresholdTransaction.StatusId = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.Confirmcharged;
                                                    db.SaveChanges();
                                                    responseCode = 0;
                                                    operationStatus = true;

                                                }
                                                else
                                                {
                                                    obj.IsServiceDelivered = false;
                                                    thresholdTransaction.StatusId = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.PaidNotCharged;
                                                    itemThreshold.Status = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.PaidNotCharged;
                                                    db.SaveChanges();
                                                    responseCode = -6;
                                                }

                                            }
                                            else if (paymentresponse.Status.Equals("0", StringComparison.OrdinalIgnoreCase))
                                            {
                                                obj.IsServiceDelivered = false;
                                                itemThreshold.Status = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.Failed;
                                                thresholdTransaction.StatusId = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.Failed;
                                                db.SaveChanges();
                                                responseCode = -7;
                                            }
                                            db.SaveChanges();
                                        }

                                    }
                                    else
                                    {
                                        operationStatus = true;
                                        responseCode = 0;
                                    }
                                }
                                else
                                {

                                    LP.WSC.Core.Logs.Logs.IntegrationError("AutomaticRechargeFromCard", "StatusCode: " + 100, "The Balance That Get From Nobill Is Bigger than Minimum Recharge Balance for the User.");
                                    responseCode = 100;
                                }

                            }
                            else
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("AutomaticRechargeFromCard", "StatusCode: " + finalData, accountDetails.response_description);
                                responseCode = 100;
                            }

                        }
                        else
                        {
                            responseCode = -2;

                        }
                    }
                    else
                    {
                        responseCode = -3;
                    }
                }
                else
                {
                    responseCode = -5;
                    HttpClientContext.Add("ResponseCode", "-5");//number not found

                }
            }
            HttpClientContext.Add("uniqueDeviceId", emailAddresss);//to NotificationEngine
            return operationStatus;
        }
        /// <summary>
        /// Add New Threshold Transaction log
        /// </summary>
        /// <param name="thresholdId"></param>
        /// <param name="transId"></param>
        /// <param name="db"></param>
        /// <returns></returns>
        private ThresholdTransaction AddNewThresholdTransaction(int thresholdId, int transId, WSCEntities db)
        {
            var thresholdTransaction = new ThresholdTransaction()
            {
                ThresholdId = thresholdId,
                PaymentTransactionId = transId,
                CreationDate = DateTime.Now,
                StatusId = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.Initial,
                CheckPaymentDate = DateTime.Now,
            };
            db.ThresholdTransaction.Add(thresholdTransaction);
            db.SaveChanges();
            var returnData = db.ThresholdTransaction.FirstOrDefault(x => x.Id == thresholdTransaction.Id);
            return returnData;

        }

        public Scheduled Scheduled(string MSISDN)
        {
            NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            Threshold objThreshold = new Threshold();
            Scheduled resultFinal = new Scheduled();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {

                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && ((x.ReservationStatus == 3 && x.BookingExpiryDate > DateTime.Now) || x.BookingStatus == 1));

                if (RegIdForMSISDN == null)
                {
                    resultFinal.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return resultFinal;
                }
                int RegId = (int)RegIdForMSISDN.RegId;
                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.RegId == RegId);

                // var checkMSISDNIfActive = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                var access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.RegID == FatherRegidInt && x.AccessTypeID == 1);
                if ((Booked_Numbers != null && access != null) || (Booked_Numbers != null && RegId == FatherRegidInt))
                {
                    var _threshold = db.Threshold.FirstOrDefault(x => x.RegId == RegId && x.IsActive == 1 && x.TypeID == 3);
                    if (_threshold != null)
                    {
                        resultFinal = new Scheduled()
                        {
                            Amount = (decimal)_threshold.Amount,
                            MSISDN = MSISDN


                        };

                        resultFinal.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                    }
                    else
                    {
                        resultFinal = new Scheduled()
                        {
                            Amount = 0,
                            MSISDN = MSISDN


                        };
                        resultFinal.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                }
            }
            return resultFinal;

        }

        public bool ApplePayTopup(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal TopupAmount, string MSISDN, int regId, out int responseCode)
        {
            bool paymentonetimeresults = false;
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            AccountData accountDetails = null;
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse = new PaymentClientResponse();
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)DataContact.RegisterCCWVerify.RechargService.OneTime_Refill);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        responseCode = 33;
                        return paymentonetimeresults;
                    }
                    if (TopupAmount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
                            {
                                responseCode = 28;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            responseCode = 29;
                            return paymentonetimeresults;
                        }

                        int Code = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + TopupAmount > MaximumAllowedWalletAmount)
                            {
                                responseCode = 32;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + Code);
                        }
                        var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                        {
                            CreationDate = DateTime.Now,
                            Amount = Convert.ToInt16(TopupAmount),
                            MSISDN = MSISDN,
                            Status = (int)DataContract.AutoRechargeDetails.RechargServiceStatus.Initial,
                            CheckPaymentDate = DateTime.Now,
                        };
                        db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);
                        db.SaveChanges();

                        decimal AmountWithVat = TopupAmount + (TopupAmount * VATAmount);

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }
                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Apple_Header = new AppleHeader();
                            paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
                            paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
                            paymentRequest.Apple_Data = apple_data;
                            paymentRequest.Apple_Signature = apple_signature;
                            paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
                            paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
                            paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
                            paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
                            paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
                            paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Services.OneTimeRecharge.ToString();
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;


                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                {
                                    responseCode = 27;
                                    return paymentonetimeresults;
                                }
                                else if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 13)
                                {
                                    responseCode = -7;
                                    return paymentonetimeresults;
                                }
                                else if (paymentresponse.NCERROR != null && paymentresponse.NCERROR.All(char.IsDigit) && Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                {
                                    responseCode = -8;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.OneTimeRecharge,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);
                            oneTimeRechargeByCardLog.ServicePayment = servicepayment;
                            db.SaveChanges();

                            if (ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode))
                            {
                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;
                                        db.SaveChanges();
                                    }

                                }
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }

                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Apple_Header = new AppleHeader();
                            paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
                            paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
                            paymentRequest.Apple_Data = apple_data;
                            paymentRequest.Apple_Signature = apple_signature;
                            paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
                            paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
                            paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
                            paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
                            paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
                            paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber; // Father CrmAccount
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString();
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Services.OneTimeRecharge.ToString();
                            paymentRequest.Benefited_UID = CRMAccountNumber; // Sub Account CrmAccount 
                            paymentRequest.IsOnlinePayment = false;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                {
                                    responseCode = 27;
                                    return paymentonetimeresults;
                                }
                                else if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 13)
                                {
                                    responseCode = -7;
                                    return paymentonetimeresults;
                                }
                                else if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                {
                                    responseCode = -8;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.TopUpForSubAccount,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };

                            db.ServicePayment.Add(servicepayment);
                            oneTimeRechargeByCardLog.ServicePayment = servicepayment;
                            db.SaveChanges();
                            //return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
                            if (ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode))
                            {
                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;
                                        db.SaveChanges();
                                    }

                                }
                                return true;
                            }
                            else
                            {
                                return false;
                            }

                        }
                    }
                    else
                    {
                        responseCode = 17;
                        return paymentonetimeresults;
                    }
                }
            }
            else
            {
                responseCode = 16;
                return paymentonetimeresults;
            }
            responseCode = 0;
            return paymentonetimeresults;
        }

        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();

            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {
                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                        RechargeAccountBalance.RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance.RechargeAccountBalance();
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.TopUp || servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                            rechargeaccountbalance.ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);

                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.FamilyPayment)
                        {
                            servicepayment.IsConfirmed = true;
                            servicepayment.IsServiceDelivered = true;
                            List<OneTimeRechargeByCardLog> recharges = db.OneTimeRechargeByCardLog.Where(r => r.ServicePaymentId == servicepayment.ID).ToList();
                            foreach (var recharge in recharges)
                            {
                                recharge.Status = 3;
                            }
                        }



                    }
                    db.SaveChanges();
                }
                responseCode = 0;
                return true;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {
                    //if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                    //{
                    if (result?.Acquirer_Response_Code != "00")
                    {
                        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(result.Acquirer_Response_Code);
                        return false;
                    }
                    else
                    {
                        responseCode = 0;
                        return true;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                        responseCode = -10;
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        responseCode = -8;
                    else
                        responseCode = -2;
                    return false;
                }

            }
        }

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
            LP.WSC.Micro.AutoRechargeDetails.API.V3.PromotionService.PromotionBenefit _evaluatePromotionAutoTopup = new V3.PromotionService.PromotionBenefit();
            LP.WSC.Micro.AutoRechargeDetails.API.V3.PromotionService.PromotionBenefit _evaluatePromotionOneOff = new V3.PromotionService.PromotionBenefit();
            // AvailableTopupDenominationsResponse OneOffTopUp = new AvailableTopupDenominationsResponse();
            //AutoTopUpList. = new DataContract.AutoRechargeDetails.Denominations();
            //AutoTopUpList.DenominationsAutoTopUp = new List<denomination>();

            //OneOffTopUp.Denominations = new DataContract.AutoRechargeDetails.Denominations();
            //OneOffTopUp.DenominationsTopUp = new List<denomination>();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (V3.PromotionService.PromotionServiceClient client = new V3.PromotionService.PromotionServiceClient())
            {
                _evaluatePromotionAutoTopup = client.EvaluatePromotion(GetProductCodeByMSISDN(regId, MSISDN), 3, PromotionPluginCode.auto_topup.ToString(), MSISDN, null, null);
                _evaluatePromotionOneOff = client.EvaluatePromotion(GetProductCodeByMSISDN(regId, MSISDN), 3, PromotionPluginCode.manual_recharge.ToString(), MSISDN, null, null);
            };
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (NumberDetails == null)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }
                Denominations = db.PromotionDenominations.Where(x => x.Brand == "Virgin").ToList();
                foreach (var PromotionDenomination in Denominations)
                {
                    //if (PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value && PromotionDenomination.EnableMinimumThresholdBalance == true)
                    //{
                    //if (PromotionDenomination.Value > 50 || PromotionDenomination.Value == 10)
                    //{

                    AutoTopUpListDenomination =

                        new denomination
                        {
                            Value = PromotionDenomination.Value != null ? Convert.ToDouble(PromotionDenomination.Value) : 0.0,
                            BonusPercentage = _evaluatePromotionAutoTopup.BonusPercentage,

                            WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0




                        };


                    Results.DenominationsAutoTopUp.Add(AutoTopUpListDenomination);
                    //}


                    OneOffDenomination =
                        new denomination
                        {
                            Value = Convert.ToDouble(PromotionDenomination.Value ?? 0),
                            BonusPercentage = BonusPercentageTopUp,//_evaluatePromotionOneOff.BonusPercentage,
                            WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0
                        };

                    Results.DenominationsTopUp.Add(OneOffDenomination);


                    //}
                    //else
                    //{
                    //    //if (PromotionDenomination.Value > 50 || PromotionDenomination.Value==10)
                    //    //{
                    //        AutoTopUpListDenomination =

                    //                new denomination
                    //                {
                    //                    Value = Convert.ToDouble(PromotionDenomination.Value ?? 0),
                    //                    BonusPercentage = 0,
                    //                    WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0
                    //                };

                    //        Results.DenominationsAutoTopUp.Add(AutoTopUpListDenomination);
                    //    //}

                    //    OneOffDenomination =
                    //        new denomination
                    //        {
                    //            Value = Convert.ToDouble(PromotionDenomination.Value ?? 0),
                    //            BonusPercentage = 0,
                    //            WalletTopupTriggerValue = PromotionDenomination.MinimumThresholdBalance <= PromotionDenomination.Value ? Convert.ToDecimal(PromotionDenomination.MinimumThresholdBalance) : 0
                    //        };

                    //    Results.DenominationsTopUp.Add(OneOffDenomination);
                    //}
                }
                Results.DenominationsAutoTopUp = Results.DenominationsAutoTopUp.OrderBy(x => x.Value).ToList();
                Results.DenominationsTopUp = Results.DenominationsTopUp.OrderBy(x => x.Value).ToList();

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