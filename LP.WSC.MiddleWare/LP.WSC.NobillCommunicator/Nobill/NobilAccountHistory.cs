
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

namespace LP.WSC.NobillCommunicator
{
    public class NobilAccountHistory
    {
        private static string userName = ConfigurationManager.AppSettings.Get("NobillCallsServiceUserName") ?? "wsc";
        private static string password = ConfigurationManager.AppSettings.Get("NobillCallsServicePassword") ?? "p@ssw0rd";

        public static UserAccountHistory[] GetTransactionData(UserAccountHistoryRequest request)
        {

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
            return finalData;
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



                            if ((m == "call_details" && (arr[0] == "1")) && (request.eventType == eEventType.call || request.eventType == eEventType.all))//call
                            {
                                isValideRecorde = false;
                                UserAccountHistoryObj.InternalReferenceId = arr[23];
                                if (arr[NobillParams.TX_RECORD_ROAMCALLIN_TYPE].ToLower().Contains("roam"))
                                {
                                    UserAccountHistoryObj.eventTypeField = eEventType.RoamingCall_In.ToString();
                                    UserAccountHistoryObj.durationField = arr[NobillParams.TX_RECORD_CALL_DURATION_INDEX];
                                    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_CALL_AMOUNT_INDEX];
                                    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_CALL_CURRENCY_INDEX];
                                    //  UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                    if (arr[0] != "1")
                                    {
                                        UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_CALL_BNO_INDEX];
                                    }
                                    isValideRecorde = true;
                                }
                            }


                            else if ((m == "call_details" && (arr[0] == "0")) && (request.eventType == eEventType.call || request.eventType == eEventType.all))//call
                            {


                                UserAccountHistoryObj.InternalReferenceId = arr[23];


                                isValideRecorde = false;
                                string disconnectReason = arr[14];
                                if (disconnectReason != null && (disconnectReason.Trim() == "6" || disconnectReason.Trim() == "7" || disconnectReason.Trim() == "9" || disconnectReason.Trim() == "10" || disconnectReason.Trim() == "8"))
                                { // to filtere for the answered calls only
                                    if (arr[0] == "0")//for outgoing calls
                                        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Outgoing;
                                    if (arr[0] == "1")//for incoming calls
                                        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Incoming;
                                    if (arr[0] == "2")//for Forwarding calls
                                        UserAccountHistoryObj.eventSubCategoryField = eEventSubCategory.Forwarding;

                                    // fill the remaining fields
                                    if (arr[NobillParams.TX_RECORD_ROAMCALL_TYPE].ToLower().Contains("roam"))
                                        UserAccountHistoryObj.eventTypeField = eEventType.RoamingCall_Out.ToString();
                                    else if (arr[NobillParams.TX_RECORD_CALL_TYPE].ToLower().Contains("intl"))
                                        UserAccountHistoryObj.eventTypeField = eEventType.InternationalCall.ToString();

                                    else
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
                                    isValideRecorde = true;
                                    // }
                                }//end of calls
                            }
                            else if ((m == "sms_details" && arr[0] == "6") && (request.eventType == eEventType.sms || request.eventType == eEventType.all))
                            {//start for sms
                                UserAccountHistoryObj.InternalReferenceId = arr[16];

                                isValideRecorde = false;
                                if (arr[NobillParams.TX_RECORD_SMSROAM_TYPE].ToLower().Contains("roam"))
                                    UserAccountHistoryObj.eventTypeField = eEventType.RoamingSMS.ToString();
                                else if (arr[NobillParams.TX_RECORD_SMS_TYPE].ToLower().Contains("intl"))
                                    UserAccountHistoryObj.eventTypeField = eEventType.InternationalSMS.ToString();
                                else
                                    UserAccountHistoryObj.eventTypeField = eEventType.sms.ToString();
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_SMS_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_SMS_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_SMS_BNO_INDEX];
                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_SMS_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_SMS_CURRENCY_INDEX];
                                isValideRecorde = true;
                            }//end of SMS
                            else if ((m == "pads_details" && arr[0] == "16") && (request.eventType == eEventType.data || request.eventType == eEventType.all))
                            {
                                UserAccountHistoryObj.InternalReferenceId = arr[23];
                                isValideRecorde = false;
                                var dataHistory = collWSCUserAccountHistoryResponseList.Where(uah => uah.eventTypeField == dataEvent && Convert.ToDateTime(uah.eventDateTimeField).ToString("dd-MM-yyyy") == Convert.ToDateTime(arr[NobillParams.TX_RECORD_GPRS_TIMESTAMP_INDEX]).ToString("dd-MM-yyyy")).FirstOrDefault();

                                if (arr[NobillParams.TX_RECORD_GPRS_LOCAL_INDEX].ToLower().Contains("data_local")|| arr[NobillParams.TX_RECORD_GPRS_LOCAL_INDEX].ToLower().Contains("data_social"))
                                    UserAccountHistoryObj.eventTypeField = eEventType.data.ToString();
                                else
                                    UserAccountHistoryObj.eventTypeField = eEventType.RoamingData.ToString();

                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_GPRS_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_GPRS_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.durationField = arr[NobillParams.TX_RECORD_PADS_DURATION_INDEX];
                                if (arr[NobillParams.TX_RECORD_PADS_CURRENCY_INDEX].Trim().ToUpper() == "AED")
                                {
                                    UserAccountHistoryObj.amountField = (Convert.ToDecimal(arr[NobillParams.TX_RECORD_PADS_AMOUNT_INDEX]) * -1).ToString();
                                }
                                else
                                {
                                    UserAccountHistoryObj.amountField = "0";
                                }
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_PADS_CURRENCY_INDEX];
                                UserAccountHistoryObj.dataVolumeField = arr[NobillParams.TX_RECORD_PADS_USEDQUOTA_INDEX];
                                UserAccountHistoryObj.phoneNumberField = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                                UserAccountHistoryObj.ServiceID = Convert.ToInt32(arr[NobillParams.TX_RECORD_PADS_SERVICEID_INDEX]);
                                isValideRecorde = true;

                            }//end of details
                            else if ((m == "adjustment_details" && (arr[0] == "voucher" || arr[4] == "Amount_From_Card")) && (request.eventType == eEventType.recharge || request.eventType == eEventType.all))
                            {
                                UserAccountHistoryObj.InternalReferenceId = arr[9];

                                isValideRecorde = false;
                                if (arr[0] == "Amount_From_Card")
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
                            else if ((m == "adjustment_details" && (arr[0] == "transfer" && arr[4] == "Credit_Transfer" )) && (request.eventType == eEventType.credittransfer || request.eventType == eEventType.all))
                            {
                                UserAccountHistoryObj.InternalReferenceId = arr[9];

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
                            //else if ((m == "adjustment_details" && (arr[0] == "manual" || arr[0] == "credit_card")) && (request.eventType == eEventType.adjustments || request.eventType == eEventType.all))//recharge or all
                            //{ //adjustment
                            //    isValideRecorde = false;

                            //    UserAccountHistoryObj.eventTypeField = eEventType.adjustments.ToString();
                            //    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                            //    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                            //    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                            //    UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX];
                            //    UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX];
                            //    //    UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                            //    isValideRecorde = true;
                            //}//end of adjustment
                            //else if ((m == "adjustment_details" && (arr[3] == "FA_Migration2Prepaid_Fee" || arr[3] == "FA_Migration2Data_Fee")) && (request.eventType == eEventType.adjustments || request.eventType == eEventType.all))//
                            //{ //adjustment
                            //    isValideRecorde = false;

                            //    UserAccountHistoryObj.eventTypeField = eEventType.adjustments.ToString();
                            //    UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];
                            //    UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX];

                            //    UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_ADJUSTMENT_AMOUNT_INDEX];
                            //    UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_ADJUSTMENT_CURRENCY_INDEX];
                            //    UserAccountHistoryObj.adjustmentTypeField = arr[NobillParams.TX_RECORD_ADJUSTMENT_DETAILS_INDEX] == "FA_Migration2Prepaid_Fee" ? "Migration to Prepaid" : "Migration to Data";
                            //    UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_ADJUSTMENT_REASON_INDEX] == "FA_Migration2Prepaid_Fee" ? "Migration to Prepaid" : "Migration to Data"; ;
                            //    //    UserAccountHistoryObj.SourceMSISDN = arr[NobillParams.TX_RECORD_CALL_ICOMING_INDEX];
                            //    isValideRecorde = true;
                            //}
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

        public static UserAccountHistory[] GetTransactionData_PaymentAccountHistory(UserAccountHistoryRequest request)
        {
            UserAccountHistory[] userAccountHistory;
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
            userAccountHistory = finalData.OrderByDescending(x => x.dateTimeOrdering).ToArray();
            return userAccountHistory;
        }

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
                            UserAccountHistoryObj.ServiceTypeDetails = new ServiceTypeDetails();
                            arr = details.values[i].Split(",".ToCharArray());

                            if ((m == "adjustment_details" && (arr[0] == "voucher" || arr[4] == "Amount_From_Card" || arr[4] == "Automatic_Recharge_From_Card")) && (request.eventType == eEventType.recharge || request.eventType == eEventType.all))
                            {
                                isValideRecorde = false;
                                if (arr[4] == "Amount_From_Card")
                                {
                                    UserAccountHistoryObj.eventTypeField =
                                        eEventType.creditcardrecharge.ToString();
                                    string comment = arr[6];//9 CardNo,CardExpiry,PlanName,related
                                    if (!string.IsNullOrWhiteSpace(comment))
                                    {
                                        string[] commentParts = comment.Split(';');
                                        if (commentParts.Length >= 3)
                                        {
                                            UserAccountHistoryObj.ServiceTypeDetails.Name = commentParts[2];
                                            UserAccountHistoryObj.CardNo = commentParts[0];
                                            // Reason : Plan renewal
                                            // Service type (plan name) commentParts[2]
                                            UserAccountHistoryObj.eventTypeField = eEventType.Plans.ToString();

                                        }
                                        if (commentParts.Length >= 4)
                                        {
                                            //Related transaction id (if transaction using both CC
                                            UserAccountHistoryObj.TransactionGroupingKey = commentParts[3];
                                        }
                                    }
                                }
                                else if (arr[4] == "Automatic_Recharge_From_Card")
                                {
                                    UserAccountHistoryObj.eventTypeField = eEventType.AutomaticRecharge.ToString();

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
                            }//end oa recharge
                            else if ((m == "adjustment_details" && (arr[0] == "transfer" && arr[4] == "Credit_Transfer")) && (request.eventType == eEventType.credittransfer || request.eventType == eEventType.all))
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
                                UserAccountHistoryObj.eventDateTimeField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.dateTimeOrdering = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX];
                                UserAccountHistoryObj.amountField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_AMOUNT_INDEX];
                                UserAccountHistoryObj.currencyField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_CURRENCY_INDEX];
                                UserAccountHistoryObj.phoneNumberField = request.MSISDN;
                                UserAccountHistoryObj.adjustmentReasonField = arr[NobillParams.TX_RECORD_BUNDLE_PAYMENT_REASON_INDEX];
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
            public static int TX_RECORD_CALL_TIMESTAMP_INDEX = 2;
            public static int TX_RECORD_CALL_BNO_INDEX = 5;
            public static int TX_RECORD_CALL_ICOMING_INDEX = 4;
            public static int TX_RECORD_CALL_DURATION_INDEX = 8;
            public static int TX_RECORD_CALL_AMOUNT_INDEX = 9;
            public static int TX_RECORD_CALL_CURRENCY_INDEX = 10;
            public static int TX_RECORD_CALL_TYPE = 12;
            public static int TX_RECORD_ROAMCALL_TYPE = 11;
            public static int TX_RECORD_ROAMCALLIN_TYPE = 12;

            public static int TX_RECORD_SMS_DETAILS_INDEX = 0;
            public static int TX_RECORD_SMS_TIMESTAMP_INDEX = 2;
            public static int TX_RECORD_SMS_BNO_INDEX = 5;
            public static int TX_RECORD_SMS_AMOUNT_INDEX = 7;
            public static int TX_RECORD_SMS_CURRENCY_INDEX = 8;
            public static int TX_RECORD_SMS_TYPE = 10;
            public static int TX_RECORD_SMSROAM_TYPE = 9;

            public static int TX_RECORD_GPRS_DETAILS_INDEX = 0;
            public static int TX_RECORD_GPRS_TIMESTAMP_INDEX = 2;
            public static int TX_RECORD_GPRS_DURATION_INDEX = 7;
            public static int TX_RECORD_GPRS_AMOUNT_INDEX = 10;
            public static int TX_RECORD_GPRS_CURRENCY_INDEX = 11;

            public static int TX_RECORD_GPRS_LOCAL_INDEX = 13;

            public static int TX_RECORD_PADS_DETAILS_INDEX = 0;
            public static int TX_RECORD_PADS_TIMESTAMP_INDEX = 2;
            public static int TX_RECORD_PADS_DURATION_INDEX = 7;
            public static int TX_RECORD_PADS_USEDQUOTA_INDEX = 8;
            public static int TX_RECORD_PADS_AMOUNT_INDEX = 10;
            public static int TX_RECORD_PADS_CURRENCY_INDEX = 11;
            public static int TX_RECORD_PADS_SERVICEID_INDEX = 6;

            public static int TX_RECORD_ADJUSTMENT_DETAILS_INDEX = 0;
            public static int TX_RECORD_ADJUSTMENT_TIMESTAMP_INDEX = 1;
            public static int TX_RECORD_ADJUSTMENT_AMOUNT_INDEX = 2;
            public static int TX_RECORD_ADJUSTMENT_CURRENCY_INDEX = 3;
            public static int TX_RECORD_ADJUSTMENT_REASON_INDEX = 4;

            public static int TX_RECORD_ADJUSTMENT_SOURCE_NUMBER_INDEX = 5;
            public static int TX_RECORD_ADJUSTMENT_DESTINATION_NUMBER_INDEX = 6;

            public static int TX_RECORD_EVENT_DETAILS_INDEX = 0;
            public static int TX_RECORD_EVENT_TIMESTAMP_INDEX = 2;
            public static int TX_RECORD_EVENT_AMOUNT_INDEX = 6;
            public static int TX_RECORD_EVENT_CURRENCY_INDEX = 7;

            public static int TX_RECORD_BUNDLE_PAYMENT_TIMESTAMP_INDEX = 0;
            public static int TX_RECORD_BUNDLE_PAYMENT_REASON_INDEX = 1;
            public static int TX_RECORD_BUNDLE_PAYMENT_AMOUNT_INDEX = 2;
            public static int TX_RECORD_BUNDLE_PAYMENT_CURRENCY_INDEX = 3;
        }

        [Serializable]
        [DataContract]
        public class UserAccountHistoryResult
        {
            [DataMember]
            public List<UserAccountHistory> userAccountHistories { get; set; }
        }
        [Serializable]
        [DataContract]
        public class UserAccountHistory
        {
            [DataMember]
            public string eventTypeField { get; set; }
            [DataMember]
            public eEventSubCategory eventSubCategoryField { get; set; }
            [DataMember]
            public string eventDateTimeField { get; set; }
            [DataMember]
            public string phoneNumberField { get; set; }
            [DataMember]
            public string currencyField { get; set; }
            [DataMember]
            public string durationField { get; set; }
            [DataMember]
            public string amountField { get; set; }
            [DataMember]
            public string dataVolumeField { get; set; }
            [DataMember]
            public string adjustmentTypeField { get; set; }
            [DataMember]
            public string adjustmentReasonField { get; set; }
            [DataMember]
            public string dateTimeOrdering { get; set; }
            [DataMember]
            public string SourceMSISDN { get; set; }
            [DataMember]
            public ServiceTypeDetails ServiceTypeDetails { get; set; }
            [DataMember]
            public string TransactionGroupingKey { get; set; }
            [DataMember]
            public string CardNo { get; set; }
            [DataMember]
            public string InternalReferenceId { get; set; }
            [DataMember]
            public int ServiceID { get; set; }
        }
        [Serializable]
        [DataContract]
        public class ServiceTypeDetails
        {
            [DataMember]
            public string Name { get; set; }
            [DataMember]
            public string Type { get; set; }
            [DataMember]
            public double Value { get; set; }
            [DataMember]
            public string Unit { get; set; }
        }
        [Serializable]
        [DataContract]
        public enum eEventSubCategory
        {

            [EnumMember]
            Undefined = -1,
            [EnumMember]
            Outgoing = 0,
            [EnumMember]
            Forwarding = 1,
            [EnumMember]
            Received = 2,
            [EnumMember]
            Transferred = 3,
            [EnumMember]
            Incoming = 4

        }
    }

    [Serializable]
    [DataContract]
    public class UserAccountHistoryRequest
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public DateTime fromDate { get; set; }
        [DataMember]
        public DateTime toDate { get; set; }
        [DataMember]
        public eEventType eventType { get; set; }
        [DataMember]
        public int quantity { get; set; }
    }
    [Serializable]
    [DataContract]
    public enum eEventType
    {
        [EnumMember]
        undefined = -1,
        [EnumMember]
        all = 0,
        [EnumMember]
        call = 1,
        [EnumMember]
        sms = 2,
        [EnumMember]
        data = 3,
        [EnumMember]
        recharge = 4,
        [EnumMember]
        credittransfer = 5,
        [EnumMember]
        adjustments = 6,
        [EnumMember]
        events = 7,
        [EnumMember]
        creditcardrecharge = 8,
        [EnumMember]
        InternationalCall = 9,
        [EnumMember]
        InternationalSMS = 10,
        [EnumMember]
        Plans = 11,
        [EnumMember]
        AutomaticRecharge = 12,
        [EnumMember]
        RoamingCall_Out = 13,
        [EnumMember]
        RoamingCall_In = 14,
        [EnumMember]
        RoamingSMS = 15,
        [EnumMember]
        RoamingData = 16
    }
}