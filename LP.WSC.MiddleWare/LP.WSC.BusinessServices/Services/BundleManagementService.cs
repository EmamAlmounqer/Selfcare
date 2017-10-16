using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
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
    public class BundleManagementService : IBundleManagement
    {
        [ParameterValidator]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        public AvailableBundlesResponse GetAvailableBundles()
        {
          
            ResponseResult returnParam = null;
            //LPLogger.Information(string.Format("Invoke method {0}", "unSubscribeRecurrent"));
            AvailableBundlesResponse availableResult = new AvailableBundlesResponse();
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(null, () => availableResult))
            {
                try
                {
                    using (BundleManagementOperatinos bundleManagementOperatinos = new LP.WSC.BusinessServices.BusinessClasses.BundleManagementOperatinos(ModelState))
                    {
                        outParam.Add("availableResult", availableResult);
                        audit.NotifyOutputParameters(outParam, "", "GetAvailableBundles");

                        return bundleManagementOperatinos.GetAvailableBundles();
                    }
                    
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    availableResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return availableResult;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    availableResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return availableResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    availableResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return availableResult;
                }
                catch (FaultException ex)
                {
                    availableResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    availableResult.Response.ErrorMessage = ex.Message;

                    return availableResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    availableResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                 //   availableResult.Response.ErrorMessage = ex.Message;

                    return availableResult;//
                }
            }
        }
        [ParameterValidator]
        public CurrentBundlesResponse GetCurrentBundles()
        {
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            //LPLogger.Information(string.Format("Invoke method {0}", "unSubscribeRecurrent"));
            CurrentBundlesResponse CurrentResult = new CurrentBundlesResponse();

            using (Audit audit = new Audit(null, () => CurrentResult))
            {
                try
                {
                    using (BundleManagementOperatinos bundleManagementOperatinos = new LP.WSC.BusinessServices.BusinessClasses.BundleManagementOperatinos(ModelState))
                    {

                        outParam.Add("CurrentResult", CurrentResult);
                        audit.NotifyOutputParameters(outParam, "", "GetCurrentBundles");
                        return bundleManagementOperatinos.GetCurrentBundles();
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    CurrentResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return CurrentResult;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    CurrentResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return CurrentResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    CurrentResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return CurrentResult;
                }
                catch (FaultException ex)
                {
                    CurrentResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    CurrentResult.Response.ErrorMessage = ex.Message;

                    return CurrentResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    CurrentResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    CurrentResult.Response.ErrorMessage = ex.Message;

                    return CurrentResult;//
                }
            }
        }
       
        [ParameterValidator]
        public booleanResult Subscribe(int subscriptionTypeID, string lang)
        {
            var param = new Dictionary<string, object>();
            param.Add("subscriptionTypeID", subscriptionTypeID);
            param.Add("lang", lang);
            var outParam = new Dictionary<string, object>();
        
            ResponseResult returnParam = null;
            //LPLogger.Information(string.Format("Invoke method {0}", "unSubscribeRecurrent"));
            booleanResult boolResult = new booleanResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (BundleManagementOperatinos bundleManagementOperatinos = new LP.WSC.BusinessServices.BusinessClasses.BundleManagementOperatinos(ModelState))
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "Subscribe");
                    
                        return bundleManagementOperatinos.Subscribe( subscriptionTypeID, lang);
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return boolResult;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                 //   boolResult.Response.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
               //     boolResult.Response.ErrorMessage = ex.Message;
                  
                    return boolResult;//
                }
            }
        }
        [ParameterValidator]
        public booleanResult StopService(int subscriptionID, string lang)//Unsubscribe
        {
            var param = new Dictionary<string, object>();
            param.Add("subscriptionID", subscriptionID);
            param.Add("lang", lang);
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            //LPLogger.Information(string.Format("Invoke method {0}", "unSubscribeRecurrent"));
            booleanResult boolResult = new booleanResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (BundleManagementOperatinos bundleManagementOperatinos = new LP.WSC.BusinessServices.BusinessClasses.BundleManagementOperatinos(ModelState))
                    {

                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "StopService");
                    
                        return bundleManagementOperatinos.StopService( subscriptionID, lang);
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                   // boolResult.Response.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
               //     boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;//
                }
            }
        }
        [ParameterValidator]
        public booleanResult DowngradeBundles( int currentSubscriptionID, int newSubscriptionTypeID, string lang)
        {
            var param = new Dictionary<string, object>();
            param.Add("currentSubscriptionID", currentSubscriptionID);
            param.Add("newSubscriptionTypeID", newSubscriptionTypeID);
            param.Add("lang", lang);
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            //LPLogger.Information(string.Format("Invoke method {0}", "unSubscribeRecurrent"));
            booleanResult boolResult = new booleanResult();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (BundleManagementOperatinos bundleManagementOperatinos = new LP.WSC.BusinessServices.BusinessClasses.BundleManagementOperatinos(ModelState))
                    {

                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "DowngradeBundles");
                    
                        return bundleManagementOperatinos.DowngradeBundles( currentSubscriptionID, newSubscriptionTypeID, lang);
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return boolResult;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                  //  boolResult.Response.ErrorMessage = ex.Message;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;//
                }
            }
        }
        [ParameterValidator]
        public booleanResult UpgradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang)
        {
            var param = new Dictionary<string, object>();
            param.Add("currentSubscriptionID", currentSubscriptionID);
            param.Add("newSubscriptionTypeID", newSubscriptionTypeID);
            param.Add("lang", lang);
     
            ResponseResult returnParam = null;
            //LPLogger.Information(string.Format("Invoke method {0}", "unSubscribeRecurrent"));
            booleanResult boolResult = new booleanResult();
            var outParam = new Dictionary<string, object>();

            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (BundleManagementOperatinos bundleManagementOperatinos = new LP.WSC.BusinessServices.BusinessClasses.BundleManagementOperatinos(ModelState))
                    {

                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "UpgradeBundles");
                    
                        return bundleManagementOperatinos.UpgradeBundles( currentSubscriptionID, newSubscriptionTypeID, lang);
                    }

                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return boolResult;


                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                  //  boolResult.Response.ErrorMessage = ex.Message;
                   LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    return boolResult;
                }

                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
               //     boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;//
                }
            }
        }
        public ModelState ModelState
        {
            get;
            set;
        }
    }
}
