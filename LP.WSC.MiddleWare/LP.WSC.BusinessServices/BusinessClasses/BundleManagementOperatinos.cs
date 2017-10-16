
using LP.WSC.BusinessLogic.Modules.BundleManagement;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ResponseDataContract;

namespace LP.WSC.BusinessServices.BusinessClasses
{
    public class BundleManagementOperatinos : OperationBase
    {
        #region Private Properties
        private ResponseResult Result { get; set; }
        private ValidationMsg validationMsg { get; set; }
        #endregion


        public BundleManagementOperatinos(WCF.Validation.Engine.ModelState ModelState)
            : base(ModelState)
        {
            Result = new ResponseResult();
            validationMsg = new ValidationMsg();
        }

        public AvailableBundlesResponse GetAvailableBundles()
        {
            AvailableBundlesResponse result = new AvailableBundlesResponse();

            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                BundleManagement BundleManagementObj = new BundleManagement();
                result.result = BundleManagementObj.GetAvailableBundles(MSISDN);
                if (result.result != null && result.result.Count > 0)
                    result.Response = validationMsg[ResponseCode.Success].Result;
                else
                    result.Response = validationMsg[ResponseCode.FAILED].Result;


            }
            else
            {
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
        public CurrentBundlesResponse GetCurrentBundles()
        {
            CurrentBundlesResponse result = new CurrentBundlesResponse();

            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                BundleManagement BundleManagementObj = new BundleManagement();
                result.result = BundleManagementObj.GetCurrentBundles(MSISDN);
                if (result.result != null && result.result.Count > 0)
                    result.Response = validationMsg[ResponseCode.Success].Result;
                else
                    result.Response = validationMsg[ResponseCode.ThereisnoBundleYouareSubscribedIn].Result;

            }
            else
            {
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public booleanResult Subscribe(int subscriptionTypeID, string lang)
       {
                    booleanResult result = new booleanResult();

                    if (IsLogin())
                    {
                        string MSISDN = ClientContext.Instance["MSISDN"];
                        BundleManagement BundleManagementObj = new BundleManagement();
                        string errorMessage;
                        result.result = BundleManagementObj.Subscribe(MSISDN, subscriptionTypeID, lang, out  errorMessage);
                        if (result.result)
                        {
                            result.Response = validationMsg[ResponseCode.Success].Result;
                        }
                        else
                        {
                            result.Response = validationMsg[ResponseCode.FAILED].Result;
                            result.Response.ErrorMessage = errorMessage;
                        }
                    }
                    else
                    {
                        result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                    }
           return result;
       }
        public booleanResult StopService(int subscriptionID, string lang)
        {
            booleanResult result = new booleanResult();

            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
  
                BundleManagement BundleManagementObj = new BundleManagement();
                string errorMessage;
                result.result = BundleManagementObj.StopService(MSISDN, subscriptionID, lang, out errorMessage);
                if (result.result)
                {
                    result.Response = validationMsg[ResponseCode.Success].Result;
                }
                else
                {
                    result.Response = validationMsg[ResponseCode.FAILED].Result;
                    result.Response.ErrorMessage = errorMessage;
                }

            }
            else
            {
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
        public booleanResult DowngradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang)
        {
            booleanResult result = new booleanResult();

            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                BundleManagement BundleManagementObj = new BundleManagement();
                string errorMessage;
                result.result = BundleManagementObj.DowngradeBundles(MSISDN, currentSubscriptionID, newSubscriptionTypeID, lang, out errorMessage);
                if (result.result)
                {
                    result.Response = validationMsg[ResponseCode.Success].Result;
                }
                else
                {
                    result.Response = validationMsg[ResponseCode.FAILED].Result;
                    result.Response.ErrorMessage = errorMessage;
                }

            }
            else
            {
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
        public booleanResult UpgradeBundles(int currentSubscriptionID, int newSubscriptionTypeID, string lang)
        {
            booleanResult result = new booleanResult();

            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                BundleManagement BundleManagementObj = new BundleManagement();
                string errorMessage;
                result.result = BundleManagementObj.UpgradeBundles(MSISDN, currentSubscriptionID, newSubscriptionTypeID, lang, out errorMessage);
                if (result.result)
                {
                    result.Response = validationMsg[ResponseCode.Success].Result;
                }
                else
                {
                    result.Response = validationMsg[ResponseCode.FAILED].Result;
                    result.Response.ErrorMessage = errorMessage;
                }

            }
            else
            {
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
    }
}
