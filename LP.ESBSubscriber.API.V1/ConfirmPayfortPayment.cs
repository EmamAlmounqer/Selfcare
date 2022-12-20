using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.NBO.CommitReservation;
using LP.WSC.Micro.RegisterCCWVerify;
using LP.WSC.Micro.RechargeAccountBalance;
//using LP.WSC.Micro.ChangeNumber;
using LP.WSC.Micro.NBO.ConfirmDelivery.API;
using LP.WSC.Micro.RegisterCCWVerify.API;

namespace LP.ESBSubscriber
{
    public class ConfirmPayfortPayment
    {

        public bool _ConfirmPayfortPayment(int paymentTransactionID, /*string cardid,*/ string orderId, ePaymentStatus status, /*string callBackData,*/ string callBackData, int DeliveryCount, out int responseCode)
        {
            //bool result = false;
            //responseCode = 1;
            //NumberBooking numberBookingObj = new NumberBooking();
            //RegisterCCWVerify registerCCWVerify = new RegisterCCWVerify();
            //RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance();
            //LP.WSC.Micro.PaymentManagement.API.PaymentManagement _paymentManagement = new LP.WSC.Micro.PaymentManagement.API.PaymentManagement();
            //// ChangeNumber changenumber = new ChangeNumber();
            //ConfirmDelivery confirmdelivery = new ConfirmDelivery();

            //var paymentTransaction = GetPaymentById(paymentTransactionID);
            //switch (paymentTransaction.ServiceId)
            //{
            //    case (int)LP.WSC.Core.Utilites.Services.BookingNumber:
            //        result = numberBookingObj.ConfirmCommitReservationPaymentCallBack(paymentTransactionID, orderId, status, out responseCode);
            //        break;
            //    case (int)LP.WSC.Core.Utilites.Services.VerifyCC:
            //        result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
            //        break;
            //    case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment:
            //        result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
            //        if (responseCode == 8 || responseCode == 5)
            //            result = numberBookingObj.commitReservationForCallBack(paymentTransactionID, orderId, status, out responseCode);

            //        break;
            //    case (int)LP.WSC.Core.Utilites.Services.KNetOnboarding:
            //        result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
            //        if (responseCode == 8 || responseCode==5)
            //            result = numberBookingObj.commitReservationForCallBack(paymentTransactionID, orderId, status, out responseCode);

            //        break;
            //    case (int)LP.WSC.Core.Utilites.Services.Onboarding:
            //        result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
            //        if (responseCode == 8 || responseCode == 5)
            //            result = numberBookingObj.commitReservationForCallBack(paymentTransactionID, orderId, status, out responseCode);
            //        break;
            //    case (int)LP.WSC.Core.Utilites.Services.OneTimeRecharge:
            //    case (int)LP.WSC.Core.Utilites.Services.TopUp:

            //    case (int)LP.WSC.Core.Utilites.Services.QuickRecharge:
            //        //if (bool.Parse(System.Configuration.ConfigurationManager.AppSettings["IgnorefirstRechargeCall"]) && DeliveryCount <= 1)
            //        //{
            //        //    result = false;
            //        //}
            //        //else
            //        //{
            //        result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
            //        //}
            //        break;
            //    //case (int)LP.WSC.Core.Utilites.Services.CancellationDeliveryFees:
            //    //    result = confirmdelivery.ConfirmCancelDeliveryOnlinePaymentCallBack(paymentTransactionID, orderId, status, callBackData, out responseCode);
            //    //    break;
            //    //case (int)LP.WSC.Core.Utilites.Services.NumbeChangeFee:
            //    //    result = changenumber.ConfirmChangeNumberOnlinePaymentCallBack(paymentTransactionID, orderId, status, out responseCode);
            //    //    break;
            //    case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge:
            //        result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
            //        result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
            //        break;

            //    case (int)LP.WSC.Core.Utilites.Services.FamilyPayment:
            //        result = _paymentManagement.ConfirmOnlinePaymentTransaction(orderId, "2", out responseCode);
            //        result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
            //        break;

            //}
            //return result;
            bool result = false;
            responseCode = 1;
            NumberBooking numberBookingObj = new NumberBooking();
            RegisterCCWVerify registerCCWVerify = new RegisterCCWVerify();
            RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance();
            // ChangeNumber changenumber = new ChangeNumber();
            ConfirmDelivery confirmdelivery = new ConfirmDelivery();

            var paymentTransaction = GetPaymentById(paymentTransactionID);
            switch (paymentTransaction.ServiceId)
            {
                case (int)LP.WSC.Core.Utilites.Services.BookingNumber:
                    result = numberBookingObj.ConfirmCommitReservationPaymentCallBack(paymentTransactionID, orderId, status, out responseCode);
                    break;
                case (int)LP.WSC.Core.Utilites.Services.VerifyCC:
                    result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
                    break;
                case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment:
                    result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
                    if (responseCode == 8 || responseCode == 5)
                        result = numberBookingObj.commitReservationForCallBack(paymentTransactionID, orderId, status, out responseCode);
                    break;
                case (int)LP.WSC.Core.Utilites.Services.Onboarding:
                    result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
                    if (responseCode == 8 || responseCode == 5)
                        result = numberBookingObj.commitReservationForCallBack(paymentTransactionID, orderId, status, out responseCode);
                    break;
                case (int)LP.WSC.Core.Utilites.Services.OneTimeRecharge:
                case (int)LP.WSC.Core.Utilites.Services.TopUp:

                case (int)LP.WSC.Core.Utilites.Services.QuickRecharge:
                    if (bool.Parse(System.Configuration.ConfigurationManager.AppSettings["IgnorefirstRechargeCall"]) && DeliveryCount <= 1)
                    {
                        result = false;
                    }
                    else
                    {
                        result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
                    }
                    break;
                case (int)LP.WSC.Core.Utilites.Services.CancellationDeliveryFees:
                    result = confirmdelivery.ConfirmCancelDeliveryOnlinePaymentCallBack(paymentTransactionID, orderId, status, callBackData, out responseCode);
                    break;

                case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge:
                    result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
                    result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
                    break;



            }
            return result;
        }


        public ServicePayment GetPaymentById(int PaymentTransactionId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var ServicePayment = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == PaymentTransactionId);

                return ServicePayment;
            }
        }

        public bool UpdatePaymentNotification(string OrderId)
        {
            List<string> ListIDs = OrderId.ToStringList();
            using (WSCEntities db = new WSCEntities())
            {
                foreach (string orderId in ListIDs)
                {
                    Booked_Numbers numberdetails = null;
                    ServicePayment Paymentdetails = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId && x.IsConfirmed == true && x.IsServiceDelivered == true);
                    if (Paymentdetails != null)
                    {
                        numberdetails = db.Booked_Numbers.FirstOrDefault(x => x.ServicePaymentId == Paymentdetails.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    }

                    if (numberdetails != null)
                    {


                        try
                        {
                            NotificationEngine notification = new NotificationEngine();
                            List<EventParam> parameterList = new List<EventParam>();



                            parameterList = new List<EventParam>();
                            parameterList.Add(new EventParam() { Name = "Amount", Value = Paymentdetails.Amount.ToString() });
                            parameterList.Add(new EventParam() { Name = "VanityLevel", Value = numberdetails.VanityLevels.Description });
                            parameterList.Add(new EventParam() { Name = "MSISDN", Value = numberdetails.BookedNumber });



                            notification.CallNotification("CreditCard/ConfirmRegistrationPayFort", numberdetails.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, "NEMRegisterCardWithRecharge");



                        };
                    }
                }

            }
            return true;
        }

    }
}