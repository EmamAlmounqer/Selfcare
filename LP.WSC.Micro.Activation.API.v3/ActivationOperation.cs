using LP.WSC.Core.AbsherIntegration;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using LP.WSC.Micro.DataContact.SimReplacement;
using LP.WSC.Micro.DataContract.Activations;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using System.Web.Util;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.Activation.API.v3
{
    public class ActivationOperation : OperationBase
    {
        private static string _confirmationAPIURL = ConfigurationManager.AppSettings["ConfirmationAPIURL"];
        private static string _creditCardInfoAPIURL = ConfigurationManager.AppSettings["CreditCardInfoAPIURL"];
        private static int ExpectedTimeOfDelivery = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTimeOfDeliveryInMin"]);
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static double ExpectedExpiryTimeOfAbsherInMin = Convert.ToDouble(ConfigurationManager.AppSettings["ExpectedExpiryTimeOfAbsherInMin"]);
        private static bool EligibleForAbsher = Convert.ToBoolean(ConfigurationManager.AppSettings["EligibleForAbsher"]);
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string ratePlan = ConfigurationManager.AppSettings["RatePlan"];
        private static string CRMSIMType = ConfigurationManager.AppSettings["CRMSIMType"];
        private static string TestOTP = ConfigurationManager.AppSettings["TestOTP"];

        private static bool AllowedTestOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowedTestOTP"]);

        private static string AbsherAuthorizeService_VirginActivation = ConfigurationManager.AppSettings["AbsherAuthorizeService_VirginActivation"];
        private static string AbsherAuthorizeService_ReplaceSIM = ConfigurationManager.AppSettings["AbsherAuthorizeService_ReplaceSIM"];

        private static string promissoryBaseUrl = ConfigurationManager.AppSettings["promissoryBaseUrl"];
        private static string promissoryUrl = ConfigurationManager.AppSettings["promissoryUrl"];
        private static string promissoryStatusupdateUrl = ConfigurationManager.AppSettings["promissoryStatusupdateUrl"];

        public ModulesResponse Modules(bool IncludeCustomerData)
        {
            Registration user = new Registration();
            AbsherDetails AbsherDetail = null;
            ESimDetails EsimDetail = null;
            List<FulfillmentPreRequisites> ListOfFulfillmentPreRequisites = new List<FulfillmentPreRequisites>();
            int DeliveryOperation = 0;
            POPlanServices POPlanServices = new POPlanServices();
            ResultCode resultCode = new ResultCode();
            ConfirmationResponse ConfirmationResult = null;
            CreditCardInfo CreditCardInfo = null;
            List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
            List<Fulfuilments> listOfFulfuilmentsTest = new List<Fulfuilments>();
            List<modules> listOfModules = new List<modules>();
            ModulesResponse modules = new ModulesResponse();
            bool isfulfilledForSim = false;
            int mandatoryCounter = 0;
            bool isfulfilledForAbsher = false;
            bool isPlansPaid = false;
            bool isValidToken = true;
            bool IsEligibleForAbsher = true;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                if (IncludeCustomerData)
                {
                    var confirmationClient = new RestClient(_confirmationAPIURL);
                    var confirmationRequest = new RestRequest(Method.GET);
                    confirmationRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    confirmationRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    confirmationRequest.AddHeader("Content-Type", "application/json");
                    confirmationRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    confirmationRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    confirmationRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    confirmationRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    IRestResponse confirmationResponse = confirmationClient.Execute(confirmationRequest);
                    if (confirmationResponse.IsSuccessful)
                    {
                        ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
                    }
                    else
                    {
                        ConfirmationResult = new ConfirmationResponse();
                        ConfirmationResult.TotalAmountVatIncluded = 0;
                    }

                    CreditCardInfo = GetCreditCardInfo(regId);
                    if (CreditCardInfo == null)
                    {
                        CreditCardInfo = new CreditCardInfo();
                    }

                    using (WSCEntities db = new WSCEntities())
                    {
                        bool IsTripEnded = false;
                        DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                        DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                                if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                                {
                                    try
                                    {
                                        IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
                                        tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
                                    }
                                    catch (Exception ex)
                                    {
                                        delivery = null;
                                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                                    }
                                }
                        }

                        var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.ServicePaymentId != null);
                        if (ifUserHadServicePaymentId != null)
                        {
                            isPlansPaid = db.ServicePayment.Any(x => x.ID == ifUserHadServicePaymentId.ServicePaymentId && x.IsConfirmed == true);
                        }
                        ListOfFulfillmentPreRequisites = db.FulfillmentPreRequisites.Select(x => x).ToList<FulfillmentPreRequisites>();
                        user = db.Registration.Include("CustomerEligibililty").FirstOrDefault(p => p.ID == regId && p.IsActive);

                        List<Booked_Numbers> userbookedNumber = user.Booked_Numbers.Where(x => x.RegId == user.ID).ToList<Booked_Numbers>();
                        if (IsTripEnded && tripInfo != null && tripInfo.status == "TRIP_ENDED") DeliveryOperation = (int)DataContract.Activations.eDelivery.SIMDelivered;
                        else if (!IsTripEnded && delivery != null && tripInfo != null && tripInfo.status != "CANCELED") DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryInProgress;
                        else DeliveryOperation = (int)DataContract.Activations.eDelivery.NoDelivery;
                        EsimDetail = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                        AbsherDetail = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid);
                    }

                }
                using (WSCEntities db = new WSCEntities())
                {
                    List<ActivationModules> _activationModules;
                    if (bool.Parse(ConfigurationManager.AppSettings["PayInStoreOnly"]) == true)
                        _activationModules = new List<ActivationModules>() { new ActivationModules { Code = "Store", ID = 3, IsActive = true, Name = "Pick up at store", ProcessName = "store_pickup_activation" } };
                    else
                        _activationModules = db.ActivationModules.Select(x => x).ToList();
                    _activationModules = _activationModules.Where(x => x.IsActive == true).ToList();
                    List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.Select(x => x).ToList();
                    List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.Include("Activationmoduledependency").Select(x => x).ToList<ActivationModuleFulfuilments>();
                    if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
                    else { isfulfilledForSim = true; }
                    if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
                    else { isfulfilledForAbsher = true; }

                    //-------------------------------------check Absher Status ------------------------------------------------------
                    IsEligibleForAbsher = user.CustomerEligibililty?.IsEligibleForAbsher ?? false;
                    if (!IsEligibleForAbsher && EligibleForAbsher)
                    {
                        ActivationModules ModuleToHide = _activationModules.FirstOrDefault(x => x.Code == "FullD");
                        _activationModules.Remove(ModuleToHide);
                    }
                    //---------------------------------------------------------------------------------------------------------------
                    foreach (var _activationModule in _activationModules)
                    {
                        LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
                        _modules.Code = _activationModule.Code;
                        _modules.Name = _activationModule.Name;
                        _modules.ID = _activationModule.ID;
                        _modules.ProcessName = _activationModule.ProcessName;
                        _modules.IsFulfilled = false;

                        foreach (var _processFulfuilments in processFulfuilments)
                        {
                            bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID);
                            if (IfRequiredFulfuilment)
                            {
                                LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
                                _fulfuilments.Id = _processFulfuilments.ID;
                                _fulfuilments.Key = _processFulfuilments.Key;
                                _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID).IsMandotry;

                                if (IncludeCustomerData)
                                {
                                    if (_fulfuilments.Id == (int)eFulfilment.Sim)
                                    {
                                        if (_fulfuilments.Mandatory) { mandatoryCounter = +1; }
                                        _fulfuilments.IsFulfilled = isfulfilledForSim;
                                        _fulfuilments.Data =
                                         new data
                                         {
                                             IsESimSelected = EsimDetail.IsESIM ?? false,
                                             IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI
                                         };
                                        if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (_fulfuilments.Mandatory) { mandatoryCounter = +1; }
                                        _fulfuilments.IsFulfilled = isPlansPaid;
                                        _fulfuilments.Data =
                                        new data
                                        {
                                            TotalCost = ConfirmationResult.TotalAmountVatIncluded,
                                            CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO,
                                            CardExpiry = CreditCardInfo.ExpiryDate ?? "",
                                            IsPaid = isPlansPaid
                                        };
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Absher)
                                    {
                                        if (_fulfuilments.Mandatory) { mandatoryCounter = +1; }
                                        _fulfuilments.IsFulfilled = isfulfilledForAbsher;
                                        _fulfuilments.Data =
                                        new data
                                        {
                                            Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token,
                                            ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "",
                                            IsValid = isValidToken,
                                        };
                                        //--------------------------------new check for Absher Expiry--------------------------------------------------------------------------------
                                        if (isfulfilledForAbsher && !(AbsherDetail.ExpiryTime <= DateTime.Now) && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else if (AbsherDetail.ExpiryTime <= DateTime.Now && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Expired;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;

                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;
                                        }
                                        switch (DeliveryOperation)
                                        {
                                            case 3:
                                                _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                                _fulfuilments.IsFulfilled = true;
                                                break;
                                            case 2:
                                                _fulfuilments.IsFulfilled = false;
                                                _fulfuilments.ModuleState = (int)eModuleState.InProgress;
                                                break;
                                            default:
                                                _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                                break;
                                        }

                                        _fulfuilments.Data = new data
                                        {
                                            Operation = (int)Core.Utilites.OperationType.ActivationSIM
                                        };

                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;

                                            if (DeliveryOperation == 3) _modules.IsFulfilled = true;
                                            else _modules.IsFulfilled = false;
                                        }
                                        switch (DeliveryOperation)
                                        {
                                            case 3:
                                                _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                                _fulfuilments.IsFulfilled = true;
                                                break;
                                            case 2:
                                                _fulfuilments.IsFulfilled = false;
                                                _fulfuilments.ModuleState = (int)eModuleState.InProgress;
                                                break;
                                            default:
                                                _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                                break;
                                        }
                                        _fulfuilments.Data = new data
                                        {
                                            Operation = (int)Core.Utilites.OperationType.SIMOnly
                                        };
                                    }
                                }
                                else
                                {
                                    _fulfuilments.Data = new data();
                                    if (_fulfuilments.Id == (int)eFulfilment.Sim)
                                    {
                                        if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }

                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }

                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Absher)
                                    {
                                        //--------------------------------new check for Absher Expiry--------------------------------------------------------------------------------
                                        if (isfulfilledForAbsher && !(AbsherDetail.ExpiryTime <= DateTime.Now) && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else if (AbsherDetail.ExpiryTime <= DateTime.Now && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Expired;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery)
                                    {
                                        _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery)
                                    {
                                        _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;
                                        isfulfilledForSim = _modules.IsFulfilled;
                                    }
                                    ;
                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;
                                        isPlansPaid = _modules.IsFulfilled;
                                    }
                                    ;
                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;
                                        isfulfilledForAbsher = _modules.IsFulfilled;
                                    }
                                    ;
                                }

                                listOfFulfuilments.Add(_fulfuilments);

                            }

                        }
                        if (mandatoryCounter == 0) _modules.IsFulfilled = true;
                        else
                        {
                            if (_modules.ID == 1)
                                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            _modules.IsFulfilled = !(listOfFulfuilments.Any(x => x.IsFulfilled == false && x.Mandatory == true));

                        }
                        _modules.Fulfilments = listOfFulfuilments;
                        listOfModules.Add(_modules);

                        //---------------------------------------new fetcher for adding dependency for the modules ----------------------------------------

                        if (_activationModuleFulfuilments.Select(x => x.ActivationModuleDependency) != null || _activationModuleFulfuilments.Select(x => x.ActivationModuleDependency).Count() != 0)
                        {

                            List<int> FullfilmentIds = new List<int>();
                            FullfilmentIds = listOfFulfuilments.Select(x => x.Id).ToList();
                            foreach (var _activationModuleFulfuilment in _activationModuleFulfuilments)
                            {
                                bool IsActivatioModule = (_activationModule.ID == _activationModuleFulfuilment.ActivationModuleID);
                                List<ActivationModuleDependency> DependencyDetails = new List<ActivationModuleDependency>();
                                if (IsActivatioModule) DependencyDetails = _activationModuleFulfuilment.ActivationModuleDependency.Where(x => FullfilmentIds.Contains(x.Module ?? 0) && x.ModuleFulfuilmentsID == _activationModuleFulfuilment.Id).ToList();
                                if (DependencyDetails != null && DependencyDetails.Count() != 0)
                                {
                                    foreach (var DependencyDetail in DependencyDetails)
                                    {
                                        Fulfuilments DependencyFulfuilmentsDetails = listOfFulfuilments.FirstOrDefault(x => x.Id == DependencyDetail.Module);
                                        List<int> states = DependencyDetail.State.ToIntegerList();
                                        Fulfuilments Dependent = listOfFulfuilments.FirstOrDefault(x => x.Id == DependencyDetail.ActivationModuleFulfuilments.ProcessFulfuilmentID);
                                        if (states.Contains(Dependent.ModuleState) && DependencyFulfuilmentsDetails != null)
                                        {
                                            if (DependencyDetail.IsHidden == true)
                                            {
                                                _modules.Fulfilments.Remove(DependencyFulfuilmentsDetails);
                                            }
                                            else if (DependencyDetail.DialogueId != 0 && DependencyFulfuilmentsDetails != null)
                                            {
                                                DependencyFulfuilmentsDetails.Data.DialogType = DependencyDetail.ModuleDialogues.Type;
                                                DependencyFulfuilmentsDetails.Data.DialogKey = DependencyDetail.ModuleDialogues.Key;
                                            }
                                            else { DependencyFulfuilmentsDetails.Mandatory = DependencyDetail.Mandatory ?? false; }



                                        }
                                    }

                                }

                            }

                            if (!IsEligibleForAbsher)
                            {
                                Fulfuilments AbsherFulfuilments = listOfFulfuilments.FirstOrDefault(x => x.Id == (int)eFulfilment.Absher);
                                _modules.Fulfilments.Remove(AbsherFulfuilments);
                            }
                        }

                        //----------------------------------------------------------------------------------------------------------------------------------

                        //--------------------------------------PreRequisites changes it must be uncommited when we  -----------------------------------------------
                        //if (listOfFulfuilments.Count != 0)
                        //{
                        //    List<FulfillmentPreRequisites> PreRequisites = ListOfFulfillmentPreRequisites.Where(x => x.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();
                        //    if (PreRequisites != null || PreRequisites.Count != 0)
                        //    {
                        //        int PreRequisiteCounter = 0;
                        //        foreach (var _preRequisite in PreRequisites)
                        //        {

                        //            var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
                        //            var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
                        //            if (preRequisites != null && Fulfillment != null)
                        //            {

                        //                if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId && PreRequisiteCounter == 0)
                        //                {
                        //                    if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;

                        //                }
                        //                else
                        //                {
                        //                    PreRequisiteCounter += 1;
                        //                    if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
                        //                }
                        //            }

                        //        }
                        //    }
                        //}
                        //----------------------------------------------------------------------------------------------------------------------------------------------------------------

                        listOfFulfuilments = new List<Fulfuilments>();
                        mandatoryCounter = 0;
                    }

                }
                modules.Modules = listOfModules;
                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return modules;
            }
            else
            {
                modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return modules;
            }
        }

        public ModulesResponse NewModules(bool IncludeCustomerData)
        {
            AbsherDetails AbsherDetail = null;
            ESimDetails EsimDetail = null;
            ConfirmationResponse ConfirmationResult = null;
            CreditCardInfo CreditCardInfo = null;
            ModulesResponse modules = new ModulesResponse();
            List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
            List<modules> listOfModules = new List<modules>();
            bool isfulfilledForSim = false;
            bool isfulfilledForAbsher = false;
            bool isPlansPaid = false;
            bool isValidToken = true;
            int DeliveryOperation = 0;
            int mandatoryCounter = 0;
            int userServicePaymentId = 0;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                if (IncludeCustomerData)
                {
                    IRestResponse confirmationResponse = null;
                    if (FillHeaders(_confirmationAPIURL, Method.GET, out confirmationResponse))
                        ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
                    else
                    {
                        ConfirmationResult = new ConfirmationResponse();
                        ConfirmationResult.TotalAmountVatIncluded = 0;
                    }

                    IRestResponse creditCardInfoResponse = null;
                    if (FillHeaders(_creditCardInfoAPIURL, Method.GET, out creditCardInfoResponse))
                        CreditCardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<CreditCardInfo>(creditCardInfoResponse.Content);
                    else
                        CreditCardInfo = new CreditCardInfo();

                    GetDelivaeryOperation(regId, out DeliveryOperation);
                }

                using (WSCEntities db = new WSCEntities())
                {
                    var userSelectedPlanWithPayment = db.UserSelectedPlan.FirstOrDefault(userPlan => userPlan.RegId == regId && userPlan.ServicePaymentId != null);
                    if (userSelectedPlanWithPayment != null)
                    {
                        userServicePaymentId = userSelectedPlanWithPayment.ServicePaymentId ?? 0;
                        isPlansPaid = db.ServicePayment.Any(payment => payment.ID == userServicePaymentId && payment.IsConfirmed == true);
                    }

                    List<ActivationModules> _activationModules = db.ActivationModules.Where(module => module.IsActive == true).ToList();
                    List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.ToList();
                    List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.ToList();

                    EsimDetail = db.ESimDetails.FirstOrDefault(details => details.RegID == regId && details.IsValid == true);
                    AbsherDetail = db.AbsherDetails.FirstOrDefault(details => details.RegID == regId && details.ExpiryTime >= DateTime.Now && details.IsValid);
                    if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
                    else { isfulfilledForSim = true; }
                    if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
                    else { isfulfilledForAbsher = true; }

                    foreach (var _activationModule in _activationModules)
                    {
                        LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
                        _modules.Code = _activationModule.Code;
                        _modules.Name = _activationModule.Name;
                        _modules.ID = _activationModule.ID;
                        _modules.ProcessName = _activationModule.ProcessName;
                        _modules.IsFulfilled = false;

                        foreach (var _processFulfuilments in processFulfuilments)
                        {
                            bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID);
                            if (IfRequiredFulfuilment)
                            {
                                LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
                                _fulfuilments.Id = _processFulfuilments.ID;
                                _fulfuilments.Key = _processFulfuilments.Key;
                                _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID).IsMandotry;

                                if (IncludeCustomerData)
                                {
                                    IsFulfilledAndData isFulfilledAndData = new IsFulfilledAndData();
                                    data _Data = new data();
                                    switch (_fulfuilments.Id)
                                    {
                                        case (int)eFulfilment.Sim:
                                            _Data.IsESimSelected = EsimDetail.IsESIM ?? false;
                                            _Data.IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForSim, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.Payment:
                                            _Data.TotalCost = ConfirmationResult.TotalAmountVatIncluded;
                                            _Data.CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO;
                                            _Data.CardExpiry = CreditCardInfo.ExpiryDate ?? "";
                                            _Data.IsPaid = isPlansPaid;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isPlansPaid, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.Absher:
                                            _Data.Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token;
                                            _Data.ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "";
                                            _Data.IsValid = isValidToken;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForAbsher, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.ActivationDelivery:
                                        case (int)eFulfilment.SIMDelivery:
                                            if (_fulfuilments.Mandatory) mandatoryCounter = +1;

                                            if (DeliveryOperation == (int)DataContract.Activations.eDelivery.SIMDelivered) _modules.IsFulfilled = true;
                                            else _modules.IsFulfilled = false;
                                            _fulfuilments.Data = new data
                                            {
                                                Operation = DeliveryOperation
                                            };
                                            _fulfuilments.ModuleState = (int)eModuleState.Disabled;
                                            break;
                                    }
                                }
                                else
                                {
                                    _fulfuilments.Data = new data();

                                    switch (_fulfuilments.Id)
                                    {
                                        case (int)eFulfilment.Sim:
                                            _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForSim, _fulfuilments.ModuleState);
                                            break;
                                        case (int)eFulfilment.Payment:
                                            _fulfuilments.ModuleState = UpdateModuleState(isPlansPaid, _fulfuilments.ModuleState);
                                            break;
                                        case (int)eFulfilment.Absher:
                                            _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForAbsher, _fulfuilments.ModuleState);
                                            break;

                                        case (int)eFulfilment.ActivationDelivery:
                                        case (int)eFulfilment.SIMDelivery:
                                            _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                            break;
                                    }

                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +3;
                                        isfulfilledForSim = _modules.IsFulfilled;
                                        isPlansPaid = _modules.IsFulfilled;
                                        isfulfilledForAbsher = _modules.IsFulfilled;
                                    }
                                    ;
                                }
                                listOfFulfuilments.Add(_fulfuilments);
                            }
                        }

                        if (mandatoryCounter == 0) _modules.IsFulfilled = true;
                        _modules.Fulfilments = listOfFulfuilments;
                        listOfModules.Add(_modules);
                        if (listOfFulfuilments.Count != 0)
                        {
                            List<FulfillmentPreRequisites> PreRequisites = db.FulfillmentPreRequisites.Where(preRequisite => preRequisite.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();

                            if (PreRequisites != null || PreRequisites.Count != 0)
                            {
                                int PreRequisiteCounter = 0;
                                foreach (var _preRequisite in PreRequisites)
                                {
                                    var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
                                    var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
                                    if (preRequisites != null && Fulfillment != null)
                                    {
                                        if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId && PreRequisiteCounter == 0)
                                        {
                                            Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;
                                        }
                                        else
                                        {
                                            PreRequisiteCounter += 1;
                                            Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
                                        }
                                    }
                                }
                            }
                        }
                        listOfFulfuilments = new List<Fulfuilments>();
                        mandatoryCounter = 0;
                    }
                }
                modules.Modules = listOfModules;
                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return modules;
            }
            else
            {
                modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return modules;
            }
        }

        public bool FillHeaders(string ApiUrl, Method MethodVerb, out IRestResponse RestResponseAsJSON)
        {
            var client = new RestClient(ApiUrl);
            var request = new RestRequest(MethodVerb);

            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

            RestResponseAsJSON = client.Execute(request);

            return RestResponseAsJSON.IsSuccessful;
        }

        public void GetDelivaeryOperation(int regId, out int DeliveryOperation)
        {
            using (WSCEntities db = new WSCEntities())
            {
                bool IsTripEnded = false;
                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(deliveryRequest => deliveryRequest.RequestDateTime)
                    .FirstOrDefault(deliveryRequest => deliveryRequest.RegID == regId && (deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.WaitingToAssignToDelivery || deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.Confirmed) && !string.IsNullOrEmpty(deliveryRequest.CareemBookingID));

                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                        delivery = null;
                    if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                    {
                        try
                        {
                            IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
                            tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
                        }
                        catch (Exception ex)
                        {
                            delivery = null;
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                        }
                    }
                }
                Registration user = db.Registration.FirstOrDefault(reg => reg.ID == regId && reg.IsActive);
                bool IsAnyNumberChanged = user.Booked_Numbers.Where(bookedNo => bookedNo.RegId == user.ID).Any(bookedNo => bookedNo.BookingStatus == (int)eBookingStatus.NumberChanged);

                if (tripInfo != null && tripInfo.status != null)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.SIMDelivered;
                else if (tripInfo.status != null && (tripInfo.status.ToUpper() == "UPCOMING") && !IsAnyNumberChanged)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryRequested;
                else if (!IsTripEnded && delivery != null && !IsAnyNumberChanged)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryInProgress;
                else
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.NoDelivery;
            }
        }

        public void UpdateFulfuilmentDetails(bool mandatory, IsFulfilledAndData isFulfilledAndData, ref modules modules, ref Fulfuilments fulfuilments, ref int mandatoryCounter)
        {
            if (mandatory)
            {
                mandatoryCounter = +1;
                modules.IsFulfilled = isFulfilledAndData.IsFulfilled;
            }

            fulfuilments.IsFulfilled = isFulfilledAndData.IsFulfilled;
            fulfuilments.Data = isFulfilledAndData.Data;

            fulfuilments.ModuleState = UpdateModuleState(isFulfilledAndData.IsFulfilled, fulfuilments.ModuleState);
        }

        public int UpdateModuleState(bool isfulfilled, int _ModuleStates)
        {
            if (isfulfilled)
                _ModuleStates = (int)eModuleState.Completed;
            else
                _ModuleStates = (int)eModuleState.Enabled;

            return _ModuleStates;
        }

        public CreditCardInfo GetCreditCardInfo(int regId)
        {
            CreditCardInfo creditCardInfo = null;
            using (WSCEntities db = new WSCEntities())
            {
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                using (POPlanServices POPlanServices = new POPlanServices())
                {
                    var paymentgateway = new PaymentGateWayAPIs();
                    if (credit != null)
                    {
                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(credit.CreditID);
                        if (!string.IsNullOrWhiteSpace(creditCard.ExpiryDate))
                        {
                            DateTime ExpiryDate = DateTime.Parse(creditCard.ExpiryDate);
                            creditCardInfo = new CreditCardInfo()
                            {
                                ID = credit.CreditID,
                                ALIAS = creditCard.ALIAS,
                                HolderName = creditCard.HolderName,
                                ExpiryDate = ExpiryDate.ToWSCFormat(),// CreditCardExpiryFormat(ExpiryDate),
                                CARDNO = creditCard.CARDNO,
                                CardType = creditCard.CardType,
                                SupportRecurringPayment = POPlanServices.IsCardPriority(POPlanServices.GetProductCode(regId)) ? creditCard.CreditCardBlockedMethodID != 0 ? false : true : false,
                            };
                        }
                    }
                }
            }
            return creditCardInfo;
        }

        public submitCustomerContact submitCustomerContact(string Name, string ContactNumber, string OTP)
        {
            ContactNumber = ContactNumber.Replace(" ", "");
            submitCustomerContact Results = new DataContract.Activations.submitCustomerContact();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

            if (regId != 0)
            {

                // ContactNumber= ContactNumber.
                using (WSCEntities db = new WSCEntities())
                {
                    VerificationOTP ExistVerificationOTP = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(x => x.MSISDN == ContactNumber && x.Status == 1 && x.Code == OTP);
                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ActivationOTP && p.Code == OTP);
                    if (ExistVerification != null || (TestOTP == OTP && AllowedTestOTP))
                    {
                        if ((TestOTP == OTP && AllowedTestOTP) || ExistVerification.ExpiryDate > DateTime.Now)
                        {
                            CustomerContactInfo info = new CustomerContactInfo
                            {
                                RegId = regId,
                                ContactNumber = ContactNumber,
                                Name = Name,
                                SubmitTime = DateTime.Now

                            };
                            db.CustomerContactInfo.Add(info);

                            ContactNumberValidation CNDetails = db.ContactNumberValidation.OrderByDescending(x => x.SubmitTime).FirstOrDefault(x => x.RegId == regId && x.ContactNumber == ContactNumber && x.IsValid == true);
                            if (CNDetails != null)
                                CNDetails.OTPVerificationDone = true;

                            if (ExistVerification != null)
                                ExistVerification.Status = 0;
                            db.SaveChanges();
                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Results;
                        }
                        else
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                            return Results;
                        }
                    }
                    else if (ExistVerificationOTP != null || (TestOTP == OTP && AllowedTestOTP))
                    {
                        if ((TestOTP == OTP && AllowedTestOTP) || ExistVerificationOTP.ExpiryDate > DateTime.Now)
                        {
                            CustomerContactInfo info = new CustomerContactInfo
                            {
                                RegId = regId,
                                ContactNumber = ContactNumber,
                                Name = Name,
                                SubmitTime = DateTime.Now

                            };
                            db.CustomerContactInfo.Add(info);

                            ContactNumberValidation CNDetails = db.ContactNumberValidation.OrderByDescending(x => x.SubmitTime).FirstOrDefault(x => x.RegId == regId && x.ContactNumber == ContactNumber && x.IsValid == true);
                            if (CNDetails != null)
                                CNDetails.OTPVerificationDone = true;


                            if (ExistVerificationOTP != null)
                                ExistVerificationOTP.Status = 0;
                            db.SaveChanges();
                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Results;
                        }
                        else
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                            return Results;
                        }
                    }
                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                    return Results;

                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }


        }

        public SendActivationOTP SendActivationOTP(string MSISDN)
        {
            MSISDN = MSISDN.Replace(" ", "");
            SendActivationOTP Result = new SendActivationOTP();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

            if (regId == 0)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            using (WSCEntities db = new WSCEntities())
            {
                string verficationCode = string.Empty;
                ResponseResult Response = new ResponseResult();

                Registration user = db.Registration.FirstOrDefault(y => y.ID == regId);

                //-------------Main Account --------------------------

                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ActivationOTP);
                if (ExistVerification != null)
                    verficationCode = ExistVerification.Code;
                else
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    Verification verficationTbl = (new Verification
                    {
                        RegID = regId,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.ActivationOTP,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1
                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();
                }

                HttpClientContext.Add("ResponseCode", "OTP");
                HttpClientContext.Add("uniqueDeviceId", MSISDN);
                HttpClientContext.Add("VerficationCode", verficationCode);
                HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);
                HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));

                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;

            }
        }

        public DataContract.Activations.booleanResult token(string Token, string CreationDate, int Category)
        {
            DateTime ExpiryDate = Convert.ToDateTime(CreationDate).ToUniversalTime();
            ExpiryDate = ExpiryDate.AddSeconds(ExpectedExpiryTimeOfAbsherInMin);
            DataContract.Activations.booleanResult tokenResult = new DataContract.Activations.booleanResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {

                    AbsherDetails AbsherDetail = (new AbsherDetails
                    {
                        RegID = regId,
                        Token = Token,
                        ExpiryTime = ExpiryDate,
                        IsValid = true,
                        Category = Category
                    });
                    db.AbsherDetails.Add(AbsherDetail);
                    db.SaveChanges();
                    tokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }

                return tokenResult;

            }

            else
            {
                tokenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return tokenResult;
            }
        }

        public TokenResponse GetToken(int Category)
        {
            TokenResponse GettokenResult = new TokenResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid && x.Category == Category);
                    if (AbsherDetails != null)
                    {
                        GettokenResult.Token = string.IsNullOrEmpty(AbsherDetails.Token) ? AbsherDetails.AbsherToken : AbsherDetails.Token;
                        GettokenResult.ExpiryDate = AbsherDetails.ExpiryTime.ToWSCFormat();

                        GettokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GettokenResult;
                    }
                    else
                    {
                        GettokenResult.Token = null;
                        GettokenResult.ExpiryDate = null;

                        GettokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GettokenResult;
                    }
                }
            }
            else
            {
                GettokenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return GettokenResult;
            }

        }

        public ManualRetryResponse ManualRetryActivation()
        {
            ManualRetryResponse tokenResult = new ManualRetryResponse();
            RequestActivation requestActivation = new RequestActivation();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                Registration UserRegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                Booked_Numbers UserCommitNumber = UserRegistrationDetails.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);
                var Brand = 2;// for VM 
                string ContactPhone = UserCommitNumber.BookedNumber;
                var servicePayment = db.ServicePayment.Where(x => x.RegId == regId).OrderByDescending(x => x.ID).FirstOrDefault(pt => pt.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || pt.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard);

                string Summary = "MSISDN" + " " + ":" + " " + ContactPhone + "," + "Email" + " " + ":" + " " + UserCommitNumber?.Email + "," + "PaymentAuthorizationCode" + " " + ":" + " " + servicePayment.PAYID;
                AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
                {
                    PhoneNo = ContactPhone,
                    Summary = Summary,
                    Description = Summary,
                    Group_ID = "",
                    Priorty = "",
                    Status = "",
                    TicketType = "",
                    TicketCategory = "11",//"End service",
                    SubTicketCategory = "28",// "Final prepaid Deactivation",
                    Attachment = "",
                    ContactPhone = ContactPhone,
                    PendingFor = "",
                    Source = "",
                    numberLimit = "",
                    FileName = "",
                    Brand = Brand,
                    Email = UserCommitNumber?.Email



                });
                tokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return tokenResult;
            }
        }


        public RequestAbsherResponse RequestAbsher(int Category)
        {
            string TransactionId;
            string AbsherIndividualAppDeepLink;

            AbsherCreateJWTTokenResponse _AbsherCreateJWTTokenResponse = new AbsherCreateJWTTokenResponse();
            DateTime ExpiryDate = DateTime.Now;
            ExpiryDate = ExpiryDate.AddSeconds(ExpectedExpiryTimeOfAbsherInMin);
            DataContract.Activations.RequestAbsherResponse AbsherResult = new DataContract.Activations.RequestAbsherResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration UserRegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);

                    CustomerEligibililty customerEligibililtyDetails = UserRegistrationDetails.CustomerEligibililty;



                    if (customerEligibililtyDetails != null && customerEligibililtyDetails.IsEligibile == true)
                    {
                        string _serviceName = null;
                        string _personIdType = null;
                        if (Category == 1) _serviceName = AbsherAuthorizeService_VirginActivation;
                        else if (Category == 2) _serviceName = AbsherAuthorizeService_ReplaceSIM;
                        else
                        {
                            AbsherResult.Response = (new ValidationMsg())[ResponseCode.InvalidCategory].Result;
                            return AbsherResult;
                        }

                        _personIdType = AbsherProxy.GetAbsherFullIdType(customerEligibililtyDetails.IDType);


                        _AbsherCreateJWTTokenResponse = AbsherProxy.CreateJWTToken(new AbsherCreateJWTTokenRequest() { isDealerApp = false, nationalityCode = customerEligibililtyDetails.NationalityID, personId = customerEligibililtyDetails.IDNumber, personIdType = _personIdType, serviceName = _serviceName });

                        if (_AbsherCreateJWTTokenResponse.isSuccess && !string.IsNullOrEmpty(_AbsherCreateJWTTokenResponse.jwttoken))
                        {
                            TransactionId = AbsherProxy.GetJwtClaim(_AbsherCreateJWTTokenResponse.jwttoken, "transactionId");
                            AbsherIndividualAppDeepLink = AbsherProxy.GetJwtClaim(_AbsherCreateJWTTokenResponse.jwttoken, "absherIndividualAppDeepLink");
                        }
                        else
                        {
                            AbsherResult.Response = (new ValidationMsg())[ResponseCode.AbsherRequestFaild].Result;
                            return AbsherResult;
                        }
                    }

                    else
                    {
                        AbsherResult.Response = (new ValidationMsg())[ResponseCode.ValidateMSISDNFirst].Result;
                        return AbsherResult;
                    }

                }

                using (WSCEntities db = new WSCEntities())
                {

                    AbsherDetails AbsherDetail = (new AbsherDetails
                    {
                        RegID = regId,
                        Token = string.Empty,
                        ExpiryTime = ExpiryDate,
                        IsValid = true,
                        Category = Category,
                        transactionId = TransactionId,
                        AbsherToken = null

                    });
                    db.AbsherDetails.Add(AbsherDetail);
                    db.SaveChanges();

                    AbsherResult.AbsherIndividualAppDeepLink = AbsherIndividualAppDeepLink;
                    AbsherResult.TransactionId = TransactionId;
                    AbsherResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }

                return AbsherResult;

            }

            else
            {
                AbsherResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return AbsherResult;
            }

        }

        public AbsherCheckStatusResponse AbsherCheckStatus(int Category)
        {
            AbsherCheckStatusResponse Response = new AbsherCheckStatusResponse();
            AbsherGetStatusJwtTokenResponse GetStatusResonse = new AbsherGetStatusJwtTokenResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId /*&& x.ExpiryTime >= DateTime.Now*/ && x.IsValid && x.Category == Category);
                    if (AbsherDetails != null)
                    {
                        GetStatusResonse = AbsherProxy.GetStatusJwtToken(new AbsherGetStatusJwtTokenRequest() { transactionId = AbsherDetails.transactionId, isDealerApp = false });

                        if (GetStatusResonse.requestStatus == "COMPLETED")

                        {

                            AbsherDetails.AbsherToken = GetStatusResonse.jwttoken;
                            db.SaveChanges();


                            Response.Status = "COMPLETED";
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Response;

                        }

                        else if (GetStatusResonse.requestStatus == "PENDING")
                        {

                            Response.Status = "PENDING";
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                        }

                        else if (GetStatusResonse.requestStatus == "FAILED")
                        {

                            Response.Response = (new ValidationMsg())[ResponseCode.AbsherRequestFaild].Result;
                            return Response;

                        }
                        else if (GetStatusResonse.requestStatus == "EXPIRED")
                        {

                            Response.Response = (new ValidationMsg())[ResponseCode.AbsherEXPIRED].Result;
                            return Response;

                        }
                        else if (GetStatusResonse.requestStatus == "UNMATCHED")
                        {

                            Response.Response = (new ValidationMsg())[ResponseCode.AbsherUNMATCHED].Result;
                            return Response;

                        }
                        else
                        {

                            Response.Response = (new ValidationMsg())[ResponseCode.AbsherRequestFaild].Result;
                            return Response;

                        }

                    }
                    else
                    {

                        Response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        return Response;
                    }
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public PromissoryNoteResponse PromissoryNote()
        {
            PromissoryNoteResponse Response = new PromissoryNoteResponse();

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var RegistrationDetails = db.Registration
                        .FirstOrDefault(x => x.ID == regId && x.IsActive == true);

                    var customerInfo = db.CustomerContactInfo
                        .FirstOrDefault(x => x.RegId == regId);

                    var Plans = db.UserSelectedPlan
                        .FirstOrDefault(x => x.RegId == regId);

                    //--- number details ----//
                    Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.BookingStatus == 0 && x.ProductCode == "12");
                    if (NumberDetails == null)
                    {
                        List<int> customerAgeRange = db.CustomerAgeRange
                        .Where(x => x.MainRegId == regId && x.BookedNumberId != null)
                        .Select(x => x.BookedNumberId.Value)
                        .ToList();

                        NumberDetails = db.Booked_Numbers.FirstOrDefault(x =>
                        customerAgeRange.Contains(x.ID) &&
                        (x.ReservationStatus == 1 || x.ReservationStatus == 3) &&
                         x.BookingStatus == 0 &&
                         x.ProductCode == "12");

                        if (NumberDetails == null)
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.NewNumberNotreserved].Result;

                            return Response;
                        }
                    }



                    if (RegistrationDetails != null &&
                        RegistrationDetails.CustomerEligibililtyID != null && Plans != null)
                    {
                        var client = new RestClient(promissoryBaseUrl);

                        client.Authenticator = new HttpBasicAuthenticator(
   ConfigurationManager.AppSettings["promissory_username"],
   ConfigurationManager.AppSettings["promissory_password"]
);

                        var request = new RestRequest(promissoryUrl, Method.POST);

                        request.AddHeader("Content-Type", "application/json");

                        var body = new
                        {
                            customerNationalId = RegistrationDetails.CustomerEligibililty.IDNumber,
                            customerPhoneNumber = customerInfo?.ContactNumber,
                            cityOfIssuance = RegistrationDetails.CustomerEligibililty.CityID,
                            planId = 1048,//Convert.ToInt16(Plans?.SubscriptionTypeIDs),
                            transactionId = Guid.NewGuid(),
                            channel = "Online",
                            idNumber = RegistrationDetails.CustomerEligibililty.IDNumber

                        }
                    ;

                        request.AddJsonBody(body);


                        var apiResponse = client.Execute<PromissoryNoteResponse>(request);

                        if (apiResponse.IsSuccessful && apiResponse.Data != null)
                        {

                            Response = apiResponse.Data;

                            PromissoryNoteDetails _PromissoryDetails = new PromissoryNoteDetails
                            {
                                PromissoryID = Convert.ToString(apiResponse.Data.id),
                                createdAt = apiResponse.Data.createdAt,
                                updatedAt = apiResponse.Data.updatedAt,
                                status = apiResponse.Data.status,
                                RegID = regId,
                                BookedNumberID = NumberDetails.ID
                            };
                            db.PromissoryNoteDetails.Add(_PromissoryDetails);


                            db.SaveChanges();


                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                            return Response;
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.Failed].Result;
                            return Response;
                        }
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.PaymentIsNotCompleted].Result;
                        return Response;
                    }
                }
            }


            Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            return Response;
        }

        public PromissoryNoteStatusResponse PromissoryNoteStatus()
        {
            var response = new PromissoryNoteStatusResponse();

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            PromissoryNoteDetails promissoryNoteDetails = null;

            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {

                    Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.BookingStatus == 0 && x.ProductCode == "12");
                    if (NumberDetails == null)
                    {
                        List<int> customerAgeRange = db.CustomerAgeRange
                        .Where(x => x.MainRegId == regId && x.BookedNumberId != null)
                        .Select(x => x.BookedNumberId.Value)
                        .ToList();

                        NumberDetails = db.Booked_Numbers.FirstOrDefault(x =>
                        customerAgeRange.Contains(x.ID) &&
                        (x.ReservationStatus == 1 || x.ReservationStatus == 3) &&
                         x.BookingStatus == 0 &&
                         x.ProductCode == "12");

                        if (NumberDetails == null)
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.NewNumberNotreserved].Result;

                            return response;
                        }
                    }
                    promissoryNoteDetails = db.PromissoryNoteDetails.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == NumberDetails.ID);

                    if (promissoryNoteDetails == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.nopindingpromissoryNote].Result;

                        return response;
                    }

                    var client = new RestClient(promissoryBaseUrl);

                    client.Authenticator = new HttpBasicAuthenticator(
ConfigurationManager.AppSettings["promissory_username"],
ConfigurationManager.AppSettings["promissory_password"]
);

                    // Example:
                    // promissoryBaseUrl = "https://domain.com"
                    // promissoryStatusupdateUrl = "/api/v1/promissory-note"

                    var request = new RestRequest(
                        $"{promissoryStatusupdateUrl}/{promissoryNoteDetails.PromissoryID}",
                        Method.GET);



                    request.AddHeader("Accept", "application/json");

                   var apiResponse =client.Execute<PromissoryNoteStatusResponse>(request);

                    if (apiResponse.IsSuccessful && apiResponse.Data != null)
                    {
                        promissoryNoteDetails.status = apiResponse.Data.status;
                        promissoryNoteDetails.updatedAt = Convert.ToString(apiResponse.Data.updatedAt);

                        db.SaveChanges();
                        // Update local values from API response
                        response.id = apiResponse.Data.id;
                        response.status = apiResponse.Data.status;
                        response.updatedAt = apiResponse.Data.updatedAt;

                        // Optional
                        response.isClaimed = apiResponse.Data.isClaimed;
                        response.totalAmount = apiResponse.Data.totalAmount;

                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    else
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }

                    return response;
                }

            }


            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }
        }
    }

}



