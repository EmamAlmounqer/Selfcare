using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.Micro.DataContract.CreditTransfer.V2;
using LP.WSC.NobillCommunicator;
using System.Configuration;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.CreditTransfer.V2.API
{
    public class CreditTransferOperation : OperationBase
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string _creditTransferUsername = ConfigurationManager.AppSettings.Get("CreditTransferUsername");
        private string _creditTransferPassword = ConfigurationManager.AppSettings.Get("CreditTransferPassword");
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static bool IsKSA = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKSA"]);
        private static bool TakeDecimal = Convert.ToBoolean(ConfigurationManager.AppSettings["TakeDecimal"]);
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"]??"5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");




        public VerificationResult Verification(CreditTransferOTPRequest request)
        {
            // RetryCreditTransfer response = new RetryCreditTransfer();
            VerificationResult verificationResult = new VerificationResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                // Convert from Arabic Digit to English 

                request.TransferTo = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(request.TransferTo);

                ///////////////////////////////////////////////////////////////////////////////////





                string verficationCode = string.Empty;
                CustomerData customerDataDetails;
                AccountData accountData = null;
                ResponseCode responseCode;
                string Email = null;
                //string amountSt = request.Amount.ToString();
                verificationResult = new VerificationResult() { Response = (new ValidationMsg())[ResponseCode.Success].Result };
                string statusMessage;
                string currentCustomerMSISDN = ClientContext.Instance["MSISDN"];
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                if (string.IsNullOrWhiteSpace(currentCustomerMSISDN))
                {

                    HttpClientContext.Add("ResponseCode", "9");
                    using (WSCEntities db = new WSCEntities())
                    {

                        if (!request.TransferFrom.StartsWith(COUNTRY_CODE))
                        {
                            request.TransferFrom = CommonUtilites.AddCountryCodeToMSISDN(request.TransferFrom);
                        }
                        var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == request.TransferFrom && p.ReservationStatus == 3 && p.BookingStatus == 1);
                        if (bookedNumber != null)
                        {
                            currentCustomerMSISDN = bookedNumber.BookedNumber;
                        }
                        else
                        {
                            verificationResult.Response = (new ValidationMsg())[ResponseCode.InvalidSourcePhoneNumber].Result;
                            HttpClientContext.Add("ResponseCode", "Failed");
                            return verificationResult;
                        }


                    }
                }
                request.TransferTo = request.TransferTo.Replace(" ", string.Empty);
                // Convert from Arabic Digit to English 
                request.TransferFrom = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(request.TransferTo);

                currentCustomerMSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(currentCustomerMSISDN);

                ///////////////////////////////////////////////////////////////////////////////////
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

                if (currentCustomerMSISDN == request.TransferTo)
                {
                    verificationResult.Response = (new ValidationMsg())[ResponseCode.Youcannottransfercredittoyourself].Result;
                    return verificationResult;
                }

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
                    {
                        if (RetryRequestOTPCount<= (ExistVerification.RetryCount??1) && ExistVerification.LastRetryDatetime!=null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime)>=DateTime.Now)
                        {
                            verificationResult.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            return verificationResult;
                        }
                        ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                        if(ExistVerification.RetryCount > RetryRequestOTPCount)
                        {
                            ExistVerification.RetryCount = 1;
                        }
                        ExistVerification.LastRetryDatetime = DateTime.Now;
                        verficationCode = ExistVerification.Code;
                        db.SaveChanges();
                        
                    }
                    else
                    {
                        int retryCount = 1;
                        Verification oldVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.CreditTransfer);
                        if (oldVerification != null)
                        {
                            if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                            {
                                verificationResult.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                                return verificationResult;
                            }
                            retryCount = (oldVerification.RetryCount ?? 1)+1;
                            if (retryCount > RetryRequestOTPCount)
                            {
                                retryCount = 1;
                            }
                        }
                            verficationCode = CommonUtilites.GeneratePin();
                        //ADD RECORD TO VERFICATION TABLED:\MVP\LP.WSC.MiddleWare\LP.WSC.Micro.CreditTransfer.API\Global.asax
                        Verification verficationTbl = (new Verification
                        {
                            RegID = regId,
                            Code = verficationCode,
                            CodeDateTime = DateTime.Now,
                            MonitoredProcessID = (int)MonitoredProcesses.CreditTransfer,
                            ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                            Status = 1,
                            RetryCount=retryCount,
                            LastRetryDatetime= DateTime.Now
                        });
                        db.Verification.Add(verficationTbl);
                        db.SaveChanges();
                    }



                    #endregion --------- Save Credit-Transfer and Generate verficationCode ----------

                    #region ---------Generate Deeplink & Notification Parameters----------


                    DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                    List<@params> param = new List<@params>();
                    param.Add(new @params { key = "ExpiryInMin", value = VerficationCodeExpiryPeriod });
                    param.Add(new @params { key = "Amount", value = AmountRiyal.ToString() });
                    param.Add(new @params { key = "MSISDN", value = request.TransferTo.ToString() });
                    param.Add(new @params { key = "code", value = verficationCode });
                    param.Add(new @params { key = "ExpiryInMin", value = VerficationCodeExpiryPeriod });
                    string Url = deepLinkingGeneration.GetDeepLinking("profile", "Credit Transfer OTP", param);

                    HttpClientContext.Add("URl_VerificationCode_DP", Url);
                    HttpClientContext.Add("VerficationCode", verficationCode);
                    HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);
                    HttpClientContext.Add("uniqueDeviceId", currentCustomerMSISDN);
                    HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);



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
                    // Convert from Arabic Digit to English 
                    request.TransferTo = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(request.TransferTo);
                    request.VerificationCode = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(request.VerificationCode);
                    request.TransferFrom = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(request.TransferFrom);
                    ///////////////////////////////////////////////////////////////////////////////////

                    Registration UserReg = db.Registration.FirstOrDefault(x => x.ID == regId);
                    if (UserReg == null)
                    {
                        transferResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                        return transferResult;
                    }
                    POPlanServices client = new POPlanServices();
                    System.Collections.Generic.List<LP.WSC.Core.ExternalProductAPIs.Feature> ProductFeaturesTree = new List<Core.ExternalProductAPIs.Feature>();
                    ProductFeaturesTree = client.GetProductFeaturesList(Convert.ToInt32(UserReg.ProductCode));
                    var ProductFeatures = ProductFeaturesTree.FirstOrDefault(x => x.Code == "otp_credit_transfer_verification");

                    if (!request.TransferFrom.StartsWith(COUNTRY_CODE))
                    {
                        request.TransferFrom = CommonUtilites.AddCountryCodeToMSISDN(request.TransferFrom);
                    }
                    if (ProductFeatures != null && ProductFeatures.Enabled == true)
                    {
                        if (!(AllowTestEnviromentRegisterationOTP == true && request.VerificationCode == TestEnviromentRegisterationOTP))
                        {
                            Verification verficationTbl = db.Verification.Where(p => p.Code == request.VerificationCode && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.RegID == regId).FirstOrDefault();
                            if (verficationTbl == null)
                            {
                                transferResult.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                                return transferResult;
                            }
                            else
                            {
                                verficationTbl.Status = 0;
                                db.SaveChanges();
                            }
                        }
                    }


                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == request.TransferFrom && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (bookedNumber != null)
                    {
                        currentCustomerMSISDN = bookedNumber.BookedNumber;
                    }
                    else
                    {
                        transferResult.Response = (new ValidationMsg())[ResponseCode.InvalidSourcePhoneNumber].Result;
                        return transferResult;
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

            request.TransferTo = request.TransferTo.Replace(" ", string.Empty);
            request.TransferTo = request.TransferTo.Replace("+", string.Empty);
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



            notification.CallNotification("CreditTransfer/Transfer", request.TransferTo, new PostEventData() { EventParam = parameterList }, "Receiver").GetAwaiter().GetResult();


            parameterList = new List<EventParam>();
            parameterList.Add(new EventParam() { Name = "Amount", Value = request.Amount.ToString() });
            parameterList.Add(new EventParam() { Name = "MSISDN", Value = request.TransferTo });

            notification.CallNotification("CreditTransfer/Transfer", currentCustomerMSISDN, new PostEventData() { EventParam = parameterList }, "Sender").GetAwaiter().GetResult();

            return transferResult;
        }

        public requestOTPForInternational requestOTPForInternational(string senderMSISDN, string destinationMSISDN, int destinationAmount, double localTransferValue)
        {
            requestOTPForInternational Results = new DataContract.CreditTransfer.V2.requestOTPForInternational();
            string statusMessage;
            string verficationCode;
            LP.WSC.Micro.CreditTransfer.V2.API.IntCreditTransferService.product[] products;
            destinationMSISDN = destinationMSISDN.Replace(" ", string.Empty);
            int regId = 0;
            try { regId = Convert.ToInt32(ClientContext.Instance["RegId"]); }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }


            HttpClientContext.Add("ResponseCode", "9");
            using (WSCEntities db = new WSCEntities())
            {
                // Convert from Arabic Digit to English 
                senderMSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(senderMSISDN);
                destinationMSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(destinationMSISDN);
                ///////////////////////////////////////////////////////////////////////////////////


                if (!senderMSISDN.StartsWith(COUNTRY_CODE))
                {
                    senderMSISDN = CommonUtilites.AddCountryCodeToMSISDN(senderMSISDN);
                }
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == senderMSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    senderMSISDN = bookedNumber.BookedNumber;
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidSourcePhoneNumber].Result;
                    return Results;
                }

                using (IntCreditTransferService.ICTClient client = new IntCreditTransferService.ICTClient())
                {
                    int clientResult = client.GetDenominations(senderMSISDN, out products);
                    if (clientResult != 0 && products == null)
                    {
                        HttpClientContext.Add("ResponseCode", "Failed");
                        //predefined error codes
                        switch (clientResult)
                        {
                            case 20:
                            case 26:
                                Results.Response = (new ValidationMsg())[ResponseCode.InvalidSourcePhoneNumber].Result;
                                return Results;

                            case 27:
                            case 33:
                                Results.Response = (new ValidationMsg())[ResponseCode.TransferToIsNOTVMCust].Result;
                                return Results;
                            case 40:
                                Results.Response = (new ValidationMsg())[ResponseCode.HalfOfBalanceExceeded].Result;
                                return Results;


                        }
                        Results.Response = new ResponseResult() { Code = int.Parse($"2727{clientResult}"), ErrorMessage = "" };
                        return Results;


                    }

                    #region --------- Save Credit-Transfer and Generate verficationCode ----------


                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.CreditTransfer);
                    if (ExistVerification != null)
                    {
                        if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            return Results;
                        }
                        ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                        if (ExistVerification.RetryCount > RetryRequestOTPCount)
                        {
                            ExistVerification.RetryCount = 1;
                        }
                        ExistVerification.LastRetryDatetime = DateTime.Now;
                        verficationCode = ExistVerification.Code;
                        db.SaveChanges();
                    }
                    else
                    {
                        int retryCount = 1;
                        Verification oldVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.CreditTransfer);
                        if (oldVerification != null)
                        {
                            if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                            {
                                Results.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                                return Results;
                            }
                            retryCount = (oldVerification.RetryCount ?? 1) + 1;
                            if (retryCount > RetryRequestOTPCount)
                            {
                                retryCount = 1;
                            }
                        }

                        verficationCode = CommonUtilites.GeneratePin();
                        //ADD RECORD TO VERFICATION TABLED:\MVP\LP.WSC.MiddleWare\LP.WSC.Micro.CreditTransfer.API\Global.asax
                        Verification verficationTbl = (new Verification
                        {
                            RegID = regId,
                            Code = verficationCode,
                            CodeDateTime = DateTime.Now,
                            MonitoredProcessID = (int)MonitoredProcesses.CreditTransfer,
                            ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                            Status = 1,
                            RetryCount = retryCount,
                            LastRetryDatetime = DateTime.Now
                        });
                        db.Verification.Add(verficationTbl);
                        db.SaveChanges();
                    }



                    #endregion --------- Save Credit-Transfer and Generate verficationCode ----------


                    #region ---------Generate Deeplink & Notification Parameters----------


                    DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                    List<@params> param = new List<@params>();
                    param.Add(new @params { key = "Amount", value = destinationAmount.ToString() });
                    param.Add(new @params { key = "MSISDN", value = destinationMSISDN.ToString() });
                    param.Add(new @params { key = "code", value = verficationCode });
                    param.Add(new @params { key = "ExpiryInMin", value = VerficationCodeExpiryPeriod });
                    string Url = deepLinkingGeneration.GetDeepLinking("profile", "Credit Transfer OTP", param);

                    HttpClientContext.Add("URl_VerificationCode_DP", Url);
                    HttpClientContext.Add("VerficationCode", verficationCode);
                    HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);
                    HttpClientContext.Add("uniqueDeviceId", senderMSISDN);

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

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }



        }

        public submitInternatiolDenomination submitInternatiolDenomination(string senderMSISDN, string destinationMSISDN, int destinationAmount, double localTransferValue, string OTP)
        {
            string destCurrency = "";
            LP.WSC.Micro.CreditTransfer.V2.API.IntCreditTransferService.product[] products;
            submitInternatiolDenomination results = new DataContract.CreditTransfer.V2.submitInternatiolDenomination();
            int regId = 0;
            AccountData accountData = null;
            string statusMessage;
            try { regId = Convert.ToInt32(ClientContext.Instance["RegId"]); }
            catch
            {
                results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return results;
            }
            using (WSCEntities db = new WSCEntities())
            {
                // Convert from Arabic Digit to English 
                senderMSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(senderMSISDN);
                destinationMSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(destinationMSISDN);
                OTP = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(OTP);
                ///////////////////////////////////////////////////////////////////////////////////
                Registration UserReg = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (UserReg == null)
                {
                    results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return results;
                }
                if (!(AllowTestEnviromentRegisterationOTP == true && OTP == TestEnviromentRegisterationOTP))
                {
                    Verification verficationTbl = db.Verification.Where(p => p.Code == OTP && p.ExpiryDate > DateTime.Now && p.Status == 1).FirstOrDefault();
                    if (verficationTbl == null)
                    {
                        results.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        return results;
                    }
                    else
                    {
                        verficationTbl.Status = 0;
                        db.SaveChanges();
                    }
                }



                if (!senderMSISDN.StartsWith(COUNTRY_CODE))
                {
                    senderMSISDN = CommonUtilites.AddCountryCodeToMSISDN(senderMSISDN);
                }

                using (IntCreditTransferService.ICTClient client = new IntCreditTransferService.ICTClient())
                {
                    int clientResult = client.GetDenominations(destinationMSISDN, out products);
                    if (clientResult == 0 && products != null)
                    {
                        destCurrency = products.FirstOrDefault().destCurrency;
                    }

                    string denomination = destinationAmount.ToString();
                    string localvalue = localTransferValue.ToString();
                    int result = client.Transfer(senderMSISDN, destinationMSISDN, denomination, localvalue, destCurrency);


                    if (result != 0)
                    {
                        //predefined error codes
                        switch (result)
                        {
                            case 20:
                            case 26:
                                results.Response = (new ValidationMsg())[ResponseCode.InvalidSourcePhoneNumber].Result;
                                return results;

                            case 27:
                            case 33:
                            case 1:
                                results.Response = (new ValidationMsg())[ResponseCode.TransferToIsNOTVMCust].Result;
                                return results;
                            case 40:
                                results.Response = (new ValidationMsg())[ResponseCode.HalfOfBalanceExceeded].Result;
                                return results;

                        }

                        HttpClientContext.Add("ResponseCode", "Failed");
                        //dynamic messages
                        results.Response = new ResponseResult() { Code = int.Parse($"2727{result}"), ErrorMessage = "" };
                        return results;
                    }

                    int Bulance = NobillCustomerDetails.GetAccountData(senderMSISDN, out accountData);
                    results.NewWalletBalance = Convert.ToDecimal(accountData.Balance);
                    results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    NotificationEngine notification = new NotificationEngine();
                    List<EventParam> parameterList = new List<EventParam>();

                    parameterList = new List<EventParam>();
                    parameterList.Add(new EventParam() { Name = "TransferAmount", Value = destinationAmount.ToString() });
                    parameterList.Add(new EventParam() { Name = "MSISDN", Value = senderMSISDN });



                    notification.CallNotification("CreditTransfer/submitInternatiolDenomination", senderMSISDN, new PostEventData() { EventParam = parameterList }, "Receiver").GetAwaiter().GetResult();


                    parameterList = new List<EventParam>();
                    parameterList.Add(new EventParam() { Name = "Amount", Value = destinationAmount.ToString() });
                    parameterList.Add(new EventParam() { Name = "MSISDN", Value = destinationMSISDN });

                    notification.CallNotification("CreditTransfer/submitInternatiolDenomination", destinationMSISDN, new PostEventData() { EventParam = parameterList }, "Sender").GetAwaiter().GetResult();

                    return results;


                }

            }




        }


        public InternatiolDenominationsResponse GetInternatiolDenominations(string MSISDN)
        {

            InternatiolDenominationsResponse Results = new InternatiolDenominationsResponse();
            Results.Denominations = new List<InternatiolDenomination>();
            List<InternatiolDenomination> ListofDenominations = new List<InternatiolDenomination>();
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

            WSCEntities db = new WSCEntities();
            Registration UserReg = db.Registration.FirstOrDefault(x => x.ID == regId);
            if (UserReg == null)
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

            LP.WSC.Micro.CreditTransfer.V2.API.IntCreditTransferService.product[] products;
            int clientResult;
           
                // Convert from Arabic Digit to English 
                MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                ///////////////////////////////////////////////////////////////////////////////////
                if (IsKSA)
                {

                    using (CreditTransferService.CreditTransferServiceClient client1 = new CreditTransferService.CreditTransferServiceClient())
                    {
                        

                        /* CreditTransferService.ValidateTransferInputsRequest */
                        var result = client1.GetDenomination();
                    }
                }
                else
                {
                using (IntCreditTransferService.ICTClient client = new IntCreditTransferService.ICTClient())
                {
                    client.ClientCredentials.Windows.ClientCredential.UserName = _creditTransferUsername;
                    client.ClientCredentials.Windows.ClientCredential.Password = _creditTransferPassword;
                    clientResult = client.GetDenominations(MSISDN, out products);
                    if (clientResult == 0 && products != null)
                    {
                        foreach (var product in products)
                        {
                            InternatiolDenomination Denomination = new InternatiolDenomination();
                            Denomination.DestinationCurrency = product.destCurrency;
                            Denomination.DestinationAmount = Convert.ToInt16(product.destAmount);
                            Denomination.LocalTransferTotalValue = Convert.ToDouble(product.localAmount);
                            Denomination.TransferFee = 0;

                            ListofDenominations.Add(Denomination);

                        }
                        Results.Denominations = ListofDenominations;
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.Transferringcreditfortheselectedcountryisnotsupportedatthemoment].Result;
                        return Results;
                    }
                }

            }



            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Results;
        }
    }
}







