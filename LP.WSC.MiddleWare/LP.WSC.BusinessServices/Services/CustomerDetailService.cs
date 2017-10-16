using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessServices.BusinessClasses;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ServicesContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Text;
using System.Threading.Tasks;
using VMSA.Common.AuditLog;
using WCF.Validation.Engine;
using System.ServiceModel;



namespace LP.WSC.BusinessServices.Services
{
    [CustomInspectorBehavior]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class CustomerDetailService : ICustomerDetails
    {


        [ParameterValidator]
        public UserAcountDataForPostPaid GetUserBalancePostPaid()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            UserAcountDataForPostPaid returnParam = new UserAcountDataForPostPaid();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserAcountDataForPostPaid");

                        returnParam = wscOperation.GetUserBalancePostPaid();
                        if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                            param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                        param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                        param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //   returnParam.Response.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }
        
        [ParameterValidator]
        public UserProfileData GetUserProfileData()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            UserProfileData returnParam = new UserProfileData();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserProfileData");
                    
                        returnParam = wscOperation.GetUserProfileData();
                        if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                        param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

                   


                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {


                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {

                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                  //  returnParam.Response.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }
        [ParameterValidator]
        public UserAcountData GetUserBalance()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            UserAcountData returnParam = new UserAcountData();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUserBalance");
                    
                        returnParam = wscOperation.GetUserBalance();
                        if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                            param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                        if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                 //   returnParam.Response.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public booleanResult UpdateUserProfile(string userProfileAltPhone, string email)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("userProfileAltPhone", userProfileAltPhone);
            //param.Add("firstName", firstName);
           // param.Add("lastName", lastName);
           // param.Add("birthDate", birthDate);
            param.Add("email", email);
            booleanResult returnParam = new booleanResult();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateUserProfile");
                    
                        returnParam = wscOperation.UpdateUserProfile(userProfileAltPhone, email);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (Exception ex)
                {


                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
                   // returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }
        [ParameterValidator]
        public booleanResult UpdateUserProfilrAirtimeTransferPassword(string userPreferenceOldPassword, string userPreferenceNewPassword)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("userPreferenceOldPassword", userPreferenceOldPassword);
            param.Add("userPreferenceNewPassword", userPreferenceNewPassword);

            booleanResult returnParam = new booleanResult();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateUserProfilrAirtimeTransferPassword");
                    

                        returnParam = wscOperation.UpdateUserProfilrAirtimeTransferPassword(userPreferenceOldPassword, userPreferenceNewPassword);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {


                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
                //    returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return returnParam;
                }
            }
        }
        [ParameterValidator]
        public booleanResult UpdateUserProfilePassword(string oldPassword, string newPassword)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("oldPassword", oldPassword);
            param.Add("newPassword", newPassword);

            booleanResult returnParam = new booleanResult();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateUserProfilePassword");
                    
                        returnParam = wscOperation.UpdateUserProfilePassword(oldPassword, newPassword);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (SessionTimeOutException ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {


                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
              //      returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }
        [ParameterValidator]
        public booleanResult UpdateUserProfileSmsSpokenLang(string SMSLang, string spokenLan)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("SMSLang", SMSLang);
            param.Add("spokenLan", spokenLan);

            booleanResult returnParam = new booleanResult();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateUserProfileSmsSpokenLang");
                    
                        returnParam = wscOperation.UpdateUserProfileSmsSpokenLang(SMSLang, spokenLan);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (SessionTimeOutException ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {


                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
       //             returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return returnParam;
                }
            }
        }


        [ParameterValidator]
        public DataContracts.booleanResult UpdateReceiveNotificationsMethod(bool IsSMS, bool IsEmail)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("IsSMS", IsSMS);
            param.Add("IsOn", IsEmail);


            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateReceiveNotificationsMethod");
                    
                        returnParam = wscOperation.ReturnSuccess(IsSMS, IsEmail);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
     //               returnParam.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }


        [ParameterValidator]
        public DataContracts.booleanResult AddTicket(string PhoneNo, string Summary, string Description, string Group_ID, string Priorty, string Status, string TicketType, string TicketCategory
            , string SubTicketCategory, string Attachment, string ContactPhone, string PendingFor, string UserName, string Password)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("PhoneNo", PhoneNo);
            param.Add("Summary", Summary);
            param.Add("Description", Description);
            param.Add("Group_ID", Group_ID);
            param.Add("Priorty", Priorty);
            param.Add("Status", Status);
            param.Add("TicketType", TicketType);
            param.Add("TicketCategory", TicketCategory);
            param.Add("SubTicketCategory", SubTicketCategory);
            param.Add("Attachment", Attachment);
            param.Add("ContactPhone", ContactPhone);
            param.Add("PendingFor", PendingFor);
            param.Add("UserName", UserName);
            param.Add("Password", Password);



            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "AddTicket");
                    
                        returnParam = wscOperation.ReturnSuccess(PhoneNo, Summary, Description, Group_ID, Priorty, Status, TicketType, TicketCategory, SubTicketCategory, Attachment, ContactPhone, PendingFor, UserName, Password);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
          //          returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public DataContracts.booleanResult UpdateMissedCallNotificationStatus(bool IsOn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            param.Add("IsOn", IsOn);



            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateMissedCallNotificationStatus");
                    
                        returnParam = wscOperation.UpdateMissedCallNotificationStatus(IsOn);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
          //          returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public DataContracts.booleanResult ActivateDeactivateRoaming()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();


            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ActivateDeactivateRoaming");
                    
                        returnParam = wscOperation.ActivateDeactivateRoaming();

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
        //            returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public DataContracts.booleanResult UpdatePostCallBalance(bool IsOn, bool OnLowbalance)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            param.Add("IsOn", IsOn);
            param.Add("OnLowbalance", OnLowbalance);


            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdatePostCallBalance");
                    
                        returnParam = wscOperation.UpdatePostCallBalance(IsOn, OnLowbalance);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
   //                 returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return returnParam;
                }
            }
        }
        [ParameterValidator]
        public DataContracts.booleanResult UpdateDirectoryListing(bool IsOn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            param.Add("IsOn", IsOn);



            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateDirectoryListing");
                    
                        returnParam = wscOperation.UpdateDirectoryListing(IsOn);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
       //             returnParam.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return returnParam;
                }
            }
        }
        [ParameterValidator]
        public booleanResult UpdateUserProfilePromotion(bool IsEmail,bool IsSMS)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            param.Add("IsEmail" , IsEmail);
            param.Add("IsSMS", IsSMS);



            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation wscOperation = new CustomerDetailOperation(ModelState)) 
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateUserProfilePromotion");
                    
                        returnParam = wscOperation.UpdateUserProfilePromotion(IsEmail,IsSMS);

                        return returnParam;
                    }
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);

                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    //audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
     //               returnParam.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return returnParam;
                }
            }
        }

        public SubscriptionActivationStatusResponse GetSubscriptionActivationStatus()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            SubscriptionActivationStatusResponse returnParam = new SubscriptionActivationStatusResponse();


            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CustomerDetailOperation CustomerDetailObj = new CustomerDetailOperation(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetSubscriptionActivationStatus");

                        returnParam = CustomerDetailObj.GetSubscriptionActivationStatus();
                        if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                            param.Add("MSISDN", ClientContext.Instance["MSISDN"]);




                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {


                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {


                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {

                    param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //  returnParam.Response.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return returnParam;
                }
            }
        }
   

        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }
    }
}
