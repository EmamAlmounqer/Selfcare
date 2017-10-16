using System.Configuration;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.DataContracts;
using System.Collections.Generic;
using LP.Utilities;
using System;
using LP.WSC.DataAccess;
using System.Linq;
using System.IO;
using System.Data;

namespace LP.WSC.BusinessLogic.Modules
{
    public class AccountManagement
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string SERVICE_CS_MISSED_CALL_ALERT = ConfigurationManager.AppSettings["SERVICE_CS_MISSED_CALL_ALERT"].ToString();
        private static string PROPERTY_ACCEPT_EMAIL = ConfigurationManager.AppSettings["PROPERTY_ACCEPT_EMAIL"].ToString();
        private static string PROPERTY_ACCEPT_SMS = ConfigurationManager.AppSettings["PROPERTY_ACCEPT_SMS"].ToString();
        private static string PROPERTY_DIRECTORY_LISTING = ConfigurationManager.AppSettings["PROPERTY_DIRECTORY_LISTING"].ToString();
        private static string SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE = ConfigurationManager.AppSettings["SERVICE_CS_LOW_BALANCE_WARNING_ACTIVE"].ToString();
        private const string SPACE = " ";
        private static string WebSelfCareWebServicesUserName = ConfigurationManager.AppSettings["WebSelfCareWebServicesUserName"];
        private static string WebSelfCareWebServicesPassword = ConfigurationManager.AppSettings["WebSelfCareWebServicesPassword"];

        public static UserAccountHistoryResponse GetAccountHistoryByType(UserAccountHistoryRequest request, int quantity)
        {
            int result = -1;
            request.MSISDN = request.MSISDN.StartsWith(COUNTRY_CODE) ? request.MSISDN : COUNTRY_CODE + request.MSISDN;
            //fetch account history from nobill
            return NobilAccountHistory.GetTransactionData(request, quantity.ToString());
        }

        public static UserAccountHistoryResponse GetAccountHistoryByType(UserAccountHistoryRequest request)
        {
            int result = -1;
            request.MSISDN = request.MSISDN.StartsWith(COUNTRY_CODE) ? request.MSISDN : COUNTRY_CODE + request.MSISDN;
            //fetch account history from nobill
            //UserAccountHistory[] userAccountHistories = null;
            return NobilAccountHistory.GetTransactionData(request);
            // return userAccountHistories;
        }



        public static string[] GetRelatedMSISDNs(string MSISDN)
        {
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

            VirginPackSimManagementService.VirginPackSimManagementServiceClient Service = new VirginPackSimManagementService.VirginPackSimManagementServiceClient();
            return Service.GetRelatedMSISDNs(MSISDN);
        }



        public static UserAccountHistoryResponse GetPaymentAccountHistory(UserAccountHistoryRequest request)
        {

            request.MSISDN = request.MSISDN.StartsWith(COUNTRY_CODE) ? request.MSISDN : COUNTRY_CODE + request.MSISDN;
            //fetch account history from nobill
            //UserAccountHistory[] userAccountHistories = null;
            return NobilAccountHistory.GetTransactionData_PaymentAccountHistory(request);
            // return userAccountHistories;
        }




        public string GetNameByMSISDN(string MSISDN)
        {
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string Name = string.Empty;
            int Result;
            VMNobillAPIs.CustomerData CustomerData = null;
            Result = NobillCustomerDetails.GetCustomerData(MSISDN, out CustomerData);
            if (Result == 0 && CustomerData != null)
            {
                Name = CustomerData.FirstName;
                return Name;
            }
            else
            {
                return null;
            }
        }

        public List<DataTable> Logs(List<UserAccountHistory> history, string EventType, string Lang)
        {
            if (string.IsNullOrEmpty(Lang) || Lang.ToLower() != "ar")
                Lang = "en";

            EventType = EventType.ToLower();

            List<DataTable> Logs = new List<DataTable>();

            string[] EventTypes = null;

            if (EventType != "all")
                EventTypes = new string[] { EventType };
            else
                EventTypes = new string[] { "call", "sms", "data", "recharge", "credittransfer", "adjustments", "events"};//, "creditcardrecharge" };

            DataTable dt = null;
            foreach (string item in EventTypes)
            {

                dt = new DataTable();
                dt.Clear();
                dt.TableName = item;
                if (Lang == "ar")
                {
                    switch (item)
                    {
                        case "data":
                            dt.Columns.Add("التاريخ");
                            dt.Columns.Add("الوقت");
                            //dt.Columns.Add("رقم الجوال");
                            dt.Columns.Add("الاتجاه");
                            //dt.Columns.Add("نوع التعديل");
                            dt.Columns.Add("حجم البيانات");
                            dt.Columns.Add("التكلفه بالريال السعودي");
                            break;
                        case "recharge":
                        case "creditcardrecharge":
                            dt.Columns.Add("التاريخ");
                            dt.Columns.Add("الوقت");
                            //dt.Columns.Add("رقم الجوال");
                            dt.Columns.Add("الاتجاه");
                            dt.Columns.Add("نوع الشحن");
                            //dt.Columns.Add("اجمالي المدة");
                            dt.Columns.Add("التكلفه بالريال السعودي");
                            break;
                        case "call":
                            dt.Columns.Add("التاريخ");
                            dt.Columns.Add("الوقت");
                            dt.Columns.Add("رقم الجوال");
                            dt.Columns.Add("الاتجاه");
                            // dt.Columns.Add("نوع التعديل");
                            dt.Columns.Add("اجمالي المدة");
                            dt.Columns.Add("التكلفه بالريال السعودي");
                            break;
                        case "sms":
                            dt.Columns.Add("التاريخ");
                            dt.Columns.Add("الوقت");
                            dt.Columns.Add("رقم الجوال");
                            dt.Columns.Add("الاتجاه");
                            // dt.Columns.Add("نوع التعديل");
                            //dt.Columns.Add("اجمالي المدة");
                            dt.Columns.Add("التكلفه بالريال السعودي");
                            break;
                        default:
                            dt.Columns.Add("التاريخ");
                            dt.Columns.Add("الوقت");
                            dt.Columns.Add("رقم الجوال");
                            dt.Columns.Add("الاتجاه");
                            dt.Columns.Add("نوع التعديل");
                            dt.Columns.Add("اجمالي المدة");
                            dt.Columns.Add("التكلفه بالريال السعودي");
                            break;

                    }

                }
                else
                {
                    switch (item)
                    {
                        case "data":
                            dt.Columns.Add("Date");
                            dt.Columns.Add("Time");
                            //dt.Columns.Add("Phone Number");
                            dt.Columns.Add("Direction");
                            //dt.Columns.Add("Adjustment Type");
                            dt.Columns.Add("Data Volume");
                            dt.Columns.Add("Cost (SAR)");
                            break;

                        case "recharge":
                        case "creditcardrecharge":
                            dt.Columns.Add("Date");
                            dt.Columns.Add("Time");
                            //dt.Columns.Add("Phone Number");
                            dt.Columns.Add("Direction");
                            dt.Columns.Add("Topup Type");
                            //dt.Columns.Add("Duration");
                            dt.Columns.Add("Cost (SAR)");
                            break;
                        case "call":
                            dt.Columns.Add("Date");
                            dt.Columns.Add("Time");
                            dt.Columns.Add("Phone Number");
                            dt.Columns.Add("Direction");
                            //dt.Columns.Add("Adjustment Type");
                            dt.Columns.Add("Duration");
                            dt.Columns.Add("Cost (SAR)");
                            break;
                        case "sms":
                            dt.Columns.Add("Date");
                            dt.Columns.Add("Time");
                            dt.Columns.Add("Phone Number");
                            dt.Columns.Add("Direction");
                            //dt.Columns.Add("Adjustment Type");
                            //dt.Columns.Add("Duration");
                            dt.Columns.Add("Cost (SAR)");
                            break;

                        default:
                            dt.Columns.Add("Date");
                            dt.Columns.Add("Time");
                            dt.Columns.Add("Phone Number");
                            dt.Columns.Add("Direction");
                            dt.Columns.Add("Adjustment Type");
                            dt.Columns.Add("Duration");
                            dt.Columns.Add("Cost (SAR)");
                            break;
                    }
                }

                foreach (UserAccountHistory usr in history.Where(x => x.eventTypeField == item.Trim() || (x.eventTypeField == eEventType.creditcardrecharge.ToString() && (EventType == eEventType.recharge.ToString() || item.Trim() == eEventType.recharge.ToString()))))
                {
                    object[] o = null;
                    switch (usr.eventTypeField)
                    {
                        case "call":
                            o = new object[]
                        {
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm") ?? string.Empty,
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty, 
                           usr.phoneNumberField ?? string.Empty, 
                            usr.eventSubCategoryField.ToString() ?? string.Empty,
                            //usr.adjustmentTypeField ?? string.Empty,
                            (TimeSpan.FromMilliseconds(Convert.ToInt32(usr.durationField ?? "0"))).ToString(@"hh\:mm\:ss", System.Globalization.CultureInfo.InvariantCulture),
                            usr.amountField ?? string.Empty
                        };
                            break;

                        case "data":
                            o = new object[]
                        {
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm"),
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty,    
                            //usr.phoneNumberField ?? string.Empty,    
                               usr.eventSubCategoryField.ToString() ?? string.Empty,
                            //usr.adjustmentTypeField ?? string.Empty,
                           NobillCustomerDetails.FormatBytes(long.Parse(usr.dataVolumeField ?? "0")),
                            usr.amountField ?? string.Empty
                        };
                            break;

                        case "sms":
                            o = new object[]
                        {
                            Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm") ?? string.Empty,
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty, 
                           usr.phoneNumberField ?? string.Empty, 
                              usr.eventSubCategoryField.ToString() ?? string.Empty,
                          //  usr.adjustmentTypeField ?? string.Empty,
                          //string.Empty,
                            usr.amountField ?? string.Empty
                        };
                            break;

                        case "recharge":
                        case "creditcardrecharge":
                            o = new object[]
                        {
                            Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm") ?? string.Empty,
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty, 
                           //usr.phoneNumberField ?? string.Empty, 
                              usr.eventSubCategoryField.ToString() ?? string.Empty,
                            usr.adjustmentTypeField ?? string.Empty,
                          //string.Empty,
                            usr.amountField ?? string.Empty
                        };
                            break;
                        case "credittransfer":
                        case "adjustments":
                        case "events":
                        default:
                            o = new object[]
                        {
                            Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm") ?? string.Empty,
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty, 
                           usr.phoneNumberField ?? string.Empty, 
                              usr.eventSubCategoryField.ToString() ?? string.Empty,
                            usr.adjustmentTypeField ?? string.Empty,
                          string.Empty,
                            usr.amountField ?? string.Empty
                        };
                            break;
                    }


                    dt.Rows.Add(o);


                }
                if (dt.Rows.Count > 0) Logs.Add(dt);
            }
        
            return Logs;
        }


        public DataTable EventTypeLog(List<UserAccountHistory> history, string EventType, string Lang)
        {

            if (string.IsNullOrEmpty(Lang) || Lang.ToLower() != "ar")
                Lang = "en";

            EventType = EventType.ToLower();

            DataTable dt = null;


            dt = new DataTable();
            dt.Clear();
            dt.TableName = EventType;
            if (Lang == "ar")
            {
                if (EventType == "data")
                {
                    dt.Columns.Add("التاريخ");
                    dt.Columns.Add("الوقت");
                    dt.Columns.Add("رقم الجوال");
                    dt.Columns.Add("الاتجاه");
                    dt.Columns.Add("نوع التعديل");
                    dt.Columns.Add("حجم البيانات");
                    dt.Columns.Add("التكلفه بالريال السعودي");
                }
                else
                {

                    dt.Columns.Add("التاريخ");
                    dt.Columns.Add("الوقت");
                    dt.Columns.Add("رقم الجوال");
                    dt.Columns.Add("الاتجاه");
                    dt.Columns.Add("نوع التعديل");
                    dt.Columns.Add("اجمالي المدة");
                    dt.Columns.Add("التكلفه بالريال السعودي");
                }
            }
            else
            {
                if (EventType == "data")
                {
                    dt.Columns.Add("Date");
                    dt.Columns.Add("Time");
                    dt.Columns.Add("Phone Number");
                    dt.Columns.Add("Direction");
                    dt.Columns.Add("Adjustment Type");
                    dt.Columns.Add("Data Volume");
                    dt.Columns.Add("Cost (SAR)");
                }
                else
                {

                    dt.Columns.Add("Date");
                    dt.Columns.Add("Time");
                    dt.Columns.Add("Phone Number");
                    dt.Columns.Add("Direction");
                    dt.Columns.Add("Adjustment Type");
                    dt.Columns.Add("Duration");
                    dt.Columns.Add("Cost (SAR)");
                }
            }


            foreach (UserAccountHistory usr in history.Where(x => x.eventTypeField == EventType))
            {
                object[] o = null;
                switch (usr.eventTypeField)
                {
                    case "call":
                        o = new object[]
                        {
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm") ?? string.Empty,
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty,  
                           usr.phoneNumberField ?? string.Empty, 
                               usr.eventSubCategoryField.ToString() ?? string.Empty,
                            usr.adjustmentTypeField ?? string.Empty,
                            (TimeSpan.FromMilliseconds(Convert.ToInt32(usr.durationField ?? "0"))).ToString(@"hh\:mm\:ss", System.Globalization.CultureInfo.InvariantCulture),
                            usr.amountField ?? string.Empty
                        };

                        break;

                    case "data":
                        o = new object[]
                        {
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm"),
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty,    
                            usr.phoneNumberField ?? string.Empty,    
                              usr.eventSubCategoryField.ToString() ?? string.Empty,
                            usr.adjustmentTypeField ?? string.Empty,
                           NobillCustomerDetails.FormatBytes(long.Parse(usr.dataVolumeField ?? "0")),
                            usr.amountField ?? string.Empty
                        };
                        break;

                    case "recharge":
                    case "creditcardrecharge":
                    case "credittransfer":
                    case "sms":
                    case "adjustments":
                    case "events":
                    default:
                        o = new object[]
                        {
                            Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToShortDateString() ?? string.Empty,
                          Convert.ToDateTime(usr.eventDateTimeField ?? "00/00/00").ToString("HH:mm") ?? string.Empty,
                          //(usr.phoneNumberField.StartsWith(COUNTRY_CODE) ? 0 + usr.phoneNumberField.Remove(0,3) : usr.phoneNumberField) ?? string.Empty, 
                           usr.phoneNumberField ?? string.Empty, 
                               usr.eventSubCategoryField.ToString() ?? string.Empty,
                            usr.adjustmentTypeField ?? string.Empty,
                           string.Empty,
                            usr.amountField ?? string.Empty
                        };
                        break;

                }
                dt.Rows.Add(o);
            }
            return dt;
        }


    }
}