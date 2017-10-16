
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using LP.WSC.BusinessLogic.VMNobillAPIs;
using LP.WSC.DataContracts;

namespace LP.WSC.BusinessLogic.Modules.Nobill
{
    public class NobilAccountHistory
    {
        private static string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName");
        private static string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword");

        public static UserAccountHistoryResponse GetTransactionData(UserAccountHistoryRequest request, string quantity)
        {
            UserAccountHistoryResponse userAccountHistory = new UserAccountHistoryResponse();
            List<collectionData> response = new List<collectionData>();
            UserAccountHistory[] finalData = null;
            int returnValue;
            using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                var data = serviceInstance.GetTransactionsDatabyQuantity(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"),
                request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
                ((int)eEventType.all).ToString(), quantity, out returnValue);
                //var x = serviceInstance.GetTransactionsData(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"),
                //    request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
                //    request.eventType.ToString(), out returnValue);
                //var x = serviceInstance.GetTransactionsData(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"),
                //    request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
                //    "0", out returnValue);
                response = data.ToList();
                finalData = GetHistoryData(response, request);
            }
            //userAccountHistory.userAccountHistories = finalData.Where(x => x.SourceMSISDN.Trim() == request.MSISDN.Trim()).ToList();
            userAccountHistory.userAccountHistories = finalData.OrderByDescending(x => x.dateTimeOrdering).ToList();
            return userAccountHistory;
        }

        public static UserAccountHistoryResponse GetTransactionData(UserAccountHistoryRequest request)
        {
            UserAccountHistoryResponse userAccountHistory = new UserAccountHistoryResponse();
            List<collectionData> response = new List<collectionData>();
            UserAccountHistory[] finalData = null;
            int returnValue;
            using (VMNobillAPIs.NobillCalls serviceInstance = new NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                response = serviceInstance.GetTransactionsData(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"), request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
                   ((int)eEventType.all).ToString(), out returnValue).ToList();
                finalData = GetHistoryData(response, request);
            }
            // userAccountHistory.userAccountHistories = finalData.Where(x => x.SourceMSISDN.Trim() == request.MSISDN.Trim()).ToList();
            userAccountHistory.userAccountHistories = finalData.OrderByDescending(x => x.dateTimeOrdering).ToList();
            return userAccountHistory;
        }

        public static UserAccountHistory[] GetHistoryData(List<collectionData> Data, UserAccountHistoryRequest request)
        {
            bool isValideRecorde = false;
            string dataEvent = eEventType.data.ToString();
            List<UserAccountHistory> collWSCUserAccountHistoryResponseList = new List<UserAccountHistory>();

            if (Data.Count > 2)
                foreach (collectionData details in Data)
                {
                    string m = details.key;
                    string[] arr = null;
                    if (m != "response_code" && m != "response_description")
                    {
                        for (int i = 0; i < details.values.Count(); i++)
                        {
                            UserAccountHistory UserAccountHistoryObj = new UserAccountHistory();

                            arr = details.values[i].Split(",".ToCharArray());

                            if ((m == "call_details" && (arr[0] == "0" || arr[0] == "2" || arr[0] == "1")) && (request.eventType == eEventType.call || request.eventType == eEventType.all))//call
                            {
                                int x = 0;



                                isValideRecorde = false;
                                if (arr[12] != null && (arr[12].Trim() == "6" || arr[12].Trim() == "7" || arr[12].Trim() == "9" || arr[12].Trim() == "10"))
                                { // to filtere for the answered calls only
                                    if (arr[0] == "0")//for outgoing calls
                                        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Outgoing;
                                    if (arr[0] == "1")//for incoming calls
                                        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Incoming;
                                    if (arr[0] == "2")//for Forwarding calls
                                        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Forwarding;

                                    // fill the remaining fields
                                    UserAccountHistoryObj.eventTypeField = eEventType.call.ToString();
                                    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_CALL_TIMESTAMP_INDEX];
                                    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_CALL_TIMESTAMP_INDEX];

                                    if (arr[0] != "1")
                                    {
                                        UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_CALL_BNO_INDEX];
                                    }
                                    else
                                    {
                                        if (arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX].Trim() == "null")
                                        {
                                            UserAccountHistoryObj.phoneNumberField = "-";
                                        }
                                        else
                                        {
                                            UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                        }
                                    }
                                    UserAccountHistoryObj.durationField = arr[NobillParams.TX_RECORD_CALL_DURATION_INDEX];
                                    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_CALL_AMOUNT_INDEX];
                                    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_CALL_CURRENCY_INDEX];
                                    //  UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                    isValideRecorde = true;
                                }
                            }//end of calls
                            else if ((m == "sms_details" && arr[0] == "6") && (request.eventType == eEventType.sms || request.eventType == eEventType.all))
                            {//start for sms
                                isValideRecorde = false;
                                UserAccountHistoryObj.eventTypeField = eEventType.sms.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_SMS_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_SMS_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_SMS_BNO_INDEX];
                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_SMS_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_SMS_CURRENCY_INDEX];
                                //    UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                isValideRecorde = true;
                            }//end of SMS
                            else if ((m == "pads_details" && arr[0] == "16") && (request.eventType == eEventType.data || request.eventType == eEventType.all))
                            {
                                isValideRecorde = false;
                                var dataHistory = collWSCUserAccountHistoryResponseList.Where(uah => uah.eventTypeField == dataEvent && Convert.ToDateTime(uah.eventDateTimeField).ToString("dd-MM-yyyy") == Convert.ToDateTime(arr[NobillParams.TX_RECORD_GPRS_TIMESTAMP_INDEX]).ToString("dd-MM-yyyy")).FirstOrDefault();

                                if (((request.eventType.ToString().ToLower() == "data") && (request.fromDate.Day == request.toDate.Day && request.fromDate.Month == request.toDate.Month && request.fromDate.Year == request.toDate.Year))

                                    || (dataHistory == null))
                                {
                                    
                                    UserAccountHistoryObj.eventTypeField = eEventType.data.ToString();
                                    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_PADS_TIMESTAMP_INDEX];
                                    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_PADS_TIMESTAMP_INDEX];
                                    UserAccountHistoryObj.durationField = arr[NobillParams.TX_RECORD_PADS_DURATION_INDEX];
                                    //collWSCUserAccountHistoryResponse[count].Duration = arrOutParam[NobillParams.TX_RECORD_PADS_DURATION_INDEX];
                                    if (arr[NobillParams.TX_RECORD_PADS_CURRENCY_INDEX].Trim().ToUpper() == "SR")
                                        UserAccountHistoryObj.amountField = (Convert.ToDecimal(arr[NobillParams.TX_RECORD_PADS_AMOUNT_INDEX]) * -1).ToString();
                                    else
                                        UserAccountHistoryObj.amountField = "0";

                                    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_PADS_CURRENCY_INDEX];
                                    UserAccountHistoryObj.dataVolumeField = arr[NobillParams.TX_RECORD_PADS_USEDQUOTA_INDEX];
                                    //   UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                    UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                    isValideRecorde = true;
                                }
                                else
                                {
                                    if ((request.eventType.ToString().ToLower() == "data") && (request.fromDate.Day == request.toDate.Day && request.fromDate.Month == request.toDate.Month && request.fromDate.Year == request.toDate.Year))
                                        UserAccountHistoryObj.dataVolumeField = arr[NobillParams.TX_RECORD_PADS_USEDQUOTA_INDEX];

                                    dataHistory.dataVolumeField = (Convert.ToDecimal(dataHistory.dataVolumeField) + Convert.ToDecimal(arr[NobillParams.TX_RECORD_PADS_USEDQUOTA_INDEX])).ToString();
                                    if (arr[NobillParams.TX_RECORD_PADS_CURRENCY_INDEX].Trim().ToUpper() == "SR")
                                        UserAccountHistoryObj.amountField = (Convert.ToDecimal(UserAccountHistoryObj.amountField) + (Convert.ToDecimal(arr[NobillParams.TX_RECORD_PADS_AMOUNT_INDEX]) * -1)).ToString();

                                }


                            }//end of details
                            else if ((m == "adjustment_details" && (arr[0] == "voucher" || arr[0] == "credit_card")) && (request.eventType == eEventType.recharge || request.eventType == eEventType.all))
                            {
                                isValideRecorde = false;
                                if (arr[0] == "credit_card")
                                {

                                    UserAccountHistoryObj.eventTypeField =
                                        eEventType.creditcardrecharge.ToString();
                                }
                                else
                                {

                                    UserAccountHistoryObj.eventTypeField = eEventType.recharge.ToString();
                                }

                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];

                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX];
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX];
                                //  UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                isValideRecorde = true;
                            }//end oa recharge
                            else if ((m == "adjustment_details" && (arr[0] == "transfer" || arr[0] == "transferFundsService" || arr[0] == "transfer_funds_action")) && (request.eventType == eEventType.credittransfer || request.eventType == eEventType.all))
                            {
                                isValideRecorde = false;

                                UserAccountHistoryObj.eventTypeField = eEventType.credittransfer.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                if (UserAccountHistoryObj.amountField.IndexOf("-") == -1)
                                    UserAccountHistoryObj.amountField = "+" + UserAccountHistoryObj.amountField.Trim();
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX];
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX];
                                //   UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];

                                string srcPhoneNumber = string.Empty;
                                if (arr[NobillParams.TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX] != null)
                                {
                                    if (arr[NobillParams.TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX].Trim() != string.Empty)
                                    {
                                        try
                                        {
                                            string[] arrFroToDetails = arr[NobillParams.TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX].Trim().Split(" ".ToCharArray());
                                            if (arrFroToDetails.Length == 11)
                                            {
                                                if (arrFroToDetails[6].Contains("phoneno") && arrFroToDetails[9].Contains("phoneno"))
                                                {
                                                    srcPhoneNumber = arrFroToDetails[7].ToString();
                                                    string destnPhoneNumber = arrFroToDetails[10].ToString();
                                                    if (UserAccountHistoryObj.amountField.IndexOf("-") == -1)
                                                    {
                                                        UserAccountHistoryObj.phoneNumberField = srcPhoneNumber;
                                                    }
                                                    else
                                                    {
                                                        UserAccountHistoryObj.phoneNumberField = destnPhoneNumber;
                                                    }
                                                }
                                            }
                                        }
                                        catch { }
                                    }
                                }
                                isValideRecorde = true;
                            }//end of transfer
                            else if ((m == "adjustment_details" && (arr[0] == "manual" || arr[0] == "credit_card")) && (request.eventType == eEventType.adjustments || request.eventType == eEventType.all))//recharge or all
                            { //adjustment
                                isValideRecorde = false;

                                UserAccountHistoryObj.eventTypeField = eEventType.adjustments.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX];
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX];
                                //    UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                isValideRecorde = true;
                            }//end of adjustment
                            else if ((m == "adjustment_details" && (arr[3] == "FA_Migration2Prepaid_Fee" || arr[3] == "FA_Migration2Data_Fee")) && (request.eventType == eEventType.adjustments || request.eventType == eEventType.all))//
                            { //adjustment
                                isValideRecorde = false;

                                UserAccountHistoryObj.eventTypeField = eEventType.adjustments.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX] == "FA_Migration2Prepaid_Fee" ? "Migration to Prepaid" : "Migration to Data";
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX] == "FA_Migration2Prepaid_Fee" ? "Migration to Prepaid" : "Migration to Data"; ;
                                //    UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                isValideRecorde = true;
                            }
                            //else if ((m == "event_details") && (request.eventType == eEventType.events || request.eventType == eEventType.all))//
                            //{
                            //    isValideRecorde = false;

                            //    UserAccountHistoryObj.eventTypeField = eEventType.events.ToString();
                            //    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_EVENT_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_EVENT_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_EVENT_AMOUNT_INDEX];
                            //    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_EVENT_CURRENCY_INDEX];
                            //    UserAccountHistoryObj.phoneNumberField = arr[4];
                            //    isValideRecorde = true;
                            //}//end of events
                            else if ((m == "bundle_Payment") && (request.eventType == eEventType.data || request.eventType == eEventType.all))//
                            {
                                isValideRecorde = false;

                                string adjustmentReasonField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_REASON_INDEX];
                                if (adjustmentReasonField.IndexOf("type") != -1 && adjustmentReasonField.IndexOf("added") != -1)
                                {
                                    UserAccountHistoryObj.eventTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));
                                    UserAccountHistoryObj.adjustmentTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));

                                }
                                //   UserAccountHistoryObj.eventTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.phoneNumberField = request.MSISDN;
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_REASON_INDEX];
                                //     UserAccountHistoryObj.SourceMSISDN = Convert.ToInt32(NobillParams.TX_RECORD_CALL_ICOMING_INDEX) >= arr.Length ? "null" : arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                //  UserAccountHistoryObj.adjustmentTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));
                                isValideRecorde = true;
                            }//end of bundle_Payment
                            else
                            {
                                isValideRecorde = false;
                            }
                            if (isValideRecorde)
                                collWSCUserAccountHistoryResponseList.Add(UserAccountHistoryObj);
                            // counter++;
                        }
                    }
                }
            UserAccountHistory[] collWSCUserAccountHistoryResponse1 = new UserAccountHistory[collWSCUserAccountHistoryResponseList.Count];
            collWSCUserAccountHistoryResponse1 = collWSCUserAccountHistoryResponseList.ToArray();

            return collWSCUserAccountHistoryResponse1;
        }

        public static UserAccountHistoryResponse GetTransactionData_PaymentAccountHistory(UserAccountHistoryRequest request)
        {
            UserAccountHistoryResponse userAccountHistory = new UserAccountHistoryResponse();
            List<collectionData> response = new List<collectionData>();
            UserAccountHistory[] finalData = null;
            int returnValue;
            using (VMNobillAPIs.NobillCalls serviceInstance = new NobillCalls())
            {
                serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

                response = serviceInstance.GetTransactionsData(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"), request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
                   ((int)eEventType.all).ToString(), out returnValue).ToList();
                finalData = GetHistoryData_PaymentAccountHistory(response, request);
            }
            userAccountHistory.userAccountHistories = finalData.OrderByDescending(x => x.dateTimeOrdering).ToList(); 
            return userAccountHistory;
        }
        //public static UserAccountHistoryResponse GetTransactionData_PaymentAccountHistory(UserAccountHistoryRequest request, string quantity)
        //{
        //    UserAccountHistoryResponse userAccountHistory = new UserAccountHistoryResponse();
        //    List<collectionData> Response = new List<collectionData>();
        //    UserAccountHistory[] finalData = null;
        //    int returnValue;
        //    using (VMNobillAPIs.NobillCalls serviceInstance = new VMNobillAPIs.NobillCalls())
        //    {
        //        serviceInstance.Credentials = new System.Net.NetworkCredential(userName, password);

        //        var data = serviceInstance.GetTransactionsDatabyQuantity(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"),
        //        request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
        //        ((int)eEventType.all).ToString(), quantity, out returnValue);
        //        //var x = serviceInstance.GetTransactionsData(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"),
        //        //    request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
        //        //    request.eventType.ToString(), out returnValue);
        //        //var x = serviceInstance.GetTransactionsData(request.MSISDN, request.fromDate.ToString("yyyy-MM-dd HH:mm:ss"),
        //        //    request.toDate.ToString("yyyy-MM-dd HH:mm:ss"),
        //        //    "0", out returnValue);
        //        Response = data.ToList();
        //        finalData = GetHistoryData_PaymentAccountHistory(Response, request);
        //    }
        //    userAccountHistory.userAccountHistories = finalData.ToList();
        //    return userAccountHistory;
        //}

        public static UserAccountHistory[] GetHistoryData_PaymentAccountHistory(List<collectionData> Data, UserAccountHistoryRequest request)
        {
            bool isValideRecorde = false;
            List<UserAccountHistory> collWSCUserAccountHistoryResponseList = new List<UserAccountHistory>();
            if (Data.Count > 2)
                foreach (collectionData details in Data)
                {
                    string m = details.key;
                    string[] arr = null;
                    if (m != "response_code" && m != "response_description")
                    {
                        for (int i = 0; i < details.values.Count(); i++)
                        {
                            UserAccountHistory UserAccountHistoryObj = new UserAccountHistory();

                            arr = details.values[i].Split(",".ToCharArray());
                            //if ((m == "call_details" && (arr[0] == "0" || arr[0] == "2" || arr[0] == "1")) && (request.eventType == eEventType.call || request.eventType == eEventType.all))//call
                            //{
                            //    isValideRecorde = false;
                            //    if (arr[0] == "0")//for outgoing calls
                            //        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Outgoing;
                            //    if (arr[0] == "1")//for incoming calls
                            //        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Incoming;
                            //    if (arr[0] == "2")//for Forwarding calls
                            //        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Forwarding;

                            //    // fill the remaining fields
                            //    UserAccountHistoryObj.eventTypeField = eEventType.call.ToString();
                            //    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_CALL_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_CALL_TIMESTAMP_INDEX];

                            //    if (arr[0] != "1")
                            //    {
                            //        UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_CALL_BNO_INDEX];
                            //    }
                            //    else
                            //    {
                            //        if (arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX].Trim() == "null")
                            //        {
                            //            UserAccountHistoryObj.phoneNumberField = "-";
                            //        }
                            //        else
                            //        {
                            //            UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                            //        }
                            //    }
                            //    UserAccountHistoryObj.durationField = arr[NobillParams.TX_RECORD_CALL_DURATION_INDEX];
                            //    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_CALL_AMOUNT_INDEX];
                            //    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_CALL_CURRENCY_INDEX];
                            //    isValideRecorde = true;
                            //}//end of calls
                            //else if ((m == "sms_details" && arr[0] == "6") && (request.eventType == eEventType.sms || request.eventType == eEventType.all))
                            //{//start for sms
                            //    isValideRecorde = false;
                            //    UserAccountHistoryObj.eventTypeField = eEventType.sms.ToString();
                            //    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_SMS_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_SMS_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_SMS_BNO_INDEX];
                            //    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_SMS_AMOUNT_INDEX];
                            //    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_SMS_CURRENCY_INDEX];
                            //    isValideRecorde = true;
                            //}//end of SMS
                            //else if ((m == "pads_details" && arr[0] == "16") && (request.eventType == eEventType.all))
                            //{
                            //    isValideRecorde = false;
                            //    UserAccountHistoryObj.eventTypeField = eEventType.data.ToString();
                            //    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_GPRS_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_GPRS_TIMESTAMP_INDEX];

                            //    //collWSCUserAccountHistoryResponse[count].Duration = arrOutParam[NobillParams.TX_RECORD_PADS_DURATION_INDEX];
                            //    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_PADS_AMOUNT_INDEX];
                            //    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_PADS_CURRENCY_INDEX];
                            //    UserAccountHistoryObj.dataVolumeField = arr[NobillParams.TX_RECORD_PADS_USEDQUOTA_INDEX];
                            //    isValideRecorde = true;
                            //}//end of details
                            if ((m == "adjustment_details" && (arr[0] == "voucher" || arr[0] == "credit_card")) && (request.eventType == eEventType.recharge || request.eventType == eEventType.all))
                            {
                                isValideRecorde = false;
                                if (arr[0] == "credit_card")
                                {

                                    UserAccountHistoryObj.eventTypeField =
                                        eEventType.creditcardrecharge.ToString();
                                }
                                else
                                {

                                    UserAccountHistoryObj.eventTypeField = eEventType.recharge.ToString();
                                }

                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];

                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX];
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX];
                                isValideRecorde = true;
                            }
                            //end oa recharge
                            else if ((m == "adjustment_details" && (arr[0] == "transfer" || arr[0] == "transferFundsService" || arr[0] == "transfer_funds_action")) && (request.eventType == eEventType.credittransfer || request.eventType == eEventType.all))
                            {
                                isValideRecorde = false;

                                UserAccountHistoryObj.eventTypeField = eEventType.credittransfer.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                if (UserAccountHistoryObj.amountField.IndexOf("-") == -1)
                                    UserAccountHistoryObj.amountField = "+" + UserAccountHistoryObj.amountField.Trim();
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX];
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX];

                                string srcPhoneNumber = string.Empty;
                                if (arr[NobillParams.TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX] != null)
                                {
                                    if (arr[NobillParams.TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX].Trim() != string.Empty)
                                    {
                                        try
                                        {
                                            string[] arrFroToDetails = arr[NobillParams.TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX].Trim().Split(" ".ToCharArray());
                                            if (arrFroToDetails.Length == 11)
                                            {
                                                if (arrFroToDetails[6].Contains("phoneno") && arrFroToDetails[9].Contains("phoneno"))
                                                {
                                                    srcPhoneNumber = arrFroToDetails[7].ToString();
                                                    string destnPhoneNumber = arrFroToDetails[10].ToString();
                                                    if (UserAccountHistoryObj.amountField.IndexOf("-") == -1)
                                                    {
                                                        UserAccountHistoryObj.phoneNumberField = srcPhoneNumber;
                                                    }
                                                    else
                                                    {
                                                        UserAccountHistoryObj.phoneNumberField = destnPhoneNumber;
                                                    }
                                                }
                                            }
                                        }
                                        catch { }
                                    }
                                }
                                isValideRecorde = true;
                            }
                            //end of transfer
                            else if ((m == "adjustment_details" && (arr[0] == "manual" || arr[0] == "credit_card")) && (request.eventType == eEventType.adjustments || request.eventType == eEventType.all))//recharge or all
                            { //adjustment
                                isValideRecorde = false;

                                UserAccountHistoryObj.eventTypeField = eEventType.adjustments.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX];
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX];
                                isValideRecorde = true;
                            }//end of adjustment
                            else if ((m == "adjustment_details" && (arr[3] == "FA_Migration2Prepaid_Fee" || arr[3] == "FA_Migration2Data_Fee")) && (request.eventType == eEventType.adjustments || request.eventType == eEventType.all))//
                            { //adjustment
                                isValideRecorde = false;

                                UserAccountHistoryObj.eventTypeField = eEventType.adjustments.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX] == "FA_Migration2Prepaid_Fee" ? "Migration to Prepaid" : "Migration to Data";
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX] == "FA_Migration2Prepaid_Fee" ? "Migration to Prepaid" : "Migration to Data"; ;
                                isValideRecorde = true;
                            }
                            else if ((m == "bundle_Payment") && (request.eventType == eEventType.data || request.eventType == eEventType.all))//
                            {
                                isValideRecorde = false;

                                string adjustmentReasonField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_REASON_INDEX];
                                if (adjustmentReasonField.IndexOf("type") != -1 && adjustmentReasonField.IndexOf("added") != -1)
                                {
                                    UserAccountHistoryObj.eventTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));
                                    UserAccountHistoryObj.adjustmentTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));

                                }
                                //   UserAccountHistoryObj.eventTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.phoneNumberField = request.MSISDN;
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_REASON_INDEX];
                                //  UserAccountHistoryObj.adjustmentTypeField = adjustmentReasonField.Substring(adjustmentReasonField.IndexOf("type") + 5, (adjustmentReasonField.IndexOf("added") - 6) - adjustmentReasonField.IndexOf("type"));
                                isValideRecorde = true;
                            }//end of bundle_Payment
                            else
                            {
                                isValideRecorde = false;
                            }
                            if (isValideRecorde)
                                collWSCUserAccountHistoryResponseList.Add(UserAccountHistoryObj);
                            // counter++;
                        }
                    }
                }
            UserAccountHistory[] collWSCUserAccountHistoryResponse1 = new UserAccountHistory[collWSCUserAccountHistoryResponseList.Count];
            collWSCUserAccountHistoryResponse1 = collWSCUserAccountHistoryResponseList.ToArray();

            return collWSCUserAccountHistoryResponse1;
        }



        public struct NobillParams
        {
            public static int TX_RECORD_CALL_DETAILS_INDEX = 0;
            public static int TX_RECORD_CALL_TIMESTAMP_INDEX = 1;
            public static int TX_RECORD_CALL_BNO_INDEX = 5;
            public static int TX_RECORD_CALL_ICOMING_INDEX = 4;
            public static int TX_RECORD_CALL_DURATION_INDEX = 7;
            public static int TX_RECORD_CALL_AMOUNT_INDEX = 8;
            public static int TX_RECORD_CALL_CURRENCY_INDEX = 9;

            public static int TX_RECORD_SMS_DETAILS_INDEX = 0;
            public static int TX_RECORD_SMS_TIMESTAMP_INDEX = 1;
            public static int TX_RECORD_SMS_BNO_INDEX = 5;
            public static int TX_RECORD_SMS_AMOUNT_INDEX = 6;
            public static int TX_RECORD_SMS_CURRENCY_INDEX = 7;

            public static int TX_RECORD_GPRS_DETAILS_INDEX = 0;
            public static int TX_RECORD_GPRS_TIMESTAMP_INDEX = 1;
            public static int TX_RECORD_GPRS_DURATION_INDEX = 6;
            public static int TX_RECORD_GPRS_AMOUNT_INDEX = 9;
            public static int TX_RECORD_GPRS_CURRENCY_INDEX = 10;

            public static int TX_RECORD_PADS_DETAILS_INDEX = 0;
            public static int TX_RECORD_PADS_TIMESTAMP_INDEX = 1;
            public static int TX_RECORD_PADS_DURATION_INDEX = 6;
            public static int TX_RECORD_PADS_USEDQUOTA_INDEX = 7;
            public static int TX_RECORD_PADS_AMOUNT_INDEX = 9;
            public static int TX_RECORD_PADS_CURRENCY_INDEX = 10;

            public static int TX_RECORD_ADJUSTMENT_DETAILS_INDEX = 0;
            public static int TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX = 1;
            public static int TX_RECORD_ADJUSTMENT_AMOUNT_INDEX = 2;
            public static int TX_RECORD_ADJUSTMENT_CURRENCY_INDEX = 3;
            public static int TX_RECORD_ADJUSTMENT_REASON_INDEX = 4;

            public static int TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX = 5;
            public static int TX_RECORD_ADJUSTMENT_DESTINATION_NUMBER_INDEX = 6;

            public static int TX_RECORD_EVENT_DETAILS_INDEX = 0;
            public static int TX_RECORD_EVENT_TIMESTAMP_INDEX = 1;
            public static int TX_RECORD_EVENT_AMOUNT_INDEX = 5;
            public static int TX_RECORD_EVENT_CURRENCY_INDEX = 6;

            public static int TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX = 0;
            public static int TX_RECORD_BUNDLE_PAYMENT_REASON_INDEX = 1;
            public static int TX_RECORD_BUNDLE_PAYMENT_AMOUNT_INDEX = 2;
            public static int TX_RECORD_BUNDLE_PAYMENT_CURRENCY_INDEX = 3;
        }
    }
}