using System;
using System.Configuration;
using LP.Utilities;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessLogic.VMNobillAPIs;
using LP.WSC.DataAccess;
using System.Linq;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ResponseDataContract;
using System.Collections.Generic;
using System.Web;
using LP.Core.Utilities.Logging;

namespace LP.WSC.BusinessLogic.Modules.SubscriptionManagement
{
    public class SubscriptionManagement
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string WebSelfCareWebServicesUserName = ConfigurationManager.AppSettings["WebSelfCareWebServicesUserName"];
        private static string WebSelfCareWebServicesPassword = ConfigurationManager.AppSettings["WebSelfCareWebServicesPassword"];
        private string strandedToPremiumUpgradeFeeAmount = ConfigurationManager.AppSettings["strandedToPremiumUpgradeFeeAmount"].Trim();
        private static readonly string CrmValidResult = ConfigurationManager.AppSettings["CRMValidResult"];
        private ValidationMsg validationMsg { get; set; }
        public int ChangeNumber(string OldMSISDN, string BookingCode, out string NewMSISDN)
        {
            int code = -1;
            NewMSISDN = string.Empty;
            if (OldMSISDN.StartsWith("0"))
            {
                OldMSISDN = OldMSISDN.Remove(0, 1);
            }
            OldMSISDN = OldMSISDN.StartsWith(COUNTRY_CODE) ? OldMSISDN : COUNTRY_CODE + OldMSISDN;
            LP.WSC.BusinessLogic.Modules.SecurityManagement.SecurityManagement secManagement = new SecurityManagement.SecurityManagement();

            using (SwapService.SwapClient client = new SwapService.SwapClient())
            {
                code = client.ReplacePhoneNumberSelfService(OldMSISDN, BookingCode);

                if (code == 0)
                {
                    //    using (WSCEntities context = new WSCEntities())
                    //    {
                    //        DataAccess.Booked_Numbers Booked_NumbersObj = new Booked_Numbers();
                    //        Booked_NumbersObj = context.Booked_Numbers.FirstOrDefault(p => p.NumberBookingCode == BookingCode && p.ReservationStatus == (int)ReservationType.commit);
                    //        if (Booked_NumbersObj != null)
                    //        {
                    //            Booked_NumbersObj.BookingStatus = 1;
                    //            NewMSISDN = Booked_NumbersObj.BookedNumber;
                    //            context.SaveChanges();
                    //        }
                    //       secManagement.NotifyChangeNumber(OldMSISDN, NewMSISDN);
                    try
                    {
                        secManagement.ClearSessionsDBbyMSISDN(OldMSISDN);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                //    }
                //}

                return code;
            }
        }

        public int SIMReplacement(string OldMSISDN, string NewMSISDN, string OldSimPUK)
        {
            int code = -1;
            using (SwapService.SwapClient client = new SwapService.SwapClient())
            {
                code = client.ReplaceSimSelfService(OldMSISDN, NewMSISDN, OldSimPUK);
                return code;
            }
        }

        public ViewPUKcodeResponse ViewPUKcode(string msisdn)
        {
            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }

            ViewPUKcodeResponse ViewPUKcode = new ViewPUKcodeResponse();
            SIMData SIMDataDetails = null;
            int result = -1;
            result = NobillCustomerDetails.GetSimeData(msisdn, out SIMDataDetails);
            if (result == 0)
            {
                ViewPUKcode.PUKcode = SIMDataDetails.puk1;
            }
            return ViewPUKcode;
        }

        public CRMResponse MigratePostToPre(string  PhoneNo,string PPLCode)
        {
            if (!PhoneNo.StartsWith(COUNTRY_CODE))
            {
                PhoneNo = COUNTRY_CODE + PhoneNo;
            }
            int ID;
            string request = string.Format("request Parameters PostToPre phoneNo={0},PPLCode={1}, UserName={2}, Password={3}",
                                        PhoneNo,PPLCode, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);

            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "MigratePostToPreWS";
                CRM_LogTransactionObj.MethodName = "PostToPre";
                CRM_LogTransactionObj.MSISDN = PhoneNo;
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }
            CRMResponse CRMResponseObj = new CRMResponse();
            using (MigratePostToPreWS.MigratePostToPreWS Client = new MigratePostToPreWS.MigratePostToPreWS())
            {
                System.Xml.XmlNode Result = Client.PostToPre(PhoneNo,PPLCode, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);

                using (WSCEntities context = new WSCEntities())
                {
                    DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                    CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                    CRM_LogTransactionObj.Response = Result.InnerXml;
                    context.SaveChanges();
                }
                Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
                CRMResponseObj = XmlUtils.Deserialize<CRMResponse>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as CRMResponse;
                return CRMResponseObj;

            }
        }

        public CRMResponse MigratePreToPost(string PhoneNo, string PPLcode,int regId)
        {
            bool isVanity=false;
            if (!PhoneNo.StartsWith(COUNTRY_CODE))
            {
                PhoneNo = COUNTRY_CODE + PhoneNo;
            }

            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookeNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == PhoneNo && x.ReservationStatus == 3);
                //if (BookeNumber != null)
                //{
                //    if (BookeNumber.VanityLevels == null)
                //    {
                //        CRMResponse result = new CRMResponse();
                //        result.ErrorCode = validationMsg[ResponseCode.UnknownVanityLevelForThisNumber].Result.Code.ToString();
                //        return result;
                //    }
                //    else
                //    {
                //        if (BookeNumber.VanityLevels.Price > 0)
                //            isVanity = true;
                //        else
                //            isVanity = false;
                //    }
                //}
               isVanity = false;
            }
            int ID;
            string request = string.Format("request Parameters PreToPost phoneNo={0},PPLcode={1}, isVanity={2}, UserName={3}, Password={4}",
                                          PhoneNo, PPLcode,isVanity, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);


            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "MigratePreToPostWS";
                CRM_LogTransactionObj.MethodName = "PreToPost";
                CRM_LogTransactionObj.MSISDN = PhoneNo;
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }
            CRMResponse CRMResponseObj = new CRMResponse();
            using (MigratePreToPostWS.MigratePreToPostWS Client = new MigratePreToPostWS.MigratePreToPostWS())
            {
                System.Xml.XmlNode Result = Client.PreToPost(PhoneNo, PPLcode,isVanity, ConfigurationSettings.AppSettings["WebSelfCareWebServicesUserName"], ConfigurationSettings.AppSettings["WebSelfCareWebServicesPassword"]);
                using (WSCEntities context = new WSCEntities())
                {
                    DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                    CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                    CRM_LogTransactionObj.Response = Result.InnerXml;
                    context.SaveChanges();
                }
                Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
                CRMResponseObj = XmlUtils.Deserialize<CRMResponse>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as CRMResponse;

                if (CRMResponseObj.ErrorCode == "0")
                {
                    int UnsubscribeThresholdResult = -1;
                    CreditManagement.CreditManagement CreditManagementObj = new CreditManagement.CreditManagement();
                    CreditManagementObj.UnsubscribeThreshold(regId, out UnsubscribeThresholdResult);
                }
                return CRMResponseObj;



            }
        }

        public CRMResponse ExchangePricePlan(string PhoneNo, string PPLcode, string alias, string Amount, bool useSavedCard, out ExchangePricePlanResults ExchangePricePlanResultsObj, out int responseCode)
        {
            responseCode = -1;
            ExchangePricePlanResultsObj = new ExchangePricePlanResults();
            CRMResponse CRMResponseObj = new CRMResponse();

            if (!PhoneNo.StartsWith(COUNTRY_CODE))
            {
                PhoneNo = COUNTRY_CODE + PhoneNo;
            }


            string MSISDNWithOutCountryCode = PhoneNo.StartsWith(COUNTRY_CODE) ? PhoneNo.Remove(0, 3) : PhoneNo;


            using (EskadeniaApi eskadeniaApi = new EskadeniaApi())
            {
                CRMResponse PricePlanValidations = new CRMResponse();
                PricePlanValidations = eskadeniaApi.PricePlanValidations(PhoneNo, PPLcode);
                if (PricePlanValidations != null && !string.IsNullOrEmpty(PricePlanValidations.ErrorCode) && PricePlanValidations.ErrorCode.Equals("0", StringComparison.OrdinalIgnoreCase))
                {
                   // string Amount = strandedToPremiumUpgradeFeeAmount;

                    //decimal amountValid;
                    //bool isAmountValid = Decimal.TryParse(Amount, out amountValid);
                    //if (!isAmountValid)
                    //{
                    //    responseCode = 11;
                    //    return CRMResponseObj;
                    //}
                    //if (amountValid <= 0)
                    //{
                    //    responseCode = 11;
                    //    return CRMResponseObj;
                    //}



                    SubscribtionData subscribtionDetails = null;
                    NobillCustomerDetails.GetSubscribtionData(PhoneNo, out subscribtionDetails);
                    if (subscribtionDetails != null && subscribtionDetails.subscriptiontype != null && subscribtionDetails.subscriptiontype.ToLower().Contains("prepaid"))
                    {
                        responseCode = 4;
                        return CRMResponseObj;
                    }
                    string emailAddresss = ClientContext.Instance["Email"];
                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        CustomerData customerDetails = null;
                        int response = NobillCustomerDetails.GetCustomerData(PhoneNo, out customerDetails);
                        emailAddresss = response == 0 ? customerDetails.Email : string.Empty;
                    }
                    if (!string.IsNullOrEmpty(emailAddresss))
                    {
                        var paymentsManagement = new PaymentsManagement();
                        int paymentTransactionId = 0;
                        const bool addNewPaymentTransaction = true;
                        string cardNum = string.Empty;
                        string userIp = HttpContext.Current.Items["UserIP"].ToString();
                        using (WSCEntities db = new WSCEntities())
                        {
                            PaymentTransactions CheckIfThisServicePending = db.PaymentTransactions.Where(p => p.MSISDN == MSISDNWithOutCountryCode && p.ServiceID == (int)Services.ExchangePP && p.IsServiceDelivered == false && p.StatusID == (int)PaymentStatus.PaymentConfirmed).FirstOrDefault();
                            if (CheckIfThisServicePending != null)
                            {
                                responseCode = 19;
                                return CRMResponseObj;

                            }
                            var ExchangePricePlanLog = new ExchangePricePlan()
                            {
                                CreationDate = DateTime.Now,
                                Amount = strandedToPremiumUpgradeFeeAmount,
                                MSISDN = MSISDNWithOutCountryCode,
                                Status = (int)RechargServiceStatus.Initial,
                                CheckPaymentDate = DateTime.Now,
                                PPLcode = PPLcode,
                            };
                            db.ExchangePricePlan.Add(ExchangePricePlanLog);
                            db.SaveChanges();




                            CreditManagement.CreditManagement CreditManagementObj = new CreditManagement.CreditManagement();
                            string CRMvalidValue = string.Empty;
                            CRM_USSD_YouSaveResponse Response = CreditManagementObj.YouSave(PhoneNo, out CRMvalidValue);
                            if (CRMvalidValue == CrmValidResult)
                            {
                                if (Math.Abs(Convert.ToDecimal(Response.Balance)) < Convert.ToDecimal(strandedToPremiumUpgradeFeeAmount))
                                {

                                    Amount = (Convert.ToDecimal(strandedToPremiumUpgradeFeeAmount) - Math.Abs(Convert.ToDecimal(Response.Balance))).ToString();
                                    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                                    if (useSavedCard)
                                    {
                                        CreditCardRegistration SavedCreditCard = paymentsManagement.GetSavedCardAlias(ClientContext.Instance["RegId"].ToString());
                                        if (SavedCreditCard != null && !string.IsNullOrEmpty(SavedCreditCard.ALIAS))
                                        {

                                            if (paymentsManagement.CheckAndDeleteExpiredCreditCard(SavedCreditCard, db))
                                            {
                                                responseCode = 10;
                                                return CRMResponseObj;
                                            }
                                            //TODO: Get alias from registerCreditCard
                                            PaymentResponse paymentresponse = paymentsManagement.PayByCreditCardOffline(PhoneNo, SavedCreditCard.ALIAS.Trim(), Convert.ToDecimal(Amount), cardNum
                                              , emailAddresss, userIp, "", "", addNewPaymentTransaction, ref paymentTransactionId, "ExchangePP_" + PhoneNo);
                                            var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                                            if (paymenttransaction != null)
                                            {
                                                paymenttransaction.ServiceID = (int)Services.ExchangePP;
                                                paymenttransaction.MSISDN = MSISDNWithOutCountryCode;
                                                db.SaveChanges();
                                                try
                                                {
                                                    ExchangePricePlanResultsObj.Status = paymentresponse.STATUS;
                                                    ExchangePricePlanLog.PaymentTransactionID = paymentTransactionId;
                                                    db.SaveChanges();

                                                    if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                                    {

                                                        ExchangePricePlanResultsObj.OrderID = paymentresponse.orderID;
                                                        int ExchangePPRResponseCode = -1;

                                                        CRMResponseObj = ConfirmExchangePP(paymenttransaction, PhoneNo, paymentresponse.orderID, db, false, out ExchangePPRResponseCode);

                                                        responseCode = ExchangePPRResponseCode;
                                                        return CRMResponseObj;
                                                    }
                                                    else
                                                    {
                                                        ExchangePricePlanResultsObj.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                                        ExchangePricePlanLog.Status = (int)RechargServiceStatus.Failed;
                                                        responseCode = 5;
                                                        db.SaveChanges();
                                                    }
                                                    ExchangePricePlanResultsObj.Status = paymentresponse.STATUS;

                                                }
                                                catch (Exception)
                                                {
                                                    responseCode = -1;
                                                    // return ExchangePricePlanResultsObj;
                                                    //abu zaid ::you must be Todo some thing here to solve this problem true in nobill & false in our database
                                                }
                                            }

                                            else
                                            {
                                                responseCode = 18;
                                                LPLogger.Error(string.Format("payment transaction is null  for paymentTransactionId =<<<< {0}  >>>**method name :: OneTimeRechargeByCard ** for MSISDN = <<< {1}>>> ** @ {2}", paymentTransactionId, PhoneNo, DateTime.Now));
                                            }
                                        }
                                        else
                                        {
                                            responseCode = 9;
                                        }
                                    }
                                    else
                                    {

                                        PaymentResponse paymentresponse = paymentsManagement.PayByCreditCard(PhoneNo, alias, Convert.ToDecimal(Amount), cardNum
                                          , emailAddresss, userIp, "", "", addNewPaymentTransaction, ref paymentTransactionId, "ExchangePP_" + PhoneNo);
                                        var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                                        if (paymenttransaction != null)
                                        {
                                            paymenttransaction.ServiceID = (int)Services.ExchangePP;
                                            paymenttransaction.MSISDN = MSISDNWithOutCountryCode;
                                            ExchangePricePlanLog.PaymentTransactionID = paymentTransactionId;
                                            db.SaveChanges();
                                            try
                                            {
                                                ExchangePricePlanResultsObj.Status = paymentresponse.STATUS;

                                                if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                                {

                                                    ExchangePricePlanResultsObj.OrderID = paymentresponse.orderID;
                                                    int ExchangePPRResponseCode = -1;
                                                    ExchangePricePlanLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                                    CRMResponseObj = ConfirmExchangePP(paymenttransaction, PhoneNo, paymentresponse.orderID, db, false, out ExchangePPRResponseCode);

                                                    responseCode = ExchangePPRResponseCode;
                                                    return CRMResponseObj;
                                                }
                                                else if (Convert.ToInt32(paymentresponse.STATUS) == 46)
                                                {
                                                    responseCode = 7;
                                                    ExchangePricePlanResultsObj.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                                                    ExchangePricePlanResultsObj.OrderID = paymentresponse.orderID;
                                                    ExchangePricePlanLog.Status = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                                                    db.SaveChanges();
                                                }
                                                else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                                                {
                                                    ExchangePricePlanResultsObj.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                                    ExchangePricePlanLog.Status = (int)RechargServiceStatus.Failed;
                                                    responseCode = 5;//Payment Error
                                                    db.SaveChanges();
                                                }
                                                else
                                                {
                                                    ExchangePricePlanResultsObj.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                                    ExchangePricePlanLog.Status = (int)RechargServiceStatus.Failed;
                                                    responseCode = 6;
                                                    db.SaveChanges();//Payment Error
                                                }
                                                ExchangePricePlanResultsObj.Status = paymentresponse.STATUS;

                                            }
                                            catch (Exception)
                                            {
                                                responseCode = -1;
                                                // return ExchangePricePlanResultsObj;
                                                //abu zaid ::you must be Todo some thing here to solve this problem true in nobill & false in our database
                                            }
                                        }
                                        else
                                        {
                                            responseCode = 18;
                                            LPLogger.Error(string.Format("payment transaction is null  for paymentTransactionId =<<<< {0}  >>>**method name :: OneTimeRechargeByCard ** for MSISDN = <<< {1}>>> ** @ {2}", paymentTransactionId, PhoneNo, DateTime.Now));
                                        }
                                    }
                                }
                                else
                                {
                                    int ID;
                                    CRMResponse ExchangePricePlanCRMResponse = CRM_ExchangePricePlan(PhoneNo, PPLcode, out ID);
                                    ExchangePricePlanLog.CreationDate = DateTime.Now;
                                    ExchangePricePlanLog.Amount = "0";
                                    ExchangePricePlanLog.MSISDN = MSISDNWithOutCountryCode;
                                    if (ExchangePricePlanCRMResponse.ErrorCode == CrmValidResult)
                                    {
                                        ExchangePricePlanLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                    }
                                    else
                                    {
                                        ExchangePricePlanLog.Status = (int)RechargServiceStatus.Failed;

                                    }
                                    // ExchangePricePlanLogObj.CheckPaymentDate = DateTime.Now;
                                    ExchangePricePlanLog.CRMExchangePPLogId = ID;
                                    ExchangePricePlanLog.PPLcode = PPLcode;
                                    db.ExchangePricePlan.Add(ExchangePricePlanLog);
                                    db.SaveChanges();
                                    return ExchangePricePlanCRMResponse;
                                }
                            }
                            else
                            {
                                //error to get balance
                            }

                        }
                    }


                    else
                    {
                        // "Email returned null from nobill";

                        responseCode = 3;
                        return CRMResponseObj;
                    }


                    return CRMResponseObj;

                }
                else
                {
                    // responseCode = CRMResponseObj.ErrorCode;
                    return PricePlanValidations;
                }

            }
        }

        private CRMResponse ConfirmExchangePP(PaymentTransactions paymenttransaction, string PhoneNo, string orderID, WSCEntities db, bool IsOnlinePayment, out int responseCode)
        {
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            responseCode = -1;
            CRMResponse CRMResponseObj = new CRMResponse();
            PaymentsManagement paymentsManagement = new PaymentsManagement();

            //Save new creditcard if it has a temporary record, delete all previous cards.
            paymentsManagement.SaveCreditCard(db, paymenttransaction.CardALIAS, RegId);



            if (paymentsManagement.ConfirmPaymentByOrderID(paymenttransaction.OrderID, db) || !IsOnlinePayment)
            {
                //ExchangePricePlan GetExchangePricePlanLog = db.ExchangePricePlan.FirstOrDefault(x => x.PaymentTransactionID == paymenttransaction.ID);
                ExchangePricePlan ExchangePricePlanLog = db.ExchangePricePlan.FirstOrDefault(x => x.PaymentTransactionID == paymenttransaction.ID);


                EskaCrmResponse eskaStatus = null;
                using (EskadeniaApi eskadeniaApi = new EskadeniaApi())
                {
                    int payLOG = -1;
                    eskaStatus = eskadeniaApi.EskaPayment(paymenttransaction.MSISDN, paymenttransaction.Amount, out payLOG);
                    ExchangePricePlanLog.CRMPaymentLogId = payLOG;
                    db.SaveChanges();
                    CRMResponseObj.ErrorCode = eskaStatus.ErrorCode;
                    CRMResponseObj.ErrorMessage = eskaStatus.ErrorMessage;
                    CRMResponseObj.ResultValue = eskaStatus.ResultValue;
                    CRMResponseObj.WebServiceMethodName = eskaStatus.WebServiceMethodName;
                    CRMResponseObj.WebServiceName = eskaStatus.WebServiceName;
                }
                if (eskaStatus != null && !string.IsNullOrEmpty(eskaStatus.ErrorCode) && eskaStatus.ErrorCode.Equals("0", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {

                        //paymenttransaction.IsServiceDelivered = true;
                        //db.SaveChanges();
                        responseCode = 0;


                        //bool isVanity = false;
                        //if (!PhoneNo.StartsWith(COUNTRY_CODE))
                        //{
                        //    PhoneNo = COUNTRY_CODE + PhoneNo;
                        //}


                        //Booked_Numbers BookeNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == PhoneNo && x.ReservationStatus == 3);
                        //if (BookeNumber != null)
                        //{
                        //    if (BookeNumber.VanityLevels == null)
                        //    {
                        //        CRMResponse result = new CRMResponse();
                        //        result.ErrorCode = validationMsg[ResponseCode.UnknownVanityLevelForThisNumber].Result.Code.ToString();
                        //        return result;
                        //    }
                        //    else
                        //    {
                        //        if (BookeNumber.VanityLevels.Price > 0)
                        //            isVanity = true;
                        //        else
                        //            isVanity = false;
                        //    }
                        //}

                        //int ID;
                        //string request = string.Format("request Parameters ExchangePricePlan phoneNo={0},PPLcode={1},isVanity={2}, UserName={3}, Password={4}",
                        //                              PhoneNo, ExchangePricePlanLog.PPLcode, isVanity.ToString(), WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);

                        //CRMResponseObj = new CRMResponse();

                        //DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                        //CRM_LogTransactionObj.CreationDate = DateTime.Now;
                        //CRM_LogTransactionObj.SarviceName = "ExchangePricePlaneWS";
                        //CRM_LogTransactionObj.MethodName = "ExchangePricePlan";
                        //CRM_LogTransactionObj.MSISDN = PhoneNo;
                        //CRM_LogTransactionObj.Request = request;
                        //db.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                        //db.SaveChanges();
                        //ID = CRM_LogTransactionObj.ID;

                        //using (ExchangePricePlanWS.ExchangePricePlanWS Client = new ExchangePricePlanWS.ExchangePricePlanWS())
                        //{
                        //    System.Xml.XmlNode Result = Client.ExchangePricePlan(PhoneNo, ExchangePricePlanLog.PPLcode, isVanity, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
                        //    //using (WSCEntities context = new WSCEntities())
                        //    //{
                        //    // DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                        //    //CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                        //    CRM_LogTransactionObj.Response = Result.InnerXml;
                        //    ExchangePricePlanLog.CRMExchangePPLogId = ID;
                        //    db.SaveChanges();
                        //    //}
                        //    Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
                        //    CRMResponseObj = XmlUtils.Deserialize<CRMResponse>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as CRMResponse;
                        int ID;
                        CRMResponseObj = CRM_ExchangePricePlan(PhoneNo, ExchangePricePlanLog.PPLcode, out ID);
                        ExchangePricePlanLog.CRMExchangePPLogId = ID;
                        db.SaveChanges();
                        if (CRMResponseObj != null && !string.IsNullOrEmpty(CRMResponseObj.ErrorCode) && CRMResponseObj.ErrorCode.Equals("0", StringComparison.OrdinalIgnoreCase))
                        {
                            if (paymentsManagement.UpdateserviceDelivery(orderID))
                            {

                                ExchangePricePlanLog.Status = (int)RechargServiceStatus.Confirmcharged;
                                db.SaveChanges();
                            }
                        }
                        return CRMResponseObj;
                        // }

                    }
                    catch (Exception)
                    {
                        //ToDo osama ::reverse eskadenia operation
                    }
                }
                else
                {
                    responseCode = 8;//Esakapayment Error
                    return CRMResponseObj;
                    // if (eskaStatus != null) pyPostPaidBill.Response.ErrorMessage = eskaStatus.ErrorMessage;
                    //   pyPostPaidBill.Response.IsSuccess = false;
                }


            }

            else
            {
                //responseCode = 2;
                CRMResponseObj.ErrorCode = "0";
            }
            return CRMResponseObj;
        }

        public CRMResponse CRM_ExchangePricePlan(string PhoneNo, string PPLcode, out int ID)
        {
            ID = -1;
            bool isVanity = false;
            if (!PhoneNo.StartsWith(COUNTRY_CODE))
            {
                PhoneNo = COUNTRY_CODE + PhoneNo;
            }

            using (WSCEntities db = new WSCEntities())
            {
                //Booked_Numbers BookeNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == PhoneNo && x.ReservationStatus == 3);
                //if (BookeNumber != null)
                //{
                //    if (BookeNumber.VanityLevels == null)
                //    {
                //        CRMResponse result = new CRMResponse();
                //        result.ErrorCode = validationMsg[ResponseCode.UnknownVanityLevelForThisNumber].Result.Code.ToString();
                //        return result;
                //    }
                //    else
                //    {
                //        if (BookeNumber.VanityLevels.Price > 0)
                //            isVanity = true;
                //        else
                //            isVanity = false;
                //    }
                //}



                string request = string.Format("request Parameters ExchangePricePlan phoneNo={0},PPLcode={1},isVanity={2}, UserName={3}, Password={4}",
                                              PhoneNo, PPLcode, isVanity.ToString(), WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
                CRMResponse CRMResponseObj = new CRMResponse();
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "ExchangePricePlaneWS";
                CRM_LogTransactionObj.MethodName = "ExchangePricePlan";
                CRM_LogTransactionObj.MSISDN = PhoneNo;
                CRM_LogTransactionObj.Request = request;
                db.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                db.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
                using (ExchangePricePlanWS.ExchangePricePlanWS Client = new ExchangePricePlanWS.ExchangePricePlanWS())
                {
                    System.Xml.XmlNode Result = Client.ExchangePricePlan(PhoneNo, PPLcode, isVanity, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
                    CRM_LogTransactionObj.Response = Result.InnerXml;
                    db.SaveChanges();
                    Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
                    CRMResponseObj = XmlUtils.Deserialize<CRMResponse>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as CRMResponse;
                    return CRMResponseObj;
                }
            }
        }


        public CRMResponse ConfirmExchangePricePlan(string orderId, string status, out int responseCode)
        {
            CRMResponse CRMResponseObj = new CRMResponse();
            var paymentsManagement = new PaymentsManagement();
            string MSISDN;
            bool result = false;
            responseCode = 1;
            MSISDN = paymentsManagement.GetMSISDN(orderId);

            if (!string.IsNullOrEmpty(MSISDN))
            {
                bool isOrderExist = false;
                if (status.Equals("9"))
                {

                    using (var db = new WSCEntities())
                    {
                        var paymenttransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);
                        if (paymenttransaction == null)
                        {
                            responseCode = 7;
                            return CRMResponseObj;
                        }
                        int ExchangePPRResponseCode = -1;
                        CRMResponseObj = ConfirmExchangePP(paymenttransaction, MSISDN, orderId, db, true, out ExchangePPRResponseCode);
                        responseCode = ExchangePPRResponseCode;
                        return CRMResponseObj;
                    }
                }
                else if (status.Equals("2") || status.Equals("93"))
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        var paymentTransaction = paymentsManagement.GetPaymentTransactionByOrderId(orderId);
                        var ExchangePricePlanLog =
                            db.ExchangePricePlan.FirstOrDefault(x => x.PaymentTransactionID == paymentTransaction.ID);
                        if (ExchangePricePlanLog != null)
                            ExchangePricePlanLog.Status = (int)RechargServiceStatus.Failed;
                        db.SaveChanges();
                    }
                    responseCode = 1;
                    isOrderExist = paymentsManagement.PaymentDeclined(orderId);
                    if (!isOrderExist)
                    {
                        responseCode = 2;//PaymentOrderIdNotExist
                        // result = false; 
                    }
                }
                else
                {
                    responseCode = 1;//payment error
                }
            }
            else
            {
                responseCode = 7;// MSISDN not exist
            }
            return CRMResponseObj;
        }

        public MigratePreToPostPricePlansResponse GetPostPaidPricePlans(string lang)
        {

            MigratePreToPostPricePlansResponse PreToPostPlanPricesObj = new MigratePreToPostPricePlansResponse();
            List<MigratePreToPostPricePlans> MigratePreToPostPrices = new List<MigratePreToPostPricePlans>();
            string Language = lang.ToUpper();
            using (WSCEntities db = new WSCEntities())
            {
                dynamic data = null;
                if (Language == "AR")
                {
                    data = from x in db.PostpaidPricePlans select new { ID = x.ID, Description = x.ArabicDescription };
                }
                else
                {
                    data = from x in db.PostpaidPricePlans select new { ID = x.ID, Description = x.EnglishDescription };
                }
                foreach (var item in data)
                {
                    MigratePreToPostPrices.Add(new MigratePreToPostPricePlans { ID = item.ID, PreToPostPricePlansType = item.Description });
                }
                PreToPostPlanPricesObj.PreToPostPricePlan = MigratePreToPostPrices;
            }


            return PreToPostPlanPricesObj;
        }


        public strandedToPremiumUpgradeFeeResponse GetstrandedToPremiumUpgradeFee(string MSISDN, out string CRMvalidValue)
        {

            strandedToPremiumUpgradeFeeResponse strandedToPremiumUpgradeFeeResponseObj = null;
            CRMvalidValue = string.Empty;
            try
            {
                strandedToPremiumUpgradeFeeResponseObj = new strandedToPremiumUpgradeFeeResponse();
                strandedToPremiumUpgradeFeeResponseObj.strandedToPremiumUpgradeFeeAmount = strandedToPremiumUpgradeFeeAmount;
                CreditManagement.CreditManagement CreditManagementObj = new CreditManagement.CreditManagement();
                
                CRM_USSD_YouSaveResponse Response = CreditManagementObj.YouSave(MSISDN, out CRMvalidValue);
                if (CRMvalidValue == CrmValidResult)
                {
                    if (Math.Abs(Convert.ToDecimal(Response.Balance)) < Convert.ToDecimal(strandedToPremiumUpgradeFeeAmount))
                    {

                        strandedToPremiumUpgradeFeeResponseObj.AmountToBePaid = (Convert.ToDecimal(strandedToPremiumUpgradeFeeAmount) - Math.Abs(Convert.ToDecimal(Response.Balance))).ToString();

                    }
                    else
                    {
                        strandedToPremiumUpgradeFeeResponseObj.AmountToBePaid = "0";

                    }
                }
            }

            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error("Error on GetstrandedToPremiumUpgradeFee Method, ex=" + ex.ToString());
            }



            return strandedToPremiumUpgradeFeeResponseObj;
        }


    }
}
