using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using System.Configuration;

namespace LP.WSC.Micro.RegisterCCWVerify
{
    public class RegisterCCWVerify
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string DefaultSpendLimit = System.Configuration.ConfigurationManager.AppSettings["DefaultSpendLimit"];
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private string ServiceType = ConfigurationManager.AppSettings.Get("ServiceType");
        

        public RegisterCreditCardWithVerificationResults RegisterCCWVerificationPayFort(string regid, string ALIAS,string fortResponse, out int responseCode)
        {
            string deviceId = string.Empty;
            int ID = 0;
            int regId = Convert.ToInt32(regid);
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool flag = false;
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                string BookedNumber = string.Empty;
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.initial);
                UserSelectedPlan selectedplan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == regId);
                if (number != null)
                {
                    BookedNumber = number.BookedNumber;
                }
                HttpClientContext.Add("BookedNumber", BookedNumber);
                if(selectedplan != null)
                {
                    NotificationSavePlan(selectedplan.SubscriptionTypeIDs);
                }

                var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
     
                string userIp = HttpContext.Current.Items["UserIP"].ToString();
         
                string emailAddresss = ClientContext.Instance["Email"];
            
                if (string.IsNullOrEmpty(emailAddresss))
                {
                    responseCode = 1;
                    return CreditCard;
                }
                param.Add(new @params { key = "email", value = emailAddresss });
                int currentCreditCardId = -99;
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                if (credit != null)
                {
                    currentCreditCardId = credit.CreditID;
                }
                var paymentgateway = new PaymentGateWayAPIs();
                var paymentresponse = paymentgateway.RegisterCreditCardWithVerification(currentCreditCardId, ALIAS, "-1", "","", "", emailAddresss, userIp, "VerifyCC_");

                LP.Core.Utilities.Logging.LPLogger.Information("STATUS="+paymentresponse.STATUS ?? "STATUS is empty,error="+ paymentresponse.NCERRORPLUS??string.Empty);
                
                //var paymenttransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == paymentTransactionId);
                //if (paymenttransaction != null)
                //{

                var servicePayment = new ServicePayment
                {
                    PaymentTransactionId = paymentresponse.PaymentTransactionsID,
                    ServiceId = (int)(int)LP.WSC.Core.Utilites.Services.VerifyCC,
                    MSISDN = string.Empty,
                    CreationDate = DateTime.Now,
                    RegId = regId,
                    PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort
                };
                db.ServicePayment.Add(servicePayment);
                db.SaveChanges();
                try
                {
                    CreditCard.Status = paymentresponse.STATUS;
                    if (string.IsNullOrWhiteSpace(paymentresponse.STATUS))
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        responseCode = 5;
                    }
                    if (Convert.ToInt32(paymentresponse.STATUS) == 0)
                    {
                        paymentgateway.ConfirmPaymentByOrderId(paymentresponse.orderID);
                       Booked_Numbers bookednumbers=db.Booked_Numbers.FirstOrDefault(c => c.RegId == regId && c.ReservationStatus == 3 && c.BookingStatus == 1);
                        if(bookednumbers != null)
                        {
                            using (Plan_Services.PlanServicesClient Client = new Plan_Services.PlanServicesClient())
                            {
                                Client.UpdateCustomerCreditCardId(bookednumbers.BookedNumber, paymentresponse.CreditCardId,string.Empty);
                            }
                        }
                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "", customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        string Note = string.Empty;
                        responseCode = 0;
                        if (responseCode == 0)//16//2
                            CreditCard.OrderID = paymentresponse.orderID;
                        CreditCard.Note = Note;
                        UserCreditCard Newcredit = new UserCreditCard
                        {
                            CreditID = paymentresponse.CreditCardId,
                            RegID = regId,
                            IsActive = true,
                            PaymentType=(int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort
                        };

                        db.UserCreditCard.Add(Newcredit);

                        decimal SpendLimit = Convert.ToDecimal(DefaultSpendLimit);

                        paymentgateway.UpdateCardLimit(Newcredit.CreditID, SpendLimit, eSetLimitPeriod.MONTHLY);

                        if (credit != null)
                        {
                            credit.IsActive = false;
                            try
                            {
                                paymentgateway.ReplaceCreditCard(credit.CreditID, Newcredit.CreditID);
                            }
                            catch {
                               
                            }
                        }


                    
                        Registration user = db.Registration.FirstOrDefault(p => p.ID == regId);
                        if (user != null)
                        {
                            user.IsSubscribed = true;
                        }
                       CreditCardInfo CreditCardInfo= GetCreditCardInfo(user.ID);
                       if (CreditCardInfo != null)
                       {
                           DateTime expiryDate = DateTime.Parse(CreditCardInfo.ExpiryDate);
                           string ExpiryDate = expiryDate.ToString("dd/MM/yyyy HH:mm:ss");
                           HttpClientContext.Add("Card_ExpiryDate", ExpiryDate);
                       }
                        db.SaveChanges();
                        // var PaymentID = db.ServicePayment.Where(p => p.MSISDN == MSISDN).FirstOrDefault();
                        //  SaveCreditCardOnConfirm( db, (int)PaymentID.PaymentTransactionId);

         
                    }
                    else if (Convert.ToInt32(paymentresponse.STATUS) == 2)
                    {
                        //UserCreditCard Newcredit = new UserCreditCard
                        //{
                        //    CreditID = paymentresponse.CreditCardId,
                        //    RegID = regId,
                        //    IsActive = false
                        //};

                        //db.UserCreditCard.Add(Newcredit);
                        //db.SaveChanges();
                        responseCode = 4;
                        CreditCard.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                        CreditCard.OrderID = paymentresponse.orderID;
                        // ccr.IsActive = false;
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        db.SaveChanges();
                        responseCode = 2;
                    }
                    else 
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        responseCode = 5;
                        db.SaveChanges();
                    }
                    CreditCard.Status = paymentresponse.STATUS;

                }

                catch (Exception)
                {
                    responseCode = -1;
                    return CreditCard;
                }
                //  }
                HttpClientContext.Add("uniqueDeviceId", deviceId);
                for (int i = 0; i < 9; i++)
                {
                    if (flag == false)
                    {
                        try
                        {
                            Url = deepLinkingGeneration.GetDeepLinking("abc", "abc", param);
                            flag = true;
                        }
                        catch
                        {
                            flag = false;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
                HttpClientContext.Add("DP_AddPaymentDetails_URL", Url);
            }
            return CreditCard;

        }

        public bool ConfirmRegisterCCWVerifyPaymentCallBackPayFort(int PaymentTransactionId, string orderID, int newCreditCardID, ePaymentStatus status, out int responseCode)
        {
            bool result = false;
            responseCode = 0;
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            using (WSCEntities db = new WSCEntities())
            {
                ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(p => p.PaymentTransactionId == PaymentTransactionId);
                if (status == ePaymentStatus.COMPLETED)//&& paymentStatus == PaymentStatus.WaitingPINVerification)
                {
                    if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(PaymentTransactionId, db))
                    {
                        try
                        {
                            using (var pay = new PaymentGateWayAPIs())
                            {
                                var payment = pay.GetPaymentTransactionById(PaymentTransactionId);
                                var cardid = pay.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                var ConfirmPaymentStatus = pay.ConfirmPaymentByOrderId(payment.OrderID);
                                var paymenttransaction = db.ServicePayment.OrderByDescending(p=>p.ID).FirstOrDefault(x => x.PaymentTransactionId == payment.ID);
                                if (cardid.ID != 0)
                                {
                                    var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == (int)paymenttransaction.RegId && x.IsActive && x.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);

                                    var paymentgateway = new PaymentGateWayAPIs();

                                    decimal SpendLimit = Convert.ToDecimal(DefaultSpendLimit);

                                    paymentgateway.UpdateCardLimit(cardid.ID, Convert.ToDecimal(SpendLimit), eSetLimitPeriod.MONTHLY);

                                    if (oldCreditCard != null)
                                    {
                                        try
                                        {
                                            paymentgateway.ReplaceCreditCard(oldCreditCard.CreditID, cardid.ID);
                                        }
                                        catch
                                        {

                                        }
                                    }

                                    paymentsManagement.SaveCreditCard_Payfort_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");

                                    
                                    Registration user = db.Registration.FirstOrDefault(p => p.ID == (int)paymenttransaction.RegId);
                                    try
                                    {
                                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = user.CustomerID, description = "", customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                                        CreditCardInfo CreditCardInfo = GetCreditCardInfo(user.ID);
                                        if (CreditCardInfo != null)
                                        {
                                            DateTime expiryDate = DateTime.Parse(CreditCardInfo.ExpiryDate);
                                            string ExpiryDate = expiryDate.ToString("dd/MM/yyyy HH:mm:ss");
                                            HttpClientContext.Add("Card_ExpiryDate", ExpiryDate);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        LP.Core.Utilities.Logging.LPLogger.Error(ex.ToString());
                                    }
                                    if (user != null)
                                    {
                                        user.IsSubscribed = true;
                                        Booked_Numbers bookednumbers = db.Booked_Numbers.FirstOrDefault(c => c.RegId == (int)paymenttransaction.RegId && c.ReservationStatus == 3 && c.BookingStatus == 1);
                                        if (bookednumbers != null)
                                        {
                                            var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == paymenttransaction.RegId && x.IsActive && x.PaymentType == 1); 
                                            using (Plan_Services.PlanServicesClient Client = new Plan_Services.PlanServicesClient())
                                            {
                                                Client.UpdateCustomerCreditCardId(bookednumbers.BookedNumber,usercredit.CreditID , string.Empty);
                                            }
                                        }
                                    }
                                    db.SaveChanges();
                                }
                            }
                            paymentsManagement.UpdateserviceDelivery(PaymentTransactionId,db);
                            result = true;
                        }
                        catch (Exception ex)
                        {
                            servicePayment.IsConfirmed = false;
                            servicePayment.IsServiceDelivered = false;
                            result = false;
                        }
                    }
                    else
                    {
                        return true;
                    }
                    db.SaveChanges();
                }
                else
                {
                    responseCode = 5;
                    result = true;
                }


            }
            return result;
        }

        public bool ConfirmUIPayment(string orderId, string status)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            return paymentGateWayAPIs.ConfirmUIPayment(orderId,status);
        }

        public bool ConfirmUIPaymentAsync(string orderId, string status, string fortResponse, int regId)
        {
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool flag = false;
            param.Add(new @params { key = "email", value = ClientContext.Instance["Email"] });
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            var Response= paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId,status);
            int responseCode;
            using (WSCEntities db = new WSCEntities())
            {
                if (Response.response.IsSuccess)
                {
                    HttpClientContext.Add("Last4DigitCreditCard", Response.CARDNO.Substring(Math.Max(0, Response.CARDNO.Length - 4)));
                    ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x=>x.CreationDate).FirstOrDefault(p => p.RegId == regId && p.ServiceId== (int)Core.Utilites.Services.VerifyCC);
                    if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                    {
                        ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderId, Response.ID, ePaymentStatus.COMPLETED, out responseCode);
                    }
                    return Response.response.IsSuccess;
                }
                else
                {
                    return Response.response.IsSuccess;
                }
            }
            for (int i = 0; i < 9; i++)
            {
                if (flag == false)
                {
                    try
                    {
                        Url = deepLinkingGeneration.GetDeepLinking("replace_card", "change_cc", param);
                        flag = true;
                    }
                    catch
                    {
                        flag = false;
                    }
                }
                else
                {
                    break;
                }
            }
            HttpClientContext.Add("DP_UpdatePaymentDetails_URL", Url);
        }

        public CreditCardInfo GetCreditCardInfo(int regId)
        {
            CreditCardInfo creditCardInfo = null;
            using (WSCEntities db = new WSCEntities())
            {
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                var BusinessSettings = db.BusinessSettings.FirstOrDefault(x => x.Key == "CC-expiry-day-of-month-check");

                var paymentgateway = new PaymentGateWayAPIs();
                if (credit != null)
                {
                    LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse CreditCard = paymentgateway.GetCreditCardInfo(credit.CreditID);
                    DateTime ExpiryDate = DateTime.Parse(CreditCard.ExpiryDate);
                    creditCardInfo = new CreditCardInfo()
                    {
                        ID = credit.CreditID,
                        ALIAS = CreditCard.ALIAS,
                        HolderName = CreditCard.HolderName,
                        ExpiryDate = ExpiryDate.ToString("yyyy-MM-") + BusinessSettings.Value,
                        CARDNO = CreditCard.CARDNO,
                        CardType = CreditCard.CardType,
                    };
                }
            }
            return creditCardInfo;
        }

        private void NotificationSavePlan(string ids)
        {
            int count = 0;
            decimal totalprice = 0;
            List<Plan_Services.Service> AvailableService = null;
            List<int> plantype = Plan_Type.ToIntegerList();
            List<int> ListIDs = ids.ToIntegerList();
            HttpClientContext.Add("RT7_local_Min", "0");
            HttpClientContext.Add("RT7_local_Min_Price", "0");
            HttpClientContext.Add("RT7_Data", "0");
            HttpClientContext.Add("RT7_Data_Price", "0");
            HttpClientContext.Add("RT7_International_Min", "0");
            HttpClientContext.Add("RT7_International_Min_Price", "0");

            var ListServiceType = ServiceType.ToStringList();
            using (Plan_Services.PlanServicesClient Client = new Plan_Services.PlanServicesClient())
            {
                Client.GetAvailableServices(plantype, out AvailableService);
            }
            foreach (var type in ListServiceType)
            {
               
                var available = AvailableService.FirstOrDefault(x => x.Id == ListIDs[count]);
                if (available != null)
                {
                    if ((int)available.ServiceType == (int)Core.Utilites.PlanType.VOICE_LCL)
                    {
                        HttpClientContext.Add("RT7_local_Min", ConverterByUnit(available.MeasurementUnit,available.InitialValue));
                        HttpClientContext.Add("RT7_local_Min_Price", Convert.ToInt32(available.Cost).ToString());
                        totalprice = totalprice+ available.Cost;
                    }
                    else if ((int)available.ServiceType == (int)Core.Utilites.PlanType.DATA)
                    {
                        
                        HttpClientContext.Add("RT7_Data", ConverterByUnit(available.MeasurementUnit, available.InitialValue));
                        HttpClientContext.Add("RT7_Data_Price", Convert.ToInt32(available.Cost).ToString());
                        totalprice = totalprice + available.Cost;
                    }
                    else 
                    {
                        HttpClientContext.Add("RT7_International_Min", ConverterByUnit(available.MeasurementUnit, available.InitialValue));
                        HttpClientContext.Add("RT7_International_Min_Price", Convert.ToInt32(available.Cost).ToString());
                        totalprice = totalprice + available.Cost;
                    }
                }

                count++;
            }
            HttpClientContext.Add("RT7_Total_Price", Convert.ToInt32(totalprice).ToString());

        }

        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse)
        {
            string card_number = "";
            string expiry_date = "";
            try
            {
                return new CheckCCEligibilityResult { IsEligibile = IsEligibile(card_number, expiry_date), Response = new Core.General.ResponseResult { IsSuccess = true } };
            }
            catch
            {
                return new CheckCCEligibilityResult { IsEligibile = false, Response = new Core.General.ResponseResult { IsSuccess = false } };
            }
        }

        private string ConverterByUnit(Plan_Services.eMeasurementUnit unit, double size)
        {
            string data = "0";

            if (unit == Plan_Services.eMeasurementUnit.MilliSeconds)
            {
                data = (TimeSpan.FromMilliseconds(size).Minutes).ToString();            
                return data;
            }
            else if (unit == Plan_Services.eMeasurementUnit.SMSs)
            {
                data = "0";
                return data;
            }
            else if (unit == Plan_Services.eMeasurementUnit.BYTES)
            {

                data= Convert.ToDouble(String.Format("{0:000.00}", size / 1048576.0)).ToString();

                return data;
            }
            return data;
        }
         
        private bool IsEligibile(string card_number, string expiry_date)
        {

            var paymentgateway = new PaymentGateWayAPIs();

            string firstSixDigts = card_number.Substring(0,5);
            string lasFourDigits = card_number.Substring(Math.Max(0, card_number.Length - 4));
            DateTime expiry = DateTime.ParseExact(expiry_date, "dd-MM-yyyy HH:mm:ss", null);
            int cardId = paymentgateway.GetCardIDByCardProperties(firstSixDigts, lasFourDigits, expiry);
            using(WSCEntities db=new WSCEntities())
            {
                if (cardId != 0)
                {
                    UserCreditCard usercard = db.UserCreditCard.FirstOrDefault(x => x.CreditID == cardId && x.IsActive);
                    if (usercard == null)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                } 
            }

        }


    }

}