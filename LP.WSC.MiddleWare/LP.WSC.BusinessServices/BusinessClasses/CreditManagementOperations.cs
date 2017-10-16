/**********************************************************************************/
/*Class Name    :  CreditManagementOperations.cs                                  */
/*Created By    :  Osama alkhalaf [abu zaid]                                      */
/*Creation Date  :  16/07/2014                                                     */
/*Comment       : BusinessClasses in  LP.WSC.BusinessServices                     */
/**********************************************************************************/

#region ============ Definition ==================
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using LP.WSC.BusinessLogic.Modules;
using LP.WSC.BusinessLogic.Modules.CreditManagement;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.DataContracts;
#endregion


namespace LP.WSC.BusinessServices.BusinessClasses
{
    public class CreditManagementOperations : OperationBase
    {
        #region Private Properties

        private ResponseResult Result { get; set; }
        private ValidationMsg ValidationMsg { get; set; }
        private readonly static string CrmValidResult = ConfigurationManager.AppSettings["CRMValidResult"];

        #region ------------- Constructor --------------
        public CreditManagementOperations(WCF.Validation.Engine.ModelState ModelState)
            : base(ModelState)
        {
            Result = new ResponseResult();
            ValidationMsg = new ValidationMsg();
        }
        #endregion

        #endregion

        #region Method :: RegisterCreditCard
        public RegisterCreditCardRespinse RegisterCreditCard(string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate)
        {
            var creditCard = new RegisterCreditCardRespinse();
            if (IsLogin())
            {
                string regId = ClientContext.Instance["RegId"];
                int response;
                using (var creditManagement = new CreditManagement())
                {
                    creditCard.ID = creditManagement.RegisterCreditCard(regId, ALIAS, CARDNO, CardType, HolderName, ExpiryDate, out response).ToString();
                }
                if (response == 0) creditCard.Response = ValidationMsg[ResponseCode.Success].Result;
                else if (response == 1) creditCard.Response = ValidationMsg[ResponseCode.Thecardisalreadyinuse].Result;
                else if (response == 3) creditCard.Response = ValidationMsg[ResponseCode.DataValiationError].Result;
                else if (response == 22) creditCard.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                else creditCard.Response = ValidationMsg[ResponseCode.FAILED].Result;
            }
            else creditCard.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return creditCard;
        }

        public RegisterCreditCardWithVerificationResults RegisterCreditCardWithVerification(string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate)
        {
            var RegisterCreditCardWithVerificationResults = new RegisterCreditCardWithVerificationResults();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                string regId = ClientContext.Instance["RegId"];
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    RegisterCreditCardWithVerificationResults = creditManagement.RegisterCreditCardWithVerification(regId, ALIAS, CARDNO, CardType, HolderName, ExpiryDate, out responseCode);

                }
                string errormsg = RegisterCreditCardWithVerificationResults.Response.ErrorMessage;
                if (responseCode == 0)
                {
                    RegisterCreditCardWithVerificationResults.Response = ValidationMsg[ResponseCode.Success].Result;
                    RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;

                }
                else if (responseCode == 1)
                {
                    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                }

                else if (responseCode == 2)
                {
                    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.Thecardisalreadyinuse].Result;
                }
                //else if (responseCode == 3)
                //{
                //    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.AuthorizationError].Result;
                //}
                else if (responseCode == 4)
                {
                    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                    RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
                }
                else if (responseCode == 5)
                {
                    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                    RegisterCreditCardWithVerificationResults.Response.ErrorMessage = errormsg;
                }
                else if (responseCode == 6)
                {
                    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                    RegisterCreditCardWithVerificationResults.Response.ErrorMessage = errormsg;
                }

                //else if (responseCode == 7)
                //{
                //    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.AuthorDeletionRefused].Result;
                //}
                //else if (responseCode == 14)
                //    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                //else if (responseCode == 15)
                //    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == 16)
                    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result;
                //else if (responseCode == 17)
                //    RegisterCreditCardWithVerificationResults.Response =
                //        (new ValidationMsg())[ResponseCode.DenominationNotSupported].Result;
                //else if (responseCode == 22)
                //    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                //else if (responseCode == 23)
                //    RegisterCreditCardWithVerificationResults.Response =
                //        (new ValidationMsg())[ResponseCode.Thisserviceonlyforprepaid].Result;
                else
                    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else RegisterCreditCardWithVerificationResults.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return RegisterCreditCardWithVerificationResults;
        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerification(string orderId, string status)
        {
            var oBooleanResult = new ConfirmRegisterCreditCardWithVerificationResult { result = false };
            if (IsLogin())
            {
                string regId = ClientContext.Instance["RegId"];
                string MSISDN = ClientContext.Instance["MSISDN"];
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    string Note = string.Empty;
                    creditManagement.ConfirmRegisterCreditCardWithVerification(orderId, status, out responseCode, out Note);
                    oBooleanResult.Note =Note;
                }
                if (responseCode == 0)
                {
                    oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    oBooleanResult.result = true;
                }
                else if (responseCode == 1)
                {
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.RefundWasRefused].Result;
                }
                //else if (responseCode == 2)
                //{
                //    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentRefundError].Result;
                //}
                //else if (responseCode == 3)
                //{
                //    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.AuthorizationError].Result;
                //}
                else if (responseCode == 5)
                {
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                }
                //else if (responseCode == 6)
                //    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                //else if (responseCode == 7)
                //    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.AuthorDeletionRefused].Result;
                //else if (responseCode == 14)
                //    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                //else if (responseCode == 15)
                //    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == 16)
                {
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result;
                }
                //else if (responseCode == 22)
                //    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                else
                {
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }

            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;

        }

        #endregion

        #region Method :: ChangeCreditCardInfo
        public booleanResult ChangeCreditCardInfo(string ID, string ALIAS, string CARDNO, string CardType, string HolderName, string ExpiryDate)
        {
            var booleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int response;
                string regId = ClientContext.Instance["RegId"];
                bool result;
                using (var creditManagement = new CreditManagement())
                {
                    result = creditManagement.ChangeCreditCardInfo(Convert.ToInt16(ID), regId, ALIAS, CARDNO, CardType, HolderName, ExpiryDate, out response);
                }
                if (result && response == 0)
                {
                    booleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    booleanResult.result = true;
                }
                else if (response == 1) booleanResult.Response = ValidationMsg[ResponseCode.Thecardisalreadyinuse].Result;
                else if (response == 2) booleanResult.Response = ValidationMsg[ResponseCode.Notfoundanydata].Result;
                else if (response == 22) booleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                else booleanResult.Response = ValidationMsg[ResponseCode.LpGeneralerror].Result;
            }
            else booleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return booleanResult;
        }
        #endregion

        #region Method :: GeCredittCardInfo
        public CreditCardResponse GeCredittCardInfo()
        {
            var creditCardResponse = new CreditCardResponse();
            if (IsLogin())
            {
                string regId = ClientContext.Instance["RegId"];
                int response;
                List<CreditCardInfoResp> creditCardInfoList;
                using (var creditManagement = new CreditManagement())
                {
                    creditCardInfoList = creditManagement.GeCredittCardInfo(regId, out response);
                }
                if (creditCardInfoList != null && creditCardInfoList.Count > 0)
                {
                    creditCardResponse.result = creditCardInfoList;
                    creditCardResponse.Response = ValidationMsg[ResponseCode.Success].Result;
                }
                else
                {
                    if (response == 0) creditCardResponse.Response = ValidationMsg[ResponseCode.Notfoundanydata].Result;
                    else if (response == 22) creditCardResponse.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                    else creditCardResponse.Response = ValidationMsg[ResponseCode.FAILED].Result;
                }
            }
            else creditCardResponse.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return creditCardResponse;
        }
        #endregion

        #region Method :: CheckSubscribeThreshold

        public CheckSubscribeThresholdResponse CheckSubscribeThreshold(string msisdn)
        {
            CheckSubscribeThresholdResponse CheckSubscribeThresholdResponseObj = new CheckSubscribeThresholdResponse();
            if (IsLogin())
            {
                int regId = -99;
                if (string.IsNullOrEmpty(msisdn)) regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                try
                {
                    using (var creditManagement = new CreditManagement())
                    {
                        CheckSubscribeThresholdResponseObj.Denomination = creditManagement.CheckSubscribeThreshold(regId, msisdn);
                    }
                    if(!string.IsNullOrEmpty(CheckSubscribeThresholdResponseObj.Denomination))
                        CheckSubscribeThresholdResponseObj.Response = ValidationMsg[ResponseCode.Success].Result;
                    else
                        CheckSubscribeThresholdResponseObj.Response = ValidationMsg[ResponseCode.YouarealreadyNotsubscribed].Result;
                }
                catch
                {
                    CheckSubscribeThresholdResponseObj.Response = ValidationMsg[ResponseCode.FAILED].Result;
                }

            }
            else CheckSubscribeThresholdResponseObj.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return CheckSubscribeThresholdResponseObj;
        }

        #endregion

        #region Method :: CheckSubscribeRecurrent

        public booleanResult CheckSubscribeRecurrent(string msisdn)
        {
            var oBooleanResult = new booleanResult();
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                try
                {
                    using (var creditManagement = new CreditManagement())
                    {
                        oBooleanResult.result = creditManagement.CheckSubscribeRecurrent(regId);
                    }
                    oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                }
                catch
                {
                    oBooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
                }

            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;
        }

        #endregion

        #region Method :: CheckSubscribeBillThreshold

        public booleanResult CheckSubscribebillRecurrent(string msisdn)
        {
            var obooleanResult = new booleanResult();
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                try
                {
                    using (var creditManagement = new CreditManagement())
                    {
                        obooleanResult.result = creditManagement.CheckSubscribeBillRecurrent(regId);
                    }
                    if (obooleanResult.result)
                    {
                        obooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    }
                    else
                    {
                        obooleanResult.Response = ValidationMsg[ResponseCode.SubscriptionNotFound].Result;
                    }
                }
                catch
                {
                    obooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
                }

            }
            else obooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obooleanResult;
        }

        #endregion

        #region Method :: changeVirginPin
        public booleanResult changeVirginPin(string MSISDN, string PIN)
        {
            var obooleanResult = new booleanResult { result = false };

            if (IsLogin())
            {
                int response;
                using (var creditManagement = new CreditManagement())
                {
                    response = creditManagement.ChangeVirginPin(MSISDN, PIN);
                }
                if (response == 0)
                {
                    obooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    obooleanResult.result = true;
                }
                else if (response == 5) obooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                else obooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
            }
            else obooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obooleanResult;

        }
        #endregion

        #region Method :: UnSubscribeRecurrent
        public booleanResult UnSubscribeRecurrent()
        {
            var obooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.UnSubscribeRecurrent(regId, out responseCode);
                }
                if (responseCode == 0)
                {
                    obooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    obooleanResult.result = true;
                }
                else if (responseCode == 1) obooleanResult.Response = ValidationMsg[ResponseCode.YouarealreadyNotsubscribed].Result;
                else if (responseCode == 22) obooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                else obooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
            }
            else obooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obooleanResult;
        }
        #endregion

        #region Method :: SubscribeRecurrent
        public booleanResult SubscribeRecurrent(int dayOfMonth, string denominationID, int cardid)
        {
            var obooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.SubscribeRecurrent(regId, dayOfMonth, denominationID, cardid, out responseCode);
                }
                if (responseCode == 0)
                {
                    obooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    obooleanResult.result = true;
                }
                else if (responseCode == 1) obooleanResult.Response = ValidationMsg[ResponseCode.Youarealreadysubscribed].Result;
                else if (responseCode == 3) obooleanResult.Response = ValidationMsg[ResponseCode.InvalidCreditCard].Result;
                else if (responseCode == 22) obooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                else obooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
            }
            else obooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obooleanResult;
        }
        #endregion

        #region Method :: UnsubscribeThreshold
        public booleanResult UnsubscribeThreshold()
        {
            var obBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.UnsubscribeThreshold(regId, out responseCode);
                }
                switch (responseCode)
                {
                    case 0:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                        obBooleanResult.result = true;
                        break;
                    case 99:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.YouarealreadyNotsubscribed].Result;
                        break;
                    case 3:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Accountnotfound].Result;
                        break;
                    case 22:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    default:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
                        break;
                }
            }
            else obBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obBooleanResult;
        }
        #endregion

        #region Method :: RechargOnThresholdAmountLow

        public booleanResult RechargOnThresholdAmountLow(string msisdn)
        {
            var oBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int response;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.RechargOnThresholdAmountLow(msisdn, out response);
                }
                switch (response)
                {
                    case 0:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                        oBooleanResult.result = true;
                        break;
                    case 1:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.YouarealreadyNotsubscribed].Result;
                        break;
                    case 3:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.WaitingpreviousRequesttocomplete].Result;
                        break;
                    case 2:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.InvalidCreditCard].Result;
                        break;
                    case 4:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.PaidNotCharged].Result;
                        break;
                    case 5:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.TheCreditCardHadBeenExpired].Result;
                        break;
                    case 6:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.PaymentError].Result;
                        break;
                    case 22:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    case 23:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Thisserviceonlyforprepaid].Result;
                        break;
                    default:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
                        break;
                }
            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;
        }

        #endregion

        #region Method :: SubscribeThreshold
        public booleanResult SubscribeThreshold(int threSholdAmount, string denominationId)
        {
            var obBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {

                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                int responseCode = -1;
                bool response = false;

                //if (threSholdAmount <= 0 || String.IsNullOrEmpty(threSholdAmount.ToString()))
                //{
                //    responseCode = 100;
                //}
                //else
                //{
                using (var creditManagement = new CreditManagement())
                {
                    response = creditManagement.SubscribeThreshold(regId, threSholdAmount, denominationId, out responseCode);
                }
                //}

                switch (responseCode)
                {
                    case 0:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                        break;
                    case 99:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Youarealreadysubscribed].Result;
                        break;
                    case 97:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.TheCreditCardHadBeenExpired].Result;
                        break;
                    case 98:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.SavedCreditCardNotFound].Result;
                        break;
                    case 3:
                    case 80:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.UnkonwnError].Result;
                        break;
                    case 81:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Accountnotfound].Result;
                        break;
                    case 22:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    case 23:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Thisserviceonlyforprepaid].Result;
                        break;
                    case 100:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.DataValiationError].Result;
                        obBooleanResult.Response.ErrorMessage = "threSholdAmount is required";
                        break;
                    default:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
                        break;
                }
                obBooleanResult.result = response;
            }
            else obBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obBooleanResult;
        }
        #endregion

        #region Method :: getReFillDenomination
        public DenominationRespons getReFillDenomination()
        {
            CreditManagement creditManagement = new CreditManagement();
            DenominationRespons response = new DenominationRespons();
            if (IsLogin())
            {
                DenominationRespons data = new DenominationRespons();
                response.result = creditManagement.getReFillDenomination();
                if (response != null)
                {
                    response.Response = ValidationMsg[ResponseCode.Success].Result;

                }
                else
                {
                    response.Response = ValidationMsg[ResponseCode.FAILED].Result;

                }
            }
            else
            {
                response.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return response;
        }
        #endregion

        #region Method :: GetCreditTransferDenominations
        public DenominationRespons_creditmng GetCreditTransferDenominations()
        {

            DenominationRespons_creditmng response = new DenominationRespons_creditmng();
            if (IsLogin())
            {
                DenominationRespons data = new DenominationRespons();
                using (var creditManagement = new CreditManagement())
                {
                    response.result = creditManagement.GetCreditTransferDenominations();
                }
                if (response != null)
                {
                    response.Response = ValidationMsg[ResponseCode.Success].Result;
                }
                else
                {
                    response.Response = ValidationMsg[ResponseCode.Failure].Result;
                }
            }
            else
            {
                response.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return response;
        }
        #endregion

        #region Method :: GetPrePaidAccountBalance
        public AccountBalance GetPrePaidAccountBalance()
        {
            AccountBalance accountBalanceResponse = new AccountBalance();
            if (IsLogin())
            {

                string MSISDN = ClientContext.Instance["MSISDN"];
                var respons = 0;
                using (var creditManagement = new CreditManagement())
                {
                    accountBalanceResponse = creditManagement.GetPrePaidAccountBalance(MSISDN, out respons);
                }
                if (respons == 0)
                    accountBalanceResponse.Response = ValidationMsg[ResponseCode.Success].Result;
                else if (respons == 7)
                {
                    accountBalanceResponse.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                }
                else
                    accountBalanceResponse.Response = ValidationMsg[ResponseCode.FAILED].Result;
            }
            else
            {

                accountBalanceResponse.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return accountBalanceResponse;
        }
        #endregion

        #region Method :: creditTransfer
        public booleanResult creditTransfer(string SourcePin, string DestinationPhoneNumber, decimal AmountToTransfer, string DestinationIdNumber)
        {
            booleanResult result = new booleanResult();
            if (IsLogin())
            {
                int response;
                string SourcePhoneNumber = ClientContext.Instance["MSISDN"];
                using (var creditManagement = new CreditManagement())
                {
                    response = creditManagement.CreditTransfer(SourcePhoneNumber, SourcePin, DestinationPhoneNumber, AmountToTransfer, DestinationIdNumber);
                }
                if (response == 0)
                {
                    result.Response = ValidationMsg[ResponseCode.Success].Result;
                    result.result = true;
                }
                else if (response == 11)
                    result.Response = ValidationMsg[ResponseCode.CIVIL_ID_IS_NOT_ATCHING].Result;
                else if (response == 12)
                    result.Response = ValidationMsg[ResponseCode.ID_IS_NOT_MATCHED].Result;
                else if (response == 2)
                    result.Response = ValidationMsg[ResponseCode.UnknownSubscriber].Result;
                else if (response == 3)
                    result.Response = ValidationMsg[ResponseCode.ApartyandBpartyphonenumbersaresame].Result;
                else if (response == 4)
                    result.Response = ValidationMsg[ResponseCode.Invalidcredittransferpassword].Result;
                else if (response == 5)
                    result.Response =
                        ValidationMsg[ResponseCode.AmountrequestedislessthantheminimumtransferrableamountbyAparty]
                            .Result;
                else if (response == 7)
                    result.Response =
                        ValidationMsg[
                            ResponseCode.AmountrequestedismorethanthemaximumamountthatcanbetransferredbytheAparty]
                            .Result;
                else if (response == 14)
                    result.Response = ValidationMsg[ResponseCode.Miscellaneouserror].Result;
                else if (response == 20)
                    result.Response = ValidationMsg[ResponseCode.InvalidSourcePhoneNumber].Result;
                else if (response == 21)
                    result.Response = ValidationMsg[ResponseCode.InvalidDestinationPhoneNumber].Result;
                else if (response == 22)
                    result.Response = ValidationMsg[ResponseCode.InvalidPIN].Result;
                else if (response == 23)
                    result.Response = ValidationMsg[ResponseCode.InsufficientCredit].Result;
                else if (response == 24)
                    result.Response = ValidationMsg[ResponseCode.SubscriptionNotFound].Result;
                else if (response == 25)
                    result.Response = ValidationMsg[ResponseCode.ConcurrentUpdateDetected].Result;
                else if (response == 26)
                    result.Response = ValidationMsg[ResponseCode.SourceSubscriptionNotFound].Result;
                else if (response == 27)
                    result.Response = ValidationMsg[ResponseCode.DestinationSubscriptionNotFound].Result;
                else if (response == 28)
                    result.Response = ValidationMsg[ResponseCode.UserNotAllowedToCallThisMethod].Result;
                else if (response == 29)
                    result.Response = ValidationMsg[ResponseCode.ConfigurationError].Result;
                else if (response == 30)
                    result.Response = ValidationMsg[ResponseCode.PropertyNotFound].Result;
                else if (response == 31)
                    result.Response = ValidationMsg[ResponseCode.ExpiredReservationCode].Result;
                else if (response == 32)
                    result.Response = ValidationMsg[ResponseCode.BadRequest].Result;
                else if (response == 33)
                    result.Response = ValidationMsg[ResponseCode.Credittransferisnotallowedtothissuchaccounttype].Result;
                else if (response == 34)
                    result.Response =
                        ValidationMsg[ResponseCode.Subscriptionhasbeenreachedthenumberoftransfersperday].Result;
                else if (response == 35)
                    result.Response = ValidationMsg[ResponseCode.InsufficientRemainingCredit].Result;
                else if (response == 36)
                    result.Response = ValidationMsg[ResponseCode.Transferamountshouldbeamultipleof5].Result;
                else if (response == 37)
                    result.Response =
                        ValidationMsg[ResponseCode.Anerroroccurredwhilesendingsmstothedestinationmsisdn].Result;
                else if (response == 38)
                    result.Response = ValidationMsg[ResponseCode.Anerroroccurredwhilereserveamount].Result;
                else if (response == 39)
                    result.Response = ValidationMsg[ResponseCode.Failedtocredittheamounttothesourcemsisdn].Result;
                else if (response == 40)
                    result.Response = ValidationMsg[ResponseCode.Yourbalanceremainingshouldbemorethan50].Result;
                else if (response == 55)
                    result.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;


                else
                    result.Response = ValidationMsg[ResponseCode.UnkonwnError].Result;

            }
            else
            {
                result.result = false;
                result.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }
        #endregion

        #region Method :: oneTimeRechargeByCard

        public OneTimeRechargeResults OneTimeRechargeByCard(string alias, string denominationID, string DestinationIdNumber, bool useSavedCard)
        {
            var oneTimeRechargeResults = new OneTimeRechargeResults();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    oneTimeRechargeResults = creditManagement.OneTimeRechargeByCard(MSISDN, alias, denominationID,DestinationIdNumber, useSavedCard, out responseCode);

                }
                string errormsg = oneTimeRechargeResults.Response.ErrorMessage;
                if (responseCode == 0)
                {
                    oneTimeRechargeResults.Response = ValidationMsg[ResponseCode.Success].Result;
                    oneTimeRechargeResults.Response.IsSuccess = true;

                }
                else if (responseCode == 4)
                {
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                    oneTimeRechargeResults.Response.IsSuccess = true;
                }
                else if (responseCode == 5)
                {
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                    oneTimeRechargeResults.Response.ErrorMessage = errormsg;
                }
                else if (responseCode == 6)
                {
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                    oneTimeRechargeResults.Response.ErrorMessage = errormsg;
                }
                else if (responseCode == 7)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;

                else if (responseCode == 10)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.CIVIL_ID_IS_NOT_ATCHING].Result;
                else if (responseCode == 11)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.ID_IS_NOT_MATCHED].Result;
                else if (responseCode == 12)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;

                else if (responseCode == 14)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                else if (responseCode == 15)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == 16)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (responseCode == 17)
                    oneTimeRechargeResults.Response =
                        (new ValidationMsg())[ResponseCode.DenominationNotSupported].Result;
                else if (responseCode == 22)
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                else if (responseCode == 23)
                    oneTimeRechargeResults.Response =
                        (new ValidationMsg())[ResponseCode.Thisserviceonlyforprepaid].Result;
                else if (responseCode == 25)
                    oneTimeRechargeResults.Response =
                        (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                else if (responseCode == 26)
                    oneTimeRechargeResults.Response =
                        (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else
                    oneTimeRechargeResults.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else oneTimeRechargeResults.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oneTimeRechargeResults;
        }
        #endregion


        #region Method :: PayPostPaidBillResults PayPostPaidBillByCard

        public PayPostPaidBillResults PayPostPaidBillByCard(string alias, string amount,bool useSavedCard)
        {
            var payPostPaidBillResults = new PayPostPaidBillResults();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                int responseCode= -1;
                string crmResult = string.Empty;
                using (var creditManagement = new CreditManagement())
                {
                    payPostPaidBillResults = creditManagement.PayPostPaidBillByCard(MSISDN, alias, amount, useSavedCard, out responseCode, ref crmResult);
                }
                string errormsg = payPostPaidBillResults.Response.ErrorMessage;
                payPostPaidBillResults.Response.IsSuccess = false;
                if (responseCode == 0 || responseCode == 40)
                {
                    payPostPaidBillResults.Response = ValidationMsg[ResponseCode.Success].Result;
                    payPostPaidBillResults.Response.IsSuccess = true;
                }
                else if (responseCode == 4)
                {
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                    payPostPaidBillResults.Response.IsSuccess = true;
                }
                else if (responseCode == 5)
                {
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                    payPostPaidBillResults.Response.ErrorMessage = errormsg;
                }
                else if (responseCode == 6)
                {
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                    payPostPaidBillResults.Response.ErrorMessage = errormsg;
                }
                else if (responseCode == 7)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                else if (responseCode == 14)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                else if (responseCode == 15)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == 16)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.CustumerEmailAddressRequired].Result;
                else if (responseCode == 17)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                else if (responseCode == 18)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.InvalidCreditCard].Result;
                else if (responseCode == 22)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                else if (responseCode == 23)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.Thisserviceonlyforpostpaid].Result;
                else if (responseCode == 24)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                else if (responseCode == 25)
                    payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else
                {
                    if (!string.IsNullOrEmpty(crmResult))
                    {
                        switch (crmResult.ToUpper())
                        {
                            case "API026":
                                payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumberC].Result;
                                break;
                            case "API351":
                                payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.InvalidPaymentChannel].Result;
                                break;
                            case "API354":
                                payPostPaidBillResults.Response =
                                    (new ValidationMsg())[ResponseCode.CannotProceedWithMinusAmount].Result;
                                break;
                            case "API356":
                                payPostPaidBillResults.Response =
                                    (new ValidationMsg())[ResponseCode.Cannotenterafuturepaymentpleasechangethepaymentdate]
                                        .Result;
                                break;
                            case "API357":
                                payPostPaidBillResults.Response =
                                    (new ValidationMsg())[
                                        ResponseCode.Cannotenterapaymentwith0amountpleasechangethepaymentamount].Result;
                                break;
                            case "API358":
                                payPostPaidBillResults.Response =
                                    (new ValidationMsg())[
                                        ResponseCode.Cannotperformapaymentbeforeapreviouspaymentpleasechangethepaymentdate]
                                        .Result;
                                break;
                            case "API359":
                                payPostPaidBillResults.Response =
                                    (new ValidationMsg())[
                                        ResponseCode.CannotperformapaymentbeforeTheterminationdatepleasechangethepaymentdate]
                                        .Result;
                                break;
                            case "API360":
                                payPostPaidBillResults.Response =
                                    (new ValidationMsg())[ResponseCode.ThereisnoAdvancedCashinyourbalance].Result;
                                break;
                            case "API361":
                                payPostPaidBillResults.Response =
                                    (new ValidationMsg())[ResponseCode.ThereisnotenoughAdvancedCashinyourbalance].Result;
                                break;
                            default:
                                payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                break;
                        }
                    }
                    else
                    {
                        payPostPaidBillResults.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    }
                }



            }
            else payPostPaidBillResults.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return payPostPaidBillResults;
        }
        #endregion

        #region Method :: object of TopUpResponse internationalAirtimeTransfe

        public booleanResult InternationalAirtimeTransfe(string DesitnationMSISDN, string destAmount, string localValue, string destCurrency)
        {
            var oBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {

                string SourceMSISDN = ClientContext.Instance["MSISDN"];
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    responseCode = creditManagement.InternationalAirtimeTransfe(SourceMSISDN, DesitnationMSISDN, destAmount, localValue, destCurrency);
                }
                switch (responseCode)
                {
                    case 0:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.TransactionSuccessful].Result;
                        break;
                    case 101:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.TransactionSuccessful].Result;
                        break;
                    case 104:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.TransactionSuccessful].Result;
                        break;
                    case 105:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.TransactionSuccessful].Result;
                        break;
                    case 201:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.TransactionSuccessful].Result;
                        break;
                    case 203:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Transactionincomplete].Result;
                        break;
                    case 204:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.DestinationAccountisnotprepaid].Result;
                        break;
                    case 205:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.OriginatingAccountisnotprepaid].Result;
                        break;
                    case 206:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Erroratdebitconfirmation].Result;
                        break;
                    case 207:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Transactionamountlimitexceeded].Result;
                        break;
                    case 208:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Dayamountlimitexceeded].Result;
                        break;
                    case 209:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Totalamountlimitexceeded].Result;
                        break;
                    case 210:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Originatordailylimitexceeded].Result;
                        break;
                    case 211:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Destinationdailylimitexceeded].Result;
                        break;
                    case 212:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Destinationmaximumbalanceexceeded].Result;
                        break;
                    case 213:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Duplicatedtransaction].Result;
                        break;
                    case 214:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Topuprefused].Result;
                        break;
                    case 215:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Denominationcurrentlyunavailable].Result;
                        break;
                    case 216:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Destinationnumbernotactivated].Result;
                        break;
                    case 217:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Destinationnumberexpired].Result;
                        break;
                    case 218:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Requesttimeout].Result;
                        break;
                    case 219:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Keydoesnotexist].Result;
                        break;
                    case 220:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Requesttimeout].Result;
                        break;
                    case 221:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Fraudsuspicion].Result;
                        break;
                    case 222:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Mobilenumbertemporarilybarredfromrefill].Result;
                        break;
                    case 223:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.IDnotreserved].Result;
                        break;
                    case 224:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.InvalidlengthofdestinationMSISDN].Result;
                        break;
                    case 230:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Recipientreachedmaximumtopupnumber].Result;
                        break;
                    case 231:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Recipientreachedmaximumtopupamount].Result;
                        break;
                    case 301:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.input_valueoutofrangeorinvalidproduct].Result;
                        break;
                    case 303:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.output_valueoutofrange].Result;
                        break;
                    case 310:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Denominationblocked].Result;
                        break;
                    case 401:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.transactionidnotfound].Result;
                        break;
                    case 901:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidaction].Result;
                        break;
                    case 902:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidinput_currency].Result;
                        break;
                    case 903:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidoutput_currency].Result;
                        break;
                    case 904:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidinput_value].Result;
                        break;
                    case 905:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidstart_date].Result;
                        break;
                    case 906:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidstop_date].Result;
                        break;
                    case 907:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidtransactionid].Result;
                        break;
                    case 908:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Accountnotconfiguredforthisservice].Result;
                        break;
                    case 909:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidflag].Result;
                        break;
                    case 919:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Allneededargumentnotreceived].Result;
                        break;
                    case 921:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Wrongkeyencoding].Result;
                        break;
                    case 922:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.OriginatingIPnotallowed].Result;
                        break;
                    case 923:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Keyalreadyusedorinvalidkeyvalue].Result;
                        break;
                    case 998:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.SystemnotavailablePleaseretrylater].Result;
                        break;
                    case 999:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.UnknownerrorPleasecontactsupport].Result;
                        break;
                    default:
                        break;
                }

                oBooleanResult.result = (responseCode == 0);
            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;
        }
        #endregion

        #region Method :: object of MsisdnDenomnationInfo getMSISDNDenomnationInfo

        public MsisdnDenomnationInfoResponse GetMSISDNDenomnationInfo(string MSISDN)
        {
            var oMsisdnDenomnationInfoResponse = new MsisdnDenomnationInfoResponse();
            if (IsLogin())
            {
                using (var creditManagement = new CreditManagement())
                {
                    oMsisdnDenomnationInfoResponse.result = creditManagement.GetMSISDNDenomnationInfo(MSISDN);
                }
                oMsisdnDenomnationInfoResponse.Response = oMsisdnDenomnationInfoResponse.result != null ? ValidationMsg[ResponseCode.Success].Result : ValidationMsg[ResponseCode.FAILED].Result;
            }
            else oMsisdnDenomnationInfoResponse.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oMsisdnDenomnationInfoResponse;
        }
        #endregion

        #region Method :: VoucherRefillDataResponse RechargeByVoucher
        public VoucherRefillDataResponse RechargeByVoucher(string voucherCode, string DestinationIdNumber)
        {

            VoucherRefillDataResponse response = new VoucherRefillDataResponse();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                VoucherRefillData data = new VoucherRefillData();
                int responseCode = 0;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.RechargeByVoucher(MSISDN, voucherCode, out data, DestinationIdNumber, out responseCode);

                }



                if (responseCode == 0)
                {
                    response.Response = ValidationMsg[ResponseCode.Success].Result;
                    response.result = data;
                }

                else if (responseCode == 3)
                {
                    response.Response = ValidationMsg[ResponseCode.UserBlockedForRefill].Result;
                }

                else if (responseCode == 4)
                {
                    response.Response = ValidationMsg[ResponseCode.VoucherHasAlreadyBeenUsedOrNotFound].Result;
                }
                else if (responseCode == 5)
                {
                    response.Response = ValidationMsg[ResponseCode.CIVIL_ID_IS_NOT_ATCHING].Result;
                }
                else if (responseCode == 6)
                {
                    response.Response = ValidationMsg[ResponseCode.ID_IS_NOT_MATCHED].Result;
                }
                else if (responseCode == 7)
                {
                    response.Response = ValidationMsg[ResponseCode.UnkonwnError].Result;
                }
                else if (responseCode == 22)
                {
                    response.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                }
                else
                {
                    response.Response = ValidationMsg[ResponseCode.FAILED].Result;
                }
            }
            else
            {
                response.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;

            }
            return response;
        }
        #endregion


        public GetVoucherDenominationResponse GetVoucherDenomination(string voucherCode)
        {

            GetVoucherDenominationResponse response = new GetVoucherDenominationResponse();
            string denomination = string.Empty;
            if (IsLogin())
            {
                int responseCode =-1;

                using (var creditManagement = new CreditManagement())
                {
                    denomination = creditManagement.GetVoucherDenomination(voucherCode, out responseCode);
                }
                if (responseCode == 0)
                {
                    response.Response = ValidationMsg[ResponseCode.Success].Result;
                }

                else if (responseCode == 1)
                {
                    response.Response = ValidationMsg[ResponseCode.VoucherNotFound].Result;
                }
                else if (responseCode == 2)
                {
                    response.Response = ValidationMsg[ResponseCode.VoucherIsUsed].Result;
                }
                else if (responseCode == 3)
                {
                    response.Response = ValidationMsg[ResponseCode.VoucherStatusIsNotValid].Result;
                }
                else if (responseCode == 4)
                {
                    response.Response = ValidationMsg[ResponseCode.Denominationblocked].Result;
                }
                else
                {
                    response.Response = ValidationMsg[ResponseCode.FAILED].Result;
                }
            }
            else
            {
                response.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            response.Denomination = denomination;
            return response;
        }


        #region Method :: ConfirmOneTimeRecharge
        public booleanResult ConfirmOneTimeRecharge(string orderId, string status)
        {
            var oBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.ConfirmOneTimeRecharge(orderId, status, out responseCode);
                }
                if (responseCode == 0)
                {
                    oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    oBooleanResult.result = true;
                }
                else if (responseCode == 4)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (responseCode == 5)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                else if (responseCode == 6)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                else if (responseCode == 7)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                else if (responseCode == 11)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentIsAlreadyConfirmed].Result;
                else if (responseCode == 14)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                else if (responseCode == 15)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == 16)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                else if (responseCode == 22)
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                else
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;

        }
        #endregion

        #region Method :: ConfirmPayPostPaidBill
        public booleanResult ConfirmPayPostPaidBill(string orderId, string status)
        {
            var oBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int responseCode;
                string eska;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.ConfirmPayPostPaidBill(orderId, status, out responseCode, out eska);
                }
                switch (responseCode)
                {
                    case 0:
                        oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                        oBooleanResult.result = true;
                        break;
                    case 4:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                        break;
                    case 5:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                        break;
                    case 6:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                        break;
                    case 7:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    case 11:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentIsAlreadyConfirmed].Result;
                        break;
                    case 14:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                        break;
                    case 15:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        break;
                    case 16:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                        break;
                    case 22:
                        oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    default:
                        switch (eska.ToUpper())
                        {
                            case "API026":
                                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumberC].Result;
                                break;
                            case "API351":
                                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.InvalidPaymentChannel].Result;
                                break;
                            case "API354":
                                oBooleanResult.Response =
                                    (new ValidationMsg())[ResponseCode.CannotProceedWithMinusAmount].Result;
                                break;
                            case "API356":
                                oBooleanResult.Response =
                                    (new ValidationMsg())[ResponseCode.Cannotenterafuturepaymentpleasechangethepaymentdate]
                                        .Result;
                                break;
                            case "API357":
                                oBooleanResult.Response =
                                    (new ValidationMsg())[
                                        ResponseCode.Cannotenterapaymentwith0amountpleasechangethepaymentamount].Result;
                                break;
                            case "API358":
                                oBooleanResult.Response =
                                    (new ValidationMsg())[
                                        ResponseCode.Cannotperformapaymentbeforeapreviouspaymentpleasechangethepaymentdate]
                                        .Result;
                                break;
                            case "API359":
                                oBooleanResult.Response =
                                    (new ValidationMsg())[
                                        ResponseCode.CannotperformapaymentbeforeTheterminationdatepleasechangethepaymentdate]
                                        .Result;
                                break;
                            case "API360":
                                oBooleanResult.Response =
                                    (new ValidationMsg())[ResponseCode.ThereisnoAdvancedCashinyourbalance].Result;
                                break;
                            case "API361":
                                oBooleanResult.Response =
                                    (new ValidationMsg())[ResponseCode.ThereisnotenoughAdvancedCashinyourbalance].Result;
                                break;
                            default:
                                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                break;
                        }
                        break;
                }
            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;

        }
        #endregion



        #region Method :: ConfirmDeleteAuthentication

        public booleanResult ConfirmDeleteAuthentication(string OrderId, string Status)
        {
            booleanResult Result = new booleanResult();
            if (IsLogin())
            {
                int response;
                CreditManagement CreditManagementObj = new CreditManagement();
                Result.result=CreditManagementObj.ConfirmDeleteAutherization(OrderId, Status, out response);
                if (response == 0)
                {
                    Result.Response = ValidationMsg[ResponseCode.Success].Result;
                    Result.result = true;
                }
                else if (response == 5)
                {
                    Result.Response = ValidationMsg[ResponseCode.AuthorDeletionRefused].Result;
                    Result.result = true;
                }
                else if (response == 16)
                {
                    Result.Response = ValidationMsg[ResponseCode.PaymentOrderIdNotExist].Result;
                    Result.result = true;
                }
                else
                {
                    Result.Response = ValidationMsg[ResponseCode.Failure].Result;
                }
            }
            else
            {
                Result.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return Result;

        }

        #endregion Method :: ConfirmDeleteAuthentication

        #region Method :: UnSubscribeBilling
        public booleanResult UnSubscribeBilling()
        {
            var oBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.UnSubscribeBilling(regId, out responseCode);
                }
                if (responseCode == 0)
                {
                    oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    oBooleanResult.result = true;
                }
                else if (responseCode == 1) oBooleanResult.Response = ValidationMsg[ResponseCode.YouarealreadyNotsubscribed].Result;
                else if (responseCode == 22) oBooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                else oBooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;

            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;
        }
        #endregion

        #region Method :: SubscribeBilling
        public booleanResult SubscribeBilling()
        {
            var obBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.SubscribeBilling(regId , out responseCode);
                }
                switch (responseCode)
                {
                    case 0:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                        obBooleanResult.result = true;
                        break;
                    case 1:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Youarealreadysubscribed].Result;
                        break;
                    case 2:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
                        break;
                    case 3:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.SavedCreditCardNotFound].Result;
                        break;
                    case 22:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    case 23:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Thisserviceonlyforpostpaid].Result;
                        break;
                    default:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
                        break;
                }
            }
            else obBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obBooleanResult;
        }
        #endregion

        #region Method :: YouSave
        public CRM_USSD_YouSaveResponse YouSave()
        {
            var crmUssdResponseObj = new CRM_USSD_YouSaveResponse();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                string crmErrorValue;
                using (var creditManagementObj = new CreditManagement())
                {
                    crmUssdResponseObj = creditManagementObj.YouSave(MSISDN, out crmErrorValue);
                }

                if (crmErrorValue == CrmValidResult)
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.Success].Result;
                    crmUssdResponseObj.Response.IsSuccess = true;
                }
                else if (crmErrorValue == "22")
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                    crmUssdResponseObj.Response.IsSuccess = false;
                }
                else
                {
                    switch (crmErrorValue.ToUpper())
                    {
                        case "API026":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.IncorrectPhoneNumberC].Result;
                            break;
                        case "API966":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.NoInvoicesfoundforInsertedPhoneNumber].Result;
                            break;
                        default:
                            crmUssdResponseObj.Response.Code = ValidationMsg[ResponseCode.CRMGeneralError].Result.Code;
                            crmUssdResponseObj.Response.IsSuccess = false;
                            break;
                    }
                }
            }
            else
            {
                crmUssdResponseObj.Response.IsSuccess = false;
                crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return crmUssdResponseObj;
        }
        #endregion

        #region Method :: IncreaseCreditLimitByCard
        public IncreaseCreditLimitResults IncreaseCreditLimitByCard(string alias, string amount , bool useSavedCard)
        {
            {
                var oIncreaseCreditLimitResults = new IncreaseCreditLimitResults();
                if (IsLogin())
                {
                    string MSISDN = ClientContext.Instance["MSISDN"];
                    int responseCode;
                    string crmMessage;
                    using (var creditManagement = new CreditManagement())
                    {
                        oIncreaseCreditLimitResults = creditManagement.IncreaseCreditLimitByCard(MSISDN, alias, amount, useSavedCard, out responseCode, out crmMessage);
                    }
                    string errormsg = oIncreaseCreditLimitResults.Response.ErrorMessage;
                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                    switch (responseCode)
                    {
                        case 0:
                            oIncreaseCreditLimitResults.Response = ValidationMsg[ResponseCode.Success].Result;
                            oIncreaseCreditLimitResults.Response.IsSuccess = true;
                            break;
                        case 4:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                            oIncreaseCreditLimitResults.Response.IsSuccess = true;
                            break;
                        case 5:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                            oIncreaseCreditLimitResults.Response.ErrorMessage = errormsg;
                            break;
                        case 6:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                            oIncreaseCreditLimitResults.Response.ErrorMessage = errormsg;
                            break;
                        case 7:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                            break;
                        case 14:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                            break;
                        case 15:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                            break;
                        case 16:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.CustumerEmailAddressRequired].Result;
                            break;
                        case 17:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                            break;
                        case 18:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.InvalidCreditCard].Result;
                            break;
                        case 19:
                            switch (crmMessage.ToUpper())
                            {
                                case "API026":
                                    oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumberC].Result;
                                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                                    break;
                                case "API312":
                                    oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.ErrorinPerformingTransferfromDeposit].Result;
                                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                                    break;
                                case "API313":
                                    oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.ErrorinIncreasingOOBUA].Result;
                                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                                    break;
                                case "API328":
                                    oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.OOBUAAmountUpdateFailed].Result;
                                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                                    break;
                                case "API314":
                                    oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.AdditionalDepositAmountCannotbeNegative].Result;
                                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                                    break;
                                case "API050":
                                    oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.IncorrectOperationType].Result;
                                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                                    break;
                                default:
                                    oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                                    break;
                            }
                            break;
                        case 22:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                            break;
                        case 23:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.Thisserviceonlyforpostpaid].Result;
                            break;
                        case 24:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            break;
                        case 25:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                            break;
                        default:
                            oIncreaseCreditLimitResults.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                            break;
                    }
                }
                else
                {
                    oIncreaseCreditLimitResults.Response.IsSuccess = false;
                    oIncreaseCreditLimitResults.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
                }
                return oIncreaseCreditLimitResults;
            }
        }
        #endregion

        #region Method :: ConfirmIncreaseCreditLimitByCard
        public booleanResult ConfirmIncreaseCreditLimitByCard(string orderId, string status)
        {
            var obBooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int responseCode;
                string crmMessage;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.ConfirmIncreaseCreditLimitByCard(orderId, status, out responseCode, out crmMessage);
                }
                switch (responseCode)
                {
                    case 0:
                        obBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                        obBooleanResult.result = true;
                        break;
                    case 4:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                        break;
                    case 5:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                        break;
                    case 6:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                        break;
                    case 7:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    case 14:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
                        break;
                    case 15:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        break;
                    case 9:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                        break;
                    case 8:
                        switch (crmMessage.ToUpper())
                        {
                            case "API026":
                                obBooleanResult.Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumberC].Result;
                                obBooleanResult.Response.IsSuccess = false;
                                break;
                            case "API312":
                                obBooleanResult.Response = (new ValidationMsg())[ResponseCode.ErrorinPerformingTransferfromDeposit].Result;
                                obBooleanResult.Response.IsSuccess = false;
                                break;
                            case "API313":
                                obBooleanResult.Response = (new ValidationMsg())[ResponseCode.ErrorinIncreasingOOBUA].Result;
                                obBooleanResult.Response.IsSuccess = false;
                                break;
                            case "API328":
                                obBooleanResult.Response = (new ValidationMsg())[ResponseCode.OOBUAAmountUpdateFailed].Result;
                                obBooleanResult.Response.IsSuccess = false;
                                break;
                            case "API314":
                                obBooleanResult.Response = (new ValidationMsg())[ResponseCode.AdditionalDepositAmountCannotbeNegative].Result;
                                obBooleanResult.Response.IsSuccess = false;
                                break;
                            case "API050":
                                obBooleanResult.Response = (new ValidationMsg())[ResponseCode.IncorrectOperationType].Result;
                                obBooleanResult.Response.IsSuccess = false;
                                break;
                            default:
                                obBooleanResult.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                obBooleanResult.Response.IsSuccess = false;
                                break;
                        }
                        break;
                    case 11:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentIsAlreadyConfirmed].Result;
                        break;
                    default:
                        obBooleanResult.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                        break;
                }
            }
            else obBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obBooleanResult;

        }
        #endregion

        #region Method :: DecreaseCreditLimit
        public booleanResult DecreaseCreditLimit(string amount)
        {
            var oBooleanResult = new booleanResult { result = false, Response = { IsSuccess = false } };
            if (IsLogin())
            {
                int ErrorValue=-1;
                EskaCrmResponse decreaseCreditLimitObj;
                string MSISDN = ClientContext.Instance["MSISDN"];
                using (var creditManagement = new CreditManagement())
                {
                    decreaseCreditLimitObj = creditManagement.DecreaseCreditLimit(MSISDN, amount, out ErrorValue);

                }
                if (ErrorValue == 1)//InValid Amount
                {
                    oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                    return oBooleanResult;
                }
                if (decreaseCreditLimitObj.ErrorCode == CrmValidResult)
                {
                    oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    oBooleanResult.Response.IsSuccess = true;
                    oBooleanResult.result = true;
                }
                else
                {
                    oBooleanResult.Response.ErrorMessage = decreaseCreditLimitObj.ErrorMessage;
                    switch (decreaseCreditLimitObj.ErrorCode.ToUpper())
                    {
                        case "API026":
                            oBooleanResult.Response = (new ValidationMsg())[ResponseCode.IncorrectPhoneNumberC].Result;
                            break;
                        case "API312":
                            oBooleanResult.Response = (new ValidationMsg())[ResponseCode.ErrorinPerformingTransferfromDeposit].Result;
                            break;
                        case "API313":
                            oBooleanResult.Response = (new ValidationMsg())[ResponseCode.ErrorinIncreasingOOBUA].Result;
                            break;
                        case "API328":
                            oBooleanResult.Response = (new ValidationMsg())[ResponseCode.OOBUAAmountUpdateFailed].Result;
                            break;
                        case "API314":
                            oBooleanResult.Response = (new ValidationMsg())[ResponseCode.AdditionalDepositAmountCannotbeNegative].Result;
                            break;
                        case "API050":
                            oBooleanResult.Response = (new ValidationMsg())[ResponseCode.IncorrectOperationType].Result;
                            break;
                        default:
                            oBooleanResult.Response.Code = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result.Code;
                            oBooleanResult.result = false;
                            oBooleanResult.Response.IsSuccess = false;
                            break;
                    }
                }
            }
            else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;
        }
        #endregion

        #region Method :: GetBillingPaymentDetail
        public BillingPaymentDetailResult GetBillingPaymentDetail()
        {
            var oBillingPaymentDetailResult = new BillingPaymentDetailResult();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                Tuple<string, int> errormessageAndCrmlodId;
                using (var creditManagement = new CreditManagement())
                {
                    oBillingPaymentDetailResult = creditManagement.GetBillingPaymentDetail(MSISDN, out errormessageAndCrmlodId);
                }
                if (oBillingPaymentDetailResult.Status.ToLower().Equals("success", StringComparison.OrdinalIgnoreCase))
                    oBillingPaymentDetailResult.Response = ValidationMsg[ResponseCode.Success].Result;
                else if (errormessageAndCrmlodId.Item1.ToLower().Equals("InvalidMSISDN".ToLower(), StringComparison.OrdinalIgnoreCase))
                    oBillingPaymentDetailResult.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
            }
            else oBillingPaymentDetailResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBillingPaymentDetailResult;
        }
        #endregion

        #region Method :: ChangeVirginPin
        public booleanResult ChangeVirginPin(string pin)
        {
            var obooleanResult = new booleanResult();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                using (var creditManagement = new CreditManagement())
                {
                    obooleanResult.result = creditManagement.ChangeVirginPin(MSISDN, pin) == 0;
                }
                obooleanResult.Response = obooleanResult.result ? ValidationMsg[ResponseCode.Success].Result : ValidationMsg[ResponseCode.FAILED].Result;
            }
            else obooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obooleanResult;
        }
        #endregion

        #region Method :: DownloadBillInvoice
        public Stream DownloadBillInvoice(string InvoiceNumber, out LP.WSC.BusinessLogic.DownloadBillInvoice.WebServiceResultsOffileClass responseCode)
        {
            Stream returnData = null;
            if (IsLogin())
            {
                using (var creditManagementObj = new CreditManagement())
                {
                    returnData = creditManagementObj.DownloadBillInvoice(InvoiceNumber, out responseCode);
                }
            }
            else responseCode = new BusinessLogic.DownloadBillInvoice.WebServiceResultsOffileClass { ErrorMessage = "the user is not logged in." };
            return returnData;
        }
        #endregion

        #region Method :: PostpaidBillHistory
        public PostpaidBillHisoryResponse PostpaidBillHistory(string lang, string numberOfRecords)
        {
            var postpaidBillHisoryListObj = new PostpaidBillHisoryResponse { Response = { IsSuccess = false } };
            if (IsLogin())
            {
                lang = lang.ToUpper();
                if (lang != "AR" && lang != "EN")
                {
                    lang = "EN";
                }
                int responseCode;
                string MSISDN = ClientContext.Instance["MSISDN"];
                using (var creditManagementObj = new CreditManagement())
                {
                    postpaidBillHisoryListObj = creditManagementObj.PostpaidBillHisory(MSISDN, lang, numberOfRecords, out responseCode);
                }
                switch (responseCode)
                {
                    case 0:

                        postpaidBillHisoryListObj.Response = ValidationMsg[ResponseCode.Success].Result;
                        postpaidBillHisoryListObj.Response.IsSuccess = true;
                        break;
                    case 1:
                        postpaidBillHisoryListObj.Response = ValidationMsg[ResponseCode.NoRecordFound].Result;
                        break;
                    case 22:
                        postpaidBillHisoryListObj.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                        break;
                    case 2:
                        postpaidBillHisoryListObj.Response = postpaidBillHisoryListObj.Response.ErrorMessage.ToUpper() == "API026" ? ValidationMsg[ResponseCode.IncorrectPhoneNumberC].Result : ValidationMsg[ResponseCode.CRMGeneralError].Result;
                        break;
                }
            }
            else postpaidBillHisoryListObj.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return postpaidBillHisoryListObj;

        }
        #endregion


        #region Method :: SubscribeRecurrent
        public booleanResult UnRegisterCreditCard()
        {
            var obooleanResult = new booleanResult { result = false };
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                int responseCode;
                using (var creditManagement = new CreditManagement())
                {
                    creditManagement.UnRegisterCreditCard(regId, out responseCode);
                }
                if (responseCode == 0)
                {
                    obooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                    obooleanResult.result = true;
                }
                else if (responseCode == 1) obooleanResult.Response = ValidationMsg[ResponseCode.Thereisnocardregistered].Result;
                else obooleanResult.Response = ValidationMsg[ResponseCode.FAILED].Result;
            }
            else obooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return obooleanResult;
        }
        #endregion


        #region Method :: ConfirmOneTimeRecharge
        public booleanResult ConfirmPayfortPayment(string orderId, string status)
        {
            var oBooleanResult = new booleanResult { result = false };
            //if (IsLogin())
            //{
            int responseCode;
            using (var creditManagement = new CreditManagement())
            {
                creditManagement.ConfirmPayfortPayment(orderId, status, out responseCode);
            }
            if (responseCode == 0)
            {
                oBooleanResult.Response = ValidationMsg[ResponseCode.Success].Result;
                oBooleanResult.result = true;
            }
            else if (responseCode == 4)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
            else if (responseCode == 6)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
            else if (responseCode == 7)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
            else if (responseCode == 14)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.UPPERLIMITEXCEEDED].Result;
            else if (responseCode == 15)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == 16)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
            else if (responseCode == 22)
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
            else
                oBooleanResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            ////}
            //else oBooleanResult.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            return oBooleanResult;

        }
        #endregion

        public CRM_USSD_PaymentsWebMethodResponse PaymentsWebMethod(string pinCode)
        {
            var crmUssdResponseObj = new CRM_USSD_PaymentsWebMethodResponse();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                string crmErrorValue;
                using (var creditManagementObj = new CreditManagement())
                {
                    crmUssdResponseObj = creditManagementObj.PaymentsWebMethod(MSISDN, pinCode, out crmErrorValue);
                }

                if (crmErrorValue == CrmValidResult)
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.Success].Result;
                    crmUssdResponseObj.Response.IsSuccess = true;
                }
                else if (crmErrorValue == "22")
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                    crmUssdResponseObj.Response.IsSuccess = false;
                }
                else
                {
                    switch (crmErrorValue.ToUpper())
                    {
                        case "API026":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.IncorrectPhoneNumberC].Result;
                            break;
                        case "API351":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.InvalidPaymentChannel].Result;
                            break;
                        case "API354":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CannotProceedWithMinusAmount].Result;
                            break;
                        case "API303":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.UnexpectedError].Result;
                            break;
                        case "API356":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CannotEnterAFuturePayment_PleaseChangeThePaymentDate].Result;
                            break;
                        case "API357":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CannotEnterAPaymentWithZeroAmountPleaseChangeThePaymentAmount].Result;
                            break;
                        case "API358":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CannotPerformAPaymentBeforeAPreviousPaymentPleaseChangeThePaymentDate].Result;
                            break;
                        case "API359":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CannotPerformAPaymentBeforeTheTerminationDatePleaseChangeThePaymentDate].Result;
                            break;
                        case "API360":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.ThereisnoAdvancedCashinyourbalance].Result;
                            break;
                        case "API361":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.ThereisnotenoughAdvancedCashinyourbalance].Result;
                            break;
                        case "127":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.VoucherHasAlreadyBeenUsed].Result;
                            break;
                        case "170":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.RefillNotAllowed].Result;
                            break;
                        case "129":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.VoucherNotFound].Result;
                            break;
                        case "100":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CRMparameterIsMissing].Result;
                            break;
                        case "101":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.NoXMLReceived].Result;
                            break;
                        default:
                            crmUssdResponseObj.Response.Code = ValidationMsg[ResponseCode.CRMGeneralError].Result.Code;
                            crmUssdResponseObj.Response.IsSuccess = false;
                            break;
                    }
                }
            }
            else
            {
                crmUssdResponseObj.Response.IsSuccess = false;
                crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return crmUssdResponseObj;

        }

        public CRM_USSD_UpdateOOBUAWebMethodResponse UpdateOOBUAWebMethod(string OperationType, string PINCode, string Amount)
        {


            var crmUssdResponseObj = new CRM_USSD_UpdateOOBUAWebMethodResponse();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                string crmErrorValue;
                using (var creditManagementObj = new CreditManagement())
                {
                    crmUssdResponseObj = creditManagementObj.UpdateOOBUAWebMethod(MSISDN, OperationType, PINCode, Amount, out crmErrorValue);
                }

                if (crmErrorValue == CrmValidResult)
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.Success].Result;
                    crmUssdResponseObj.Response.IsSuccess = true;
                }
                else if (crmErrorValue == "22")
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.Invalidmobilenumber].Result;
                    crmUssdResponseObj.Response.IsSuccess = false;
                }
                else if (crmErrorValue == "1")
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.InvalidOperationType].Result;
                    crmUssdResponseObj.Response.IsSuccess = false;
                }
                else if (crmErrorValue == "2")
                {
                    crmUssdResponseObj.Response = ValidationMsg[ResponseCode.Invalidamount].Result;
                    crmUssdResponseObj.Response.IsSuccess = false;
                }
                else if (crmErrorValue == "3")
                {
                    crmUssdResponseObj.Response.ErrorMessage = "Validation error Amount is required";
                    crmUssdResponseObj.Response.IsSuccess = false;
                    crmUssdResponseObj.Response.Code = -1001;
                }
                else if (crmErrorValue == "4")
                {
                    crmUssdResponseObj.Response.ErrorMessage = "Validation error pinCode is required";
                    crmUssdResponseObj.Response.IsSuccess = false;
                    crmUssdResponseObj.Response.Code = -1001;
                }
                else
                {
                    switch (crmErrorValue.ToUpper())
                    {
                        case "API026":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.IncorrectPhoneNumberC].Result;
                            break;
                        case "API303":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.UnexpectedError].Result;
                            break;
                        case "API312":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.ErrorinPerformingTransferfromDeposit].Result;
                            break;
                        case "API313":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.ErrorinIncreasingOOBUA].Result;
                            break;
                        case "API328":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.OOBUAAmountUpdateFailed].Result;
                            break;
                        case "API314":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.AdditionalDepositAmountCannotbeNegative].Result;
                            break;
                        case "127":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.VoucherHasAlreadyBeenUsed].Result;
                            break;
                        case "170":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.NOBILLERROR_REFILL_NOT_ALLOWED].Result;
                            break;
                        case "129":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.VoucherNotFound].Result;
                            break;
                        case "100":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CRMparameterIsMissing].Result;
                            break;
                        case "101":
                            crmUssdResponseObj.Response.IsSuccess = false;
                            crmUssdResponseObj.Response = ValidationMsg[ResponseCode.NoXMLReceived].Result;
                            break;
                        default:
                            crmUssdResponseObj.Response.Code = ValidationMsg[ResponseCode.CRMGeneralError].Result.Code;
                            crmUssdResponseObj.Response.IsSuccess = false;
                            break;
                    }
                }
            }
            else
            {
                crmUssdResponseObj.Response.IsSuccess = false;
                crmUssdResponseObj.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return crmUssdResponseObj;

        }


        public PostpaidPaymentsHistoryResponse GetPostpaidPaymentsHistory(string ContractNumber)
        {
            var PostpaidPaymentsHistoryResponseObj = new PostpaidPaymentsHistoryResponse();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                string crmErrorValue;
                using (var creditManagementObj = new CreditManagement())
                {
                    PostpaidPaymentsHistoryResponseObj = creditManagementObj.GetPostpaidPaymentsHistory(MSISDN, ContractNumber, out crmErrorValue);
                }

                if (crmErrorValue == CrmValidResult)
                {
                    PostpaidPaymentsHistoryResponseObj.Response = ValidationMsg[ResponseCode.Success].Result;
                    PostpaidPaymentsHistoryResponseObj.Response.IsSuccess = true;
                }
                else
                {
                    switch (crmErrorValue.ToUpper())
                    {
                        case "API026":
                            PostpaidPaymentsHistoryResponseObj.Response.IsSuccess = false;
                            PostpaidPaymentsHistoryResponseObj.Response = ValidationMsg[ResponseCode.IncorrectPhoneNumber].Result;
                           break;
                        default:
                           PostpaidPaymentsHistoryResponseObj.Response = ValidationMsg[ResponseCode.CRMGeneralError].Result;
                           PostpaidPaymentsHistoryResponseObj.Response.IsSuccess = false;
                            break;
                    }
                }
            }
            else
            {
                PostpaidPaymentsHistoryResponseObj.Response.IsSuccess = false;
                PostpaidPaymentsHistoryResponseObj.Response = ValidationMsg[ResponseCode.CallloginFirst].Result;
            }
            return PostpaidPaymentsHistoryResponseObj;

        }
        
    }
}

