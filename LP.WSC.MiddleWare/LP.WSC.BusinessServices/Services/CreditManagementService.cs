/************************************************************************************************/
/*Class Name    :  CreditManagementService.cs                                                   */
/*Created By    :  Osama alkhalaf [abu zaid]                                                    */
/*Ceation Date  :  16/07/2014                                                                   */
/*Comment       : WCF  LP.WSC.BusinessServices implemented ICreditManagementService Interface   */
/************************************************************************************************/
#region Definition
using System;
using System.Collections.Generic;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessServices.BusinessClasses;
using LP.WSC.DataContracts;
using VMSA.Common.AuditLog;
using LP.WSC.DataContracts.ServicesContracts;
using WCF.Validation.Engine;
using System.ServiceModel;
using System.IO;

#endregion

namespace LP.WSC.BusinessServices.Services
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class CreditManagementService : ICreditManagementService
    {
        public ModelState ModelState
        {
            get;
            set;
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public RegisterCreditCardRespinse RegisterCreditCard(string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("ALIAS", ALIAS);
            param.Add("CARDNO", CARDNO);
            param.Add("CardType", CardType);
            param.Add("HolderName", HolderName);
            param.Add("ExpiryDate", ExpiryDate);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            RegisterCreditCardRespinse Result = new RegisterCreditCardRespinse();
            LPLogger.Information(string.Format("Invoke method {0}", "RegisterCreditCard"));
            using (Audit audit = new Audit(param, () => Result))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        Result = creditManagementOperations.RegisterCreditCard(ALIAS, CARDNO, CardType, HolderName, ExpiryDate);
                        outParam.Add("returnParam", Result);
                        audit.NotifyOutputParameters(outParam, "", "RegisterCreditCard");

                        return Result;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return Result;
                }
                catch (FaultException ex)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;

                    //Result.Response.ErrorMessage = ex.Message;

                    return Result;
                }
            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public RegisterCreditCardWithVerificationResults RegisterCreditCardWithVerification(string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate)
        {

            var outParam = new Dictionary<string, object>();
            //ResponseResult returnParam = null;
            //  LPLogger.Information(string.Format("Invoke method {0}", "oneTimeRechargeByCard"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            RegisterCreditCardWithVerificationResults RegisterCreditCardWithVerificationResultsObj = new RegisterCreditCardWithVerificationResults();
            var param = new Dictionary<string, object>();
            param.Add("ALIAS", ALIAS);
            param.Add("CARDNO", CARDNO);
            param.Add("CardType", CardType);
            param.Add("HolderName", HolderName);
            param.Add("ExpiryDate", ExpiryDate);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            using (Audit audit = new Audit(param, () => RegisterCreditCardWithVerificationResultsObj))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        RegisterCreditCardWithVerificationResultsObj = creditManagementOperations.RegisterCreditCardWithVerification(ALIAS, CARDNO, CardType, HolderName, ExpiryDate);
                        outParam.Add("RegisterCreditCardWithVerificationResultsObj", RegisterCreditCardWithVerificationResultsObj);
                        audit.NotifyOutputParameters(outParam, "", "RegisterCreditCardWithVerification");
                        return RegisterCreditCardWithVerificationResultsObj;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    RegisterCreditCardWithVerificationResultsObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return RegisterCreditCardWithVerificationResultsObj;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    RegisterCreditCardWithVerificationResultsObj.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return RegisterCreditCardWithVerificationResultsObj;
                }
                catch (FaultException ex)
                {
                    RegisterCreditCardWithVerificationResultsObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    RegisterCreditCardWithVerificationResultsObj.Response.ErrorMessage = ex.Message;
                    return RegisterCreditCardWithVerificationResultsObj;
                }
                catch (LoginIdExpireException ex)
                {
                    RegisterCreditCardWithVerificationResultsObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;
                    return RegisterCreditCardWithVerificationResultsObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    RegisterCreditCardWithVerificationResultsObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return RegisterCreditCardWithVerificationResultsObj;//
                }
            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerification(string orderId, string status)
        {
            var param = new Dictionary<string, object>();
            param.Add("orderId", orderId);
            param.Add("status", status);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerificationObj = new ConfirmRegisterCreditCardWithVerificationResult();
            using (Audit audit = new Audit(param, () => ConfirmRegisterCreditCardWithVerificationObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        ConfirmRegisterCreditCardWithVerificationObj = creditManagementOperations.ConfirmRegisterCreditCardWithVerification(orderId, status);
                        outParam.Add("ConfirmRegisterCreditCardWithVerificationObj", ConfirmRegisterCreditCardWithVerificationObj);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmRegisterCreditCardWithVerification");
                        return ConfirmRegisterCreditCardWithVerificationObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    ConfirmRegisterCreditCardWithVerificationObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return ConfirmRegisterCreditCardWithVerificationObj;
                }
                catch (FaultException ex)
                {
                    ConfirmRegisterCreditCardWithVerificationObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    ConfirmRegisterCreditCardWithVerificationObj.Response.ErrorMessage = ex.Message;

                    return ConfirmRegisterCreditCardWithVerificationObj;
                }
                catch (LoginIdExpireException ex)
                {
                    ConfirmRegisterCreditCardWithVerificationObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return ConfirmRegisterCreditCardWithVerificationObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    ConfirmRegisterCreditCardWithVerificationObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return ConfirmRegisterCreditCardWithVerificationObj;//
                }

            }

        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult ChangeCreditCardInfo(string ID, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("ID", ALIAS);
            param.Add("ALIAS", ALIAS);
            param.Add("CARDNO", CARDNO);
            param.Add("CardType", CardType);
            param.Add("HolderName", HolderName);
            param.Add("ExpiryDate", ExpiryDate);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            booleanResult Result = new booleanResult();
            LPLogger.Information(string.Format("Invoke method {0}", "ChangeCreditCardInfo"));
            using (Audit audit = new Audit(param, () => Result))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        Result = creditManagementOperations.ChangeCreditCardInfo(ID, ALIAS, CARDNO, CardType, HolderName, ExpiryDate);
                        outParam.Add("returnParam", Result);
                        audit.NotifyOutputParameters(outParam, "", "ChangeCreditCardInfo");

                        return Result;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    Result.result = false;
                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    Result.result = false;
                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    Result.result = false;
                    return Result;
                }
                // catch (FaultException ex)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    returnParam.Response.ErrorMessage = ex.Message;

                //    return returnParam;
                //}
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // Result.Response.ErrorMessage = ex.Message;
                    Result.result = false;

                    return Result;
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult ConfirmDeleteAuthentication(string OrderId, string Status)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("OrderId", OrderId);
            param.Add("Status", Status);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            booleanResult Result = new booleanResult();
            LPLogger.Information(string.Format("Invoke method {0}", "ConfirmDeleteAuthentication"));
            using (Audit audit = new Audit(param, () => Result))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        Result = creditManagementOperations.ConfirmDeleteAuthentication(OrderId, Status);
                        outParam.Add("returnParam", Result);
                        audit.NotifyOutputParameters(outParam, "", "ChangeCreditCardInfo");

                        return Result;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    Result.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    Result.result = false;
                    return Result;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    Result.result = false;
                    return Result;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    Result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    Result.result = false;
                    return Result;
                }
                // catch (FaultException ex)
                //{
                //    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //    returnParam.Response.ErrorMessage = ex.Message;

                //    return returnParam;
                //}
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    // Result.Response.ErrorMessage = ex.Message;
                    Result.result = false;

                    return Result;
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public CreditCardResponse GetCreditCardInfo()
        {
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            LPLogger.Information(string.Format("Invoke method {0}", "RegisterCreditCard"));
            CreditCardResponse creditCardResponse = new CreditCardResponse();

            using (Audit audit = new Audit(param, () => creditCardResponse))
            {
                try
                {

                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        creditCardResponse = creditManagementOperations.GeCredittCardInfo();
                        outParam.Add("creditCardResponse", creditCardResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetCreditCardInfo");

                        return creditCardResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    creditCardResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return creditCardResponse;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    creditCardResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return creditCardResponse;
                }
                catch (LoginIdExpireException exe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(exe);
                    creditCardResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return creditCardResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    creditCardResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //creditCardResponse.Response.ErrorMessage = ex.Message;

                    return creditCardResponse;//
                }
            }
        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult UnSubscribeRecurrent()
        {
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            LPLogger.Information(string.Format("Invoke method {0}", "unSubscribeRecurrent"));
            booleanResult objbooleanResult = new booleanResult();

            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.UnSubscribeRecurrent();
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "UnSubscribeRecurrent");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException exe)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = exe.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult SubscribeRecurrent(int dayOfMonth, string denominationID, int cardid)
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            LPLogger.Information(string.Format("Invoke method {0}", "SubscribeRecurrent"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            booleanResult objbooleanResult = new booleanResult();
            var param = new Dictionary<string, object>();
            param.Add("dayOfMonth", dayOfMonth);
            param.Add("denominationID", denominationID);
            param.Add("cardid", cardid);
        
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.SubscribeRecurrent(dayOfMonth, denominationID, cardid);
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "SubscribeRecurrent");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException exe)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = exe.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult SubscribeBilling()
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            LPLogger.Information(string.Format("Invoke method {0}", "SubscribeBilling"));
            booleanResult objbooleanResult = new booleanResult();
            var param = new Dictionary<string, object>();
           
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
          
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.SubscribeBilling();
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "SubscribeBilling");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException exe)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = exe.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult UnSubscribeBilling()
        {

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            LPLogger.Information(string.Format("Invoke method {0}", "UnSubscribeBilling"));
            booleanResult objbooleanResult = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {

                        objbooleanResult = creditManagementOperations.UnSubscribeBilling();
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "UnSubscribeBilling");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException exe)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = exe.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult UnsubscribeThreshold()
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;

            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
            //LPLogger.Information(string.Format("Invoke method {0}", "UnsubscribeThreshold"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            booleanResult objbooleanResult = new booleanResult();

            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.UnsubscribeThreshold();
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "UnsubscribeThreshold");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult SubscribeThreshold(int threSholdAmount, string denominationID)
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            LPLogger.Information(string.Format("Invoke method {0}", "subscribeThreshold"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            booleanResult objbooleanResult = new booleanResult();
            var param = new Dictionary<string, object>();
            param.Add("threSholdAmount", threSholdAmount);
            param.Add("denominationID", denominationID);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
         
            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.SubscribeThreshold(threSholdAmount, denominationID);
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "SubscribeThreshold");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult CreditTransfer(string SourcePin, string DestinationPhoneNumber, decimal AmountToTransfer, string DestinationIdNumber)
        {

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            LPLogger.Information(string.Format("Invoke method {0}", "creditTransfer"));
            //   CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            booleanResult objbooleanResult = new booleanResult();
            var param = new Dictionary<string, object>();
            param.Add("SourcePin", SourcePin);
            param.Add("DestinationPhoneNumber", DestinationPhoneNumber);
            param.Add("AmountToTransfer", AmountToTransfer);
            param.Add("DestinationIdNumber", DestinationIdNumber);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                param.Add("MSISDN", MSISDN);
            }
            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.creditTransfer(SourcePin, DestinationPhoneNumber, AmountToTransfer, DestinationIdNumber);
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "CreditTransfer");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public OneTimeRechargeResults OneTimeRechargeByCard(string alias, string denominationID, string DestinationIdNumber, bool useSavedCard)
        {

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            //  LPLogger.Information(string.Format("Invoke method {0}", "oneTimeRechargeByCard"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            OneTimeRechargeResults objbooleanResult = new OneTimeRechargeResults();
            var param = new Dictionary<string, object>();
            param.Add("alias", alias);
            param.Add("denominationID", denominationID);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                param.Add("MSISDN", MSISDN);
            }

            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.OneTimeRechargeByCard(alias, denominationID,DestinationIdNumber, useSavedCard);
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "OneTimeRechargeByCard");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public PayPostPaidBillResults PayPostPaidBillByCard(string alias, string amount, bool useSavedCard)
        {

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            //  LPLogger.Information(string.Format("Invoke method {0}", "oneTimeRechargeByCard"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            PayPostPaidBillResults objbooleanResult = new PayPostPaidBillResults();
            var param = new Dictionary<string, object>();
            param.Add("alias", alias);
            param.Add("amount", amount);

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.PayPostPaidBillByCard(alias, amount, useSavedCard);
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "PayPostPaidBillByCard");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                   // objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;//
                }
            }
        }
        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult InternationalAirtimeTransfe(string DesitnationMSISDN, string destAmount, string localValue, string destCurrency)
        {


            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;

            LPLogger.Information(string.Format("Invoke method {0}", "internationalAirtimeTransfe"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            var param = new Dictionary<string, object>();
            param.Add("DesitnationMSISDN", DesitnationMSISDN);
            param.Add("destAmount", destAmount);
            param.Add("localValue", localValue);
            param.Add("destCurrency", destCurrency);

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            booleanResult topUpDateResponse = new booleanResult();
            using (Audit audit = new Audit(param, () => topUpDateResponse))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        topUpDateResponse = creditManagementOperations.InternationalAirtimeTransfe(DesitnationMSISDN, destAmount, localValue, destCurrency);
                        outParam.Add("topUpDateResponse", topUpDateResponse);
                        audit.NotifyOutputParameters(outParam, "", "InternationalAirtimeTransfe");
                        return topUpDateResponse;
                    }


                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return topUpDateResponse;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    topUpDateResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return topUpDateResponse;
                }
                catch (FaultException ex)
                {
                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    topUpDateResponse.Response.ErrorMessage = ex.Message;

                    return topUpDateResponse;
                }
                catch (LoginIdExpireException ex)
                {
                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //topUpDateResponse.Response.ErrorMessage = ex.Message;

                    return topUpDateResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // topUpDateResponse.Response.ErrorMessage = ex.Message;

                    return topUpDateResponse;//
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public MsisdnDenomnationInfoResponse GetMSISDNDenomnationInfo(string DesitnationMSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("DesitnationMSISDN", DesitnationMSISDN);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            string MSISDN = DesitnationMSISDN;
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;

            LPLogger.Information(string.Format("Invoke method {0}", "getMSISDNDenomnationInfo"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            MsisdnDenomnationInfoResponse topUpDateResponse = new MsisdnDenomnationInfoResponse();
            using (Audit audit = new Audit(param, () => topUpDateResponse))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        topUpDateResponse = creditManagementOperations.GetMSISDNDenomnationInfo(MSISDN);
                        outParam.Add("topUpDateResponse", topUpDateResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetMSISDNDenomnationInfo");
                        return topUpDateResponse;
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return topUpDateResponse;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    topUpDateResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return topUpDateResponse;
                }
                catch (FaultException ex)
                {
                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    topUpDateResponse.Response.ErrorMessage = ex.Message;

                    return topUpDateResponse;
                }
                catch (LoginIdExpireException ex)
                {
                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //topUpDateResponse.Response.ErrorMessage = ex.Message;

                    return topUpDateResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    topUpDateResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //topUpDateResponse.Response.ErrorMessage = ex.Message;

                    return topUpDateResponse;//
                }
            }
        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public AccountBalance GetPrePaidAccountBalance()
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            //   LPLogger.Information(string.Format("Invoke method {0}", "getPrePaidAccountBalance"));
            AccountBalance accountBalanceResponse = new AccountBalance();
            using (Audit audit = new Audit(param, () => accountBalanceResponse))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        outParam.Add("accountBalanceResponse", accountBalanceResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetMSISDNDenomnationInfo");

                        return creditManagementOperations.GetPrePaidAccountBalance();
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    accountBalanceResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return accountBalanceResponse;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    accountBalanceResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return accountBalanceResponse;
                }
                catch (FaultException ex)
                {
                    accountBalanceResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    accountBalanceResponse.Response.ErrorMessage = ex.Message;

                    return accountBalanceResponse;
                }
                catch (LoginIdExpireException ex)
                {
                    accountBalanceResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //accountBalanceResponse.Response.ErrorMessage = ex.Message;

                    return accountBalanceResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    accountBalanceResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //accountBalanceResponse.Response.ErrorMessage = ex.Message;

                    return accountBalanceResponse;//
                }
            }
        }





        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public DenominationRespons getReFillDenomination()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            DenominationRespons DenominationResponsObj = new DenominationRespons();
            using (Audit audit = new Audit(param, () => DenominationResponsObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        DenominationResponsObj = creditManagementOperations.getReFillDenomination();
                        outParam.Add("DenominationResponsObj", DenominationResponsObj);
                        audit.NotifyOutputParameters(outParam, "", "getReFillDenomination");
                        return DenominationResponsObj;
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return DenominationResponsObj;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    DenominationResponsObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return DenominationResponsObj;
                }
                catch (FaultException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (LoginIdExpireException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;//
                }
            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public DenominationRespons_creditmng GetCreditTransferDenominations()
        {

            var outParam = new Dictionary<string, object>();

            ResponseResult returnParam = null;
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            DenominationRespons_creditmng DenominationResponsObj = new DenominationRespons_creditmng();
            using (Audit audit = new Audit(param, () => DenominationResponsObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        DenominationResponsObj = creditManagementOperations.GetCreditTransferDenominations();
                        outParam.Add("DenominationResponsObj", DenominationResponsObj);
                        audit.NotifyOutputParameters(outParam, "", "GetCreditTransferDenominations");
                        return DenominationResponsObj;
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return DenominationResponsObj;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    DenominationResponsObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return DenominationResponsObj;
                }
                catch (FaultException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (LoginIdExpireException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;//
                }
            }
        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult ConfirmOneTimeRecharge(string orderId, string status)
        {
            var param = new Dictionary<string, object>();
            param.Add("orderId", orderId);
            param.Add("status", status);

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            booleanResult DenominationResponsObj = new booleanResult();
            using (Audit audit = new Audit(param, () => DenominationResponsObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        DenominationResponsObj = creditManagementOperations.ConfirmOneTimeRecharge(orderId, status);
                        outParam.Add("DenominationResponsObj", DenominationResponsObj);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmOneTimeRecharge");
                        return DenominationResponsObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    DenominationResponsObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return DenominationResponsObj;
                }
                catch (FaultException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (LoginIdExpireException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;//
                }

            }

        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult ConfirmPayPostPaidBill(string orderId, string status)
        {
            var param = new Dictionary<string, object>();
            param.Add("orderId", orderId);
            param.Add("status", status);

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            booleanResult DenominationResponsObj = new booleanResult();
            using (Audit audit = new Audit(param, () => DenominationResponsObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        DenominationResponsObj = creditManagementOperations.ConfirmPayPostPaidBill(orderId, status);
                        outParam.Add("DenominationResponsObj", DenominationResponsObj);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmPayPostPaidBill");
                        return DenominationResponsObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    DenominationResponsObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return DenominationResponsObj;
                }
                catch (FaultException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (LoginIdExpireException ex)
                {
                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    DenominationResponsObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //DenominationResponsObj.Response.ErrorMessage = ex.Message;

                    return DenominationResponsObj;//
                }

            }

        }



        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public VoucherRefillDataResponse RechargeByVoucher(string voucherCode, string DestinationIdNumber)
        {
            var param = new Dictionary<string, object>();
            param.Add("voucherCode", voucherCode);
            param.Add("DestinationIdNumber", DestinationIdNumber);
        
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            VoucherRefillDataResponse result = new VoucherRefillDataResponse();
            using (Audit audit = new Audit(param, () => result))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        result = creditManagementOperations.RechargeByVoucher(voucherCode, DestinationIdNumber);
                        outParam.Add("result", result);
                        audit.NotifyOutputParameters(outParam, "", "RechargeByVoucher");
                        return result;
                    }

                }

                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return result;
                }
                catch (FaultException ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    result.Response.ErrorMessage = ex.Message;

                    return result;
                }
                catch (LoginIdExpireException ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //result.Response.ErrorMessage = ex.Message;

                    return result;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // result.Response.ErrorMessage = ex.Message;

                    return result;//
                }

            }

        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public GetVoucherDenominationResponse GetVoucherDenomination(string voucherCode)
        {
            var param = new Dictionary<string, object>();
            param.Add("voucherCode", voucherCode);
            var outParam = new Dictionary<string, object>();
            GetVoucherDenominationResponse result = new GetVoucherDenominationResponse();
            using (Audit audit = new Audit(param, () => result))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        result = creditManagementOperations.GetVoucherDenomination(voucherCode);
                        outParam.Add("result", result);
                        audit.NotifyOutputParameters(outParam, "", "GetVoucherDenomination");
                        return result;
                }

                }

                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    result.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return result;
                }
                catch (FaultException ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    result.Response.ErrorMessage = ex.Message;

                    return result;
                }
                catch (LoginIdExpireException ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //result.Response.ErrorMessage = ex.Message;

                    return result;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // result.Response.ErrorMessage = ex.Message;

                    return result;//
                }

            }

        }



          


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public CheckSubscribeThresholdResponse CheckSubscribeThreshold(string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            var Param = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            CheckSubscribeThresholdResponse CheckSubscribeThresholdResponseObj = new CheckSubscribeThresholdResponse();
            Param.Add("msisdn", msisdn);
          
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                Param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
            using (Audit audit = new Audit(Param, () => CheckSubscribeThresholdResponseObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        CheckSubscribeThresholdResponseObj = creditManagementOperations.CheckSubscribeThreshold(msisdn);
                        outParam.Add("DenominationResponsObj", CheckSubscribeThresholdResponseObj);
                        audit.NotifyOutputParameters(outParam, "", "CheckSubscribeThreshold");
                        return CheckSubscribeThresholdResponseObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    CheckSubscribeThresholdResponseObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return CheckSubscribeThresholdResponseObj;
                }
                catch (FaultException ex)
                {
                    CheckSubscribeThresholdResponseObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    CheckSubscribeThresholdResponseObj.Response.ErrorMessage = ex.Message;

                    return CheckSubscribeThresholdResponseObj;
                }
                catch (LoginIdExpireException ex)
                {
                    CheckSubscribeThresholdResponseObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //BooleanResult.Response.ErrorMessage = ex.Message;

                    return CheckSubscribeThresholdResponseObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    CheckSubscribeThresholdResponseObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //BooleanResult.Response.ErrorMessage = ex.Message;

                    return CheckSubscribeThresholdResponseObj;//
                }

            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult CheckSubscribeRecurrent(string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("msisdn", msisdn);
            ResponseResult returnParam = null;
            booleanResult BooleanResult = new booleanResult();
            using (Audit audit = new Audit(param, () => BooleanResult))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        BooleanResult = creditManagementOperations.CheckSubscribeRecurrent(msisdn);
                        outParam.Add("DenominationResponsObj", BooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "CheckSubscribeRecurrent");
                        return BooleanResult;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    BooleanResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return BooleanResult;
                }
                catch (FaultException ex)
                {
                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;//
                }

            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult CheckSubscribebillRecurrent(string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            booleanResult BooleanResult = new booleanResult();
            using (Audit audit = new Audit(null, () => BooleanResult))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        BooleanResult = creditManagementOperations.CheckSubscribebillRecurrent(msisdn);
                        outParam.Add("DenominationResponsObj", BooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "CheckSubscribeThreshold");
                        return BooleanResult;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    BooleanResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return BooleanResult;
                }
                catch (FaultException ex)
                {
                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                   // BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;//
                }

            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult RechargOnThresholdAmountLow(string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            booleanResult BooleanResult = new booleanResult();
            using (Audit audit = new Audit(param, () => BooleanResult))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        BooleanResult = creditManagementOperations.RechargOnThresholdAmountLow(msisdn);
                        outParam.Add("DenominationResponsObj", BooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "RechargOnThresholdAmountLow");
                        int response = -1;
                        return BooleanResult;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    BooleanResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return BooleanResult;
                }
                catch (FaultException ex)
                {
                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    BooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //BooleanResult.Response.ErrorMessage = ex.Message;

                    return BooleanResult;//
                }

            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public CRM_USSD_YouSaveResponse YouSave()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            CRM_USSD_YouSaveResponse YouSaveResponsObj = new CRM_USSD_YouSaveResponse();
            using (Audit audit = new Audit(param, () => YouSaveResponsObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        YouSaveResponsObj = creditManagementOperations.YouSave();
                        outParam.Add("YouSaveResponsObj", YouSaveResponsObj);
                        audit.NotifyOutputParameters(outParam, "", "YouSave");
                        return YouSaveResponsObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    YouSaveResponsObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return YouSaveResponsObj;
                }
                catch (FaultException ex)
                {
                    YouSaveResponsObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return YouSaveResponsObj;
                }
                catch (LoginIdExpireException ex)
                {
                    YouSaveResponsObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return YouSaveResponsObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    YouSaveResponsObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return YouSaveResponsObj;
                }

            }

        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public IncreaseCreditLimitResults IncreaseCreditLimitByCard(string alias, string Amount,bool useSavedCard)
        {

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            //  LPLogger.Information(string.Format("Invoke method {0}", "oneTimeRechargeByCard"));
            //CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState);
            IncreaseCreditLimitResults objbooleanResult = new IncreaseCreditLimitResults();
            var param = new Dictionary<string, object>();
            param.Add("alias", alias);
            param.Add("Amount", Amount);

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.IncreaseCreditLimitByCard(alias, Amount, useSavedCard);
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "IncreaseCreditLimitByCard");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
            }
        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult ConfirmIncreaseCreditLimitByCard(string orderId, string status)
        {
            var param = new Dictionary<string, object>();
            param.Add("orderId", orderId);
            param.Add("status", status);
   
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            booleanResult IncreaseCreditLimitObj = new booleanResult();
            using (Audit audit = new Audit(param, () => IncreaseCreditLimitObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        IncreaseCreditLimitObj = creditManagementOperations.ConfirmIncreaseCreditLimitByCard(orderId, status);
                        outParam.Add("IncreaseCreditLimitObj", IncreaseCreditLimitObj);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmIncreaseCreditLimitByCard");
                        return IncreaseCreditLimitObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    IncreaseCreditLimitObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return IncreaseCreditLimitObj;
                }
                catch (FaultException ex)
                {
                    IncreaseCreditLimitObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    IncreaseCreditLimitObj.Response.ErrorMessage = ex.Message;

                    return IncreaseCreditLimitObj;
                }
                catch (LoginIdExpireException ex)
                {
                    IncreaseCreditLimitObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //IncreaseCreditLimitObj.Response.ErrorMessage = ex.Message;

                    return IncreaseCreditLimitObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    IncreaseCreditLimitObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //IncreaseCreditLimitObj.Response.ErrorMessage = ex.Message;

                    return IncreaseCreditLimitObj;
                }

            }

        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult DecreaseCreditLimit(string Amount)
        {
            var param = new Dictionary<string, object>();
            param.Add("Amount", Amount);

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            var outParam = new Dictionary<string, object>();
            booleanResult BooleanResultObj = new booleanResult();
            ResponseResult returnParam = null;
            using (Audit audit = new Audit(param, () => BooleanResultObj))
            {
                try
                {
                    using (CreditManagementOperations CreditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        BooleanResultObj = CreditManagementOperations.DecreaseCreditLimit(Amount);
                        outParam.Add("ResponseResultObj", BooleanResultObj);
                        audit.NotifyOutputParameters(outParam, "", "DecreaseCreditLimit");
                        return BooleanResultObj;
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
                    //BooleanResultObj.Response.ErrorMessage = ex.Message;
                    BooleanResultObj.result = false;
                    return BooleanResultObj;
                }
                return BooleanResultObj;
            }

        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public BillingPaymentDetailResult GetBillingPaymentDetail()
        {
            var objbooleanResult = new BillingPaymentDetailResult();
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            using (Audit audit = new Audit(param, () => objbooleanResult))
            {
                try
                {
                    var outParam = new Dictionary<string, object>();
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        objbooleanResult = creditManagementOperations.GetBillingPaymentDetail();
                        outParam.Add("objbooleanResult", objbooleanResult);
                        audit.NotifyOutputParameters(outParam, "", "GetBillingPaymentDetail");
                        return objbooleanResult;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (LoginIdExpireException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
            }
        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult ChangeVirginPin(string pin)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("Pin", pin);
          
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            var booleanresult = new booleanResult();
            using (Audit audit = new Audit(param, () => booleanresult))
            {

                try
                {
                    using (var creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        booleanresult = creditManagementOperations.ChangeVirginPin(pin);
                        outParam.Add("IncreaseCreditLimitObj", booleanresult);
                        audit.NotifyOutputParameters(outParam, "", "ChangeVirginPin");
                        return booleanresult;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    booleanresult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return booleanresult;
                }
                catch (FaultException ex)
                {
                    booleanresult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    booleanresult.Response.ErrorMessage = ex.Message;

                    return booleanresult;
                }
                catch (LoginIdExpireException ex)
                {
                    booleanresult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //booleanresult.Response.ErrorMessage = ex.Message;

                    return booleanresult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    booleanresult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                   // booleanresult.Response.ErrorMessage = ex.Message;

                    return booleanresult;
                }

            }

        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public Stream DownloadBillInvoice(string InvoiceNumber)
        {
            LP.WSC.BusinessLogic.DownloadBillInvoice.WebServiceResultsOffileClass responseCode = null;
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("InvoiceNumber", InvoiceNumber);
   
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            Stream returnParam = null;
            using (Audit audit = new Audit(param, () => returnParam))
            {

                try
                {
                    using (CreditManagementOperations operation = new CreditManagementOperations(ModelState))
                    {
                        returnParam = operation.DownloadBillInvoice(InvoiceNumber, out responseCode);

                        if (returnParam != null)
                        {
                            outParam.Add("DownloadBillInvoice", returnParam);
                            audit.NotifyOutputParameters(outParam, "", "DownloadBillInvoice");
                            if (responseCode.ErrorCode == "0")
                                LPLogger.Error("DownloadBillInvoice :: SUCCESS");
                            else
                                LPLogger.Error(string.Format("DownloadBillInvoice :: CRM GENERAL ERROR :: {0}", responseCode.ErrorMessage));
                        }
                        else
                            LPLogger.Error(string.Format("DownloadBillInvoice :: ERROR :: {0}", responseCode.ErrorMessage));


                        return returnParam;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    return returnParam;
                }
                catch (FaultException ex)
                {
                    LPLogger.Error(string.Format("DataValedatorError : {0}", ex.Message));
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    return returnParam;
                }
            }


        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public PostpaidBillHisoryResponse PostpaidBillHistory(string Lang, string NumberOfRecords)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("Lang", Lang);
            param.Add("NumberOfRecords", NumberOfRecords);
        
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            PostpaidBillHisoryResponse PostpaidBill = new PostpaidBillHisoryResponse();
            using (Audit audit = new Audit(param, () => PostpaidBill))
            {

                try
                {
                    using (CreditManagementOperations operation = new CreditManagementOperations(ModelState))
                    {
                        PostpaidBill = operation.PostpaidBillHistory(Lang, NumberOfRecords);

                        outParam.Add("PostpaidBill", PostpaidBill);
                        audit.NotifyOutputParameters(outParam, "", "PostpaidBill");

                        return PostpaidBill;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    PostpaidBill.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return PostpaidBill;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    PostpaidBill.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return PostpaidBill;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    PostpaidBill.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return PostpaidBill;
                }
                catch (FaultException ex)
                {
                    PostpaidBill.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    PostpaidBill.Response.ErrorMessage = ex.Message;

                    return PostpaidBill;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    PostpaidBill.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //LookUps.Response.ErrorMessage = ex.Message;

                    return PostpaidBill;
                }
            }
        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult UnRegisterCreditCard()
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            LPLogger.Information(string.Format("Invoke method {0}", "UnRegisterCreditCard"));
            var objbooleanResult = new booleanResult();
            var booleanResultout = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (var creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        booleanResultout = creditManagementOperations.UnRegisterCreditCard();
                        outParam.Add("booleanResult", booleanResultout);
                        audit.NotifyOutputParameters(outParam, "", "UnRegisterCreditCard");
                        return booleanResultout;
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
                catch (FaultException ex)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    objbooleanResult.Response.ErrorMessage = ex.Message;

                    return objbooleanResult;
                }
                catch (LoginIdExpireException exe)
                {
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //objbooleanResult.Response.ErrorMessage = exe.Message;

                    return objbooleanResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    objbooleanResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //objbooleanResult.Response.ErrorMessage = ex.Message;
                    return objbooleanResult;//
                }
            }
        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public booleanResult ConfirmPayfortPayment(string orderId, string status)
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            booleanResult booleanResultObj = new booleanResult();
            var param = new Dictionary<string, object>();
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            using (Audit audit = new Audit(param, () => booleanResultObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        booleanResultObj = creditManagementOperations.ConfirmPayfortPayment(orderId, status);
                        outParam.Add("BooleanResultObj", booleanResultObj);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmPayfortPayment");
                        return booleanResultObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    booleanResultObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return booleanResultObj;
                }
                catch (FaultException ex)
                {
                    booleanResultObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    booleanResultObj.Response.ErrorMessage = ex.Message;

                    return booleanResultObj;
                }
                catch (LoginIdExpireException ex)
                {
                    booleanResultObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //booleanResultObj.Response.ErrorMessage = ex.Message;

                    return booleanResultObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    booleanResultObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //booleanResultObj.Response.ErrorMessage = ex.Message;

                    return booleanResultObj;//
                }

            }

        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public CRM_USSD_PaymentsWebMethodResponse PaymentsWebMethod(string pinCode)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("pinCode", pinCode);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            CRM_USSD_PaymentsWebMethodResponse PaymentsWebMethodResponsObj = new CRM_USSD_PaymentsWebMethodResponse();
            using (Audit audit = new Audit(param, () => PaymentsWebMethodResponsObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        PaymentsWebMethodResponsObj = creditManagementOperations.PaymentsWebMethod(pinCode);
                        outParam.Add("PaymentsWebMethodResponsObj", PaymentsWebMethodResponsObj);
                        audit.NotifyOutputParameters(outParam, "", "PaymentsWebMethod");
                        return PaymentsWebMethodResponsObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    PaymentsWebMethodResponsObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return PaymentsWebMethodResponsObj;
                }
                catch (FaultException ex)
                {
                    PaymentsWebMethodResponsObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    PaymentsWebMethodResponsObj.Response.ErrorMessage = ex.Message;

                    return PaymentsWebMethodResponsObj;
                }
                catch (LoginIdExpireException ex)
                {
                    PaymentsWebMethodResponsObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return PaymentsWebMethodResponsObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    PaymentsWebMethodResponsObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    // YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return PaymentsWebMethodResponsObj;
                }

            }

        }

        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public CRM_USSD_UpdateOOBUAWebMethodResponse UpdateOOBUAWebMethod(string OperationType, string pinCode, string Amount)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("OperationType", OperationType);
            param.Add("pinCode", pinCode);
            param.Add("Amount", Amount);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            CRM_USSD_UpdateOOBUAWebMethodResponse UpdateOOBUAWebMethodObj = new CRM_USSD_UpdateOOBUAWebMethodResponse();
            using (Audit audit = new Audit(param, () => UpdateOOBUAWebMethodObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        UpdateOOBUAWebMethodObj = creditManagementOperations.UpdateOOBUAWebMethod(OperationType, pinCode, Amount);
                        outParam.Add("UpdateOOBUAWebMethodObj", UpdateOOBUAWebMethodObj);
                        audit.NotifyOutputParameters(outParam, "", "UpdateOOBUAWebMethod");
                        return UpdateOOBUAWebMethodObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    UpdateOOBUAWebMethodObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return UpdateOOBUAWebMethodObj;
                }
                catch (FaultException ex)
                {
                    UpdateOOBUAWebMethodObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    UpdateOOBUAWebMethodObj.Response.ErrorMessage = ex.Message;

                    return UpdateOOBUAWebMethodObj;
                }
                catch (LoginIdExpireException ex)
                {
                    UpdateOOBUAWebMethodObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return UpdateOOBUAWebMethodObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    UpdateOOBUAWebMethodObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    // YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return UpdateOOBUAWebMethodObj;
                }

            }

        }


        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public PostpaidPaymentsHistoryResponse GetPostpaidPaymentsHistory(string ContractNumber)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("ContractNumber", ContractNumber);
         
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            PostpaidPaymentsHistoryResponse GetPostpaidPaymentsHistoryObj = new PostpaidPaymentsHistoryResponse();
            using (Audit audit = new Audit(param, () => GetPostpaidPaymentsHistoryObj))
            {

                try
                {
                    using (CreditManagementOperations creditManagementOperations = new CreditManagementOperations(ModelState))
                    {
                        GetPostpaidPaymentsHistoryObj = creditManagementOperations.GetPostpaidPaymentsHistory(ContractNumber);
                        outParam.Add("GetPostpaidPaymentsHistoryObj", GetPostpaidPaymentsHistoryObj);
                        audit.NotifyOutputParameters(outParam, "", "GetPostpaidPaymentsHistory");
                        return GetPostpaidPaymentsHistoryObj;
                    }
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    GetPostpaidPaymentsHistoryObj.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return GetPostpaidPaymentsHistoryObj;
                }
                catch (FaultException ex)
                {
                    GetPostpaidPaymentsHistoryObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    GetPostpaidPaymentsHistoryObj.Response.ErrorMessage = ex.Message;

                    return GetPostpaidPaymentsHistoryObj;
                }
                catch (LoginIdExpireException ex)
                {
                    GetPostpaidPaymentsHistoryObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return GetPostpaidPaymentsHistoryObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    GetPostpaidPaymentsHistoryObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    // YouSaveResponsObj.Response.ErrorMessage = ex.Message;

                    return GetPostpaidPaymentsHistoryObj;
                }

            }

        }
    }
}
