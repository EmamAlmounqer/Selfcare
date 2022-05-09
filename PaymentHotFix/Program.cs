using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.NBO.CommitReservation;
using LP.WSC.Micro.NBO.ConfirmDelivery.API;
using LP.WSC.Micro.RechargeAccountBalance;
using LP.WSC.Micro.RegisterCCWVerify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace PaymentHotFix
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new Service1()
            };
            ServiceBase.Run(ServicesToRun);
            //using (WSCEntities db = new WSCEntities())
            //{
            //    var sessionOut = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCAPISessionID == SessionID);
            //    //foreach (var seOut in sessionOut.WSCSessionData)
            //    //{
            //    //    db.WSCSessionData.Remove(seOut);
            //    //}
            //    //db.WSCSession.Remove(sessionOut);
            //    //db.SaveChanges();
            //    db.Database.ExecuteSqlCommand("delete from [VMWSC.Digital].[dbo].[WSCSessionData]  where sessionID='" + sessionOut.ID + "'");
            //    db.Database.ExecuteSqlCommand("delete from [VMWSC.Digital].[dbo].[WSCSession]  where WSCAPISessionID='" + sessionOut.WSCAPISessionID + "'");

            //}


            using (WSCEntities db = new WSCEntities())
            {
                string date = "2022-05-08 00:00";
                List<ServicePayment> paymentsneedfix = db.ServicePayment.Where(x => x.IsServiceDelivered == false && (x.IsConfirmed == null || x.IsConfirmed == false) && x.CreationDate > Convert.ToDateTime(date) && (x.ServiceId == 20 || x.ServiceId == 26)).ToList();

                foreach (var paymentneedfix in paymentsneedfix)
                {
                    bool haveinitialnumber = db.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.initial && x.RegId == paymentneedfix.RegId);

                    if (haveinitialnumber)
                    {
                        bool result = false;
                        int responseCode = 1;
                        NumberBooking numberBookingObj = new NumberBooking();
                        RegisterCCWVerify registerCCWVerify = new RegisterCCWVerify();
                        RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance();
                        // ChangeNumber changenumber = new ChangeNumber();
                        ConfirmDelivery confirmdelivery = new ConfirmDelivery();

                        //var paymentTransaction = GetPaymentById(paymentneedfix.PaymentTransactionId);
                        switch (paymentneedfix.ServiceId)
                        {
                            case (int)LP.WSC.Core.Utilites.Services.BookingNumber:
                                result = numberBookingObj.ConfirmCommitReservationPaymentCallBack(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);
                                break;
                            case (int)LP.WSC.Core.Utilites.Services.VerifyCC:
                                result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);
                                break;
                            case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment:
                                result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);
                                if (responseCode == 8 || responseCode == 5)
                                    result = numberBookingObj.commitReservationForCallBack(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);

                                break;
                            case (int)LP.WSC.Core.Utilites.Services.KNetOnboarding:
                                result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);
                                if (responseCode == 8 || responseCode == 5)
                                    result = numberBookingObj.commitReservationForCallBack(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);

                                break;
                            case (int)LP.WSC.Core.Utilites.Services.Onboarding:
                                result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);
                                if (responseCode == 8 || responseCode == 5)
                                    result = numberBookingObj.commitReservationForCallBack(paymentneedfix.PaymentTransactionId ?? 0, paymentneedfix.OrderID, ePaymentStatus.COMPLETED, out responseCode);
                                break;
                                //case (int)LP.WSC.Core.Utilites.Services.OneTimeRecharge:
                                //case (int)LP.WSC.Core.Utilites.Services.TopUp:

                                //case (int)LP.WSC.Core.Utilites.Services.QuickRecharge:
                                //    //if (bool.Parse(System.Configuration.ConfigurationManager.AppSettings["IgnorefirstRechargeCall"]) && DeliveryCount <= 1)
                                //    //{
                                //    //    result = false;
                                //    //}
                                //    //else
                                //    //{
                                //    result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
                                //    //}
                                //    break;
                                ////case (int)LP.WSC.Core.Utilites.Services.CancellationDeliveryFees:
                                ////    result = confirmdelivery.ConfirmCancelDeliveryOnlinePaymentCallBack(paymentTransactionID, orderId, status, callBackData, out responseCode);
                                ////    break;
                                ////case (int)LP.WSC.Core.Utilites.Services.NumbeChangeFee:
                                ////    result = changenumber.ConfirmChangeNumberOnlinePaymentCallBack(paymentTransactionID, orderId, status, out responseCode);
                                ////    break;
                                //case (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge:
                                //    result = registerCCWVerify.ConfirmRegisterCCWVerifyPaymentCallBackPayFort(paymentTransactionID, orderId, status, out responseCode);
                                //    result = rechargeaccountbalance.ConfirmOneTimeRecharge(paymentTransactionID, orderId, status, out responseCode);
                                //    break;



                        }
                    }

                }

            }

        }


    }
}
