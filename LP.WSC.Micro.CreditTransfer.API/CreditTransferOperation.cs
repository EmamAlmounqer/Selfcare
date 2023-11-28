using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.Micro.DataContract.CreditTransfer;
using LP.WSC.NobillCommunicator;
using System.Configuration;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.CreditTransfer.API
{
    public class CreditTransferOperation : OperationBase
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string _creditTransferUsername = ConfigurationManager.AppSettings.Get("CreditTransferUsername");
        private string _creditTransferPassword = ConfigurationManager.AppSettings.Get("CreditTransferPassword");
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static bool TakeDecimal = Convert.ToBoolean(ConfigurationManager.AppSettings["TakeDecimal"]);

        public VerificationResult Verification(CreditTransferOTPRequest request)
        {
            // RetryCreditTransfer response = new RetryCreditTransfer();
            VerificationResult verificationResult = new VerificationResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                string verficationCode = string.Empty;
                CustomerData customerDataDetails;
                AccountData accountData = null;
                ResponseCode responseCode;
                string Email = null;
                //string amountSt = request.Amount.ToString();
                verificationResult = new VerificationResult() { Response = (new ValidationMsg())[ResponseCode.Success].Result };

                //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                //{
                //    Email = ClientContext.Instance["Email"].Trim();
                //}
                //else
                //{
                //    verificationResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                //    return verificationResult;
                //}
                string statusMessage;
                string currentCustomerMSISDN = ClientContext.Instance["MSISDN"];
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                if (string.IsNullOrWhiteSpace(currentCustomerMSISDN))
                {
                    HttpClientContext.Add("ResponseCode", "9");
                    using (WSCEntities db = new WSCEntities())
                    {
                        var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == 3 && p.BookingStatus == 1);
                        if (bookedNumber != null)
                        {
                            currentCustomerMSISDN = bookedNumber.BookedNumber;
                        }
                    }
                }
                request.TransferTo = request.TransferTo.Replace(" ", string.Empty);
                int AmountRiyal = Convert.ToInt32(request.Amount);
                //format the number of the transfer to
                if (!request.TransferTo.StartsWith(COUNTRY_CODE))
                {
                    request.TransferTo = CommonUtilites.AddCountryCodeToMSISDN(request.TransferTo);
                }

                int customerDetails = NobillCustomerDetails.GetCustomerData(request.TransferTo, out customerDataDetails);
                if (customerDetails != 0)
                {

                    verificationResult.Response = (new ValidationMsg())[ResponseCode.InvalidVirginUser].Result;
                    return verificationResult;

                }


                // int customerDetails = NobillCustomerDetails.GetCustomerData(request.TransferTo, out customerDataDetails);

                //Validate the Credit transfer inputs through CreditTransferService : ValidateTransferInputs
                using (CreditTransferService.CreditTransferServiceClient client = new CreditTransferService.CreditTransferServiceClient())
                {
                    client.ClientCredentials.Windows.ClientCredential.UserName = _creditTransferUsername;
                    client.ClientCredentials.Windows.ClientCredential.Password = _creditTransferPassword;

                    /* CreditTransferService.ValidateTransferInputsRequest */
                    int result = client.ValidateTransferInputs(currentCustomerMSISDN, request.TransferTo, TakeDecimal ? request.Amount : AmountRiyal, out statusMessage);

                    // int code = Convert.ToInt32(statusMessage);

                    if (result != 0)
                    {
                        HttpClientContext.Add("ResponseCode", "Failed");
                        //predefined error codes
                        switch (result)
                        {
                            case 20:
                            case 26:
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.InvalidSourcePhoneNumber].Result;
                                return verificationResult;

                            case 27:
                            case 33:
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.TransferToIsNOTVMCust].Result;
                                return verificationResult;
                            case 40:
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.HalfOfBalanceExceeded].Result;
                                return verificationResult;
                            case 43:
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.TransferAmountExceedsMaxValue].Result;
                                return verificationResult;
                            case 7:
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.TransferAmountAboveMax].Result;
                                return verificationResult;
                            case 5:
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.TransferAmountBelowMin].Result;
                                return verificationResult;
                            case 35:
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.BalanceNotEnough].Result;
                                return verificationResult;

                        }




                        //dynamic messages
                        verificationResult.Response = new ResponseResult() { Code = int.Parse($"2727{result}"), ErrorMessage = statusMessage };
                        return verificationResult;


                    }



                    //catch (Exception ex)
                    //{

                    //    LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-ValidateTransferInputs", "MSISDN=" + currentCustomerMSISDN + ",responseCode=" + code);
                    //    return verificationResult;


                    //}
                }

                //Success validation, send the code

                #region --------- Save Credit-Transfer and Generate verficationCode ----------
                using (WSCEntities db = new WSCEntities())
                {

                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.CreditTransfer);
                    if (ExistVerification != null)
                        verficationCode = ExistVerification.Code;
                    else
                    {
                        verficationCode = CommonUtilites.GeneratePin();
                        //ADD RECORD TO VERFICATION TABLED:\MVP\LP.WSC.MiddleWare\LP.WSC.Micro.CreditTransfer.API\Global.asax
                        Verification verficationTbl = (new Verification
                        {
                            RegID = regId,
                            Code = verficationCode,
                            CodeDateTime = DateTime.Now,
                            MonitoredProcessID = (int)MonitoredProcesses.CreditTransfer,
                            ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                            Status = 1
                        });
                        db.Verification.Add(verficationTbl);
                        db.SaveChanges();
                    }



                    #endregion --------- Save Credit-Transfer and Generate verficationCode ----------

                    #region ---------Generate Deeplink & Notification Parameters----------


                    DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                    List<@params> param = new List<@params>();
                    param.Add(new @params { key = "Amount", value = AmountRiyal.ToString() });
                    param.Add(new @params { key = "MSISDN", value = request.TransferTo.ToString() });
                    param.Add(new @params { key = "code", value = verficationCode });
                    string Url = deepLinkingGeneration.GetDeepLinking("profile", "Credit Transfer OTP", param);

                    HttpClientContext.Add("URl_VerificationCode_DP", Url);
                    HttpClientContext.Add("VerficationCode", verficationCode);
                    HttpClientContext.Add("uniqueDeviceId", currentCustomerMSISDN);
                    //NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                    //UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                    //{
                    //    Lang = HttpClientContext.Get("Lang"),
                    //    DeviceId = new List<string>() { (string)HttpClientContext.Get("Virgin-Device-Id") },
                    //    Email = Email,
                    //    OperationType = "UPDATELANG",
                    //    WaitResponse = false


                    //}

                    #endregion ---------Generate Deeplink & Notification Parameters----------



                }




            }

            verificationResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return verificationResult;
        }

        //public ValidatenResult Validate(CreditTransferOTPRequest request)
        //{
        //    string verficationCode = string.Empty;
        //    CustomerData customerDataDetails;
        //    AccountData accountData = null;
        //    ResponseCode responseCode;
        //    string Email = null;
        //    //string amountSt = request.Amount.ToString();
        //    ValidatenResult validatenResult = new ValidatenResult();
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        Email = ClientContext.Instance["Email"].Trim();
        //    }
        //    else
        //    {
        //        validatenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return validatenResult;
        //    }

        //    string MSISDN = ClientContext.Instance["MSISDN"];
        //    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    int CustomerAcoountDetails = NobillCustomerDetails.GetAccountData(MSISDN, out accountData);
        //    int Balance = Convert.ToInt32(accountData.BalanceCurrency);

        //    if (request.Amount >= Balance)
        //    {


        //        return validatenResult;
        //    }
        //    else
        //    {
        //        LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + CustomerAcoountDetails);
        //        return validatenResult;
        //    }

        //    if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;
        //    // int customerDetails = NobillCustomerDetails.GetCustomerData(request.TransferTo, out customerDataDetails);

        //    NobillCommunicator.VMNobillAPIs.SubscribtionData subscribtionData;

        //    subscribtionData = null;
        //    int responseResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionData);
        //    if (subscribtionData.status == status.activeInUse)
        //    {
        //        return true;
        //    }
        //    else return false;


        //}


        public TransferResult Transfer(CreditTransferRequest request)
        {
            request.TransferTo = request.TransferTo.Replace(" ", string.Empty);
            TransferResult transferResult = new TransferResult() { Response = (new ValidationMsg())[ResponseCode.Success].Result };
            string verficationCode = string.Empty;
            CustomerData customerDataDetails;
            AccountData accountData = null;
            ResponseCode responseCode;
            string Email = null;
            string ReceiverEmail = null;
            string statusMessage;
            string currentCustomerMSISDN = ClientContext.Instance["MSISDN"];
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            Email = ClientContext.Instance["Email"];
            if (string.IsNullOrWhiteSpace(currentCustomerMSISDN))
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Verification verficationTbl = db.Verification.Where(p => p.Code == request.VerificationCode && p.ExpiryDate > DateTime.Now && p.Status == 1).FirstOrDefault();
                    if (verficationTbl == null && !(AllowTestEnviromentRegisterationOTP && request.VerificationCode == TestEnviromentRegisterationOTP))
                    {
                        transferResult.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        return transferResult;
                    }
                    else
                    {
                        if (verficationTbl != null)
                            verficationTbl.Status = 0;
                        db.SaveChanges();
                    }
                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (bookedNumber != null)
                    {
                        currentCustomerMSISDN = bookedNumber.BookedNumber;
                    }
                    if (!request.TransferTo.StartsWith(COUNTRY_CODE))
                    {
                        request.TransferTo = CommonUtilites.AddCountryCodeToMSISDN(request.TransferTo);
                    }

                    var ReciverbookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == request.TransferTo && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (ReciverbookedNumber != null)
                        ReceiverEmail = ReciverbookedNumber.Registration.Email;


                }
            }

            int AmountRiyal = Convert.ToInt32(request.Amount);

            //format the number of the transfer to
            if (!request.TransferTo.StartsWith(COUNTRY_CODE))
            {
                request.TransferTo = CommonUtilites.AddCountryCodeToMSISDN(request.TransferTo);
            }

            string MSISDN = request.TransferTo.ToString();
            // int customerDetails = NobillCustomerDetails.GetCustomerData(request.TransferTo, out customerDataDetails);

            //Validate the Credit transfer inputs through CreditTransferService : ValidateTransferInputs

            using (CreditTransferService.CreditTransferServiceClient client = new CreditTransferService.CreditTransferServiceClient())
            {

                client.ClientCredentials.Windows.ClientCredential.UserName = _creditTransferUsername;
                client.ClientCredentials.Windows.ClientCredential.Password = _creditTransferPassword;


                /* CreditTransferService.ValidateTransferInputsRequest */
                int result = client.TransferCreditWithoutPinforSC(currentCustomerMSISDN, request.TransferTo, TakeDecimal ? request.Amount : AmountRiyal, out statusMessage);
                //int code = Convert.ToInt32(statusMessage);

                if (result != 0)
                {
                    //predefined error codes
                    switch (result)
                    {
                        case 20:
                        case 26:
                            transferResult.Response = (new ValidationMsg())[ResponseCode.InvalidSourcePhoneNumber].Result;
                            return transferResult;

                        case 27:
                        case 33:
                            transferResult.Response = (new ValidationMsg())[ResponseCode.TransferToIsNOTVMCust].Result;
                            return transferResult;
                        case 40:
                            transferResult.Response = (new ValidationMsg())[ResponseCode.HalfOfBalanceExceeded].Result;
                            return transferResult;
                        case 43:
                            transferResult.Response = (new ValidationMsg())[ResponseCode.TransferAmountExceedsMaxValue].Result;
                            return transferResult;
                        case 7:
                            transferResult.Response = (new ValidationMsg())[ResponseCode.TransferAmountAboveMax].Result;
                            return transferResult;
                        case 5:
                            transferResult.Response = (new ValidationMsg())[ResponseCode.TransferAmountBelowMin].Result;
                            return transferResult;
                        case 35:
                            transferResult.Response = (new ValidationMsg())[ResponseCode.BalanceNotEnough].Result;
                            return transferResult;

                    }

                    HttpClientContext.Add("ResponseCode", "Failed");
                    //dynamic messages
                    transferResult.Response = new ResponseResult() { Code = int.Parse($"2727{result}"), ErrorMessage = statusMessage };
                    return transferResult;
                }
            }


            int Bulance = NobillCustomerDetails.GetAccountData(currentCustomerMSISDN, out accountData);
            transferResult.NewWalletBalance = Convert.ToDecimal(accountData.Balance);
            transferResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();

            parameterList = new List<EventParam>();
            parameterList.Add(new EventParam() { Name = "TransferAmount", Value = request.Amount.ToString() });
            parameterList.Add(new EventParam() { Name = "MSISDN", Value = currentCustomerMSISDN });



            notification.CallNotification("CreditTransfer/Transfer", ReceiverEmail, new PostEventData() { EventParam = parameterList }, "Receiver").GetAwaiter().GetResult();


            parameterList = new List<EventParam>();
            parameterList.Add(new EventParam() { Name = "Amount", Value = request.Amount.ToString() });
            parameterList.Add(new EventParam() { Name = "MSISDN", Value = request.TransferTo });

            notification.CallNotification("CreditTransfer/Transfer", Email, new PostEventData() { EventParam = parameterList }, "Sender").GetAwaiter().GetResult();

            return transferResult;
        }
    }
}



