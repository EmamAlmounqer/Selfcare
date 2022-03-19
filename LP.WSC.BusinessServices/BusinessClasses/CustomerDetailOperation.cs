using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessLogic.Utilities;
using LP.WSC.DataContracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.BusinessLogic.Modules.SecurityManagement;
using LP.WSC.BusinessLogic.Modules.CustomerDetails;
using System.Text.RegularExpressions;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.DataAccess;
using LP.WSC.BusinessLogic.Modules.CreditManagement;


namespace LP.WSC.BusinessServices.BusinessClasses
{
    public class CustomerDetailOperation : OperationBase
    {
        private const string PIPE_SEPARATOR = "|";
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private const string CODE = "Code: ";

        private double PIN_EXPIRY_TIME_IN_MINUTES =
            Convert.ToDouble(ConfigurationManager.AppSettings["PIN_EXPIRY_TIME_IN_MINUTES"]);

        private double PIN_EXPIRY_TIME_IN_MINUTES_2 =
            Convert.ToDouble(ConfigurationManager.AppSettings["PIN_EXPIRY_TIME_IN_MINUTES_2"]);

        private const int CREDIT_PASSWORD_VALID_LENGTH = 4;
        private string CountrtyCode = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string SelfCareWSUserName = ConfigurationManager.AppSettings["SelfCareWSUserName"];
        private string SelfCareWSUserPassword = ConfigurationManager.AppSettings["SelfCareWSPassword"];
        private string SR = ConfigurationManager.AppSettings["SR"];

        private const int USER_ID_LENGTH = 10; // Change it to 8 for Oman numbers
        private const int SECONDS_MULTIPLIER = 60;
        private const string SPACE = " ";
        private const int PASSWORD_MIN_LENGTH = 6;
        private const int PASSWORD_MAX_LENGTH = 14;
        private const int VOUCHER_PIN_MIN_LENGTH = 9;
        private const int VOUCHER_PIN_MAX_LENGTH = 18;
        private int DESCRIPTION_LENGTH = 500;
        private const int DEST_PHONE_LENGTH = 8;
        private const int REFILL_PIN_LENGTH = 4;
        private string CRMValidResult = ConfigurationManager.AppSettings["CRMValidResult"];
        private string CounterIdOutOffBundleCreditLimit = ConfigurationManager.AppSettings["CounterIdOutOffBundleCreditLimit"];
        private string CounterIdBaseCreditLimit = ConfigurationManager.AppSettings["CounterIdBaseCreditLimit"];
        private string CounterIdRemainingData = ConfigurationManager.AppSettings["CounterIdRemainingData"];
        private string CounterIdRemainingOFFNetMinutes = ConfigurationManager.AppSettings["CounterIdRemainingOFFNetMinutes"];
        private string CounterIdRemainingOFFNetSMS = ConfigurationManager.AppSettings["CounterIdRemainingOFFNetSMS"];
        private string CounterIdRemainingOnNetMinutes = ConfigurationManager.AppSettings["CounterIdRemainingOnNetMinutes"];
        private string CounterIdRemainingOnNetSMS = ConfigurationManager.AppSettings["CounterIdRemainingOnNetSMS"];
        private string StandardKey = ConfigurationManager.AppSettings["StandardKey"];
        private string PremiumKey = ConfigurationManager.AppSettings["PremiumKey"];
        private double PrepaidUsageThreshold = Convert.ToDouble(ConfigurationManager.AppSettings["PrepaidUsageThreshold"]);

        private ResponseResult Result;
        private ValidationMsg validationMsg;


        public CustomerDetailOperation(WCF.Validation.Engine.ModelState ModelState)
            : base(ModelState)
        {
            Result = new ResponseResult();
            validationMsg = new ValidationMsg();
        }
        internal UserProfileData GetUserProfileData()
        {

            UserProfileData userProfileData = new UserProfileData();
            if (IsLogin())
            {
                userProfileData = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.FillUserProfileData();

                if (userProfileData == null)
                {
                    userProfileData.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    
                }

                userProfileData.Response = validationMsg[ResponseCode.Success].Result;
             
            }
            else
            {
                userProfileData.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                
            }
            return userProfileData;
        }

        internal UserAcountData GetUserBalance()
        {
            validationContant cont = new validationContant(ResponseCode.LpNoDataFound);
            UserAcountData accountData = new UserAcountData();
            eSubscriptionType subscriptionType = eSubscriptionType.Prepaid;
            if (IsLogin())
            {
                var subData = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetSubscribtionData(ClientContext.Instance["MSISDN"].ToString());
                DateTime accountExpiaryDate = subData.expiry_date;//LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetAccountExpiryDate(ClientContext.Instance["MSISDN"].ToString());
                //var objAccountBalResponse = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetUserAccountData(ClientContext.Instance["MSISDN"].ToString());
                if (subData.subscriptiontype.ToLower().Contains("prepaid"))
                    subscriptionType = eSubscriptionType.Prepaid;

                else if (subData.subscriptiontype.ToLower().Contains("postpaid"))
                    subscriptionType = eSubscriptionType.Postpaid;

                //var subscriptionType = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetSubscriptionType(CountrtyCode + ClientContext.Instance["MSISDN"].ToString());
                var objAccountCounterResponse =
                    LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetRemainingFreeMinutesAndSms(ClientContext.Instance["MSISDN"].ToString(), subscriptionType);

                
              
                if (subscriptionType == eSubscriptionType.Prepaid)
                {
                    //var objAccountData = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetAccountData(ClientContext.Instance["MSISDN"].ToString());

                    //if (objAccountBandles != null)
                    //{
                    //    accountData.OriginalData = objAccountBandles.OriginalData != null ?
                    //        NobillCustomerDetails.FormatBytes(long.Parse(objAccountBandles.OriginalData)) :
                    //        objAccountBandles.OriginalData;

                    //    accountData.RemainingData = objAccountBandles.RemainingData != null ?
                    //        NobillCustomerDetails.FormatBytes(long.Parse(objAccountBandles.RemainingData)) :
                    //        objAccountBandles.RemainingData;

                    //    accountData.OriginalSMS = objAccountBandles.OriginalSMS;
                    //    accountData.RemainingSMS = objAccountBandles.RemainingSMS;
                    //}

                    accountData.OriginalData = NobillCustomerDetails.FormatBytes(long.Parse(objAccountCounterResponse.OriginalData));
                    accountData.OriginalSMS = objAccountCounterResponse.OriginalSMS;
                    accountData.RemainingSMS = objAccountCounterResponse.RemainingSMS;
                    accountData.RemainingData = NobillCustomerDetails.FormatBytes(long.Parse(objAccountCounterResponse.RemainingData));
                    accountData.Remainingbalance = objAccountCounterResponse.RemainingBalance;
                    accountData.OriginalRoaming = NobillCustomerDetails.FormatBytes(long.Parse(objAccountCounterResponse.OriginalRoaming));
                    accountData.RemainingRoaming = NobillCustomerDetails.FormatBytes(long.Parse(objAccountCounterResponse.RemainingRoaming));
                    accountData.FreeMinutes = string.Empty; //objAccountCounterResponse.RemainingFreeMinutes;
                    accountData.FreeSMS = string.Empty; //objAccountCounterResponse.RemainingFreeSms;

                       // accountData.Remainingbalance =NumberFormatter.RoundOffTo3PlacesAfterDecimalPoint(decimal.Parse(objAccountData.Balance),2);
                      
                       // accountData.HasCrossed30SarThreeshold = CustomerDetails.HasCrossed30SarThreeshold(ClientContext.Instance["MSISDN"].ToString());
                        accountData.IsPrepaidOfferThresholdCrossed = Convert.ToDouble(objAccountCounterResponse.TackingUsage) >= PrepaidUsageThreshold ? true : false;
                        accountData.LeftAmountToReachTheThreshold = accountData.IsPrepaidOfferThresholdCrossed ? "0" : (PrepaidUsageThreshold - Convert.ToDouble(objAccountCounterResponse.TackingUsage)).ToString();
                        accountData.Currancy = SR;//objAccountData.BalanceCurrency;
                        accountData.ExpiryDate = String.Format("{0:dd-MM-yyyy}", accountExpiaryDate);
                        
                        accountData.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return accountData;
                    



                }
                else if (subscriptionType == eSubscriptionType.Postpaid)
                {
                    if (objAccountCounterResponse != null)
                    {
                        var objAccountData = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetAccountData(ClientContext.Instance["MSISDN"].ToString());
                        if (objAccountData != null)
                        {
                            accountData.Currancy = objAccountData.BalanceCurrency;
                            accountData.Remainingbalance = accountData.Remainingbalance = NumberFormatter.RoundOffTo3PlacesAfterDecimalPoint(decimal.Parse(objAccountData.Balance), 2);
                            accountData.FreeMinutes = objAccountCounterResponse.RemainingFreeMinutes;
                            accountData.RemainingSMS = objAccountCounterResponse.RemainingSMS;
                            accountData.FreeSMS = objAccountCounterResponse.RemainingFreeSms;
                            accountData.RemainingData =
                                objAccountCounterResponse.RemainingData.Replace("minutes", "")
                                    .Replace("Minutes", "")
                                 .Replace(SR.ToUpper(), "")
                                .Replace(SR.ToLower(), "")
                                    .PadLeft(2, '0');
                            accountData.ExpiryDate = String.Format("{0:dd-MM-yyyy}", accountExpiaryDate);


                            accountData = accountData;
                            accountData.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                            return accountData;
                        }

                    }
                }
                else
                    accountData.Response = validationMsg[ResponseCode.FAILED].Result;

            }
            else
            {

                accountData.Response = validationMsg[ResponseCode.CallloginFirst].Result;

                return accountData;

            }
            accountData.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return accountData;
        }

        internal UserAcountDataForPostPaid GetUserBalancePostPaid()
        {

             int SecondsToMin = 60;
             int result = -1;
             string MonthlyFees = string.Empty;

            UserAcountDataForPostPaid AcountData = new UserAcountDataForPostPaid();
         
            if (IsLogin())
            {
                var subscriptionType = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetSubscriptionType(CountrtyCode + ClientContext.Instance["MSISDN"].ToString());
                var counters = CustomerDetails.GetUserBalancePostPaid(ClientContext.Instance["MSISDN"].ToString());
                if (subscriptionType == eSubscriptionType.Postpaid)
                {
                    if (counters != null)
                    {
  
                        AcountData.DueAmount = string.Empty;
                        AcountData.BillSavaingSoFar = string.Empty;

                        LP.WSC.BusinessLogic.Modules.CreditManagement.CreditManagement CreditManagement = new BusinessLogic.Modules.CreditManagement.CreditManagement();
                        try
                        {
                            
                            string CRM_Value=string.Empty;
                           string value= CreditManagement.YouSave(ClientContext.Instance["MSISDN"].ToString(),out  CRM_Value).SavedAmount;
                           if (CRM_Value == CRMValidResult)
                               AcountData.BillSavaingSoFar = value;
                           else
                               AcountData.BillSavaingSoFar = string.Empty;


                        }
                        catch (Exception ex)
                        {
                               AcountData.BillSavaingSoFar = string.Empty;
                               LP.Core.Utilities.Logging.LPLogger.Error(ex);
                        }
       
                        DateTime nextMonth = DateTime.Now.AddMonths(1);
                        DateTime dueDate = new DateTime(nextMonth.Year, nextMonth.Month, 1);

                        AcountData.DueDate = string.Format("{0}/{1}/{2}", dueDate.Day, dueDate.Month, dueDate.Year);


                        AcountData.DaysUntilYourNextBillIsDue = (dueDate.Subtract(DateTime.Now)).Days.ToString();


                        var creditManagement = new CreditManagement();
                        Tuple<string, int> errormessageAndCrmlodId;
                        var Result = creditManagement.GetBillingPaymentDetail(ClientContext.Instance["MSISDN"], out errormessageAndCrmlodId);
                        if(Result !=null && Result.Results !=null && Result.Results.TotalDueAmount !=null)
                        AcountData.DueAmount = Result.Results.TotalDueAmount.ToString();
                    
                        AcountData.OutOffBundleCreditLimit =
                            counters.FirstOrDefault(x => x.ID == CounterIdOutOffBundleCreditLimit) != null ?
                            (counters.FirstOrDefault(x => x.ID == CounterIdOutOffBundleCreditLimit).CounterValue).Trim()
                            : "";

                        string RomaningData =
                            counters.FirstOrDefault(x => x.ID == CounterIdRemainingData) != null ?
                            (counters.FirstOrDefault(x => x.ID == CounterIdRemainingData).CounterValue).Trim()
                            :"";

                        AcountData.RemainingData =
                            !string.IsNullOrEmpty(RomaningData) ?
                            NobillCustomerDetails.FormatBytes(long.Parse(RomaningData)) 
                            : "";


                        var list = counters.Where(x => x.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.data && x.Name.ToLower().Contains("roaming")).ToList();

                        string RemainingRoaming = "0";
                        string OriginalRoaming = "0";

                        foreach (var item in list)
                        {
                            if (item.CounterValue != null)
                                OriginalRoaming = (Convert.ToInt64(OriginalRoaming) + Convert.ToInt64(item.initialBalance)).ToString();

                            if (item.CounterValue != null)
                                RemainingRoaming = (Convert.ToInt64(RemainingRoaming) + Convert.ToInt64(item.CounterValue)).ToString();
                        }


                        //string RemainingRoaming =
                        //   counters.FirstOrDefault(x => x.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.data && x.Name.ToLower().Contains("roaming")) != null ?
                        //   (counters.FirstOrDefault(x => x.Type == LP.WSC.BusinessLogic.VMNobillAPIs.CounterType.data && x.Name.ToLower().Contains("roaming")).CounterValue).Trim()
                        //   : "";

                        AcountData.RemainingRoaming =
                            !string.IsNullOrEmpty(RemainingRoaming) ?
                            NobillCustomerDetails.FormatBytes(long.Parse(RemainingRoaming))
                            : "";
                        AcountData.OriginalRoaming =
                           !string.IsNullOrEmpty(OriginalRoaming) ?
                           NobillCustomerDetails.FormatBytes(long.Parse(OriginalRoaming))
                           : "";

                        AcountData.RemainingOFFNetMinutes = 
                            counters.FirstOrDefault(x => x.ID == CounterIdRemainingOFFNetMinutes) != null ? 
                            (Convert.ToInt64(counters.FirstOrDefault(x => x.ID == CounterIdRemainingOFFNetMinutes).CounterValue.Trim()) / SecondsToMin ).ToString() 
                            : "";

                        AcountData.RemainingOFFNetSMS =
                            counters.FirstOrDefault(x => x.ID == CounterIdRemainingOFFNetSMS) != null ?
                            (counters.FirstOrDefault(x => x.ID == CounterIdRemainingOFFNetSMS).CounterValue).Trim() 
                            :"";

                        AcountData.RemainingOnNetMinutes =
                            counters.FirstOrDefault(x => x.ID == CounterIdRemainingOnNetMinutes) !=null ? 
                            (Convert.ToInt64(counters.FirstOrDefault(x => x.ID == CounterIdRemainingOnNetMinutes).CounterValue.Trim()) / SecondsToMin ).ToString()
                            : "";

                        AcountData.RemainingOnNetSMS = 
                            counters.FirstOrDefault(x => x.ID == CounterIdRemainingOnNetSMS) !=null ? 
                            (counters.FirstOrDefault(x => x.ID == CounterIdRemainingOnNetSMS).CounterValue).Trim() 
                            : "";

                        bool IsStandard = NobillCustomerDetails.GetListCustomerServicesData(CountrtyCode + ClientContext.Instance["MSISDN"].ToString(), StandardKey, out result); // Check If Standerd
                        AcountData.SubscriptionType = (IsStandard == true ? "Standard " : "Premium ")+ subscriptionType.ToString();

                       string BaseLimit =  counters.FirstOrDefault(x => x.ID == CounterIdBaseCreditLimit) != null ?
                            (counters.FirstOrDefault(x => x.ID == CounterIdBaseCreditLimit).CounterValue).Trim()
                            : "0";

                        AcountData.CreditLimit = (Convert.ToDecimal(IsStandard == true ? 50 : 100) + Convert.ToDecimal(BaseLimit)).ToString();
                            
                           
                        using (WSCEntities context = new WSCEntities())
                        {
                            SubscripthionPlan SubscripthionPlanObj = new SubscripthionPlan();
                            if (IsStandard == true && result == 0)
                            {
                                SubscripthionPlanObj = context.SubscripthionPlan.FirstOrDefault(x => x.SubscriptionType == StandardKey);
                                if (SubscripthionPlanObj != null)
                                {
                                    AcountData.OriginalOnNetFreeMinutes = SubscripthionPlanObj.OnNetMinutes;
                                    AcountData.OriginalOFFNetFreeMinutes = SubscripthionPlanObj.OFFNetMinutes;
                                    AcountData.OriginalOnNetFreeSMS = SubscripthionPlanObj.OnNetSMS;
                                    AcountData.OriginalOFFNetFreeSMS = SubscripthionPlanObj.OFFNetSMS;
                                    AcountData.OriginalData = SubscripthionPlanObj.Data;
                                    AcountData.MonthlyFees = SubscripthionPlanObj.MonthlyFees;
                                }
                                else
                                {
                                    AcountData.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                                    return AcountData;
                                }
                            }
                            else if (IsStandard == false && result == 0)
                            {
                                SubscripthionPlanObj = context.SubscripthionPlan.FirstOrDefault(x => x.SubscriptionType == PremiumKey);
                                if (SubscripthionPlanObj != null)
                                {
                                    AcountData.OriginalOnNetFreeMinutes = SubscripthionPlanObj.OnNetMinutes;
                                    AcountData.OriginalOFFNetFreeMinutes = SubscripthionPlanObj.OFFNetMinutes;
                                    AcountData.OriginalOnNetFreeSMS = SubscripthionPlanObj.OnNetSMS;
                                    AcountData.OriginalOFFNetFreeSMS = SubscripthionPlanObj.OFFNetSMS;
                                    AcountData.OriginalData = SubscripthionPlanObj.Data;
                                    AcountData.MonthlyFees= SubscripthionPlanObj.MonthlyFees;
                                }
                                else
                                {
                                    AcountData.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                                    return AcountData;
                                }
                            }
                            else
                            {
                                AcountData.Response = validationMsg[ResponseCode.Failure].Result;
                                return AcountData;
                            }
                        }
 
                        AcountData.Response = validationMsg[ResponseCode.Success].Result;
                        return AcountData;
                    }
                    else
                    {
                        AcountData.Response = validationMsg[ResponseCode.Failure].Result;
                        return AcountData;
                    }
                }
                else
                {
                AcountData.Response = validationMsg[ResponseCode.SubscriptionNotFound].Result;
                return AcountData;
                }
             }
                
            
            else
            {
                AcountData.Response = validationMsg[ResponseCode.CallloginFirst].Result;

                return AcountData;
            }
        }

        internal booleanResult UpdateUserProfilePromotion(bool IsEmail, bool IsSMS)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {

                var request = new WSUserProfileUpdateRequest();
                bool updateUserProfile = false;
                UserProfileData userProfileData = null;
                int result = 0;

                //  if (string.IsNullOrWhiteSpace(acceptPromotionVia))
                // return validationMsg[ResponseCode.AcceptPromotionViaNotSelected].Result;
                #region UserProfilePromotion
                if (IsSMS)
                {
                    try
                    {
                        request.UpdateAcceptPromotionalSMS = true;
                        request.AcceptPromotionalSMS = eAcceptPromotionalSMS.yes;
                        updateUserProfile = true;
                        WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                        string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                        int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                        response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                          int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId , out result);
                        //   return validationMsg[ResponseCode.Success].Result;
                    }
                    catch
                    {
                       Result.Response = validationMsg[ResponseCode.UserProfilePromoSMSUpdateErr].Result;
                       Result.result = false;
                    }
                }
                else
                {
                    try
                    {
                        request.UpdateAcceptPromotionalSMS = true;
                        request.AcceptPromotionalSMS = eAcceptPromotionalSMS.no;
                        updateUserProfile = true;
                        WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                        string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                        int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                        response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                          int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId, out result);
                        //return validationMsg[ResponseCode.Success].Result;
                    }
                    catch
                    {
                        Result.Response = validationMsg[ResponseCode.UserProfilePromoSMSUpdateErr].Result;
                        Result.result = false;
                    }
                }

                if (IsEmail)
                {

                    try
                    {
                        request.UpdateAcceptPromotionalEmail = true;
                        request.AcceptPromotionalEmail = eAcceptPromotionalEmail.yes;
                        updateUserProfile = true;
                        WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                        string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                        int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                        response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                          int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId, out result);
                        //     return validationMsg[ResponseCode.Success].Result;
                    }
                    catch
                    {
                        Result.Response =  validationMsg[ResponseCode.UserProfilePromoEmailUpdateErr].Result;
                        Result.result = false;
                    }
                }
                else
                {
                    try
                    {
                        request.UpdateAcceptPromotionalEmail = true;
                        request.AcceptPromotionalEmail = eAcceptPromotionalEmail.no;
                        updateUserProfile = true;
                        WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                        string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                        int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                        response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                          int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId , out result);
                        //   return validationMsg[ResponseCode.Success].Result;
                    }
                    catch
                    {
                        Result.Response = validationMsg[ResponseCode.UserProfilePromoEmailUpdateErr].Result;
                        Result.result = false;
                    }

                }
                #endregion
                if (result == 0)
                {
                    Result.Response = validationMsg[ResponseCode.Success].Result;
                    Result.result = true;
                }
                else if (result == 76)
                {
                    Result.Response = validationMsg[ResponseCode.UnknownErrorFromNobil].Result;
                    Result.result = false;
                }
                else if (result == 77)
                {
                    Result.Response = validationMsg[ResponseCode.PROPERTY_TYPE_NOT_FOUND_FROM_NOBIL].Result;
                    Result.result = false;
                }
                else
                {
                    Result.Response = validationMsg[ResponseCode.FAILED].Result;
                    Result.result = false;
                }

            }
            else
            {
                Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;//.GenaratResultFormat();
                Result.result = false;
            }
            return Result;

        }
        internal booleanResult UpdateUserProfileSmsSpokenLang(string SMSLang, string spokenLan)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                SMSLang = SMSLang.ToLower();
                spokenLan = spokenLan.ToLower();
                int result = 0;

                if ((SMSLang != "arabic" && SMSLang != "english") || (spokenLan != "arabic" && spokenLan != "english"))
                {
                    Result.Response =  validationMsg[ResponseCode.preferredlanguageAR_EN].Result;
                    Result.result = false;
                }
                else
                {
                    var request = new WSUserProfileUpdateRequest();
                    bool updateUserProfile = false;
                    UserProfileData userProfileData = null;



                    if (string.IsNullOrWhiteSpace(spokenLan) && string.IsNullOrWhiteSpace(SMSLang))
                    {
                        Result.Response = validationMsg[ResponseCode.LocalSpokenLangNotSelected].Result;
                        Result.result = false;
                    }
                    else
                    {
                        if (spokenLan.ToLower() == "arabic" && SMSLang.ToLower() == "arabic")
                        {

                            request.UpdateSpokenLanguage = true;
                            request.UpdateMessagingLanguagePreference = true;
                            request.SpokenLanguage = eLanguage.ARABIC;
                            request.MessagingLanguagePreference = eLanguage.ARABIC;
                        }
                        else if (spokenLan.ToLower() == "english" && SMSLang.ToLower() == "english")
                        {

                            request.UpdateSpokenLanguage = true;
                            request.UpdateMessagingLanguagePreference = true;
                            request.SpokenLanguage = eLanguage.ENGLISH;
                            request.MessagingLanguagePreference = eLanguage.ENGLISH;

                        }
                        else if (spokenLan.ToLower() == "arabic" && SMSLang.ToLower() == "english")
                        {

                            request.UpdateSpokenLanguage = true;
                            request.UpdateMessagingLanguagePreference = true;
                            request.SpokenLanguage = eLanguage.ARABIC;
                            request.MessagingLanguagePreference = eLanguage.ENGLISH;
                        }
                        else if (spokenLan.ToLower() == "english" && SMSLang.ToLower() == "arabic")
                        {

                            request.UpdateSpokenLanguage = true;
                            request.UpdateMessagingLanguagePreference = true;
                            request.SpokenLanguage = eLanguage.ENGLISH;
                            request.MessagingLanguagePreference = eLanguage.ARABIC;
                        }
                        updateUserProfile = true;
                        WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                        string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                        int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                        response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                          int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId , out result);
                        if (result == 0)
                        {
                            Result.Response = validationMsg[ResponseCode.Success].Result;
                            Result.result = true;
                        }
                        else if (result == 74)
                        {
                            Result.Response = validationMsg[ResponseCode.UnknownErrorFromNobil].Result;
                            Result.result = false;
                        }
                        else if (result == 75)
                        {
                            Result.Response = validationMsg[ResponseCode.PHONE_NUMBER_NOT_FOUND_FROM_NOBIL].Result;
                            Result.result = false;
                        }
                        else
                        {
                            Result.Response = validationMsg[ResponseCode.FAILED].Result;
                            Result.result = false;
                        }

                    }

                }
            }
            else
            {
                Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                Result.result = false;
            }
            return Result;
        }
        internal booleanResult UpdateUserProfilePassword(string oldPassword, string newPassword)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                if (!WSCExtensions.ValidPassword(newPassword))
                {
                    Result.Response = validationMsg[ResponseCode.NewPasswordInvalid].Result;
                    Result.result = false;
                    return Result;
                }
                if (oldPassword == newPassword)
                {
                    Result.Response = validationMsg[ResponseCode.OldPasswordCantBeTheSameResultWithNewPassword].Result;
                    Result.result = false;
                    return Result;
                }
                else
                {
                //var request = new WSUserProfileUpdateRequest();

                SecurityManagement securityObj = new SecurityManagement();
                //UserProfileData userProfileData = new UserProfileData();
                //userProfileData = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.FillUserProfileData();
                #region UserProfilePassword


                //request.UpdateWSCAccountPassword = true;
                //request.WSCAccountPassword = newPassword;
                //updateUserProfile = true;
                SecurityManagement SecurityManagement = new SecurityManagement();
                bool UserPasswordUpdated = SecurityManagement.UpdateUserPassword(newPassword, oldPassword);
                if (UserPasswordUpdated)
                {
                    Result.Response = validationMsg[ResponseCode.Success].Result;
                    Result.result = true;
                }
                else
                {
                    Result.Response = validationMsg[ResponseCode.OldPasswordMismatch].Result;
                    Result.result = false;
                }

                #endregion
            }
            }
            else
            {
                Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;//.GenaratResultFormat();
                Result.result = false;
            }
            return Result;
        }
        internal booleanResult UpdateUserProfilrAirtimeTransferPassword(string userPreferenceOldPassword, string userPreferenceNewPassword)
        {
            
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {

                int result = 0;
                var request = new WSUserProfileUpdateRequest();
                bool updateUserProfile = false;
                UserProfileData userProfileData = new UserProfileData();
                if (userPreferenceOldPassword == userPreferenceNewPassword)
                {
                    Result.Response = validationMsg[ResponseCode.OldPasswordCantBeTheSameResultWithNewPassword].Result;
                    Result.result = false;
                }
                
                else
                {
                    const string pattern = @"^\d{4}$"; // This Means The Paasword Must be 4 Digets Only 
                    var match = Regex.Match(userPreferenceNewPassword, pattern);
                    if (!match.Success)
                    {
                          Result.Response = validationMsg[ResponseCode.NewPasswordFormatInvalid].Result;
                          Result.result = false;
                    }
                    else 
                    {

                    if (userPreferenceOldPassword.Length != 4 || userPreferenceNewPassword.Length != 4)
                    {
                          Result.Response = validationMsg[ResponseCode.TheLengthOfYourPasswordShouldBeOnlyFourDigits].Result;
                          Result.result = false;
                    }
                    else 
                    {


                    userProfileData = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.FillUserProfileData();
                    if ((userProfileData.CreditTransferPassword ?? "0000") == userPreferenceOldPassword)
                    {

                        if (string.IsNullOrWhiteSpace(userPreferenceNewPassword))
                        {

                              Result.Response = validationMsg[ResponseCode.RefillPinEmpty].Result;
                              Result.result = false;

                        }

                        else
                        {

                            request.UpdateCreditTransferPassword = true;
                            request.CreditTransferPassword = userPreferenceNewPassword;
                            updateUserProfile = true;

                            WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                            string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                            int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));
                            response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                              int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId, out result);
                            if (result == 72)
                            {
                                  Result.Response = validationMsg[ResponseCode.UnknownErrorFromNobil].Result;
                                  Result.result = false;
                            }
                            else if (result == 73)
                            {
                                  Result.Response = validationMsg[ResponseCode.SubscriptionNotFoundFromNobil].Result;
                                  Result.result = false;
                            }
                            else if (result == 0)
                            {
                                  Result.Response = validationMsg[ResponseCode.Success].Result;
                                  Result.result = true;
                            }
                            else
                            {
                                  Result.Response = validationMsg[ResponseCode.FAILED].Result;
                                  Result.result = false;
                            }



                        }
                    }
                    else
                    {
                          Result.Response = validationMsg[ResponseCode.RefillPinMismatch].Result;
                          Result.result = false;
                    }
                }
                }
                }
            }
            else
            {
                  Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;//.GenaratResultFormat();
                  Result.result = false;
            }
            return Result;
        }
        internal booleanResult UpdateUserProfile(string userProfileAltPhone, string email)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                int result;
                UserProfileData userProfileData = null;
                bool TryUpdateAnyFeild = false;

                userProfileData = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.FillUserProfileData(true,false,false,false,false,false);

                if (userProfileData == null)
                {
                    Result.Response =  validationMsg[ResponseCode.LpGeneralerror].Result;
                    Result.result = false;

                }

                var request = new WSUserProfileUpdateRequest();
                bool updateUserProfile = false;


                #region emailaddress

                if (!string.IsNullOrWhiteSpace(email))
                {
                    if (email.Trim().ToUpper() != userProfileData.EmailAddress.ToUpper())
                    {
                        //if (string.IsNullOrWhiteSpace(email))
                        //{
                        //      Result.Response = validationMsg[ResponseCode.EmailAddressRequired].Result;
                        //    Result.result = false;
                        //}
                        //else 
                        if (!WSCExtensions.IsValidEmailAddress(email))
                        {
                            Result.Response = validationMsg[ResponseCode.EmailFormatInvalid].Result;
                            Result.result = false;
                        }
                        else
                        {

                            request.UpdateEmailAddress = true;
                            request.EmailAddress = email.Trim();
                            updateUserProfile = true;

                        }
                    }
                }
                #endregion

                #region AltPhone

                if (!string.IsNullOrWhiteSpace(userProfileAltPhone))
                {
                    if (userProfileAltPhone.Trim().ToUpper() != userProfileData.AlternatePhone.ToUpper())
                    {

                        //    Result.Response = validationMsg[ResponseCode.AltPhoneEmpty].Result;
                        //    Result.result = false;
                        //}
                        //else if (userProfileAltPhone.Trim().Length != USER_ID_LENGTH)
                        //{
                        //    Result.Response = validationMsg[ResponseCode.LoginIdLength].Result;
                        //    Result.result = false;
                        //}
                        //else
                        //{

                        request.UpdateAlternatePhone = true;
                        request.AlternatePhone = userProfileAltPhone.Trim();
                        updateUserProfile = true;

                        //}
                    }
                }

                #endregion AltPhone

                //#region firstName

                //if (firstName.Trim().ToUpper() != userProfileData.FirstName.ToUpper())
                //{
                //    TryUpdateAnyFeild = true;
                //    if (string.IsNullOrWhiteSpace(firstName))
                //    {
                //        return validationMsg[ResponseCode.FirstNameEmpty].Result;
                //    }
                //    else
                //    {

                //        request.UpdateFirstName = true;
                //        request.firstName = firstName.Trim();
                //        updateUserProfile = true;

                //    }
                //}


                //#endregion firstName
                //#region lastName

                //if (lastName.Trim().ToUpper() != userProfileData.LastName.ToUpper())
                //{
                //    TryUpdateAnyFeild = true;
                //    if (string.IsNullOrWhiteSpace(lastName))
                //    {
                //        return validationMsg[ResponseCode.LastNameEmpty].Result;

                //    }
                //    else
                //    {

                //        request.UpdateLastName = true;
                //        request.lastName = lastName.Trim();
                //        updateUserProfile = true;

                //    }
                //}


                //#endregion lastName

                //#region birthDate
                //DateTime bd;
                //DateTime Dt;

                //if (string.IsNullOrWhiteSpace(birthDate))
                //{
                //    return validationMsg[ResponseCode.IncorecctDateFormat].Result;
                //}
                //else
                //{
                //    try
                //    {
                //        bd = DateTime.ParseExact(birthDate, "yyyyMMdd", CultureInfo.InvariantCulture);
                //    }
                //    catch (Exception ex)
                //    {
                //        return validationMsg[ResponseCode.IncorecctDateFormat].Result;

                //    }

                //    if (userProfileData.BirthDate == null)
                //    {
                //        TryUpdateAnyFeild = true;
                //        request.UpdateBithDate = true;
                //        updateUserProfile = true;

                //    }
                //}

                //#endregion birthDate





                if (updateUserProfile)
                {
                    string message = "";
                    bool IsSuccess = true;
                    WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                    string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                    int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                    response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(ClientContext.Instance["MSISDN"],
                      int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId , out result);
                    if (response == null)
                        Result.Response = validationMsg[ResponseCode.Failure].Result;
                    Result.result = false;

                    if (request.UpdateEmailAddress)
                    {
                        if (response.EmailAddressUpdateResponse.IsEmailUpdated)
                        {
                 
                            message += "The Email Address is Updated,";

                        }
                        else
                        {
                            IsSuccess = false;
                            message += "The Email Address dose not Updated," + response.EmailAddressUpdateResponse.ErorrMassage + ",";

                        }
                    }

                    if (request.UpdateAlternatePhone)
                    {
                        if (response.AlternatePhoneUpdateResponse)
                        {

                            message += "The Alternate Phone is Updated,";

                        }
                        else
                        {
                            IsSuccess = false;
                            message += "The Alternate Phone dose not Updated,";

                        }
                    }


                    if (request.UpdateBithDate)
                    {
                        if (response.BirthDateUpdateResponse)
                        {

                            message += "The BirthDate is Updated,";

                        }
                        else
                        {
                            IsSuccess = false;
                            message += "The BirthDate dose not Updated,";


                        }
                    }
                    if (request.UpdateFirstName)
                    {
                        if (response.Name)
                        {

                            message += "The First Name is Updated,";

                        }
                        else
                        {
                            IsSuccess = false;
                            message += "The First Name dose not Updated,";

                        }
                    }

                    if (request.UpdateLastName)
                    {
                        if (response.Name)
                        {

                            message += "The Last Name is Updated,";

                        }
                        else
                        {
                            IsSuccess = false;
                            message += "The Last Name dose not Updated,";

                        }
                    }

                    booleanResult Msg = new booleanResult();

                    if (IsSuccess == false)
                    {
                        if (!response.EmailAddressUpdateResponse.IsEmailUpdated)
                        {
                            switch (response.EmailAddressUpdateResponse.ErorrMassage.ToUpper())
                            {
                                case "-1":
                                    {
                                        Msg.result = false;
                                        Msg.Response = validationMsg[ResponseCode.UnknownErrorFromNobil].Result;
                                        break;
                                    }
                                case "-2":
                                    {
                                        Msg.result = false;
                                        Msg.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                                        break;
                                    }
                                case "API325":
                                    {
                                        Msg.result = false;
                                        Msg.Response = validationMsg[ResponseCode.EmailUpdateFailedC].Result;
                                        break;
                                    }
                                case "API930":
                                    {
                                        Msg.result = false;
                                        Msg.Response = validationMsg[ResponseCode.IncorrectEmailFormat].Result;
                                        break;
                                    }
                                case "API026":
                                    {
                                        Msg.result = false;
                                        Msg.Response = validationMsg[ResponseCode.IncorrectPhoneNumberC].Result;
                                        break;
                                    }
                                default:
                                    {
                                        Msg.result = false;
                                        Msg.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                                        break;
                                    }
                            }
                        }
                        else
                        {
                            Msg.result = false;
                            Msg.Response = validationMsg[ResponseCode.FAILED].Result;
                        }

                    }
                    else
                    {
                        Msg.result = true;
                        Msg.Response = validationMsg[ResponseCode.Success].Result;
                        Msg.Response.SuccessMessage = message.TrimEnd(',') + ".";
                    }

                    return Msg;

                }
                else
                {
                    Result.Response = validationMsg[ResponseCode.UserProfileUpdateNoChg].Result;
                    Result.result = false;
                }
            }
            else
            {
                Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                Result.result = false;
            }
            return Result;

        }
        internal booleanResult UpdateMissedCallNotificationStatus(bool IsOn)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {

                var request = new WSUserProfileUpdateRequest();
                bool updateUserProfile = false;
                UserProfileData userProfileData = null;
                int result = 0;
                // if (string.IsNullOrWhiteSpace(IsOn))
                //      return validationMsg[ResponseCode.AcceptPromotionViaNotSelected].Result;

                try
                {
                    request.UpdateMissedCallNotificationStatus = true;
                    if (IsOn == true)
                    {
                        request.MissedCallNotificationStatus = eMissedCallNotification.On;
                    }
                    else if (IsOn == false)
                    {
                        request.MissedCallNotificationStatus = eMissedCallNotification.Off;
                    }
                    else
                    {
                        Result.Response =  validationMsg[ResponseCode.FAILED].Result;
                        Result.result = false;
                    }

                    updateUserProfile = true;
                    WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                    string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                    int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                    response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                      int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId , out result);
                    if (result == 0)
                    {
                       Result.Response  = validationMsg[ResponseCode.Success].Result;
                           Result.result = true;
                   
                    }
                    else if  (result == 71)
                    {
                        Result.Response  = validationMsg[ResponseCode.SubscriptionNotFoundFromNobil].Result;
                                Result.result = false;
                      
                    }
                    else if (result == 70)
                    {
                        Result.Response = validationMsg[ResponseCode.UnknownErrorFromNobil].Result;
                                Result.result = false;
           
                     
                    }
                    else
                    {
                   Result.Response  = validationMsg[ResponseCode.FAILED].Result;
                                Result.result = false;
                    
                    }
                }
                catch
                {
                     Result.Response = validationMsg[ResponseCode.FAILED].Result;
                            Result.result = false;
                }

            }


            else
            {
                 Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                        Result.result = false;
            }
            return Result;
        }

        internal booleanResult UpdateDirectoryListing(bool IsOn)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                int result = 0;
                var request = new WSUserProfileUpdateRequest();
                bool updateUserProfile = false;
                UserProfileData userProfileData = null;

                //if (string.IsNullOrWhiteSpace(IsOn))
                //    return validationMsg[ResponseCode.AcceptPromotionViaNotSelected].Result;
                try
                {
                    request.UpdateDirectoryListing = true;
                    if (IsOn == true)
                    {
                        request.IncludeInDirectoryListings = eDirectoryListing.yes;
                    }
                    else if (IsOn == false)
                    {
                        request.IncludeInDirectoryListings = eDirectoryListing.no;
                    }
                    else
                    {
                        Result.Response = validationMsg[ResponseCode.FAILED].Result;
                        Result.result = false;
                    }
                    // request.AcceptPromotionalEmail = eAcceptPromotionalEmail.no;
                    updateUserProfile = true;
                    WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                    string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                    int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                    response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                      int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId , out result);
                    if (result == 0)
                    {
                         Result.Response = validationMsg[ResponseCode.Success].Result;
                           Result.result = true;
                    }
                    else if (result == 78)
                    {
                         Result.Response = validationMsg[ResponseCode.UnknownErrorFromNobil].Result;
                           Result.result = false;
                    }
                    else if (result == 79)
                    {
                         Result.Response = validationMsg[ResponseCode.PROPERTY_TYPE_NOT_FOUND_FROM_NOBIL].Result;
                           Result.result = false;
                    }
                    else
                    {
                         Result.Response = validationMsg[ResponseCode.FAILED].Result;
                           Result.result = false;
                    }

                }
                catch (Exception e)
                {
                     Result.Response = validationMsg[ResponseCode.FAILED].Result;
                       Result.result = false;
                }

            }
            else
            {
                 Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                   Result.result = false;
            }
            return Result;
        }

        internal booleanResult UpdatePostCallBalance(bool IsOn, bool OnLowbalance)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                int result = 0;
                var request = new WSUserProfileUpdateRequest();
                bool updateUserProfile = false;
                UserProfileData userProfileData = null;
                var subscriptionType = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetSubscriptionType(CountrtyCode + ClientContext.Instance["MSISDN"].ToString());
            
                // if (string.IsNullOrWhiteSpace(IsOn))
                //      return validationMsg[ResponseCode.AcceptPromotionViaNotSelected].Result;
                try
                {
                    request.UpdateBalanceInformation = true;
                    if ((IsOn == true && OnLowbalance == true) || (IsOn == true && OnLowbalance == false))
                    {
                        request.BalanceInformation = eBalanceInfoNotification.AlwaysOn;
                    }
                    else if (IsOn == false && OnLowbalance == false)
                    {
                        request.BalanceInformation = eBalanceInfoNotification.Never;
                    }
                    else if (IsOn == false && OnLowbalance == true)
                    {
                        request.BalanceInformation = eBalanceInfoNotification.WhenBalanceLow;
                    }
                    else
                    {
                        Result.Response = validationMsg[ResponseCode.FAILED].Result;
                        Result.result = false;
                        return Result;
                    }
                    if (request.BalanceInformation == eBalanceInfoNotification.WhenBalanceLow)
                    {
                        if (subscriptionType == eSubscriptionType.Postpaid)
                        {
                              Result.Response = validationMsg[ResponseCode.YouCantAddThisServiceForPostPaidSubscription].Result;
                             Result.result = false;
                             return Result;
                        }
                    }
                        
                    updateUserProfile = true;
                    WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                    string ipAddress = WSCGetLocalMachineIpAddress.GetIpAddress();
                    int brandId = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BrandId"));

                    response = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ModifyUserProfileData(CountrtyCode + ClientContext.Instance["MSISDN"],
                      int.Parse(ClientContext.Instance["CustomerNumber"]), request, ipAddress, brandId, out result);
                    if (result == 0)
                    {
                          Result.Response = validationMsg[ResponseCode.Success].Result;
                         Result.result = true;
                    }
                    else if (result == 80)
                    {
                          Result.Response = validationMsg[ResponseCode.UnknownErrorFromNobil].Result;
                         Result.result = false;
                    }
                    else if (result == 81)
                    {
                          Result.Response = validationMsg[ResponseCode.SubscriptionNotFoundFromNobil].Result;
                         Result.result = false;
                    }
                    else 
                    {
                          Result.Response = validationMsg[ResponseCode.FAILED].Result;
                         Result.result = false;
                    }
                
                }
                catch
                {
                      Result.Response = validationMsg[ResponseCode.FAILED].Result;
                     Result.result = false;
                }
            }
            else
            {
                  Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                 Result.result = false;
            }
            return Result;
        }

        internal SubscriptionActivationStatusResponse GetSubscriptionActivationStatus()
        {
            string MSISDN = ClientContext.Instance["MSISDN"].ToString();
               SubscriptionActivationStatusResponse SubscriptionActivationStatusResponseObj = new SubscriptionActivationStatusResponse();
            if (IsLogin())
            {
                SubscriptionActivationStatusResponseObj = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.GetSubscriptionActivationStatus(MSISDN);

                if (SubscriptionActivationStatusResponseObj == null)
                {
                    SubscriptionActivationStatusResponseObj.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    
                }

                SubscriptionActivationStatusResponseObj.Response = validationMsg[ResponseCode.Success].Result;
             
            }
            else
            {
                SubscriptionActivationStatusResponseObj.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                
            }
            return SubscriptionActivationStatusResponseObj;
        }

        


        public booleanResult ActivateDeactivateRoaming() 
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                CustomerDetails CustomerDetailsObj = new CustomerDetails();
                CRMResponse CRMResponseObj = new CRMResponse();
                CRMResponseObj = CustomerDetailsObj.ActivateDeactivateRoaming();
                if (CRMResponseObj.ErrorCode == "0")
                {
                    Result.Response = validationMsg[ResponseCode.Success].Result;
                    Result.result = true;
                }
                else
                {
                      Result.Response  = validationMsg[ResponseCode.CRMGeneralError].Result;
                    Result.Response.ErrorMessage = CRMResponseObj.ErrorMessage;
                     Result.result  = false;
                }
            }
            else
            {
                   Result.result  = false;
                 Result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return Result;

        }

       
        public booleanResult AddTicket(string PhoneNo, string Summary, string Description, string Group_ID, string Priorty, string Status, string TicketType, string TicketCategory
            , string SubTicketCategory, string Attachment, string ContactPhone, string PendingFor, string UserName, string Password)

        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                CustomerDetails CustomerDetailsObj = new CustomerDetails();
                CRMResponse CRMResponseObj = new CRMResponse();
                CRMResponseObj = CustomerDetailsObj.AddTicket(PhoneNo, Summary, Description, Group_ID, Priorty, Status, TicketType, TicketCategory, SubTicketCategory, Attachment, ContactPhone, PendingFor, UserName, Password);

                if (CRMResponseObj.ErrorCode == CRMValidResult)
                {
                    Result.Response = validationMsg[ResponseCode.Success].Result;
                    Result.result = true;
                }
                else
                {
                      Result.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                      Result.Response.ErrorMessage = CRMResponseObj.ErrorMessage;
                        Result.result = false;
                }
            }
            else
            {
                
                  Result.Response  = validationMsg[ResponseCode.CallloginFirst].Result;
                    Result.result = false;
            }
            return Result;

        }

        internal booleanResult ReturnSuccess(params object[] param)
        {
            booleanResult Result = new booleanResult();
            Result.Response = validationMsg[ResponseCode.Success].Result;
            Result.result = true;
            return Result ; 
        }
    }

}

