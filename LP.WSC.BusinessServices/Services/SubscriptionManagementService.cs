using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Text;
using System.Threading.Tasks;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessServices.BusinessClasses;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ResponseDataContract;
using LP.WSC.DataContracts.ServicesContracts;
using VMSA.Common.AuditLog;
using WCF.Validation.Engine;

namespace LP.WSC.BusinessServices.Services
{
    [CustomInspectorBehavior]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class SubscriptionManagementService : ISubscriptionManagement
    {
        [ParameterValidator]
        public booleanResult SIMReplacement(string OldMSISDN, string NewMSISDN,string OldSimPUK)
        {
            var param = new Dictionary<string, object>();
            param.Add("OldMSISDN", OldMSISDN);
            param.Add("NewMSISDN", NewMSISDN);
            param.Add("OldSimPUK", OldSimPUK);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
            var outParam = new Dictionary<string, object>();
            booleanResult objbooleanResult = new booleanResult();
          //  string MSISDN = ClientContext.Instance["MSISDN"];
            ResponseResult returnParam = null;
           // LPLogger.Information(string.Format("Invoke method {0}", "RegisterCreditCard"));
            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                    {

                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "SIMReplacement"); 
                        return SubscriptionManagementOperation.SIMReplacement(OldMSISDN, NewMSISDN,OldSimPUK);

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return objbooleanResult;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    objbooleanResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return objbooleanResult;
                }
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
               //     objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }
        [ParameterValidator]
        public ChangeNumberResponse ChangeNumber(string BookingCode)
        {
            var param = new Dictionary<string, object>();
            param.Add("BookingCode", BookingCode);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
            var outParam = new Dictionary<string, object>();
            ChangeNumberResponse objChangeNumberResponse = new ChangeNumberResponse();
            string MSISDN = "";
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
            {
                MSISDN = ClientContext.Instance["MSISDN"];
                param.Add("MSISDN", MSISDN);
            }
            ResponseResult returnParam = null;
            // LPLogger.Information(string.Format("Invoke method {0}", "RegisterCreditCard"));
            using (Audit audit = new Audit(param, () => objChangeNumberResponse))
            {
                try
                {
                    using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                    {
                        outParam.Add("objbooleanResult", objChangeNumberResponse);
                        audit.NotifyOutputParameters(outParam, "", "ChangeNumber");
                        return SubscriptionManagementOperation.ChangeNumber(MSISDN, BookingCode);

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    objChangeNumberResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return objChangeNumberResponse;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    objChangeNumberResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return objChangeNumberResponse;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    objChangeNumberResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return objChangeNumberResponse;
                }
                catch (FaultException ex)
                {
                    objChangeNumberResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objChangeNumberResponse.Response.ErrorMessage = ex.Message;

                    return objChangeNumberResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objChangeNumberResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objChangeNumberResponse.Response.ErrorMessage = ex.Message;

                    return objChangeNumberResponse;//
                }
            }

        }
        [ParameterValidator]
        public ViewPUKcodeResponse ViewPUKCode()
        {
            ViewPUKcodeResponse ViewPUKCodeResponse = new ViewPUKcodeResponse();
            ResponseResult returnParam = null;
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(null, () => ViewPUKCodeResponse))
            {
                try
                {
                    using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                    {
                        outParam.Add("ViewPUKCodeResponse", ViewPUKCodeResponse);
                        audit.NotifyOutputParameters(outParam, "", "ViewPUKCode");                                                             
                        ViewPUKCodeResponse = SubscriptionManagementOperation.ViewPUKcode();

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    ViewPUKCodeResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return ViewPUKCodeResponse;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    ViewPUKCodeResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return ViewPUKCodeResponse;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    ViewPUKCodeResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return ViewPUKCodeResponse;
                }
                catch (FaultException ex)
                {
                    ViewPUKCodeResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ViewPUKCodeResponse.Response.ErrorMessage = ex.Message;

                    return ViewPUKCodeResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    ViewPUKCodeResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                 //   ViewPUKCodeResponse.Response.ErrorMessage = ex.Message;

                    return ViewPUKCodeResponse;
                }
                return ViewPUKCodeResponse;
            }
          
        
        }
         [ParameterValidator]
        public booleanResult MigratePostToPre(string PPLCode)
        {
            var param = new Dictionary<string, object>();
            param.Add("PPLCode", PPLCode);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
            var outParam = new Dictionary<string, object>();
            booleanResult BooleanResultObj = new booleanResult();
            ResponseResult returnParam = null;
            using (Audit audit = new Audit(param, () => BooleanResultObj))
            {
                try
                {
                    using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                    {
                        outParam.Add("ResponseResultObj", BooleanResultObj);
                        audit.NotifyOutputParameters(outParam, "", "MigratePostToPre");                                                              
                        BooleanResultObj = SubscriptionManagementOperation.MigratePostToPre(PPLCode);

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    BooleanResultObj.result = false;
                    return BooleanResultObj;


                }
                catch (UnAuthorizedException uoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(uoe);
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                catch (FaultException ex)
                {
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    BooleanResultObj.Response.ErrorMessage = ex.Message;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                 //   BooleanResultObj.Response.ErrorMessage = ex.Message;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                return BooleanResultObj;
            }


        }
         [ParameterValidator]
        public booleanResult MigratePreToPost(string PPLcode)
        {
            var param = new Dictionary<string, object>();
            param.Add("PPLcode", PPLcode);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
            var outParam = new Dictionary<string, object>();
            booleanResult BooleanResultObj = new booleanResult();
            ResponseResult returnParam = null;
            using (Audit audit = new Audit(param, () => BooleanResultObj))
            {
                try
                {
                    using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                    {
                        outParam.Add("ResponseResultObj", BooleanResultObj);
                        audit.NotifyOutputParameters(outParam, "", "MigratePreToPost");                                                              
                        BooleanResultObj = SubscriptionManagementOperation.MigratePreToPost(PPLcode);

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    BooleanResultObj.result = false;
                    return BooleanResultObj;


                }
                catch (UnAuthorizedException uoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(uoe);
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                catch (FaultException ex)
                {
                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    BooleanResultObj.Response.ErrorMessage = ex.Message;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // BooleanResultObj.Response.ErrorMessage = ex.Message;
                    BooleanResultObj.result = false;

                    return BooleanResultObj;
                }
                return BooleanResultObj;
            }

        }
         [ParameterValidator]
         public ExchangePricePlanResults ExchangePricePlan(string PPLcode, string alias, string Amount, bool useSavedCard)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("PPLcode", PPLcode);
            param.Add("ALIAS", alias);
            param.Add("Amount", Amount);
            param.Add("useSavedCard", useSavedCard);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

         
            ExchangePricePlanResults ExchangePricePlanResults = new ExchangePricePlanResults();
            ResponseResult returnParam = null;
            using (Audit audit = new Audit(param, () => ExchangePricePlanResults))
            {
                try
                {
                    using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                    {
                        outParam.Add("ResponseResultObj", ExchangePricePlanResults);
                        audit.NotifyOutputParameters(outParam, "", "ExchangePricePlan");
                        ExchangePricePlanResults = SubscriptionManagementOperation.ExchangePricePlan(PPLcode, alias, Amount, useSavedCard);

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    ExchangePricePlanResults.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                   // BooleanResultObj.result = false;
                    return ExchangePricePlanResults;


                }
                catch (UnAuthorizedException uoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(uoe);
                    ExchangePricePlanResults.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;
                   // BooleanResultObj.result = false;
                    return ExchangePricePlanResults;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    ExchangePricePlanResults.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //BooleanResultObj.result = false;
                    return ExchangePricePlanResults;
                }
                catch (FaultException ex)
                {
                    ExchangePricePlanResults.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ExchangePricePlanResults.Response.ErrorMessage = ex.Message;
                   // BooleanResultObj.result = false;
                    return ExchangePricePlanResults;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    ExchangePricePlanResults.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // ExchangePricePlanResults.Response.ErrorMessage = ex.Message;
                  //  BooleanResultObj.result = false;
                    return ExchangePricePlanResults;
                }
                return ExchangePricePlanResults;
            }

        }

         [ParameterValidator]
         public booleanResult ConfirmExchangePricePlan(string orderID, string status)
         {
             var param = new Dictionary<string, object>();
             param.Add("orderID", orderID);
             param.Add("status", status);
             if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                 param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
           
             var outParam = new Dictionary<string, object>();
             booleanResult BooleanResultObj = new booleanResult();
             ResponseResult returnParam = null;
             using (Audit audit = new Audit(param, () => BooleanResultObj))
             {
                 try
                 {
                     using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                     {
                         outParam.Add("ResponseResultObj", BooleanResultObj);
                         audit.NotifyOutputParameters(outParam, "", "ConfirmExchangePricePlan");
                         BooleanResultObj = SubscriptionManagementOperation.ConfirmExchangePricePlan(orderID,status);

                     }
                 }
                 catch (SessionTimeOutException stoe)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                     BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                     BooleanResultObj.result = false;
                     return BooleanResultObj;


                 }
                 catch (UnAuthorizedException uoe)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(uoe);
                     BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;
                     BooleanResultObj.result = false;

                     return BooleanResultObj;
                 }
                 catch (LoginIdExpireException e)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(e);
                     BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                     BooleanResultObj.result = false;

                     return BooleanResultObj;
                 }
                 catch (FaultException ex)
                 {
                     BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                     BooleanResultObj.Response.ErrorMessage = ex.Message;
                     BooleanResultObj.result = false;

                     return BooleanResultObj;
                 }
                 catch (Exception ex)
                 {
                     audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                     LP.Core.Utilities.Logging.LPLogger.Error(ex);

                     BooleanResultObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    // BooleanResultObj.Response.ErrorMessage = ex.Message;
                     BooleanResultObj.result = false;

                     return BooleanResultObj;
                 }
                 return BooleanResultObj;
             }

         }


         [ParameterValidator]
         public strandedToPremiumUpgradeFeeResponse GetstrandedToPremiumUpgradeFee()
         {
             var param = new Dictionary<string, object>();
            

             var outParam = new Dictionary<string, object>();
             strandedToPremiumUpgradeFeeResponse strandedToPremiumUpgradeFeeResponseObj = new strandedToPremiumUpgradeFeeResponse();
             ResponseResult returnParam = null;
             using (Audit audit = new Audit(param, () => strandedToPremiumUpgradeFeeResponseObj))
             {
                 try
                 {
                     using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                     {
                         outParam.Add("ResponseResultObj", strandedToPremiumUpgradeFeeResponseObj);
                         audit.NotifyOutputParameters(outParam, "", "GetstrandedToPremiumUpgradeFee");
                         strandedToPremiumUpgradeFeeResponseObj = SubscriptionManagementOperation.GetstrandedToPremiumUpgradeFee();

                     }
                 }
                 catch (SessionTimeOutException stoe)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                     strandedToPremiumUpgradeFeeResponseObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                     return strandedToPremiumUpgradeFeeResponseObj;


                 }
                 catch (UnAuthorizedException uoe)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(uoe);
                     strandedToPremiumUpgradeFeeResponseObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                     return strandedToPremiumUpgradeFeeResponseObj;
                 }
                 catch (LoginIdExpireException e)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(e);
                     strandedToPremiumUpgradeFeeResponseObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                     return strandedToPremiumUpgradeFeeResponseObj;
                 }
                 catch (FaultException ex)
                 {
                     strandedToPremiumUpgradeFeeResponseObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                     strandedToPremiumUpgradeFeeResponseObj.Response.ErrorMessage = ex.Message;
                     return strandedToPremiumUpgradeFeeResponseObj;
                 }
                 catch (Exception ex)
                 {
                     audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                     LP.Core.Utilities.Logging.LPLogger.Error(ex);

                     strandedToPremiumUpgradeFeeResponseObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    // strandedToPremiumUpgradeFeeResponseObj.Response.ErrorMessage = ex.Message;
                     return strandedToPremiumUpgradeFeeResponseObj;
                 }
                 return strandedToPremiumUpgradeFeeResponseObj;
             }

         }

         [ParameterValidator]
         public MigratePreToPostPricePlansResponse GetPostPaidPricePlans(string lang)
         {
             MigratePreToPostPricePlansResponse PreToPostPricePlanResponse = new MigratePreToPostPricePlansResponse();
             ResponseResult returnParam = null;
             var outParam = new Dictionary<string, object>();
             using (Audit audit = new Audit(null, () => PreToPostPricePlanResponse))
             {
                 try
                 {
                     using (SubscriptionManagementOperation SubscriptionManagementOperation = new SubscriptionManagementOperation(ModelState))
                     {
                         outParam.Add("PreToPostPlanPricesResponse", PreToPostPricePlanResponse);
                         audit.NotifyOutputParameters(outParam, "", "GetPostPricePlans");
                         PreToPostPricePlanResponse = SubscriptionManagementOperation.GetPostPaidPricePlans(lang);

                     }
                 }
                 catch (SessionTimeOutException stoe)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                     PreToPostPricePlanResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                     return PreToPostPricePlanResponse;


                 }
                 catch (UnAuthorizedException e)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(e);
                     PreToPostPricePlanResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                     return PreToPostPricePlanResponse;
                 }
                 catch (LoginIdExpireException e)
                 {
                     LP.Core.Utilities.Logging.LPLogger.Error(e);
                     PreToPostPricePlanResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                     return PreToPostPricePlanResponse;
                 }
                 catch (FaultException ex)
                 {
                     PreToPostPricePlanResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                     PreToPostPricePlanResponse.Response.ErrorMessage = ex.Message;

                     return PreToPostPricePlanResponse;
                 }
                 catch (Exception ex)
                 {
                     audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                     LP.Core.Utilities.Logging.LPLogger.Error(ex);

                     PreToPostPricePlanResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    // PreToPostPricePlanResponse.Response.ErrorMessage = ex.Message;

                     return PreToPostPricePlanResponse;
                 }
                 return PreToPostPricePlanResponse;
             }


         }

        public ModelState ModelState
        {
            get;
            set;
        }










    }
}
