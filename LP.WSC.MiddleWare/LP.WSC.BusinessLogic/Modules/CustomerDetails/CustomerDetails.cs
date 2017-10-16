using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Configuration;
using System.Linq;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessLogic.Modules.WSCExceptions;
using LP.WSC.BusinessLogic.VMNobillAPIs;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using LP.Utilities;


namespace LP.WSC.BusinessLogic.Modules.CustomerDetails
{
    public class CustomerDetails
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string SERVICE_CS_MISSED_CALL_ALERT = ConfigurationManager.AppSettings["SERVICE_CS_MISSED_CALL_ALERT"];
        private static string PROPERTY_ACCEPT_EMAIL = ConfigurationManager.AppSettings["PROPERTY_ACCEPT_EMAIL"];
        private static string PROPERTY_ACCEPT_SMS = ConfigurationManager.AppSettings["PROPERTY_ACCEPT_SMS"];
        private static string PROPERTY_DIRECTORY_LISTING = ConfigurationManager.AppSettings["PROPERTY_DIRECTORY_LISTING"];
        private static string SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE = ConfigurationManager.AppSettings["SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE"];
        private const string SPACE = " ";
        private static string TotalAllowedAttempts = ConfigurationManager.AppSettings["stringTotalAllowedAttempts"];
        private static string BlockingDuration = ConfigurationManager.AppSettings["BlockingDuration_in_min"];
        private static string SERVICE_CS_CREDIT_TRANSFER = ConfigurationManager.AppSettings["SERVICE_CS_CREDIT_TRANSFER"];
        private static string SERVICE_CS_CREDIT_TRANSFER_PIN = ConfigurationManager.AppSettings["SERVICE_CS_CREDIT_TRANSFER_PIN"];
        private static string SERVICE_CS_CREDIT_TRANSFER_MAX_AMOUNT = ConfigurationManager.AppSettings["SERVICE_CS_CREDIT_TRANSFER_MAX_AMOUNT"];

        private static string WebSelfCareWebServicesUserName = ConfigurationManager.AppSettings["WebSelfCareWebServicesUserName"];
        private static string WebSelfCareWebServicesPassword = ConfigurationManager.AppSettings["WebSelfCareWebServicesPassword"];
        private static string CS_VM_Prepaid_Onnet_Discounted = ConfigurationManager.AppSettings["CS_VM_Prepaid_Onnet_Discounted"];
        private static string CS_VM_Prepaid_Offnet_Discounted = ConfigurationManager.AppSettings["CS_VM_Prepaid_Offnet_Discounted"];

        public static bool HasCrossed30SarThreeshold(string msisdn)
        {

            msisdn = msisdn.StartsWith(COUNTRY_CODE) ? msisdn : COUNTRY_CODE + msisdn;
            int OutValue = -1;
            int OutValue2 = -1;

            bool val = NobillCustomerDetails.GetListCustomerServicesData(msisdn, CS_VM_Prepaid_Onnet_Discounted, out OutValue);
            bool val2 = NobillCustomerDetails.GetListCustomerServicesData(msisdn, CS_VM_Prepaid_Offnet_Discounted, out OutValue2);
            if ((val == true && OutValue == 0) || (val2 == true && OutValue2 == 0))
                return true;
            else
                return false;
        }


        public static UserProfileData FillUserProfileData(bool GetCustomerData = true, bool GetSubscribtionData = true, bool GetPropertyValue = true, bool GetCustomerServiceData = true, bool GetPUK = false, bool GetPostCallNotification = true, bool GetCreditTransferValue=false)
        {
            int customerNumber = int.Parse((ClientContext.Instance["CustomerNumber"] ?? "0"));
            var userProfileData = new UserProfileData();

            string MSISDN = ClientContext.Instance["MSISDN"].ToString();
            UserProfileData response = GetUserProfileData(MSISDN, ref customerNumber, GetCustomerData, GetSubscribtionData, GetPropertyValue, GetCustomerServiceData, GetPUK, GetPostCallNotification, GetCreditTransferValue);
            ClientContext.Instance.Add("CustomerNumber", customerNumber.ToString());
            if (response == null) return null;

            userProfileData = response;
            userProfileData.CreditTransferPassword = userProfileData.CreditTransferPassword != null ? userProfileData.CreditTransferPassword.ToString() : userProfileData.CreditTransferPassword;
            userProfileData.AcceptPromotionalSMS = userProfileData.eAcceptPromotionalSMS.ToString();
            userProfileData.AcceptPromotionalEmail = userProfileData.eAcceptPromotionalEmail.ToString();
            userProfileData.BalanceInformation = userProfileData.eBalanceInformation.ToString();
            userProfileData.IncludeInDirectoryListings = userProfileData.eIncludeInDirectoryListings.ToString();
            userProfileData.MessagingLanguagePreference = userProfileData.eMessagingLanguagePreference.ToString();
            userProfileData.SpokenLanguage = userProfileData.eSpokenLanguage.ToString();

            userProfileData.MissedCallNotificationStatus = userProfileData.eMissedCallNotificationStatus.ToString();
            userProfileData.Response = null;

            userProfileData.AlternatePhone = (response.AlternatePhone ?? "").Trim() != string.Empty
                ? response.AlternatePhone
                : string.Empty;

            userProfileData.FirstName = (response.FirstName ?? "").ToLower() != "unknown"
                ? response.FirstName
                : string.Empty;

            userProfileData.LastName = (response.LastName ?? "").ToLower() != "unKnown"
                ? response.LastName
                : string.Empty;

            userProfileData.BirthDate = Convert.ToDateTime(response.BirthDate) == DateTime.MinValue ? string.Empty : String.Format("{0:dd-MM-yyyy}", Convert.ToDateTime(response.BirthDate));

            return userProfileData;
        }

        public static AccountBalanceResponse GetUserAccountData(string msisdn)
        {
            AccountBalanceResponse objAccountBalResponse = new AccountBalanceResponse();

            try
            {
                int response;
                AccountData accountDetails = null;
                // Get the user's current account balance amount and currency from Nobill.                
                //objAccountBalResponse = SnapshotCommunicator.RetrieveAccountBalance(COUNTRY_CODE + msisdn);
                if (!msisdn.StartsWith(COUNTRY_CODE))
                    msisdn = COUNTRY_CODE + msisdn;
                response = Nobill.NobillCustomerDetails.GetAccountData(msisdn, out accountDetails);
                if (response == 0)
                {
                    objAccountBalResponse.Balance = Convert.ToDecimal(accountDetails.Balance);
                    objAccountBalResponse.Currency = accountDetails.BalanceCurrency;
                    objAccountBalResponse.ExpiryDate = GetAccountExpiryDate(msisdn);
                }
            }
            catch (NobillConnectionException e)
            {
                throw e;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return objAccountBalResponse;
        }

        public static DateTime GetAccountExpiryDate(string msisdn)
        {
            DateTime accountExpiarydate = DateTime.MinValue;
            try
            {
                if (!msisdn.StartsWith(COUNTRY_CODE))
                    msisdn = COUNTRY_CODE + msisdn;
                //accountExpiarydate = SnapshotCommunicator.GetAccountExpiryDate(COUNTRY_CODE + msisdn);
                int response;
                SubscribtionData subscribtionDetails = null;
                response = Nobill.NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
                accountExpiarydate = subscribtionDetails.expiry_date;
            }
            catch (NobillConnectionException e)
            {
                throw e;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return accountExpiarydate;
        }

        public static SubscribtionData GetSubscribtionData(string msisdn)
        {
            DateTime accountExpiarydate = DateTime.MinValue;
            SubscribtionData subscribtionDetails = null;
            try
            {
                if (!msisdn.StartsWith(COUNTRY_CODE))
                    msisdn = COUNTRY_CODE + msisdn;
                //accountExpiarydate = SnapshotCommunicator.GetAccountExpiryDate(COUNTRY_CODE + msisdn);
                int response;
              
                response = Nobill.NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
            }
            catch (NobillConnectionException e)
            {
                throw e;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return subscribtionDetails;
        }

        public static eSubscriptionType GetSubscriptionType(string MSISDN)
        {
            if (!MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = COUNTRY_CODE + MSISDN;

            SubscribtionData subscribtiondetails = null;
            int responseResult;
            responseResult = Nobill.NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtiondetails);
            if (subscribtiondetails.subscriptiontype.ToLower().Contains("prepaid"))
                return eSubscriptionType.Prepaid;

            else if (subscribtiondetails.subscriptiontype.ToLower().Contains("postpaid"))
            return eSubscriptionType.Postpaid;

            else
                return eSubscriptionType.None;
        }

        public static AccountData GetAccountData(string msisdn)
        {
            msisdn = (!msisdn.StartsWith(COUNTRY_CODE)) ? COUNTRY_CODE + msisdn : msisdn;
            AccountData objAccountData = null;
            Nobill.NobillCustomerDetails.GetAccountData(msisdn, out objAccountData);
            // send the required details back to the calling method
            return objAccountData;
        }

        public static UserProfileData GetUserProfileData(string msisdn, ref int customerNumber, bool GetCustomerData = true, bool GetSubscribtionData = true, bool GetPropertyValue = true, bool GetCustomerServiceData = true, bool GetPUK=false, bool GetPostCallNotification = true, bool GetCreditTransferValue = false)
        {
            UserProfileData objWSCUserProfileData = new UserProfileData();

            try
            {
                int result = -1;
                // Fetch user profile data from Nobill
                CustomerData customerDetails = null;
                SubscribtionData subscribtionDetails = null;
                PropertiesValues propertiersDetails = null;
                CustomerServiceData CustomerServicDetails = new CustomerServiceData();
                SIMData SIMDataDetails = null;

                #region GetCustomerData

                if (GetCustomerData)
                {
                    if (!msisdn.StartsWith(COUNTRY_CODE))
                        msisdn = COUNTRY_CODE + msisdn;
                    result = NobillCustomerDetails.GetCustomerData(msisdn, out customerDetails);
                    if (result == 0)
                    {
                        objWSCUserProfileData.EmailAddress = customerDetails.Email;
                        objWSCUserProfileData.AlternatePhone = customerDetails.HomePhone;
                        objWSCUserProfileData.FirstName = customerDetails.FirstName;
                        objWSCUserProfileData.LastName = customerDetails.LastName;
                        objWSCUserProfileData.BirthDate = customerDetails.BirthDate.ToShortDateString();
                     
                    }
                }

                #endregion GetCustomerData

                customerNumber = int.Parse(customerDetails.CustomerNum);
                if (customerNumber == -1)
                {
                    return objWSCUserProfileData;
                }

                #region GetSubscribtionData

                if (GetSubscribtionData)
                {
                    result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
                   
                    
                    if (result == 0)
                    {
                        objWSCUserProfileData.eMessagingLanguagePreference = eLanguage.ENGLISH;
                        objWSCUserProfileData.eSpokenLanguage = eLanguage.ENGLISH;

                        if (subscribtionDetails.locale == "en_GB")
                            objWSCUserProfileData.eMessagingLanguagePreference = eLanguage.ENGLISH;
                        else if (subscribtionDetails.locale == "ar")
                            objWSCUserProfileData.eMessagingLanguagePreference = eLanguage.ARABIC;
                        else
                            objWSCUserProfileData.eMessagingLanguagePreference = eLanguage.ENGLISH;

                        switch (subscribtionDetails.spoken_locale)
                        {
                            case "en_GB":
                                objWSCUserProfileData.eSpokenLanguage = eLanguage.ENGLISH;
                                break;

                            case "ar":
                                objWSCUserProfileData.eSpokenLanguage = eLanguage.ARABIC;
                                break;

                            case "ur":
                                objWSCUserProfileData.eSpokenLanguage = eLanguage.URDU;
                                break;

                            case "hi":
                                objWSCUserProfileData.eSpokenLanguage = eLanguage.HINDI;
                                break;

                            case "bn":
                                objWSCUserProfileData.eSpokenLanguage = eLanguage.BENGALI;
                                break;

                            case "ml":
                                objWSCUserProfileData.eSpokenLanguage = eLanguage.MALAYALAM;
                                break;

                            default:
                                objWSCUserProfileData.eMessagingLanguagePreference = eLanguage.ENGLISH;

                                break;
                        }
                       
                        //  responseResult = Nobill.NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtiondetails);
                        //if (subscribtionDetails.subscriptiontype.ToLower().Contains("prepaid"))
                        //{
                        //    objWSCUserProfileData.SubscriptionType = Enum.GetName(typeof(eSubscriptionType), eSubscriptionType.Prepaid);
                        //}
                        //else
                        //{
                        //    objWSCUserProfileData.SubscriptionType = Enum.GetName(typeof(eSubscriptionType), eSubscriptionType.Postpaid);
                        //}
                        if (Enum.GetName(typeof(VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(VMNobillAPIs.status), VMNobillAPIs.status.activeInUse))
                            objWSCUserProfileData.SubscriptionStatus = "Active" ;//Config
                        else
                        {
                           
                            objWSCUserProfileData.SubscriptionStatus ="InActive";//Config
                        }
                        objWSCUserProfileData.AccountNumber = subscribtionDetails.account_number;
                        

                    }
                }

                if (GetPostCallNotification)
                {
                    if(subscribtionDetails == null)
                        result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);

                    if (subscribtionDetails.send_post_call_balance == "false")
                    {
                        objWSCUserProfileData.eBalanceInformation = eBalanceInfoNotification.Never;
                    }
                    else if (subscribtionDetails.send_post_call_balance == "true")
                    {
                        objWSCUserProfileData.eBalanceInformation = eBalanceInfoNotification.AlwaysOn;
                    }

                    int returnValue = 0;

                    bool val = NobillCustomerDetails.GetListCustomerServicesData(msisdn, SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE, out returnValue);
                    if (returnValue == 0)
                    {
                        if (val)
                            objWSCUserProfileData.eBalanceInformation = eBalanceInfoNotification.WhenBalanceLow;
                    }
                }

                #endregion GetSubscribtionData

                #region GetPropertyValue

                string acceptEmailValue, AcceptSMSValue, DirectoryListingValue;
                if (GetPropertyValue)
                {
                    result = NobillCustomerDetails.GetPropertyValue(customerNumber.ToString(), PROPERTY_ACCEPT_EMAIL, out acceptEmailValue);
                    if (result == 0)
                    {
                        if (acceptEmailValue == "true")
                            objWSCUserProfileData.eAcceptPromotionalEmail = eAcceptPromotionalEmail.yes;
                        else
                            objWSCUserProfileData.eAcceptPromotionalEmail = eAcceptPromotionalEmail.no;
                    }
                    result = NobillCustomerDetails.GetPropertyValue(customerNumber.ToString(), PROPERTY_ACCEPT_SMS, out AcceptSMSValue);
                    if (result == 0)
                    {
                        if (AcceptSMSValue == "true")
                            objWSCUserProfileData.eAcceptPromotionalSMS = eAcceptPromotionalSMS.yes;
                        else
                            objWSCUserProfileData.eAcceptPromotionalSMS = eAcceptPromotionalSMS.no;
                    }
                    result = NobillCustomerDetails.GetPropertyValue(customerNumber.ToString(), PROPERTY_DIRECTORY_LISTING, out DirectoryListingValue);
                    if (result == 0)
                    {
                        if (DirectoryListingValue == "true")
                            objWSCUserProfileData.eIncludeInDirectoryListings = eDirectoryListing.yes;
                        else
                            objWSCUserProfileData.eIncludeInDirectoryListings = eDirectoryListing.no;
                    }
                }

                #endregion GetPropertyValue

                #region GetCustomerServiceData

                if (GetCustomerServiceData)
                {
                   

                    bool status;
                    int value;
                    status = NobillCustomerDetails.GetListCustomerServicesData(msisdn, SERVICE_CS_MISSED_CALL_ALERT, out value);
                    if (status)
                        objWSCUserProfileData.eMissedCallNotificationStatus = eMissedCallNotification.On;
                    else
                        objWSCUserProfileData.eMissedCallNotificationStatus = eMissedCallNotification.Off;
                }

                if (GetCreditTransferValue)
                {
                    string OldPassword = "";
                    CreditTransferItem item = new CreditTransferItem();
                    result = NobillCustomerDetails.GetCreditTransferValueByServiceName(msisdn, item, SERVICE_CS_CREDIT_TRANSFER, out OldPassword);
                    if (result == 0)
                    {
                        objWSCUserProfileData.CreditTransferPassword = OldPassword;
                        objWSCUserProfileData.MaximumCreditTransferAmount = Convert.ToDecimal(CustomerServicDetails.p_maxamount);
                    }
                }
               

                if (GetPUK)
                {
                    result = NobillCustomerDetails.GetSimeData(msisdn, out SIMDataDetails);
                    if (result == 0)
                    {
                        objWSCUserProfileData.PUK1Code = SIMDataDetails.puk1;
                    }
                }

                //SNOWITE
                //string Snowitepassword = string.Empty;
                //int? BuddyId = null;
                using (WSCEntities db = new WSCEntities())
                {
                    string MSISDN = msisdn;
                    if (msisdn.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = MSISDN.Remove(0, 3);
                    }

                    Registration reg = (db.Registration.Where(p => p.PrimaryMSISDN == MSISDN && p.IsActive == true)).FirstOrDefault();
                    
                    objWSCUserProfileData.AccountNumber = reg.AccountNumber;
                    //objWSCUserProfileData.BuddyId = reg.BuddyId;
                    //objWSCUserProfileData.SnowitePassword = reg.SnowitePassword;
                }
               
                #endregion GetCustomerServiceData
            }
            catch (NobillConnectionException e)
            {
                //throw e;
            }
            catch (Exception ex)
            {
                //throw ex;
            }

            // Send the data back to the calling method.
            return objWSCUserProfileData;
        }

        public static WSCMSISDNValidityResponse ValidateMSISDN(MSISDNValidity msisdnValidityRequest, CustomerData customerDetails, SubscribtionData customerSubscribtionData)
        {
            WSCMSISDNValidityResponse msisdnValidityResponse = new WSCMSISDNValidityResponse();
            try
            {
                //Onsite code 08-04-2009 - starts
                msisdnValidityResponse.Result = new StatusInformation();
                msisdnValidityResponse.Result.Status = StatusCode.Valid;
                //Onsite code 08-04-2009 - ends

                //CustomerData customerData = null;
                string msisdn = (!msisdnValidityRequest.MSISDN.StartsWith(COUNTRY_CODE)) ? COUNTRY_CODE + msisdnValidityRequest.MSISDN : msisdnValidityRequest.MSISDN;

                //int responseCode = NobillCustomerDetails.GetCustomerData(msisdn, out customerData);
                //SubscribtionData customerSubscribtionData = new SubscribtionData();
                //int responseCode1 = NobillCustomerDetails.GetSubscribtionData(msisdn, out  customerSubscribtionData);

                bool isValidMsisdn = false;
                //if (responseCode == 0)
                //{

                    if (customerDetails != null && customerSubscribtionData != null && customerSubscribtionData.subscriptiontype != null && customerSubscribtionData.subscriptiontype.ToLower().Contains(ConfigurationManager.AppSettings["SubscribtionType"].ToLower())) // Registered Virgin number
                    {

                        isValidMsisdn = true;

                    }

                    else // number is not registered in Virgin
                    {
                        isValidMsisdn = false;
                    }
                //}
                //else // number is not registered in Virgin
                //{
                //    isValidMsisdn = false;
                //}

                msisdnValidityResponse.MSISDN = msisdnValidityRequest.MSISDN;
                msisdnValidityResponse.NobillResponseCode = NobillResponseCode.OK;
                msisdnValidityResponse.Result.Status = StatusCode.Valid;
                if (isValidMsisdn)
                {
                    msisdnValidityResponse.NobillResponseCode = NobillResponseCode.OK;
                    msisdnValidityResponse.Result.Status = StatusCode.Valid;
                }
                else
                {
                    msisdnValidityResponse.Result.Status = StatusCode.Invalid;
                    msisdnValidityResponse.NobillResponseCode = (NobillResponseCode)Convert.ToInt32(customerDetails.response_code);
                }
            }
            catch (NobillConnectionException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return msisdnValidityResponse;
        }



        public static RegistrationValidationResponse ValidateMSISDN(string msisdn, string userIpAddress, int subscriptionBrandId, string subscriptionBrandName)
        {
            RegistrationValidationResponse response = new RegistrationValidationResponse();
            response.Result = new StatusInformation();
            response.Result.Status = StatusCode.Valid;

            try
            {
                // Check if the user is a registered Virgin user or not.
                // For a valid Virgin user, account data like Customer Number, DOB and e-mail address 
                // are populated in the Response object by the called function.
                // Attach the country code before calling the Nobill APIs
                //RegistrationValidationResponse objRegValResponse = new RegistrationValidationResponse();
                int result = 0;
                int responseResult = 0;
                bool subscrubted = false;
                SubscribtionData subscribtiondetails = null;
                responseResult = NobillCustomerDetails.GetSubscribtionData(COUNTRY_CODE + msisdn, out subscribtiondetails);
                if (responseResult == 0)
                {
                    subscrubted = true;
                }
                else
                {
                    response.NobillResponseCode = (NobillResponseCode)NobillResponseCode.Parse(typeof(NobillResponseCode), subscribtiondetails.response_code);
                }
                CustomerData customerDetails = null;

                result = NobillCustomerDetails.GetCustomerData(COUNTRY_CODE + msisdn, out customerDetails);
                if (result == 0)
                {
                    if (!subscrubted)
                    {
                        response.VirginUserStatus = StatusCode.InvalidVirginUser;
                    }
                    else
                    {
                        response.VirginUserStatus = StatusCode.ValidVirginUser;
                        response.NobillResponseCode = NobillResponseCode.OK;
                        response.CustomerNumber = Convert.ToInt32(customerDetails.CustomerNum);

                        response.DateOfBirth = Convert.ToDateTime(customerDetails.BirthDate);
                      //  Response.EMailAddress = customerDetails.Email;
                    }
                }
                else
                {
                    response = new RegistrationValidationResponse();
                    response.VirginUserStatus = StatusCode.InvalidVirginUser;
                    response.NobillResponseCode = (NobillResponseCode)NobillResponseCode.Parse(typeof(NobillResponseCode), customerDetails.response_code);
                }

                if (response.VirginUserStatus == StatusCode.ValidVirginUser)
                {
                    bool isVirginAccountActive;
                    // If registered Virgin user, check if the Virgin account is active or not.
                    int status1 = Convert.ToInt32(subscribtiondetails.status);
                    switch (status1)
                    {
                        case (int)NobillResponseCode.SUBSCRIPTION_DATA_STATUS_ACTIVE_IN_USE:
                        case (int)NobillResponseCode.SUBSCRIPTION_DATA_STATUS_ACTIVE_COOLING:
                        case (int)NobillResponseCode.SUBSCRIPTION_DATA_STATUS_ACTIVE_COLD:
                            isVirginAccountActive = true;
                            break;

                        default:
                            isVirginAccountActive = false;
                            break;
                    }

                    // Perform next validation checks only if the user's Virgin account is active.
                    if (isVirginAccountActive)
                    {
                        response.VirginAccountStatus = StatusCode.VirginAccountActive;

                        using (WSCEntities db = new WSCEntities())
                        {
                            response.PreRegistrationStatus.TotalAllowedAttempts = int.Parse(TotalAllowedAttempts);
                            response.PreRegistrationStatus.BlockingDuration = int.Parse(BlockingDuration);

                            var VMAccount = db.Registration.FirstOrDefault(z => z.PrimaryMSISDN == msisdn);
                            if (VMAccount == null)
                                response.WSCUserStatus = StatusCode.NotRegisteredInWSC;
                            else
                            {
                                var VMAccountStatus = VMAccount.RegistrationStatus.OrderByDescending(z => z.ID).FirstOrDefault();

                                if (VMAccountStatus.DateTime.Value.AddMinutes(15) <= DateTime.Now)
                                {
                                    db.RegistrationStatus.Remove(VMAccountStatus);
                                    response.WSCUserStatus = StatusCode.RegisteredInWSC;
                                }
                                else
                                {
                                    if (VMAccount.AcountStatus == (int)StatusCode.Blocked)
                                    {
                                        response.PreRegistrationStatus.NumberStatus = StatusCode.Blocked;
                                        response.PreRegistrationStatus.ReleaseTime = VMAccountStatus.DateTime.Value.AddMinutes(15);
                                    }
                                }
                            }
                        }
                    }
                    else // If user's Virgin account is not active
                        response.VirginAccountStatus = StatusCode.VirginAccountNotActive;
                }
                else // If user is not a registered Virgin user
                {
                    response.VirginUserStatus = StatusCode.InvalidVirginUser;
                }
            }
            catch (NobillConnectionException e)
            {
                throw e;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            // Return the registration validation Response object.
            return response;
        }

        public static AccountCounterResponse GetRemainingFreeMinutesAndSms(string msisdn, eSubscriptionType subscriptionType)
        {
            AccountCounterResponse objAccountCounterResponse = null;
            msisdn = msisdn.StartsWith(COUNTRY_CODE) ? msisdn : COUNTRY_CODE + msisdn;
            try
            {
                // Get the user's remaining free minutes and SMS from Nobill.                
                //objAccountCounterResponse = SnapshotCommunicator.GetRemainingFreeMinutesAndSms(COUNTRY_CODE + msisdn);
                Counter[] counterDetails = null;
                objAccountCounterResponse = Nobill.NobillCustomerDetails.GetRemainingFreeMinutesAndSms(msisdn, out counterDetails, subscriptionType);
            }
            catch (NobillConnectionException e)
            {
                throw e;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            // send the required details back to the calling method
            return objAccountCounterResponse;
        }


        public static AccountCounterResponse getRemainingDataAndSms(string msisdn)
        {
            AccountCounterResponse objAccountCounterResponse = new AccountCounterResponse();
            msisdn = msisdn.StartsWith(COUNTRY_CODE) ? msisdn : COUNTRY_CODE + msisdn;
            try
            {
                objAccountCounterResponse.RemainingData = "0";
                objAccountCounterResponse.OriginalData = "0";
                objAccountCounterResponse.RemainingSMS = "0";
                objAccountCounterResponse.OriginalSMS = "0"; 

                BundleManagement.BundleManagement BundleManagementObj = new BundleManagement.BundleManagement();
                var Response = BundleManagementObj.GetCurrentBundles(msisdn);

                var DataList = Response.Where(x => x.ServiceTypeid == (int)eBundlesServiceTypes.virginData).ToList();
                var SMSList = Response.Where(x => x.ServiceTypeid == (int)eBundlesServiceTypes.virginSMS).ToList();

               if (DataList !=null)
                foreach (var item in DataList)
                {
                    if(!string.IsNullOrEmpty(item.RemainingBalance))
                        objAccountCounterResponse.RemainingData = (Convert.ToInt64(objAccountCounterResponse.RemainingData) + Convert.ToInt64(item.RemainingBalance)).ToString();

                    if (!string.IsNullOrEmpty(item.InitialBalance))
                        objAccountCounterResponse.OriginalData = (Convert.ToInt64(objAccountCounterResponse.OriginalData) + Convert.ToInt64(item.InitialBalance)).ToString();
                }

               if (SMSList != null)
                foreach (var item in SMSList)
                {
                    if (!string.IsNullOrEmpty(item.RemainingBalance))
                        objAccountCounterResponse.RemainingSMS = (Convert.ToInt64(objAccountCounterResponse.RemainingSMS) + Convert.ToInt64(item.RemainingBalance)).ToString();

                    if (!string.IsNullOrEmpty(item.InitialBalance))
                        objAccountCounterResponse.OriginalSMS = (Convert.ToInt64(objAccountCounterResponse.OriginalSMS) + Convert.ToInt64(item.InitialBalance)).ToString();
                }
           
            }
            catch (NobillConnectionException e)
            {
                throw e;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            // send the required details back to the calling method
            return objAccountCounterResponse;
        }

        private static WSCPasswordChangeResponse ChangeWSCPassword(string msisdn, string newWSCPassword)
        {
            WSCPasswordChangeResponse passwordChangeResponse = new WSCPasswordChangeResponse();
            passwordChangeResponse.Result = new StatusInformation();
            return passwordChangeResponse;
        }

        public static WSUserProfileUpdateResponse ModifyUserProfileData(string msisdn,
                                                             int customerNumber,
                                                             WSUserProfileUpdateRequest request,
                                                             string ipAddress, int brandId, out int responseCode)
        {
            int NobilResponse = -1;
            responseCode = -1;
            WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();

            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }

            // Update User's profile data in Nobill.
            //     Response = UserProfileCommunicator.ModifyUserProfileData(COUNTRY_CODE + msisdn, customerNumber, request, brandId);
            // E-mail address
            //var creditManagement = new CreditManagement.CreditManagement();
            //if (creditManagement.IsMsisdnValidToRemoveCountryCode(msisdn, out msisdn, "ModifyUserProfileData"))
            //{
            //    responseCode = 23;
            //    return false;
            //}
            if (request.UpdateEmailAddress)
            {
                WSUserProfileUpdateEmail WSUserProfileUpdateEmailObj = new WSUserProfileUpdateEmail();
                bool nobillEmailUpdateResult = false;

                using (WSCEntities db = new WSCEntities())
                {
                    Registration RegistrationObj = new Registration();
                    response.EmailAddressUpdateResponse = WSUserProfileUpdateEmailObj; 
                    RegistrationObj = db.Registration.FirstOrDefault(x => x.PrimaryMSISDN == (msisdn.StartsWith(COUNTRY_CODE) ? msisdn.Remove(0, 3) : msisdn) && x.IsActive);
                    if (RegistrationObj != null)
                    {
                        RegistrationObj.Email = request.EmailAddress;
                     
                        response.CRMResponseUpdateEmail = UpdateEmail(request.EmailAddress, msisdn);
               

                        if (response.CRMResponseUpdateEmail.ErrorCode == "0")
                        {
                            WSUserProfileUpdateEmailObj.IsEmailUpdated = true;
                        }
                        else
                        {
                            response.EmailAddressUpdateResponse.ErorrMassage = response.CRMResponseUpdateEmail.ErrorCode;
                            WSUserProfileUpdateEmailObj.IsEmailUpdated = false;
                        }

                       if(WSUserProfileUpdateEmailObj.IsEmailUpdated) //if ESKA UPDATE NOBILL
                       nobillEmailUpdateResult = NobillCustomerDetails.ModifyUserProfileData(customerNumber.ToString(), VMNobillAPIs.ModifyCustomerData.email, request.EmailAddress);

                       if (nobillEmailUpdateResult) //if NOBILL UPDATE DB
                       {
                           db.SaveChanges();
                       }
                       else
                       {
                           response.EmailAddressUpdateResponse.IsEmailUpdated = false;
                           response.EmailAddressUpdateResponse.ErorrMassage = "-1";
                       }
                    }
                    else
                    {
                        response.EmailAddressUpdateResponse.ErorrMassage = "-2";
                        response.EmailAddressUpdateResponse.IsEmailUpdated = false;
                        WSUserProfileUpdateEmailObj.IsEmailUpdated = false;
                    }
                }
            }

            bool modifySubscription = false;

            // Alternate Phone
            if (request.UpdateAlternatePhone)
            {
                response.AlternatePhoneUpdateResponse = NobillCustomerDetails.ModifyUserProfileData(customerNumber.ToString(), VMNobillAPIs.ModifyCustomerData.homephone, request.AlternatePhone);
            }

            if (request.UpdateBithDate)
            {
                //   Response.BirthDateUpdateResponse = NobillCustomerDetails.ModifyUserProfileData(customerNumber.ToString(), VMNobillAPIs.ModifyCustomerData.birthdate, request.dateBirth.ToString("yyyy-MM-dd"));//UserProfile.ModifyUserProfileData(customerNumber.ToString(), APIsProxyCommunicator.NobillCalls.ModifyCustomerData.birthdate, request.dateBirth);
            }
            if (request.UpdateFirstName)
            {
                //   Response.Name = NobillCustomerDetails.ModifyUserProfileData(customerNumber.ToString(), VMNobillAPIs.ModifyCustomerData.firstname, request.firstName);
            }

            if (request.UpdateLastName)
            {
                //  Response.Name = NobillCustomerDetails.ModifyUserProfileData(customerNumber.ToString(), VMNobillAPIs.ModifyCustomerData.lastname, request.lastName);
            }

            VMNobillAPIs.SubscibtionPropertyValue locale = VMNobillAPIs.SubscibtionPropertyValue.en_GB;
            VMNobillAPIs.SubscibtionPropertyValue spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.ar;

            switch (request.MessagingLanguagePreference)
            {
                case eLanguage.ENGLISH:
                    if (brandId == 1)
                    {
                        locale = VMNobillAPIs.SubscibtionPropertyValue.en_GB; //en_GB
                    }
                    else if (brandId == 2)
                    {
                        locale = VMNobillAPIs.SubscibtionPropertyValue.en_GB; //en_GB
                    }
                    break;

                case eLanguage.ARABIC:
                    if (brandId == 1)
                    {
                        locale = VMNobillAPIs.SubscibtionPropertyValue.ar; //ar
                    }
                    else if (brandId == 2)
                    {
                        locale = VMNobillAPIs.SubscibtionPropertyValue.ar;//ar
                    }
                    break;
            }
            switch (request.SpokenLanguage)
            {
                case eLanguage.ENGLISH:
                    if (brandId == 1)
                    {
                        spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.en_GB; //en_GB
                    }
                    else if (brandId == 2)
                    {
                        spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.en_NZ; //en_NZ
                    }
                    break;

                case eLanguage.ARABIC:
                    if (brandId == 1)
                    {
                        spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.ar; //ar
                    }
                    else if (brandId == 2)
                    {
                        spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.ar_SA; //ar_SA
                    }
                    break;

                case eLanguage.HINDI:
                    spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.hi; //ar_SA
                    break;

                case eLanguage.URDU:
                    spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.ur; //ar_SA
                    break;

                case eLanguage.BENGALI:
                    spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.bn;
                    break;

                case eLanguage.MALAYALAM:
                    spokenLocale = VMNobillAPIs.SubscibtionPropertyValue.ml;
                    break;
            }

            // Messaging Language preference (English/Arabic)
            if (request.UpdateMessagingLanguagePreference)
            {
                //NobillCustomerDetails.ModifySubscription(msisdn, VMNobillAPIs.SubscribtionPropertyName.locale, locale);
                NobilResponse = NobillCustomerDetails.ModifySubscription(msisdn, VMNobillAPIs.SubscribtionPropertyName.locale, locale);
                switch (NobilResponse)
                {
                    case 0:
                        responseCode = 0;
                        response.MessagingLanguageUpdateResponse = NobillResponseCode.OK;
                        break;
                    case 3:
                        responseCode = 74;
                        response.MessagingLanguageUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                        break;
                    case 5:
                        responseCode = 75;
                        response.MessagingLanguageUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                        break;
                }
            }

            if (request.UpdateSpokenLanguage)
            {
                //Response.SpokenLanguageUpdateResponse = (NobillResponseCode)NobillCustomerDetails.ModifySubscription(msisdn, VMNobillAPIs.SubscribtionPropertyName.spokenlocale, spokenLocale);
                NobilResponse = NobillCustomerDetails.ModifySubscription(msisdn, VMNobillAPIs.SubscribtionPropertyName.spokenlocale, spokenLocale);
                switch (NobilResponse)
                {
                    case 0:
                        responseCode = 0;
                        response.SpokenLanguageUpdateResponse = NobillResponseCode.OK;
                        break;
                    case 3:
                        responseCode = 74;
                        response.SpokenLanguageUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                        break;
                    case 5:
                        responseCode = 75;
                        response.SpokenLanguageUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                        break;
                }
            }

            VMNobillAPIs.SubscibtionPropertyValue sendPostCallBalance = VMNobillAPIs.SubscibtionPropertyValue.yes;
            // Balance Information (Always on/When balance low/Never)
            if (request.UpdateBalanceInformation)
            {
                
                modifySubscription = true;

                if (request.BalanceInformation == eBalanceInfoNotification.Never || request.BalanceInformation == eBalanceInfoNotification.WhenBalanceLow)
                {
                    sendPostCallBalance = VMNobillAPIs.SubscibtionPropertyValue.no;
                }

                #region Create service "CS.Low_balance_warning_active" if BalanceInfo = "WhenBalanceLow", else Delete service if BalanceInfo = "Always On" or "Never"

                string requestURLToCreateOrDeleteService = string.Empty;
                if (request.BalanceInformation == eBalanceInfoNotification.WhenBalanceLow)
                {
                    //Response.BalanceInformationUpdateResponse = (NobillResponseCode)NobillCustomerDetails.AddCustomerService(msisdn, SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE);
                    //checked if the service NOT exist
                    int OutValue = -1;
                    bool val = NobillCustomerDetails.GetListCustomerServicesData(msisdn, SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE, out OutValue);
                    if (OutValue == 0 && val == false)
                    {
                        NobilResponse = NobillCustomerDetails.AddCustomerService(msisdn, SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE);
                        switch (NobilResponse)
                        {
                            case 0:
                                responseCode = 0;
                                response.BalanceInformationUpdateResponse = NobillResponseCode.OK;
                                break;
                            case 3:
                                responseCode = 80;
                                response.BalanceInformationUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                                break;
                            case 1:
                                responseCode = 81;
                                response.BalanceInformationUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                                break;
                        }
                    }
                    else
                    {
                        responseCode = 0;
                        response.BalanceInformationUpdateResponse = NobillResponseCode.OK;
                    }

                }
                else // if BalanceInformation = "Always On" or "Never", delete service "CS.Low_balance_warning_active"
                {
                    //Response.BalanceInformationUpdateResponse = (NobillResponseCode)NobillCustomerDetails.RemoveCustomerService(msisdn, SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE);
                    //checked if the service exist
                    int returnValue = -1;
                    bool val = NobillCustomerDetails.GetListCustomerServicesData(msisdn, SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE, out returnValue);
                    if (returnValue == 0 && val == true)
                    {

                        NobilResponse = NobillCustomerDetails.RemoveCustomerService(msisdn, SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE);
                        switch (NobilResponse)
                        {
                            case 0:
                                responseCode = 0;
                                response.BalanceInformationUpdateResponse = NobillResponseCode.OK;
                                break;
                            case 3:
                                responseCode = 80;
                                response.BalanceInformationUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                                break;
                            case 1:
                                responseCode = 81;
                                response.BalanceInformationUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                                break;
                        }
                    }
                    else
                    {
                        responseCode = 0;
                        response.BalanceInformationUpdateResponse = NobillResponseCode.OK;
                    }
                }

                #endregion Create service "CS.Low_balance_warning_active" if BalanceInfo = "WhenBalanceLow", else Delete service if BalanceInfo = "Always On" or "Never"
            }

            // call API modify_subscription to modify the post call balance info if the flag = true
            if (modifySubscription)
            {
                response.MessagingLanguageUpdateResponse = (NobillResponseCode)NobillCustomerDetails.ModifySubscription(msisdn, VMNobillAPIs.SubscribtionPropertyName.sendpostcallbalance, sendPostCallBalance);
            }

            // Accept Promotional email
            if (request.UpdateAcceptPromotionalEmail)
            {
                bool acceptEmailPropertyValue = false;
                switch (request.AcceptPromotionalEmail)
                {
                    case eAcceptPromotionalEmail.yes:
                        acceptEmailPropertyValue = true;
                        break;

                    case eAcceptPromotionalEmail.no:
                        acceptEmailPropertyValue = false;
                        break;
                }

                //Response.AcceptPromotionalEmailUpdateResponse = (NobillResponseCode)NobillCustomerDetails.SetProperty(customerNumber.ToString(), PROPERTY_ACCEPT_EMAIL, acceptEmailPropertyValue);
                NobilResponse = NobillCustomerDetails.SetProperty(customerNumber.ToString(), PROPERTY_ACCEPT_EMAIL, acceptEmailPropertyValue);
                switch (NobilResponse)
                {
                    case 0:
                        responseCode = 0;
                        response.AcceptPromotionalEmailUpdateResponse = NobillResponseCode.OK;
                        break;
                    case 3:
                        responseCode = 76;
                        response.AcceptPromotionalEmailUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                        break;
                    case 9:
                        responseCode = 77;
                        response.AcceptPromotionalEmailUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                        break;

                }
            }

            // Accept Promotional SMS
            if (request.UpdateAcceptPromotionalSMS)
            {
                bool acceptSMSPropertyValue = false;
                switch (request.AcceptPromotionalSMS)
                {
                    case eAcceptPromotionalSMS.yes:
                        acceptSMSPropertyValue = true;
                        break;

                    case eAcceptPromotionalSMS.no:
                        acceptSMSPropertyValue = false;
                        break;
                }

                //Response.AcceptPromotionalSMSUpdateResponse = (NobillResponseCode)NobillCustomerDetails.SetProperty(customerNumber.ToString(), PROPERTY_ACCEPT_SMS, acceptSMSPropertyValue);
                NobilResponse = NobillCustomerDetails.SetProperty(customerNumber.ToString(), PROPERTY_ACCEPT_SMS, acceptSMSPropertyValue);
                switch (NobilResponse)
                {
                    case 0:
                        responseCode = 0;
                        response.AcceptPromotionalSMSUpdateResponse = NobillResponseCode.OK;
                        break;
                    case 3:
                        responseCode = 76;
                        response.AcceptPromotionalSMSUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                        break;
                    case 9:
                        responseCode = 77;
                        response.AcceptPromotionalSMSUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                        break;

                }
            }

            // Directory Listing (yes/no) preference
            if (request.UpdateDirectoryListing)
            {
                bool directoryListingPropertyValue = false;
                switch (request.IncludeInDirectoryListings)
                {
                    case eDirectoryListing.yes:
                        directoryListingPropertyValue = true;
                        break;

                    case eDirectoryListing.no:
                        directoryListingPropertyValue = false;
                        break;
                }

                //Response.DirectoryListingUpdateResponse = (NobillResponseCode)NobillCustomerDetails.SetProperty(customerNumber.ToString(), PROPERTY_DIRECTORY_LISTING, directoryListingPropertyValue);
                NobilResponse = NobillCustomerDetails.SetProperty(customerNumber.ToString(), PROPERTY_DIRECTORY_LISTING, directoryListingPropertyValue);
                switch (NobilResponse)
                {
                    case 0:
                        responseCode = 0;
                        response.DirectoryListingUpdateResponse = NobillResponseCode.OK;
                        break;
                    case 3:
                        responseCode = 78;
                        response.DirectoryListingUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                        break;
                    case 9:
                        responseCode = 79;
                        response.DirectoryListingUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;

                        break;
                }
            }

            // Flexible Refill PIN-code
            if (request.UpdateCreditTransferPassword)
            {
                //Response.CreditTransferPasswordUpdateResponse = (NobillResponseCode)NobillCustomerDetails.ModifyCustomerService(msisdn, SERVICE_CS_CREDIT_TRANSFER, SERVICE_CS_CREDIT_TRANSFER_PIN, request.CreditTransferPassword);
                NobilResponse = NobillCustomerDetails.ModifyCustomerService(msisdn, SERVICE_CS_CREDIT_TRANSFER, SERVICE_CS_CREDIT_TRANSFER_PIN, request.CreditTransferPassword);
                switch (NobilResponse)
                {
                    case 0:
                        responseCode = 0;
                        response.CreditTransferPasswordUpdateResponse = NobillResponseCode.OK;
                        break;
                    case 3:
                        responseCode = 72;
                        response.CreditTransferPasswordUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                        break;
                    case 5:
                        responseCode = 73;
                        response.CreditTransferPasswordUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                        break;
                }
            }

            // Maximum amount for Flexible Refill
            if (request.UpdateMaximumCreditTransferAmount)
            {
                response.MaximumCreditTransferUpdateResponse = (NobillResponseCode)NobillCustomerDetails.ModifyCustomerService(msisdn, SERVICE_CS_CREDIT_TRANSFER, SERVICE_CS_CREDIT_TRANSFER_MAX_AMOUNT, request.MaximumCreditTransferAmount.ToString());
            }

            // Missed Call Notification (on/off) status   
            if (request.UpdateMissedCallNotificationStatus)
            {
                // retrieve the Response from Nobill...
                switch (request.MissedCallNotificationStatus)
                {
                    case eMissedCallNotification.On:
                        //Response.MissedCallNotificationUpdateResponse = (NobillResponseCode)NobillCustomerDetails.AddCustomerService(msisdn, SERVICE_CS_MISSED_CALL_ALERT);
                        int value;
                        var status = NobillCustomerDetails.GetListCustomerServicesData(msisdn, SERVICE_CS_MISSED_CALL_ALERT, out value);
                        if (status != true && value == 0)
                        {
                            NobilResponse = NobillCustomerDetails.AddCustomerService(msisdn, SERVICE_CS_MISSED_CALL_ALERT);
                            switch (NobilResponse)
                            {
                                case 0:
                                    responseCode = 0;
                                    response.MessagingLanguageUpdateResponse = NobillResponseCode.OK;
                                    break;
                                case 3:
                                    responseCode = 70;
                                    response.MessagingLanguageUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                                    break;
                                case 1:
                                    responseCode = 71;
                                    response.MessagingLanguageUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                                    break;
                            }
                        }
                        else
                        {
                            responseCode = 0;
                            response.MessagingLanguageUpdateResponse = NobillResponseCode.OK;
                        }
                        break;

                    case eMissedCallNotification.Off:
                        //Response.MissedCallNotificationUpdateResponse = (NobillResponseCode)NobillCustomerDetails.RemoveCustomerService(msisdn, SERVICE_CS_MISSED_CALL_ALERT);
                        int val;
                        var Status = NobillCustomerDetails.GetListCustomerServicesData(msisdn, SERVICE_CS_MISSED_CALL_ALERT, out val);
                        if (Status == true && val == 0)
                        {
                            NobilResponse = NobillCustomerDetails.RemoveCustomerService(msisdn, SERVICE_CS_MISSED_CALL_ALERT);
                            switch (NobilResponse)
                            {
                                case 0:
                                    responseCode = 0;
                                    response.MessagingLanguageUpdateResponse = NobillResponseCode.OK;
                                    break;
                                case 1:
                                    responseCode = 71;
                                    response.MessagingLanguageUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;

                                    break;
                                case 3:
                                    responseCode = 70;
                                    response.MessagingLanguageUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;

                                    break;
                            }
                        }
                        else
                        {
                            responseCode = 0;
                            response.MessagingLanguageUpdateResponse = NobillResponseCode.OK;
                        }
                        break;
                }
            }

            if (request.UpdateWSCAccountPassword)
            {
                WSCPasswordChangeResponse objPasswordChangeResponse = new WSCPasswordChangeResponse();
                if (msisdn.StartsWith(ConfigurationManager.AppSettings["COUNTRY_CODE"].ToString()))
                {
                    msisdn = msisdn.Remove(0, 2);
                }
                objPasswordChangeResponse = ChangeWSCPassword(msisdn, request.WSCAccountPassword);

                if (objPasswordChangeResponse.Result != null)
                {
                    if (objPasswordChangeResponse.Result.Status == StatusCode.Valid)
                    {
                        if (objPasswordChangeResponse.CurrentRegistrationStatus == StatusCode.RegisteredInWSC)
                            response.WSCAccountPasswordUpdateResponse = StatusCode.Success;
                        else
                            response.WSCAccountPasswordUpdateResponse = StatusCode.Failure;
                    }
                    else
                        response.WSCAccountPasswordUpdateResponse = StatusCode.Failure;
                }
                else
                    response.WSCAccountPasswordUpdateResponse = StatusCode.Failure;
            }

            // Send the result back to the calling method.
            return response;

        }

        public static SubscriptionActivationStatusResponse GetSubscriptionActivationStatus(string msisdn)
        {
            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }
            SubscribtionData subscribtionDetails = null;
            SubscriptionActivationStatusResponse SubscriptionActivationStatusResponseObj =new SubscriptionActivationStatusResponse();
            int result = -1;
                result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
            if (Enum.GetName(typeof(VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(VMNobillAPIs.status), VMNobillAPIs.status.activeInUse))
            {
                SubscriptionActivationStatusResponseObj.Status = "Active";//Config
            }
            else
            {

                SubscriptionActivationStatusResponseObj.Status = "InActive";//Config
            }
            return SubscriptionActivationStatusResponseObj;
                   

        }

        public static CRMResponse UpdateEmail(string Email, string PhoneNo)
        {
            int ID;
            string request = string.Format("request Parameters UpdateEmail phoneNo={0},Email={1}, UserName={2}, Password={3}",
                                          PhoneNo, Email, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);


            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "UpdateEmailWS";
                CRM_LogTransactionObj.MethodName = "UpdateEmail";
                CRM_LogTransactionObj.MSISDN = PhoneNo;
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }
            CRMResponse CRMResponseObj = new CRMResponse();
            using (UpdateEmailWS.UpdateEmailWS Client = new UpdateEmailWS.UpdateEmailWS())
            {
                System.Xml.XmlNode Result = Client.UpdateEmail(PhoneNo, Email, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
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

        public CRMResponse AddTicket(string PhoneNo, string Summary, string Description, string Group_ID, string Priorty, string Status, string TicketType, string TicketCategory
            , string SubTicketCategory, string Attachment, string ContactPhone, string PendingFor, string UserName, string Password)
        {
            int ID;
            string request = string.Format("request Parameters AddTicket phoneNo={0},Summary={1}, Description={2}, Group_ID={3}, Priorty={4}, Status={5}, TicketType={6}, TicketCategory={7}, SubTicketCategory={8}, Attachment={9}, ContactPhone={10}, PendingFor={11}, UserName={12}, Password={13}",
                                          PhoneNo, Summary, Description, Group_ID, Priorty, Status, TicketType, TicketCategory, SubTicketCategory, Attachment, ContactPhone, PendingFor, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);


            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "AddTicketWS";
                CRM_LogTransactionObj.MethodName = "AddTicket";
                CRM_LogTransactionObj.MSISDN = PhoneNo;
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }


            using (AddTicketWS.AddTicketWS client = new AddTicketWS.AddTicketWS())
            {
                CRMResponse CRMResponseObj = new CRMResponse();

                System.Xml.XmlNode Result = client.AddTiketWithAttachment(PhoneNo, Summary, Description, Group_ID, Priorty, Status, TicketType, TicketCategory, SubTicketCategory, Attachment, ContactPhone, PendingFor, WebSelfCareWebServicesUserName, WebSelfCareWebServicesPassword);
                Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
                CRMResponseObj = XmlUtils.Deserialize<CRMResponse>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as CRMResponse;
                return CRMResponseObj;
            }
        }
        public CRMResponse ActivateDeactivateRoaming()
        {
            CRMResponse CRMResponseObj = new CRMResponse();
            return CRMResponseObj;
        }

        public static Counter[] GetUserBalancePostPaid(string msisdn)
        {
            msisdn = msisdn.StartsWith(COUNTRY_CODE) ? msisdn : COUNTRY_CODE + msisdn;
            Counter[] counters =null;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName");
                string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword");
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                //if (isArabic)
                //    message = Microsoft.JScript.GlobalObject.encodeURIComponent(message);
               
                var result = serviceInstance.GetAccountCounters(msisdn,out counters);
            }
            return counters;
        }
        
           


    }





}
