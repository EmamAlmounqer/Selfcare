using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using LP.Core.Utilities.Logging;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Core.General
{
    public class PaymentsManagement
    {
        #region ................................Members ..............................
        private static string Credit_Card_Currency = ConfigurationManager.AppSettings.Get("Currency");
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static int PendingPaymentWatingCheck = Convert.ToInt32(ConfigurationManager.AppSettings.Get("PendingPaymentWatingCheck"));

        #endregion ................................Members ..............................


        public string GetBookingCode(int paymenttransactionid)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId.Value == paymenttransactionid);

                if (paymentTransaction != null)
                {
                    var bookedNumbers = db.Booked_Numbers.FirstOrDefault(bn => bn.ServicePaymentId == paymentTransaction.ID);
                    //return paymentTransaction.BookingCode;
                    return bookedNumbers.NumberBookingCode;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public bool ConfirmPaymentByPaymentTransactionId(int PaymentTransactionId, WSCEntities db)
        {
            bool isPaymentConfirmed = false;

            var sqlParamOrderParam = new SqlParameter("@PaymentTransactionId", PaymentTransactionId);
            sqlParamOrderParam.Direction = ParameterDirection.Input;
            var isPaymentConfirmedParam = new SqlParameter("@Result", SqlDbType.Bit);
            isPaymentConfirmedParam.Direction = ParameterDirection.Output;


            db.Database.ExecuteSqlCommand("ConfirmPayment @PaymentTransactionId, @Result out", sqlParamOrderParam, isPaymentConfirmedParam);

            isPaymentConfirmed = (bool)isPaymentConfirmedParam.Value;
            //try
            //{
            //    if (isPaymentConfirmed)
            //    {
            //        var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == PaymentTransactionId);
            //        AddPaymentHistory(PaymentStatus.PaymentConfirmed, "", 0, "", paymentTransaction.ID, string.Empty);
            //    }
            //}
            //catch { }
            return isPaymentConfirmed;
        }

        public bool UpdateserviceDelivery(int PaymentTransactionId, WSCEntities db)
        {
            bool result = false;

            var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == PaymentTransactionId);
            if (paymentTransaction != null)
            {
                if (paymentTransaction.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge)
                {
                    paymentTransaction.IsConfirmed = true;
                    paymentTransaction.UpdateStatusDate = DateTime.Now;
                    result = true;
                }
                else
                {
                    paymentTransaction.IsConfirmed = true;
                    paymentTransaction.IsServiceDelivered = true;
                    paymentTransaction.UpdateStatusDate = DateTime.Now;
                    result = true;
                }
            }
            else
            {
                result = false;
            }

            db.SaveChanges();

            return result;
        }

        public bool IsPaymentProcessed(Booked_Numbers booked_number)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                //var bookingNumber = db.Booked_Numbers.FirstOrDefault(bn => bn.NumberBookingCode == bookingCode);
                ServicePayment paymentTransaction = null;
                if (booked_number != null && booked_number.ServicePaymentId != null && booked_number.PaymentStatus != null)
                    paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.ID == booked_number.ServicePaymentId);
                if (paymentTransaction != null && (booked_number.PaymentStatus == (int)LP.WSC.Core.Utilites.PaymentStatus.WaitingPINVerification || booked_number.PaymentStatus == (int)LP.WSC.Core.Utilites.PaymentStatus.PaymentConfirmed))
                {
                    result = true;
                }
                else
                {
                    result = false;
                }

                db.SaveChanges();
            }
            return result;
        }

        public int AddInitialPayment(string MSISDN, decimal AMOUNT, string BookingCode, int PaymentTypes)
        {
            ServicePayment paymentTransaction;
            try
            {
                string ChannelID = "Web";
                if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
                {
                    ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                }
                //ClientContext.Instance["ChannelID"] ?? "Web";
                using (WSCEntities db = new WSCEntities())
                {
                    paymentTransaction = new ServicePayment
                    {
                        CreationDate = DateTime.Now,
                        MSISDN = MSISDN,
                        IsConfirmed = false,
                        PaymentTransactionId = null,
                        Amount = AMOUNT,
                        IsServiceDelivered = false,
                        BookingCode = BookingCode,
                        PaymentTypeId = PaymentTypes,
                        ChannelId = ChannelID,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.BookingNumber
                    };
                    db.ServicePayment.Add(paymentTransaction);
                    db.SaveChanges();
                }
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    string er1 = string.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                          eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        string er2 = string.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
                throw;
            }
            return paymentTransaction.ID;
        }

        public void SaveCreditCard_Payfort(WSCEntities db, string Alias, string CardNo, int RegId, string brand, string name, string uid)
        {
            bool IsDefaultForTopUp = false;
            bool IsDefultforRecurringPayment = false;
            bool SupportRecurringPayment = false;
            var paymentgateway = new PaymentGateWayAPIs();
            var card = paymentgateway.RegisterCreditCard(Alias, CardNo, brand, name, "", uid);
            if (card.Status == "1" || card.Status == "3")
            {

                var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.IsActive);
                //if (oldCreditCard != null)
                //{
                //    oldCreditCard.IsActive = false;
                //    paymentgateway.UnRegisterOldCreditCard(oldCreditCard.ID, card.CardId);
                //}
                //-----------------Check if the payment method SupportRecurringPayment--------------------------------------------
                int CheckSupportRecurringPayment = card.CardId != 0 ? paymentgateway.GetCardBlockingById(card.CardId) : 2;
                if (CheckSupportRecurringPayment == 0) SupportRecurringPayment = true;
                if (oldCreditCard == null) IsDefaultForTopUp = true;
                if (oldCreditCard == null && SupportRecurringPayment) IsDefultforRecurringPayment = true;
                //-----------------------------------------------------------------------------------------------------------------
                int _PaymentType = 0;
                if (brand != "ApplePay") _PaymentType = (int)ePaymentTypes.CreditCardPayfort;
                else _PaymentType = (int)ePaymentTypes.ApplePay;
                var cardinClient = db.UserCreditCard.FirstOrDefault(x => x.CreditID == card.CardId);
                if (cardinClient == null)
                {
                    var newcreitcard = new UserCreditCard
                    {
                        RegID = RegId,
                        CreditID = card.CardId,
                        IsActive = true,
                        CreationDate = DateTime.Now,
                        PaymentType = _PaymentType,
                        SupportRecurringPayment = SupportRecurringPayment,
                        IsDefaultForTopUp = IsDefaultForTopUp,
                        IsDefultforRecurringPayment = IsDefultforRecurringPayment
                    };
                    db.UserCreditCard.Add(newcreitcard);
                }
                else cardinClient.IsActive = true;
                db.SaveChanges();


            }

        }
        //public void SaveCreditCard_Payfort_ForOldVirgin(WSCEntities db, string Alias, string CardNo, int RegId, string brand, string name, string uid)
        //{
        //    bool IsDefaultForTopUp = false;
        //    bool IsDefultforRecurringPayment = false;
        //    bool SupportRecurringPayment = false;
        //    var paymentgateway = new PaymentGateWayAPIs();
        //    var card = paymentgateway.RegisterCreditCard(Alias, CardNo, brand, name, "", uid);
        //    if (card.Status == "1" || card.Status == "3")
        //    {

        //        var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.IsActive);
        //        if (oldCreditCard != null)
        //        {
        //            oldCreditCard.IsActive = false;
        //            paymentgateway.UnRegisterOldCreditCard(oldCreditCard.ID, card.CardId);
        //        }
        //        //-----------------Check if the payment method SupportRecurringPayment--------------------------------------------
        //        int CheckSupportRecurringPayment = paymentgateway.GetCardBlockingById(card.CardId);
        //        if (CheckSupportRecurringPayment == 0) SupportRecurringPayment = true;
        //        if (oldCreditCard == null) IsDefaultForTopUp = true;
        //        if (oldCreditCard == null && SupportRecurringPayment) IsDefultforRecurringPayment = true;
        //        //-----------------------------------------------------------------------------------------------------------------
        //        int _PaymentType = 0;
        //        if (brand != "ApplePay") _PaymentType = (int)ePaymentTypes.CreditCardPayfort;
        //        else _PaymentType = (int)ePaymentTypes.ApplePay;
        //        var cardinClient = db.UserCreditCard.FirstOrDefault(x => x.CreditID == card.CardId);
        //        if (cardinClient == null)
        //        {
        //            var newcreitcard = new UserCreditCard
        //            {
        //                RegID = RegId,
        //                CreditID = card.CardId,
        //                IsActive = true,
        //                CreationDate = DateTime.Now,
        //                PaymentType = _PaymentType,
        //                SupportRecurringPayment = SupportRecurringPayment,
        //                IsDefaultForTopUp = IsDefaultForTopUp,
        //                IsDefultforRecurringPayment = IsDefultforRecurringPayment
        //            };
        //            db.UserCreditCard.Add(newcreitcard);
        //        }
        //        else cardinClient.IsActive = true;
        //        db.SaveChanges();


        //    }

        //}

        public void SaveCreditCard_PayPal(WSCEntities db, int CardID, int RegId)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.IsActive && x.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayPal);
            //if (oldCreditCard != null)
            //{
            //    oldCreditCard.IsActive = false;
            //    paymentgateway.UnRegisterOldCreditCard(oldCreditCard.ID, CardID);
            //}

            var cardinClient = db.UserCreditCard.FirstOrDefault(x => x.CreditID == CardID);
            if (cardinClient == null)
            {
                var newcreitcard = new UserCreditCard
                {
                    RegID = RegId,
                    CreditID = CardID,
                    IsActive = true,
                    PaymentType = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayPal,
                    CreationDate = DateTime.Now
                };
                db.UserCreditCard.Add(newcreitcard);
            }
            else
                cardinClient.IsActive = true;
            db.SaveChanges();
            //  UserCreditCard validCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.CreditID == card.ID);
            // if (validCreditCard != null)
            //   {

            //     validCreditCard.IsActive = true;
            //   List<UserCreditCard> inValidCreditCardList = db.UserCreditCard.Where(x => x.RegID == RegId && x.IsActive == true && x.ID != validCreditCard.ID).ToList();
            //     foreach (UserCreditCard item in inValidCreditCardList)
            //    {

            //  paymentgateway.UnRegisterOldCreditCard(item.CreditID, validCreditCard.CreditID);
            //   item.IsActive = false;
            //     }

            //  db.SaveChanges();

        }

        public void SaveCreditCard_Payfort_(WSCEntities db, int cardid, int RegId, string brand, string name)
        {
            bool IsDefaultForTopUp = false;
            bool IsDefultforRecurringPayment = false;
            bool SupportRecurringPayment = false;
            var paymentgateway = new PaymentGateWayAPIs();
            var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.IsActive /*&& x.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
            //if (oldCreditCard != null)
            //{
            //    oldCreditCard.IsActive = false;
            //    paymentgateway.UnRegisterOldCreditCard(oldCreditCard.ID, -99);
            //}

            //-----------------Check if the payment method SupportRecurringPayment--------------------------------------------
            int CheckSupportRecurringPayment = cardid != 0 ? paymentgateway.GetCardBlockingById(cardid) : 2;

            if (CheckSupportRecurringPayment == 0) SupportRecurringPayment = true;
            if (oldCreditCard == null) IsDefaultForTopUp = true;
            if (oldCreditCard == null && SupportRecurringPayment) IsDefultforRecurringPayment = true;

            //-----------------------------------------------------------------------------------------------------------------
            int _PaymentType = 0;
            if (brand != "ApplePay") _PaymentType = (int)ePaymentTypes.CreditCardPayfort;
            else _PaymentType = (int)ePaymentTypes.ApplePay;
            //-------------------------------------------------
            //------------------------------------------------

            var NewCardinfo = paymentgateway.GetSavedCard(cardid.ToString(), eCardBy.Id);
            var cardinClient = db.UserCreditCard.Where(x => x.RegID == RegId).ToList();
            bool ExistingCard = false;
            foreach (var card in cardinClient)
            {
                var CurrentCard = paymentgateway.GetSavedCard(card.CreditID.ToString(), eCardBy.Id);

                if (CurrentCard.CARDNO == NewCardinfo.CARDNO && CurrentCard.ExpiryDate == NewCardinfo.ExpiryDate)
                {
                    card.IsActive = true;
                    ExistingCard = true;
                    break;
                }


            }

            if (!ExistingCard)
            {
                var newcreitcard = new UserCreditCard
                {
                    RegID = RegId,
                    CreditID = cardid,
                    IsActive = true,
                    PaymentType = _PaymentType,
                    CreationDate = DateTime.Now,
                    SupportRecurringPayment = SupportRecurringPayment,
                    IsDefaultForTopUp = IsDefaultForTopUp,
                    IsDefultforRecurringPayment = IsDefultforRecurringPayment
                };
                db.UserCreditCard.Add(newcreitcard);
            }
            //else cardinClient.IsActive = true;

            db.SaveChanges();

        }
        public void SaveCreditCard_Payfort_ForOldVirgin_(WSCEntities db, int cardid, int RegId, string brand, string name)
        {
            bool IsDefaultForTopUp = false;
            bool IsDefultforRecurringPayment = false;
            bool SupportRecurringPayment = false;
            var paymentgateway = new PaymentGateWayAPIs();
            var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == RegId && x.IsActive /*&& x.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
            if (oldCreditCard != null)
            {
                oldCreditCard.IsActive = false;
                paymentgateway.UnRegisterOldCreditCard(oldCreditCard.ID, -99);
            }

            //-----------------Check if the payment method SupportRecurringPayment--------------------------------------------
            int CheckSupportRecurringPayment = cardid != 0 ? paymentgateway.GetCardBlockingById(cardid) : 2; ;
            if (CheckSupportRecurringPayment == 0) SupportRecurringPayment = true;
            if (oldCreditCard == null) IsDefaultForTopUp = true;
            if (oldCreditCard == null && SupportRecurringPayment) IsDefultforRecurringPayment = true;

            //-----------------------------------------------------------------------------------------------------------------
            int _PaymentType = 0;
            if (brand != "ApplePay") _PaymentType = (int)ePaymentTypes.CreditCardPayfort;
            else _PaymentType = (int)ePaymentTypes.ApplePay;
            var cardinClient = db.UserCreditCard.FirstOrDefault(x => x.CreditID == cardid);
            if (cardinClient == null)
            {
                var newcreitcard = new UserCreditCard
                {
                    RegID = RegId,
                    CreditID = cardid,
                    IsActive = true,
                    PaymentType = _PaymentType,
                    CreationDate = DateTime.Now,
                    SupportRecurringPayment = SupportRecurringPayment,
                    IsDefaultForTopUp = IsDefaultForTopUp,
                    IsDefultforRecurringPayment = IsDefultforRecurringPayment
                };
                db.UserCreditCard.Add(newcreitcard);
            }
            else cardinClient.IsActive = true;
            db.SaveChanges();

        }

        public bool CheckPendingPayments(int paymentServiceType, int regId, bool skipPendingPaymentCheck)
        {
            bool result = false;
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.ServiceId == paymentServiceType && x.RegId == regId && x.Status != (int)ServiceStatus.Success && x.PaymentStatus == (int)Core.Utilites.PaymentStatus.PaymentConfirmed);
                    if (servicepayment != null && skipPendingPaymentCheck && servicepayment.CreationDate.AddMinutes(PendingPaymentWatingCheck) >= DateTime.Now)
                    {
                        if (skipPendingPaymentCheck == servicepayment.Services.ApplicableToSkipPendingPaymentCheck)
                            result = false;
                        else
                            result = true;
                    }
                    else if (servicepayment != null && servicepayment.CreationDate.AddMinutes(PendingPaymentWatingCheck) >= DateTime.Now)
                    {
                        result = true;
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Payment-CheckPendingPayments", "paymentServiceType=" + paymentServiceType + ",regId=" + regId, "ex:" + ex);
                return false;
            }
        }


    }

}


