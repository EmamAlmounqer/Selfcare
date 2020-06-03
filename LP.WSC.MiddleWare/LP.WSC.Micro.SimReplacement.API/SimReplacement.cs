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
using LP.WSC.Micro.DataContact.SimReplacement;
using System.Configuration;
using System.Globalization;
using LP.WSC.Core.Integration;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.PlanServices;
using System.Runtime.Remoting.Messaging;
using RestSharp;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace LP.WSC.Micro.SimReplacement.API
{
    public class SimReplacement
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

        //public PaymentMethodsResponse UserPaymentMethods(string MSISDN, int regId)
        //{
        //    int PaymentMethodId = 0;
        //    bool DefultforRecurringPayment = false;
        //    var paymentgateway = new PaymentGateWayAPIs();
        //    PaymentMethodsResponse Results = new PaymentMethodsResponse();
        //    Results.PaymentMethods = new List<PaymentMethod>();
        //    List<UserCreditCard> UserPaymentMethod = new List<UserCreditCard>();
        //    int ChildUserPaymentMethod = 0;
        //    //PaymentMethod _paymentmethode = new PaymentMethod();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        if (MSISDN != null)
        //        {
        //            if (!MSISDN.StartsWith(COUNTRY_CODE))
        //            {
        //                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //            }

        //            Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit /*&& x.BookingStatus == 1*/);
        //            Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.RegID == regId);
        //            if (BookedNumberDetails.RegId == regId || AccessDetails != null)
        //            {
        //                Threshold ThresholdDetails = db.Threshold.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.IsActive == 1 && x.TypeID == 3);
        //                if (ThresholdDetails != null)
        //                {
        //                    PaymentMethodId = ThresholdDetails.CardId ?? 0;
        //                    if (PaymentMethodId != 0) ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.CreditID == PaymentMethodId)?.CreditID??0;
        //                    else ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.IsDefultforRecurringPayment == true)?.CreditID??0;

        //                }
        //                else
        //                {
        //                    ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.IsDefultforRecurringPayment == true)?.CreditID??0;
        //                }

        //            }

        //            else
        //            {
        //                Results.PaymentMethods = new List<PaymentMethod>();
        //            }
        //        }

        //        UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();

        //        if (UserPaymentMethod.Count != 0)
        //        {
        //            foreach (var Paymentmethod in UserPaymentMethod)
        //            {

        //                PaymentMethod _paymentmethode = new PaymentMethod();
        //                string _method = null;
        //                LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(Paymentmethod.CreditID);
        //                if (creditCard.PaymentChannel != ePaymentChannelID.ApplePayPayFort) _method = "CreditCard";
        //                else _method = ePaymentTypes.ApplePay.ToString();
        //                DateTime ExpiryDate = DateTime.Parse(creditCard.ExpiryDate);
        //                int AllowedRecurringPayment = paymentgateway.GetCardBlockingById(Paymentmethod.CreditID);
        //                if (AllowedRecurringPayment == 0) DefultforRecurringPayment = true;
        //                _paymentmethode.IsDefaultForNonRecurring = Paymentmethod.IsDefaultForTopUp;
        //                _paymentmethode.IsDefultforRecurringPayment = Paymentmethod.IsDefultforRecurringPayment ?? false;
        //                _paymentmethode.info = "";
        //                _paymentmethode.method = _method;//Enum.GetName(typeof(eMethodID), Paymentmethod.PaymentType); 
        //                _paymentmethode.ExpiryDate = ExpiryDate.ToWSCFormat();
        //                _paymentmethode.SupportRecurringPayment = Paymentmethod.SupportRecurringPayment ?? false;
        //                _paymentmethode.Id = Paymentmethod.CreditID;
        //                _paymentmethode.CARDNO = creditCard.CARDNO;
        //                _paymentmethode.HolderName = creditCard.HolderName;

        //                if (creditCard.PaymentChannel == ePaymentChannelID.ApplePayPayFort) _paymentmethode.CardType = _method;
        //                else _paymentmethode.CardType = creditCard.CardType;

        //                if (ChildUserPaymentMethod != 0)
        //                {
        //                    if (_paymentmethode.Id != ChildUserPaymentMethod)
        //                    {
        //                        _paymentmethode.IsDefultforRecurringPayment = false;
        //                    };
        //                }

        //                Results.PaymentMethods.Add(_paymentmethode);


        //            }


        //        }
        //        else
        //        {
        //            Results.PaymentMethods = new List<PaymentMethod>();
        //        }

        //    }

        //    return Results;
        //}


    }
}


