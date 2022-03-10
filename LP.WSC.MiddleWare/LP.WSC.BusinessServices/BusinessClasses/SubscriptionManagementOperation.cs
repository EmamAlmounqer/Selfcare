
using System.Configuration;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessLogic.Modules.SubscriptionManagement;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ResponseDataContract;
using System;

namespace LP.WSC.BusinessServices.BusinessClasses
{
    public class SubscriptionManagementOperation : OperationBase
    {

        private ResponseResult Result { get; set; }
        private ValidationMsg validationMsg { get; set; }



        public SubscriptionManagementOperation(WCF.Validation.Engine.ModelState ModelState)
            : base(ModelState)
        {
            Result = new ResponseResult();
            validationMsg = new ValidationMsg();
        }

       // private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string CRMValidResult = ConfigurationManager.AppSettings["CRMValidResult"];


        public ChangeNumberResponse ChangeNumber(string OldMSISDN, string BookingCode)
        {
            LP.Core.Utilities.Logging.LPLogger.Information("changeNumber_2");
            ChangeNumberResponse result = new ChangeNumberResponse();
            string newMSISDN = string.Empty;
            if (IsLogin())
            {
                OldMSISDN = ClientContext.Instance["MSISDN"];
                LP.Core.Utilities.Logging.LPLogger.Information("changeNumber_3");
                SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
                int response = SubscriptionManagement.ChangeNumber(OldMSISDN, BookingCode,out newMSISDN);
                LP.Core.Utilities.Logging.LPLogger.Information("changeNumber_6_" + response.ToString());
                if (response == 0)
                {
                    result.Response = validationMsg[ResponseCode.Success].Result;
                    result.NewMSISDN = newMSISDN;
                }
                else if (response == 1)
                {
                    result.Response = validationMsg[ResponseCode.SubscriptionNotFound].Result;
                    //result.result = false;
                }
                else if (response == 2)
                {
                    result.Response = validationMsg[ResponseCode.AccessDenied].Result;
                    //result.result = false;
                }
                else if (response == 3)
                {
                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    //result.result = false;
                }
                else if (response == 4)
                {
                    result.Response = validationMsg[ResponseCode.NetworkConnectionError].Result;
                   // result.result = false;
                }
                else if (response == 5)
                {
                    result.Response = validationMsg[ResponseCode.PhoneNumberNotFound].Result;
                    //result.result = false;
                }
                else if (response == 7)
                {
                    result.Response = validationMsg[ResponseCode.NobillRelatedError].Result;
                    //result.result = false;
                }
                else if (response == 14)
                {
                    result.Response = validationMsg[ResponseCode.TransferAccountFundIsUnsuccessful].Result;
                    //result.result = false;
                }
                else if (response == 15)
                {
                    result.Response = validationMsg[ResponseCode.TransferCountersFundsIsNotSuccessful].Result;
                    //result.result = false;
                }
                else if (response == 17)
                {
                    result.Response = validationMsg[ResponseCode.MSISDNLengthIsNotCorrectItShouldBe11Digits].Result;
                    //result.result = false;
                }
                else if (response == 19)
                {
                    result.Response = validationMsg[ResponseCode.ProvisioningError].Result;
                    //result.result = false;
                }
                else if (response == -1)
                {
                    result.Response = validationMsg[ResponseCode.Nobookingreservationfound].Result;
                    //result.result = false;
                }

                else
                {
                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    //result.result = false;
                }

            }
            else
            {
                LP.Core.Utilities.Logging.LPLogger.Information("changeNumber_7");
                //result.result = false;
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
        public booleanResult SIMReplacement(string OldMSISDN, string NewMSISDN, string OldSimPUK)
        {
            booleanResult result = new booleanResult();
            if (IsLogin())
            {
                SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
                int response = SubscriptionManagement.SIMReplacement(OldMSISDN, NewMSISDN, OldSimPUK);
                if (response == 0)
                {
                    result.Response = validationMsg[ResponseCode.Success].Result;
                    result.result = true;
                }
                else if (response == 1)
                {
                    result.Response = validationMsg[ResponseCode.SubscriptionNotFound].Result;
                    result.result = false;
                }
                else if (response == 2)
                {
                    result.Response = validationMsg[ResponseCode.AccessDenied].Result;
                    result.result = false;
                }
                else if (response == 3)
                {
                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    result.result = false;
                }
                else if (response == 4)
                {
                    result.Response = validationMsg[ResponseCode.NetworkConnectionError].Result;
                    result.result = false;
                }
                else if (response == 5)
                {
                    result.Response = validationMsg[ResponseCode.PhoneNumberNotFound].Result;
                    result.result = false;
                }
                else if (response == 7)
                {
                    result.Response = validationMsg[ResponseCode.NobillRelatedError].Result;
                    result.result = false;
                }
                else if (response == 14)
                {
                    result.Response = validationMsg[ResponseCode.TransferAccountFundIsUnsuccessful].Result;
                    result.result = false;
                }
                else if (response == 15)
                {
                    result.Response = validationMsg[ResponseCode.TransferCountersFundsIsNotSuccessful].Result;
                    result.result = false;
                }
                else if (response == 17)
                {
                    result.Response = validationMsg[ResponseCode.MSISDNLengthIsNotCorrectItShouldBe11Digits].Result;
                    result.result = false;
                }
                else if (response == 19)
                {
                    result.Response = validationMsg[ResponseCode.ProvisioningError].Result;
                    result.result = false;
                }
                else
                {
                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    result.result = false;
                }
            }
            else
            {
                result.result = false;
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
        public ViewPUKcodeResponse ViewPUKcode()
        {
            SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
            ViewPUKcodeResponse ViewPUKcode = new ViewPUKcodeResponse();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];

                ViewPUKcode = SubscriptionManagement.ViewPUKcode(MSISDN);
                if (ViewPUKcode.PUKcode != null)
                {
                    ViewPUKcode.Response = validationMsg[ResponseCode.Success].Result;
                    ViewPUKcode.Response.IsSuccess = true;
                }
                else
                {
                    ViewPUKcode.Response = validationMsg[ResponseCode.FAILED].Result;
                    ViewPUKcode.Response.IsSuccess = false;
                }
            }
            else
            {
                ViewPUKcode.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return ViewPUKcode;
        }
        public booleanResult MigratePostToPre(string PPLCode)
        {
            booleanResult booleanResultObj = new booleanResult();
            CRMResponse MigratePostToPreObj = new CRMResponse();
            if (IsLogin())
            {
                SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
                string MSISDN = ClientContext.Instance["MSISDN"];
                MigratePostToPreObj = SubscriptionManagement.MigratePostToPre(MSISDN,PPLCode);

                //if (MigratePostToPreObj.ErrorCode == "0")
                //{
                //    ResponseResultObj = validationMsg[ResponseCode.Success].Result;
                //    ResponseResultObj.IsSuccess= true;
                //}
               //else if (MigratePostToPreObj.ErrorCode == "API926")
               // {
               //     ResponseResultObj = validationMsg[ResponseCode.InvalidUsernameOrPassword].Result;
               //     ResponseResultObj.IsSuccess = false;
               // }
               // else if (MigratePostToPreObj.ErrorCode == "API320")
               // {
               //     ResponseResultObj = validationMsg[ResponseCode.PostToPreMigrationFailed].Result;
               //     ResponseResultObj.IsSuccess = false;
               // }
               // else if (MigratePostToPreObj.ErrorCode == "API026")
               // {
               //     ResponseResultObj = validationMsg[ResponseCode.IncorrectPhoneNumber].Result;
               //     ResponseResultObj.IsSuccess = false;
               // }
               // else if (MigratePostToPreObj.ErrorCode == "API318")
               // {
               //     ResponseResultObj = validationMsg[ResponseCode.CannotProceedThisAccountHasOpenInvoices].Result;
               //     ResponseResultObj.IsSuccess = false;
               // }
               // else if (MigratePostToPreObj.ErrorCode == "API319")
               // {
               //     ResponseResultObj = validationMsg[ResponseCode.AccountActivationFailed].Result;
               //     ResponseResultObj.IsSuccess = false;
               // }
               // else if (MigratePostToPreObj.ErrorCode == "API310")
               // {
               //     ResponseResultObj = validationMsg[ResponseCode.ErrorInPerformingTransferFromDeposit].Result;
               //     ResponseResultObj.IsSuccess = false;
               // }
                //else
                //{
                if (MigratePostToPreObj.ErrorCode == CRMValidResult)
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.Success].Result;
                        booleanResultObj.Response.IsSuccess = true;
                        booleanResultObj.result = true;
                    }
                    else
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                        booleanResultObj.Response.ErrorMessage = MigratePostToPreObj.ErrorMessage;
                        booleanResultObj.Response.IsSuccess = false;
                        booleanResultObj.result = false;
                    }
                 
                


            }
            else
            {
                booleanResultObj.Response.IsSuccess = false;
                booleanResultObj.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                booleanResultObj.result = false;
            }
            return booleanResultObj;

        }

        public booleanResult MigratePreToPost(string PPLcode)
        {
            var booleanResultObj = new booleanResult{Response = {IsSuccess = false},result = false};
            if (IsLogin())
            {
                var subscriptionManagement = new SubscriptionManagement();
                string MSISDN = ClientContext.Instance["MSISDN"];
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                CRMResponse mCrmResponse = subscriptionManagement.MigratePreToPost(MSISDN, PPLcode, regId);

                if (mCrmResponse.ErrorCode == CRMValidResult)
                {
                    booleanResultObj.Response = validationMsg[ResponseCode.Success].Result;
                    booleanResultObj.Response.IsSuccess = true;
                    booleanResultObj.result = true;
                    var securityManagement = new BusinessLogic.Modules.SecurityManagement.SecurityManagement();
                    securityManagement.ClearSessionsDBbyMSISDN(MSISDN);
                    try
                    {
                        LP.WSC.BusinessLogic.Modules.CreditManagement.CreditManagement CreditManagementObj =
                            new LP.WSC.BusinessLogic.Modules.CreditManagement.CreditManagement();
                        int Result;
                        CreditManagementObj.UnsubscribeThreshold(Convert.ToInt32(ClientContext.Instance["RegId"]), out Result);
                    }
                    catch (Exception ex) { throw ex; }
                }
                else switch (mCrmResponse.ErrorCode.ToUpper())
                {
                    case "API323":
                        booleanResultObj.Response = validationMsg[ResponseCode.PretoPostMigrationFailed].Result;
                        break;
                    case "API338":
                        booleanResultObj.Response = validationMsg[ResponseCode.ThisPricePlanDoesnotExist].Result;
                        break;
                    case "API026":
                        booleanResultObj.Response = validationMsg[ResponseCode.IncorrectPhoneNumberC].Result;
                        break;
                    case "API321":
                        booleanResultObj.Response = validationMsg[ResponseCode.CustomerMustbe18YearsorOlder].Result;
                        break;
                    case "API319":
                        booleanResultObj.Response = validationMsg[ResponseCode.AccountActivationFailedC].Result;
                        break;
                    case "API322":
                        booleanResultObj.Response = validationMsg[ResponseCode.CustomerMustbeSaudiArabian].Result;
                        break;
                    case "API370":
                        booleanResultObj.Response = validationMsg[ResponseCode.NotActiveNotPrimarySubscription].Result;
                        break;

                    case "3":
                        booleanResultObj.Response = validationMsg[ResponseCode.Thesubscriberdoesnothaveenoughbalance].Result;
                        break;

                    default:
                        booleanResultObj.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                        break;
                }
            }
            else booleanResultObj.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            return booleanResultObj;
        }

        public ExchangePricePlanResults ExchangePricePlan(string PPLcode, string alias, string Amount, bool useSavedCard)
        {
            booleanResult booleanResultObj = new booleanResult();
            CRMResponse CRMResponseeObj = new CRMResponse();

             ExchangePricePlanResults ExchangePricePlanResultsObj=new ExchangePricePlanResults();
             int responseCode=0;
            if (IsLogin())
            {
                SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
                string MSISDN = ClientContext.Instance["MSISDN"];
                CRMResponseeObj = SubscriptionManagement.ExchangePricePlan(MSISDN, PPLcode, alias, Amount, useSavedCard, out ExchangePricePlanResultsObj, out responseCode);
                string errormsg = ExchangePricePlanResultsObj.Response.ErrorMessage;
                if (responseCode == 1)
                {
                    ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.PaymentError].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    return ExchangePricePlanResultsObj; 
                }

               else if (responseCode == 2)
                {
                    ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.PaymentOrderIdNotExist].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    return ExchangePricePlanResultsObj;
                }
               else if (responseCode == 3)
                {
                    ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.EmailIsNullOrEmpty].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    return ExchangePricePlanResultsObj;
                }

               else if (responseCode == 4)
                {
                    ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.Thisserviceonlyforpostpaid].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    return ExchangePricePlanResultsObj;
                }

                else if (responseCode == 5)
                {
                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                    ExchangePricePlanResultsObj.Response.ErrorMessage = errormsg;
                    return ExchangePricePlanResultsObj;
                }
                else if (responseCode == 6)
                {


                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                    ExchangePricePlanResultsObj.Response.ErrorMessage = errormsg;
                    return ExchangePricePlanResultsObj;
                }
                else if (responseCode == 7)
                {
                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = true;
                    return ExchangePricePlanResultsObj;
                }
                else if (responseCode == 9)
                {
                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }

                else if (responseCode == 10)
                {
                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                }
                else if (responseCode == 11)
                {
                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                }
                else if (responseCode == 18)
                {
                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.InvalidCreditCard].Result;
                }
                else if (responseCode == 19)
                {
                    ExchangePricePlanResultsObj.Response = (new ValidationMsg())[ResponseCode.yourTransactionIsUnderProcessing].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = true;
                    return ExchangePricePlanResultsObj;
                }
                else if (CRMResponseeObj.ErrorCode == CRMValidResult)
                {
                    ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.Success].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = true;
                   
                    //ExchangePricePlanResultsObj.result = true;
                }

                else if (CRMResponseeObj.ErrorCode == validationMsg[ResponseCode.UnknownVanityLevelForThisNumber].Result.Code.ToString())
                {
                    ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.UnknownVanityLevelForThisNumber].Result;
                    ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    // ExchangePricePlanResultsObj.result = false;
                }
                else
                {
                    //Exchange Price Plane

                    if (CRMResponseeObj.ErrorCode.ToUpper() == "API344")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.NotAValidPricePlan].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API345")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.ExchangePricePlanFailed].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API348")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.TheExchangedPricePlansShouldHaveTheSameType].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API349")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.YouDontHaveEnoughBalanceToProceedWithPricePlanUpgrade].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API350")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.ThisContractAlreadyHasAScheduledDowngradeRequest].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API371")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotExchangeaPrepaidPricePlan].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }


                  //payment eska

                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API026")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.Incorrect_PhoneNumber].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API351")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.InvalidPaymentChannel].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API354")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotProceedWithMinusAmount].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API356")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.Cannotenterafuturepaymentpleasechangethepaymentdate].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API357")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.Cannotenterapaymentwith0amountpleasechangethepaymentamount].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API358")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.Cannotperformapaymentbeforeapreviouspaymentpleasechangethepaymentdate].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API359")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotperformapaymentbeforeTheterminationdatepleasechangethepaymentdate].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API360")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.ThereisnoAdvancedCashinyourbalance].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API361")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.ThereisnotenoughAdvancedCashinyourbalance].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    //PRICE PLAN VALIDATION 

                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API366" || CRMResponseeObj.ErrorCode.ToUpper() == "API336")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.PricePlanExchangeisAllowedforPostpaidSubscriptionsOnly].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API318")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotProceed_ThisAccountHasOpenInvoices].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API337")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.YouCannotExchangeaPricePlanwithItself].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API338")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.ThisPricePlanDoesnotExist].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API339")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotExchangeaPricePlanforaTerminatedAccount].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API340")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotExchangeaPostpaidPricePlanforaPrepaidAccount].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API341")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotAddThisPricePlantotheAccount_ThereareAccountLevelProductsorServiceswithnoPayingParty].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API342")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CannotAddthisPricePlan_ThereareSUSPENDEDSubscriptionwhoUsetheOldPricePlan].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API303")
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.UnexpectedErrorCRM].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;

                    }
                    else
                    {
                        ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                        ExchangePricePlanResultsObj.Response.IsSuccess = false;
                    }
                }
            }
            else
            {
                ExchangePricePlanResultsObj.Response.IsSuccess = false;
                ExchangePricePlanResultsObj.Response = validationMsg[ResponseCode.CallloginFirst].Result;
               // ExchangePricePlanResultsObj.result = false;
            }

            return ExchangePricePlanResultsObj;
        }


        public booleanResult ConfirmExchangePricePlan(string  orderID,string status)
        {
            booleanResult booleanResultObj = new booleanResult();
            CRMResponse CRMResponseeObj = new CRMResponse();

            int responseCode = 0;
            if (IsLogin())
            {
                SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
                string MSISDN = ClientContext.Instance["MSISDN"];
                CRMResponseeObj = SubscriptionManagement.ConfirmExchangePricePlan(orderID,status, out responseCode);
                string errormsg = CRMResponseeObj.ErrorMessage;
                if (responseCode == 1)
                {
                    booleanResultObj.Response = validationMsg[ResponseCode.PaymentError].Result;
                    booleanResultObj.Response.IsSuccess = false;
                }

               else if (responseCode == 2)
                {
                    booleanResultObj.Response = validationMsg[ResponseCode.PaymentOrderIdNotExist].Result;
                    booleanResultObj.Response.IsSuccess = false;
                }
               
                else if (responseCode == 7)
                {
                    booleanResultObj.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                  //  booleanResultObj.Response.ErrorMessage = errormsg;
                }

                else if (CRMResponseeObj.ErrorCode == CRMValidResult)
                {
                    booleanResultObj.Response = validationMsg[ResponseCode.Success].Result;
                    booleanResultObj.Response.IsSuccess = true;
                    booleanResultObj.result = true;
                    //ExchangePricePlanResultsObj.result = true;
                }

                else if (CRMResponseeObj.ErrorCode == validationMsg[ResponseCode.UnknownVanityLevelForThisNumber].Result.Code.ToString())
                {
                    booleanResultObj.Response = validationMsg[ResponseCode.UnknownVanityLevelForThisNumber].Result;
                    booleanResultObj.Response.IsSuccess = false;
                    // ExchangePricePlanResultsObj.result = false;
                }
                else
                {
                        
                    // Exchange Price Plane
                    if (CRMResponseeObj.ErrorCode.ToUpper() == "API344")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.NotAValidPricePlan].Result;
                        booleanResultObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API345")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.ExchangePricePlanFailed].Result;
                        booleanResultObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API348")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.TheExchangedPricePlansShouldHaveTheSameType].Result;
                        booleanResultObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API349")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.YouDontHaveEnoughBalanceToProceedWithPricePlanUpgrade].Result;
                        booleanResultObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API350")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.ThisContractAlreadyHasAScheduledDowngradeRequest].Result;
                        booleanResultObj.Response.IsSuccess = false;
                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API371")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotExchangeaPrepaidPricePlan].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }




//payment service Eksa


                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API026")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.Incorrect_PhoneNumber].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API351")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.InvalidPaymentChannel].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API354")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotProceedWithMinusAmount].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API356")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.Cannotenterafuturepaymentpleasechangethepaymentdate].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API357")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.Cannotenterapaymentwith0amountpleasechangethepaymentamount].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API358")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.Cannotperformapaymentbeforeapreviouspaymentpleasechangethepaymentdate ].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API359")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotperformapaymentbeforeTheterminationdatepleasechangethepaymentdate].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API360")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.ThereisnoAdvancedCashinyourbalance].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API361")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.ThereisnotenoughAdvancedCashinyourbalance].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }

                           //PRICE PLAN VALIDATION 

                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API366" || CRMResponseeObj.ErrorCode.ToUpper() == "API336")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.PricePlanExchangeisAllowedforPostpaidSubscriptionsOnly].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API318")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotProceed_ThisAccountHasOpenInvoices].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API337")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.YouCannotExchangeaPricePlanwithItself].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API338")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.ThisPricePlanDoesnotExist].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API339")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotExchangeaPricePlanforaTerminatedAccount].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API340")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotExchangeaPostpaidPricePlanforaPrepaidAccount].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API341")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotAddThisPricePlantotheAccount_ThereareAccountLevelProductsorServiceswithnoPayingParty].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }
                    else if (CRMResponseeObj.ErrorCode.ToUpper() == "API342")
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CannotAddthisPricePlan_ThereareSUSPENDEDSubscriptionwhoUsetheOldPricePlan].Result;
                        booleanResultObj.Response.IsSuccess = false;

                    }


                    else
                    {
                        booleanResultObj.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                        booleanResultObj.Response.IsSuccess = false;
                    }
                }
            }
            else
            {
                booleanResultObj.Response.IsSuccess = false;
                booleanResultObj.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                // ExchangePricePlanResultsObj.result = false;
            }

            return booleanResultObj;
        }


        public strandedToPremiumUpgradeFeeResponse GetstrandedToPremiumUpgradeFee()
        {
            strandedToPremiumUpgradeFeeResponse strandedToPremiumUpgradeFeeResponseObj = new strandedToPremiumUpgradeFeeResponse();
            if (IsLogin())
            {
                string CRMvalidValue = string.Empty;
                SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
                string MSISDN = ClientContext.Instance["MSISDN"];
                strandedToPremiumUpgradeFeeResponseObj = SubscriptionManagement.GetstrandedToPremiumUpgradeFee(MSISDN, out CRMvalidValue);
                if (strandedToPremiumUpgradeFeeResponseObj != null)
                {
                    strandedToPremiumUpgradeFeeResponseObj.Response = validationMsg[ResponseCode.Success].Result;
                }
                else if (CRMvalidValue != CRMValidResult)
                {
                    strandedToPremiumUpgradeFeeResponseObj.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    strandedToPremiumUpgradeFeeResponseObj.Response.Code = validationMsg[ResponseCode.CRMGeneralError].Result.Code;
                }
                else
                {
                    strandedToPremiumUpgradeFeeResponseObj.Response = validationMsg[ResponseCode.Failure].Result;
                }
            }
            else
            {
                strandedToPremiumUpgradeFeeResponseObj.Response.IsSuccess = false;
                strandedToPremiumUpgradeFeeResponseObj.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return strandedToPremiumUpgradeFeeResponseObj;
        }

        public MigratePreToPostPricePlansResponse GetPostPaidPricePlans(string lang)
        {
            SubscriptionManagement SubscriptionManagement = new SubscriptionManagement();
            MigratePreToPostPricePlansResponse PreToPostPricesPlanResponse = new MigratePreToPostPricePlansResponse();


            PreToPostPricesPlanResponse = SubscriptionManagement.GetPostPaidPricePlans(lang);
            if (PreToPostPricesPlanResponse.PreToPostPricePlan != null && PreToPostPricesPlanResponse.PreToPostPricePlan.Count > 0)
                {
                    PreToPostPricesPlanResponse.Response = validationMsg[ResponseCode.Success].Result;
                    PreToPostPricesPlanResponse.Response.IsSuccess = true;
                }
                else
                {
                    PreToPostPricesPlanResponse.Response = validationMsg[ResponseCode.FAILED].Result;
                    PreToPostPricesPlanResponse.Response.IsSuccess = false;
                }


            return PreToPostPricesPlanResponse;
        }
    }
}
