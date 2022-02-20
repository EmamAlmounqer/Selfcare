using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using System.Configuration;
using System.Globalization;
using LP.WSC.Core.Integration;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.PlanServices;
using System.Runtime.Remoting.Messaging;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using LP.WSC.Micro.DataContract.Extras;
using System.Threading.Tasks;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace LP.WSC.Micro.RegisterCCWVerify.V2.API
{
    public class RegisterCCWVerify
    {
        private string customerjourneystatus_CCregistration = System.Configuration.ConfigurationManager.AppSettings["CRM_CCRegistration"];
        private string customerjourneystatus_PaymentMethod = System.Configuration.ConfigurationManager.AppSettings["CRM_PaymentMethod"];
        private string DefaultSpendLimit = System.Configuration.ConfigurationManager.AppSettings["DefaultSpendLimit"];
        private string IsEligibileFlag = ConfigurationManager.AppSettings.Get("IsEligibileFlag");
        private string VATApplied = ConfigurationManager.AppSettings.Get("VATApplied");
        private int NumberofCreditCard = Convert.ToInt16(ConfigurationManager.AppSettings.Get("NumberofCreditCard"));
        private string WhiteListedEmailCreditCard = ConfigurationManager.AppSettings.Get("WhiteListedEmailCreditCard");
        private int ConfirmSleep = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ConfirmSleep"));
        private bool ActivationCompletion = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ActivationCompletion"));
        private int ActivationCompletionTime = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ActivationCompletionTime"));
        private bool CreditCardExpiryFormatFromBusinessSettings = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("CreditCardExpiryFormatFromBusinessSettings"));
        private static int BusinessSettingsIDforTheGoldPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheGoldPlanIDs"]);
        private static int BusinessSettingsIDforTheSilverPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheSilverPlanIDs"]);
        private int ExtendBookingExpiryDate = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ExtendBookingExpiryDate"));
        private int ImageWidth = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageWidth"));
        private int ImageHeight = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageHeight"));
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public PaymentMethodsResponse UserPaymentMethods(string MSISDN, int regId)
        {
            int PaymentMethodId = 0;

            var paymentgateway = new PaymentGateWayAPIs();
            PaymentMethodsResponse Results = new PaymentMethodsResponse();
            Results.PaymentMethods = new List<PaymentMethod>();
            List<UserCreditCard> UserPaymentMethod = new List<UserCreditCard>();
            int ChildUserPaymentMethod = 0;
            //PaymentMethod _paymentmethode = new PaymentMethod();
            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit /*&& x.BookingStatus == 1*/);
                    Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.RegID == regId && x.AccessTypeID == 1);
                    if (BookedNumberDetails.RegId == regId || AccessDetails != null)
                    {
                        Threshold ThresholdDetails = db.Threshold.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.IsActive == 1 && x.TypeID == 3);
                        if (ThresholdDetails != null)
                        {
                            PaymentMethodId = ThresholdDetails.CardId ?? 0;
                            if (PaymentMethodId != 0) ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.CreditID == PaymentMethodId)?.CreditID ?? 0;
                            else ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.IsDefultforRecurringPayment == true)?.CreditID ?? 0;

                        }
                        else
                        {
                            ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.IsDefultforRecurringPayment == true)?.CreditID ?? 0;
                        }

                    }

                    else
                    {
                        Results.PaymentMethods = new List<PaymentMethod>();
                    }
                }

                UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();

                if (UserPaymentMethod.Count != 0)
                {

                    foreach (var Paymentmethod in UserPaymentMethod)
                    {
                        bool SupportRecurringPayment = false;
                        PaymentMethod _paymentmethode = new PaymentMethod();
                        string _method = null;
                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(Paymentmethod.CreditID);
                        if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = "CreditCard";
                        else _method = ePaymentTypes.ApplePay.ToString();
                        if (!string.IsNullOrEmpty(creditCard.ExpiryDate))
                        {
                            DateTime ExpiryDate = DateTime.Parse(creditCard?.ExpiryDate);
                            _paymentmethode.ExpiryDate = ExpiryDate.ToWSCFormat();
                        }
                        else
                        {
                            _paymentmethode.ExpiryDate = string.Empty;
                        }

                        int AllowedRecurringPayment = paymentgateway.GetCardBlockingById(Paymentmethod.CreditID);
                        if (AllowedRecurringPayment == 0) SupportRecurringPayment = true;
                        _paymentmethode.IsDefaultForNonRecurring = Paymentmethod.IsDefaultForTopUp;
                        _paymentmethode.IsDefultforRecurringPayment = Paymentmethod.IsDefultforRecurringPayment ?? false;
                        _paymentmethode.info = "";
                        _paymentmethode.method = _method;//Enum.GetName(typeof(eMethodID), Paymentmethod.PaymentType); 

                        _paymentmethode.SupportRecurringPayment = SupportRecurringPayment;
                        _paymentmethode.Id = Paymentmethod.CreditID;
                        _paymentmethode.CARDNO = creditCard.CARDNO;
                        _paymentmethode.HolderName = creditCard.HolderName;

                        if (creditCard.PaymentChannel == ePaymentChannelID.ApplePayPayFort) _paymentmethode.CardType = _method;
                        else _paymentmethode.CardType = creditCard.CardType;

                        if (ChildUserPaymentMethod != 0)
                        {
                            if (_paymentmethode.Id != ChildUserPaymentMethod)
                            {
                                _paymentmethode.IsDefultforRecurringPayment = false;
                            };
                        }

                        Results.PaymentMethods.Add(_paymentmethode);


                    }


                }
                else
                {
                    Results.PaymentMethods = new List<PaymentMethod>();
                }


                //bool IsKWT = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKWT"] ?? "false");
                //bool AddKnetCardPayment = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AddKnetCardPayment"] ?? "false");

                //if (IsKWT && AddKnetCardPayment)
                //{
                //    var knetCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.CreditID == 0 && x.IsActive);


                //    if (knetCreditCard == null)
                //    {
                //        db.UserCreditCard.Add(new UserCreditCard()
                //        {
                //            RegID = regId,
                //            CreditID = 0,
                //            IsActive = true,
                //            PaymentType = 1,
                //            CreationDate = DateTime.Now,
                //            IsDefaultForTopUp = false,
                //            IsDefultforRecurringPayment = false,
                //            SupportRecurringPayment = false
                //        });
                //        db.SaveChanges();
                //    }

                //    Results.PaymentMethods.Add(new PaymentMethod
                //    {
                //        Id = 0,
                //        method = "KNET",
                //        info = "",
                //        IsDefaultForNonRecurring = false,
                //        IsDefultforRecurringPayment = false,
                //        SupportRecurringPayment = false,
                //        CARDNO = "KNET",
                //        HolderName = "KNET",
                //        CardType = "KNET",
                //        //ExpiryDate = "2021-05-30T21:00:00Z",
                //    });
                //}

            }



            return Results;
        }

        public CheckCCEligibilityResult CheckEligibility(string ALIAS, string CardNumber, string ExpiryDate, out ResponseCode responseCode)
        {
            CheckCCEligibilityResult checkcceligibilityresult = new CheckCCEligibilityResult();
            var paymentgateway = new PaymentGateWayAPIs();
            string decodedUrl = string.Empty;
            Uri myUri = null;
            try
            {

                string card_number = CardNumber;
                string expiry_date = ExpiryDate;
                if (card_number != null && expiry_date != null)
                {
                    DateTime expiry = DateTime.ParseExact(expiry_date, "yyMM", null);
                    checkcceligibilityresult.IsEligibile = IsEligibile(card_number, expiry);
                    checkcceligibilityresult.SupportRecurringPayment = paymentgateway.GetCardBlockingByBin(card_number.Substring(0, 6)) != 0 ? false : true;
                    responseCode = ResponseCode.Success;
                    return checkcceligibilityresult;
                }
                else
                {
                    responseCode = ResponseCode.FAILED;
                    return checkcceligibilityresult;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "CheckEligibilityWithoutfortResponse-CardNumber-ExpiryDate:" + CardNumber + ExpiryDate);
                responseCode = ResponseCode.Success;
                return checkcceligibilityresult;
            }
        }

        private bool IsEligibile(string card_number, DateTime expiry_date)
        {

            string cardDetails = card_number + "|" + expiry_date.ToString("MM/yy", CultureInfo.InvariantCulture);
            List<string> WhiteListedEmailCreditCardList = WhiteListedEmailCreditCard.ToStringList();
            foreach (string item in WhiteListedEmailCreditCardList)
            {
                if (item == cardDetails)
                {
                    return true;
                }
            }
            if (!Convert.ToBoolean(IsEligibileFlag))
            {
                return true;
            }
            using (PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs())
            {
                int count = 0;
                string firstSixDigts = card_number.Substring(0, 6);
                string lasFourDigits = card_number.Substring(Math.Max(0, card_number.Length - 4));
                int[] cardId = paymentgateway.GetCardIDByCardProperties(firstSixDigts, lasFourDigits, expiry_date);
                List<int> cardlist = cardId.ToList();
                using (WSCEntities db = new WSCEntities())
                {
                    if (cardlist.Count != 0)
                    {
                        foreach (int item in cardlist)
                        {
                            UserCreditCard usercard = db.UserCreditCard.FirstOrDefault(x => x.CreditID == item && x.IsActive);
                            if (usercard != null)
                            {
                                count++;
                            }
                        }
                        if (count >= NumberofCreditCard)
                            return false;
                        else
                            return true;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
        }

    }
}


