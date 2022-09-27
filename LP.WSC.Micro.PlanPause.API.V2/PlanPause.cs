using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.PlanPause;
using System.Text.RegularExpressions;
using VMSA.Common.ErrorHandling;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.POPlanServices;
using System.ServiceModel;
using RestSharp;
using LP.WSC.Core.SessionsManagement;
namespace LP.WSC.Micro.PlanPause.API.V2
{
    public class PlanPause
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static bool IsOMAN = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOMAN"]);
        /// <summary>
        /// Schedule Pause Plan
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool _SchedulePausePlan(int regId, string autoResumePlanDate, string MSISDN, out int responseCode)
        {
            Registration registration = new Registration();
            string msisdn = null;
            string Brand = "";
            try
            {
                string nextrenewaldatetime = string.Empty;
                bool result = false;
                Booked_Numbers bookednumber = new Booked_Numbers();
                using (WSCEntities db = new WSCEntities())
                {
                    if (HttpClientContext.Get("Virgin-Brand") != null)
                    {
                        Brand = HttpClientContext.Get("Virgin-Brand");
                    }

                    if (MSISDN == null)
                    {
                        registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                        bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                        msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;
                    }
                    else
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }

                        registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                        bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.BookedNumber == MSISDN);
                        msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;
                    }
                    
                    if (registration != null)
                    {
                        #region --------- cancel Schedule Termination ----------
                        if (registration.IsTerminationScheduled == true)
                        {
                            if (!CancelScheduleTermination())
                            {
                                responseCode = -4;
                                return false;
                            }
                            registration.ScheduledActionDate = null;
                            db.SaveChanges();
                        }
                        #endregion --------- cancel Schedule Termination ----------

                        if()
                        nextrenewaldatetime = GetNextPlanRenewal(msisdn);

                        if (IsOMAN || Brand == "friendi") {
                            using (POPlanServices client = new POPlanServices())
                            {
                                LP.WSC.Core.POPlanServices.ResultCode resultCode = new LP.WSC.Core.POPlanServices.ResultCode();
                                client.ManageAllOrSpecificSubscriptions(new ManageSubscriptionsRequest { MSISDN = msisdn, SubscriptionAction = eSubscriptionAction.Pause }, out resultCode);
                                if (resultCode.ErrorCode == "000")
                                    result = true;
                            }
                            if (result)
                            {
                                ScheduleHistory schedulehistory = new ScheduleHistory()
                                {
                                    Action = eScheduledActionHistory.RequestHibernation.ToString(),
                                    DateTime = DateTime.Now,
                                    RegId = regId
                                };
                                db.ScheduleHistory.Add(schedulehistory);
                                registration.IsPlanPaused = true;
                                registration.IsTerminationScheduled = false;
                                registration.TerminationReason = null;
                                registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldatetime);
                                db.SaveChanges();
                            }
                            else
                            {
                                responseCode = -4;
                                return false;
                            }
                        }

                        if (!string.IsNullOrEmpty(nextrenewaldatetime))
                        {
                            if (!string.IsNullOrEmpty(autoResumePlanDate) )
                            {
                                DateTime resumeplandate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(autoResumePlanDate));
                                result = ApplyCustomerPlansScheduleStatusWithAutoCancel(msisdn, resumeplandate);
                            }
                            else
                            {
                                result = ApplyCustomerPlansScheduleStatus(msisdn);
                            }
                            if (result)
                            {
                                ScheduleHistory schedulehistory = new ScheduleHistory()
                                {
                                    Action = eScheduledActionHistory.RequestHibernation.ToString(),
                                    DateTime = DateTime.Now,
                                    RegId = regId
                                };
                                db.ScheduleHistory.Add(schedulehistory);
                                registration.IsPlanPaused = true;
                                registration.IsTerminationScheduled = false;
                                registration.TerminationReason = null;
                                registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldatetime);
                                db.SaveChanges();
                            }
                            else
                            {
                                responseCode = -4;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = -4;
                            return false;
                        }

                    }
                    else
                    {
                        responseCode = -2;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-SchedulePausePlan", " ex: " + ex);
                responseCode = -1;
                return false;
            }
            responseCode = 0;
            return true;

        }
        /// <summary>
        /// Resume Paused Plan
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="planIDs">101,99,104</param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public List<PaymentMethod> ResumePausedPlan(string MSISDN, string planIDs, int regId, string PromotionCodes, out int code, out Core.POPlanServices.ResultCode result)
        {
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj = new List<PaymentMethod>();
            SubscribtionData subscribtionDetails = null;
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;


            List<PromotionRequest> promotionRequest = new List<PromotionRequest>();

            if (PromotionCodes != null)
            {
                List<string> promolist = PromotionCodes.ToStringList();
                foreach (string promo in promolist)
                {
                    string[] strList = promo.Split('_');

                    List<string> PromoDetailsList = new List<string>();
                    for (int i = 0; i < strList.Length; i++)
                    {
                        PromoDetailsList.Add(strList[i].Trim());
                    }
                    PromotionRequest promoRequest = new PromotionRequest();
                    promoRequest.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                    promoRequest.PluginCode = PromoDetailsList[1];
                    promotionRequest.Add(promoRequest);
                }

            }

            using (WSCEntities db = new WSCEntities())
            {
                var registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN);
                if (bookednumber == null)
                {
                    result = resultCode;
                    code = -6;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
                    {
                        code = -7;
                        result = resultCode;
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("SubscribeBooster-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                    code = -8;
                    result = resultCode;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                //var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);
                //if (usercrdit != null)
                //{
                using (POPlanServices Client = new POPlanServices())
                {
                    List<PaymentHistory> paymentHistory = Client.Subscribe(new SubscribeRequest { CustomerInfo = new SRECustomerInfo { CardId = 0, MSISDN = MSISDN, ProductCode = Client.GetProductCode(regId), UID = registration?.AccountNumber }, ServiceIds = planIDs.ToIntegerList(), ProcessAction = eProcessAction.Resume, Promotions = promotionRequest }, out resultCode);
                    foreach (var item in paymentHistory)
                    {
                        if (item.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard)
                        {
                            PaymentMethodobj.Add(new PaymentMethod() { Amount = Convert.ToDouble(item.PaidAmount), Name = "CrditCard" });
                        }
                        else if (item.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet)
                        {
                            PaymentMethodobj.Add(new PaymentMethod() { Amount = Convert.ToDouble(item.PaidAmount), Name = "Balance" });
                        }
                    }
                    if (resultCode.ErrorCode == "000")
                    {
                        registration.IsPlanPaused = false;
                        registration.ScheduledActionDate = null;
                        ScheduleHistory ScheduleHistory = new ScheduleHistory
                        {
                            Action = eScheduledActionHistory.ResumePausedPlan.ToString(),
                            RegId = regId,
                            DateTime = DateTime.Now
                        };
                        db.SaveChanges();
                        code = 0;
                        result = resultCode;
                        return PaymentMethodobj;
                    }
                    else
                    {
                        code = 0;
                        result = resultCode;
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
                //}
                //else
                //{
                //    result = resultCode;
                //    code = 5;//Saved credit card not found.
                //    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                //}
            }
        }
        /// <summary>
        /// Cancel Schedule Pause Plan
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool CancelSchedulePausePlan(int regId, string MSISDN, int subscriptionId, out int responseCode)
        {
            Registration registration = new Registration();
            string msisdn;
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (MSISDN == null)
                    {
                        registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                        var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                        msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;
                    }
                    else
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }

                        registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                        var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.BookedNumber == MSISDN);
                        msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;
                    }

                    if (registration != null)
                    {

                        //if (registration.ScheduledActionDate != null)
                        //{
                        //if (registration.ScheduledActionDate < DateTime.Now)
                        //{
                        //    responseCode = 0;
                        //    return true;
                        //}
                        if (CancleCustomerPlansScheduleStatus(msisdn, subscriptionId))
                        {
                            ScheduleHistory schedulehistory = new ScheduleHistory()
                            {
                                Action = eScheduledActionHistory.CancelHibernation.ToString(),
                                DateTime = DateTime.Now,
                                RegId = regId
                            };
                            db.ScheduleHistory.Add(schedulehistory);
                            registration.IsPlanPaused = false;
                            registration.ScheduledActionDate = null;
                            db.SaveChanges();
                        }
                        else
                        {
                            responseCode = -1;
                            return false;
                        }
                        //}
                        //else
                        //{
                        //    responseCode = 0;
                        //    return true;
                        //}
                    }
                    else
                    {
                        responseCode = -2;
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-CancelSchedulePausePlan", " ex: " + ex);
            }
            responseCode = 0;
            return true;
        }
        /// <summary>
        /// Get Next Plan Renewal Date
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private string GetNextPlanRenewal(string MSISDN)
        {
            string nextrenewaldatetime = string.Empty;
            Core.POPlanServices.ResultCode resultcode = null;
            using (POPlanServices client = new POPlanServices())
            {
                NextRenewalDetails nextRenewalDetails = null;

                nextRenewalDetails = client.GetNextRenewalDetails(MSISDN, 0, out resultcode);
                if (resultcode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    nextrenewaldatetime = nextRenewalDetails.NextRenewalDate.ToString();
                }
                return nextrenewaldatetime;
            }
        }
        /// <summary>
        /// Suspend Customer Subscriptions
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private bool ApplyCustomerPlansScheduleStatusWithAutoCancel(string MSISDN, DateTime autoCancelDate)
        {
            Core.POPlanServices.ResultCode resultcode = null;
            using (POPlanServices client = new POPlanServices())
            {
                client.ApplyCustomerPlansScheduleStatus(MSISDN, Core.POPlanServices.eAutoRenewalScheduledActions.Hibernate, autoCancelDate, 0, out resultcode);
                if (resultcode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    return true;
                }
                return true;
            }
        }
        /// <summary>
        /// Suspend Customer Subscriptions
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private bool ApplyCustomerPlansScheduleStatus(string MSISDN)
        {
            Core.POPlanServices.ResultCode resultcode = null;
            using (POPlanServices client = new POPlanServices())
            {
                client.ApplyCustomerPlansScheduleStatus(MSISDN, Core.POPlanServices.eAutoRenewalScheduledActions.Hibernate, null, 0, out resultcode);
                if (resultcode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    return true;
                }
                return true;
            }
        }
        /// <summary>
        /// Cancel Customer Plans Suspension
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private bool CancleCustomerPlansScheduleStatus(string MSISDN, int subscriptionId)
        {
            Core.POPlanServices.ResultCode resultcode = null;
            using (POPlanServices client = new POPlanServices())
            {
                client.ApplyCustomerPlansScheduleStatus(MSISDN, Core.POPlanServices.eAutoRenewalScheduledActions.CancelSchedule, DateTime.Now, subscriptionId, out resultcode);
                if (resultcode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    return true;
                }
                return true;
            }
        }


        public bool CancelScheduleTermination()
        {
            try
            {
                //using (Termination.SCTerminationClient client = new Termination.SCTerminationClient())
                //{
                //    string SecTokn = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] ?? "";
                //    string UserIP = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["UserIP"] ?? "";
                //    string LoginId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["LoginId"] ?? "";
                //    string DeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"] ?? "";
                //    string SessionID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionID"] ?? "";
                //    using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                //    {
                //        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                //        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                //        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
                //        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionID", SessionID);
                //        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceId);
                //        return client.CancelTermination().Response.IsSuccess;
                //    }
                //}
                IRestResponse response = null;
                RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
                RestRequest request = new RestRequest(ConfigurationManager.AppSettings["TerminationApiURL"], Method.POST);
                request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                request.AddHeader("Loginid", (string)HttpClientContext.Get("LoginId"));
                request.AddHeader("Sectokn", (string)HttpClientContext.Get("SecTokn"));
                request.AddHeader("Userip", (string)HttpClientContext.Get("UserIP"));
                request.AddHeader("Virgin-Device-Id", (string)HttpClientContext.Get("Virgin-Device-Id"));
                response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "PlanPause-CancelScheduleTermination");
                return false;
            }
        }
    }
}