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
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Micro.SimReplacement.API.v2.ActivationService;

namespace LP.WSC.Micro.SimReplacement.API.V2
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
        private decimal SIM_To_ESIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["SIM_To_ESIMPrice"]);
        private decimal ESIM_To_SIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ESIM_To_SIMPrice"]);
        private decimal ESIM_To_ESIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["ESIM_To_ESIMPrice"]);
        private decimal SIM_To_SIMPrice = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["SIM_To_SIMPrice"]);
        private string CRMBlockedReason = System.Configuration.ConfigurationManager.AppSettings["CRMBlockedReason"];
        private string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
        private string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
        private string _testOTP = ConfigurationManager.AppSettings.Get("TestOTP");
        private bool _allowedTestOTP = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("AllowedTestOTP"));



        public bool BlockSIM(string MSISDN, bool block, string otp, string Email, int regid, out int code)
        {
            using (WSCEntities db = new WSCEntities())
            {

                VMSA.Common.ErrorHandling.ResultCode resultCode;
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = COUNTRY_CODE + MSISDN;
                Booked_Numbers booked_numbers = new Booked_Numbers();
                Registration userDetails = new Registration();
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if(BookedNumberDetails == null)
                {
                    code = -1;
                    return false;
                }

                Verification verificationOTP = db.Verification.FirstOrDefault(x => x.RegID == (int)BookedNumberDetails.RegId && x.ExpiryDate > DateTime.Now && x.Status == 1 && x.Code == otp);

                bool IsValidOTP = false;

                if (verificationOTP != null || (otp == _testOTP && _allowedTestOTP))
                    IsValidOTP = true;
                else
                {
                    if (!block)
                    {
                        IsValidOTP = true;
                    }
                    else
                    {
                        code = -6;
                        return false;
                    }
                }

                if (BookedNumberDetails != null && IsValidOTP)
                {
                    if (BookedNumberDetails.RegId == regid) userDetails = db.Registration.FirstOrDefault(x => x.ID == regid);
                    else userDetails = db.Registration.FirstOrDefault(x => x.ID == BookedNumberDetails.RegId);

                    if (block)
                    {
                        if (verificationOTP != null)
                        {
                            verificationOTP.Status = 0;
                            db.SaveChanges();
                        }
                        if (BookedNumberDetails.RegId == regid)
                        {
                            if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == false)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                if (result == 0)
                                {
                                    //UpdateSubscriptionResponse UpdateSubscription = Core.CRMIntegration.CRMWrapper.UpdateSubscription(new Core.CRMIntegration.UpdateSubscriptionRequest() { msisdn = MSISDN, Blockedreason = CRMBlockedReason });
                                    //if (UpdateSubscription.StatusCode != (int)CRMEnums.CRM_Response.Success || UpdateSubscription.Data == null || string.IsNullOrEmpty(UpdateSubscription.Data.ContactId))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-UpdateSubscription, in SimReplacement/block , Email=" + userDetails.Email, "ErrorCode: " + UpdateSubscription.StatusCode + " message: " + UpdateSubscription.Status, UpdateSubscription.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                    //    code = -2;
                                    //    return false;
                                    //}
                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = true };
                                        db.SimReplacement.Add(log);
                                        //db.SaveChanges();
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacementId = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = true;
                                    }

                                    db.SaveChanges();
                                    // CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;



                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = booked_numbers.BookedNumber });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("BlockSim", param);
                                    //HttpClientContext.Add("ResponseCode", "Normal");


                                    return true;


                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }
                            }
                            else
                            {
                                code = 0;
                                return true;
                            }




                        }
                        else
                        {
                            Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.RegID == regid && x.AccessTypeID == 1);
                            if (AccessDetails != null && BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == false)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                if (result == 0)
                                {
                                    //UpdateSubscriptionResponse DeactivateSIM = Core.CRMIntegration.CRMWrapper.DeactivateSIM(MSISDN);

                                    //if (DeactivateSIM.StatusCode != (int)CRMEnums.CRM_Response.Success || DeactivateSIM.Data == null || string.IsNullOrEmpty(DeactivateSIM.Data.ContactId))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-DeactivateSIM, in SimReplacement/block API , Email=" + userDetails.Email, "ErrorCode: " + DeactivateSIM.StatusCode + " message: " + DeactivateSIM.Status, DeactivateSIM.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                    //    code = -2;
                                    //    return false;
                                    //}

                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = true };
                                        db.SimReplacement.Add(log);
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacement.Id = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = true;
                                    }

                                    db.SaveChanges();
                                    // CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;

                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = AccessDetails.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("LostSimData", param);
                                    //HttpClientContext.Add("ResponseCode", "Family");


                                    return true;
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }




                            }
                            else
                            {
                                code = 0;
                                return true;
                            }
                        }
                    }
                    else
                    {
                        if (verificationOTP != null)
                        {
                            verificationOTP.Status = 0;
                            db.SaveChanges();
                        }

                        if (BookedNumberDetails.RegId == regid)
                        {
                            if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == true)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                if (result == 0)
                                {
                                    //ReactivateCustomerResponse ReactivateCustomer = Core.CRMIntegration.CRMWrapper.ReactivateCustomer(new Core.CRMIntegration.ReactivateCustomerRequest() { contactid = userDetails.CustomerID, email = userDetails.Email });

                                    //if (ReactivateCustomer.StatusCode != (int)CRMEnums.CRM_Response.Success || ReactivateCustomer.Data == null || string.IsNullOrEmpty(ReactivateCustomer.Data.contactid))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReactivateCustomer, in SimReplacement/block API , Email=" + userDetails.Email, "ErrorCode: " + ReactivateCustomer.StatusCode + " message: " + ReactivateCustomer.Status, ReactivateCustomer.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                    //    code = -2;
                                    //    return false;
                                    //}
                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = false };
                                        db.SimReplacement.Add(log);
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacementId = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = false;
                                    }

                                    db.SaveChanges();
                                    //CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;



                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = booked_numbers.BookedNumber });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("BlockSim", param);
                                    //HttpClientContext.Add("ResponseCode", "Normal");


                                    return true;


                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }
                            }
                            else
                            {
                                code = 0;
                                return true;
                            }




                        }
                        else
                        {
                            Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.RegID == regid && x.AccessTypeID == 1);
                            if (AccessDetails != null && BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsBlocked == true)
                            {
                                int result = 0;//NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                if (result == 0)
                                {
                                    //ReactivateCustomerResponse ReactivateCustomer = Core.CRMIntegration.CRMWrapper.ReactivateCustomer(new Core.CRMIntegration.ReactivateCustomerRequest() { contactid = userDetails.CustomerID, email = userDetails.Email });
                                    //if (ReactivateCustomer.StatusCode != (int)CRMEnums.CRM_Response.Success || ReactivateCustomer.Data == null || string.IsNullOrEmpty(ReactivateCustomer.Data.contactid))
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-ReactivateCustomer, in SimReplacement/block API , Email=" + userDetails.Email, "ErrorCode: " + ReactivateCustomer.StatusCode + " message: " + ReactivateCustomer.Status, ReactivateCustomer.Data);
                                    //    //Roll Back in Nobill
                                    //    NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                                    //    code = -2;
                                    //    return false;
                                    //}

                                    if (BookedNumberDetails.SimReplacementId == null || BookedNumberDetails.SimReplacement.IsActivated == true)
                                    {
                                        DataAccess.SimReplacement log = new DataAccess.SimReplacement() { IsBlocked = true };
                                        db.SimReplacement.Add(log);
                                        BookedNumberDetails.SimReplacement = log;
                                        BookedNumberDetails.SimReplacement.Id = log.Id;
                                    }
                                    else
                                    {
                                        BookedNumberDetails.SimReplacement.IsBlocked = true;
                                    }

                                    db.SaveChanges();
                                    // CommonSession.ClearSessionsDBExceptSessionID(userDetails.Email, ClientContext.APISessionId());
                                    code = 0;

                                    //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = userDetails.Email });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                                    //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = AccessDetails.TagName });

                                    //HttpClientContext.Add("AlternativeEmail", userDetails.Email);
                                    //HttpClientContext.Add("LostSimData", param);
                                    //HttpClientContext.Add("ResponseCode", "Family");


                                    return true;
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                                    code = result;
                                    return false;
                                }




                            }
                            else
                            {
                                code = 0;
                                return true;
                            }
                        }
                    }
                }
                else
                {
                    code = -1;
                    return false;
                }


            }
        }








    }
}


