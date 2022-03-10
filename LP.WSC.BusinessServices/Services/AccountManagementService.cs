using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.ServiceModel.Activation;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessServices.BusinessClasses;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ServicesContracts;
using VMSA.Common.AuditLog;
using System.ServiceModel;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.BusinessLogic.Modules;
using System.Configuration;

namespace LP.WSC.BusinessServices.Services
{
    [CustomInspectorBehavior]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    class AccountManagementService : IAccountManagment
    {
        #region Account History


        private string ArFontUrl = ConfigurationManager.AppSettings.Get("AR_FONT_URL");
        private string LogeUrl = ConfigurationManager.AppSettings.Get("VM_LOGO_URL");
        private string VM_Header_En_URL = ConfigurationManager.AppSettings.Get("VM_Header_En_URL");
        private string VM_Header_Ar_URL = ConfigurationManager.AppSettings.Get("VM_Header_Ar_URL");

        private string DateImage_URL = ConfigurationManager.AppSettings.Get("VM_DateImage_URL");
        private string PhoneNumberImage_URL = ConfigurationManager.AppSettings.Get("VM_PhoneNumberImage_URL");
        private string NameImage_URL = ConfigurationManager.AppSettings.Get("VM_NameImage_URL");
        private string VM_Footer_URL = ConfigurationManager.AppSettings.Get("VM_Footer_URL");

        private  string CallLog_En_URL = ConfigurationManager.AppSettings.Get("VM_CallLog_En_URL");
        private  string CreditTransfer_En_URL = ConfigurationManager.AppSettings.Get("VM_CreditTransfer_En_URL");
        private  string DataLogs_En_URL = ConfigurationManager.AppSettings.Get("VM_DataLogs_En_URL");
        private string EventLogs_En_URL = ConfigurationManager.AppSettings.Get("VM_EventLogs_En_URL");
        private  string Overview_En_URL = ConfigurationManager.AppSettings.Get("VM_Overview_En_URL");
        private  string RechargeLogs_En_URL = ConfigurationManager.AppSettings.Get("VM_RechargeLogs_En_URL");
        private  string SMSLogs_En_URL = ConfigurationManager.AppSettings.Get("VM_SMSLogs_En_URL");
        private  string VM_AdjustmentsLogs_En_URL = ConfigurationManager.AppSettings.Get("VM_AdjustmentsLogs_En_URL");

        private  string CallLog_Ar_URL = ConfigurationManager.AppSettings.Get("VM_CallLog_Ar_URL");
        private  string CreditTransfer_Ar_URL = ConfigurationManager.AppSettings.Get("VM_CreditTransfer_Ar_URL");
        private  string DataLogs_Ar_URL = ConfigurationManager.AppSettings.Get("VM_DataLogs_Ar_URL");
        private  string EventLogs_Ar_URL = ConfigurationManager.AppSettings.Get("VM_EventLogs_Ar_URL");
        private  string Overview_Ar_URL = ConfigurationManager.AppSettings.Get("VM_Overview_Ar_URL");
        private  string RechargeLogs_Ar_URL = ConfigurationManager.AppSettings.Get("VM_RechargeLogs_Ar_URL");
        private  string SMSLogs_Ar_URL = ConfigurationManager.AppSettings.Get("VM_SMSLogs_Ar_URL");
        private  string VM_AdjustmentsLogs_Ar_URL = ConfigurationManager.AppSettings.Get("VM_AdjustmentsLogs_Ar_URL");



        public UserAccountHistoryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string quantity, string MSISDN)
        {

            var param = new Dictionary<string, object>();
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();
            var outParam = new Dictionary<string, object>();
            param.Add("fromDate", fromDate);
            param.Add("toDate", toDate);
            param.Add("eventType", eventType);
            param.Add("quantity", quantity);
            param.Add("MSISDN", MSISDN);

            ResponseResult returnParam = null;
            using (Audit audit = new Audit(param, () => userAccountHistoryResponse))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        userAccountHistoryResponse = wscOperation.GetAccountHistoryByType(fromDate, toDate, eventType, quantity, MSISDN);

                        outParam.Add("userAccountHistoryResponse", userAccountHistoryResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetAccountHistoryByType");
                        //  param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                        return userAccountHistoryResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return userAccountHistoryResponse; //
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return userAccountHistoryResponse; //
                }
                catch (FaultException ex)
                {
                    //.......shareef
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //userAccountHistoryResponse.Response.ErrorMessage = ex.Message;
                    return userAccountHistoryResponse; //



                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //userAccountHistoryResponse.Response.ErrorMessage = ex.Message;

                    return userAccountHistoryResponse;//
                }
            }
        }




        //public UserAccountHistoryResponse GetAccumulativeAccountHistoryByType(DateTime fromDate, DateTime toDate, LP.WSC.DataContracts.eEventType eventType)
        //{
        //    LPLogger.Information(string.Format("Invoke method {0}", "GetAccumulativeAccountHistoryByType"));
        //    var param = new Dictionary<string, object>();
        //    UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();
        //    param.Add("fromDate", fromDate);
        //    param.Add("toDate", toDate);
        //    param.Add("eventType", eventType);
        //    ResponseResult returnParam = null;
        //    //   using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
        //            {
        //                userAccountHistoryResponse = wscOperation.GetAccumulativeAccountHistoryByType(fromDate, toDate, eventType);
        //                //  param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
        //                return userAccountHistoryResponse;
        //            }
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(stoe);
        //            userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            return userAccountHistoryResponse; //
        //        }
        //        catch (UnAuthorizedException)
        //        {
        //            userAccountHistoryResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            return userAccountHistoryResponse; //
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);
        //            userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            userAccountHistoryResponse.Response.ErrorMessage = ex.Message;

        //            return userAccountHistoryResponse;//
        //        }
        //    }
        //}


        public Stream PrintAccountHistoryByType(string fromDate, string toDate, string eventType, string MSISDN, string Lang)
        {


            //Lang = "ar";

            #region ---------- Declare Summary Vars ----------

            // overView Table values 

            int callCounter = 0;
            TimeSpan call_Sum_Duration = TimeSpan.Parse("00:00:00");
            string call_Sum_Amount = "0.00";

            int SMSCounter = 0;
            string SMS_Sum_Duration = string.Empty;
            string SMS_Sum_Amount = "0.00";

            int RechargeCounter = 0;
            string Recharge_Sum_Duration = string.Empty;
            string Recharge_Sum_Amount = "0.00";

            int DataCounter = 0;
            string Data_Sum_Duration = string.Empty;
            string Data_Sum_Amount = "0.00";


            int CreditTransferCounter = 0;
            string CreditTransfer_Sum_Duration = string.Empty;
            string CreditTransfer_Sum_Amount = "0.00";

            int AdjustmentCounter = 0;
            string Adjustment_Sum_Duration = string.Empty;
            string Adjustment_Sum_Amount = "0.00";

            int EventCounter = 0;
            string Event_Sum_Duration = string.Empty;
            string Event_Sum_Amount = "0.00";

            #endregion ---------- Declare Summary Vars ----------

            if (string.IsNullOrEmpty(Lang) || Lang.ToLower() != "ar")
                Lang = "en";




            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("fromDate", fromDate);
            param.Add("toDate", toDate);
            param.Add("eventType", eventType);
           // param.Add("quantity", quantity);
            param.Add("MSISDN", MSISDN);
            param.Add("Lang", Lang);
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();
            string CustomerName = string.Empty;
            using (Audit audit = new Audit(param, () => userAccountHistoryResponse))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        System.IO.Stream returnData = null;

                        userAccountHistoryResponse = wscOperation.GetAccountHistoryByType(fromDate, toDate, eventType, MSISDN);



                        #region ---------- Fill Summary(overView) Vars From Obj ----------

                        callCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.call.ToString()).Count();
                        if (callCounter > 0)
                        {
                            call_Sum_Duration = TimeSpan.FromMilliseconds(Convert.ToInt32(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.call.ToString() && x.durationField != null).Sum(y => Convert.ToDecimal(y.durationField))));
                            call_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.call.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
                        }

                        SMSCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.sms.ToString()).Count();
                        if (SMSCounter > 0)
                        {
                            SMS_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.sms.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
                        }

                        RechargeCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.recharge.ToString() || x.eventTypeField == eEventType.creditcardrecharge.ToString()).Count();
                        if (RechargeCounter > 0)
                        {
                            Recharge_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && (x.eventTypeField == eEventType.recharge.ToString() || x.eventTypeField == eEventType.creditcardrecharge.ToString())).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
                        }

                        DataCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.data.ToString()).Count();
                        if (DataCounter > 0)
                        {
                            Data_Sum_Duration = NobillCustomerDetails.FormatBytes(long.Parse(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.data.ToString() && x.dataVolumeField != null).Sum(y => Convert.ToDecimal(y.dataVolumeField)).ToString()));
                            Data_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.data.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
                        }



                        CreditTransferCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.credittransfer.ToString()).Count();
                        if (CreditTransferCounter > 0)
                        {
                            CreditTransfer_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && x.eventTypeField == eEventType.credittransfer.ToString()).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
                        }

                        AdjustmentCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.adjustments.ToString()).Count();
                        if (AdjustmentCounter > 0)
                        {
                            Adjustment_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && x.eventTypeField == eEventType.adjustments.ToString()).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
                        }

                        EventCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.events.ToString()).Count();
                        if (EventCounter > 0)
                        {
                            Event_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && x.eventTypeField == eEventType.events.ToString()).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
                        }

                        #endregion ---------- Fill Summary(overView) Vars From Obj ----------


                        #region ---------- OverView DataTable ----------

                        DataTable OverViewDataTable = new DataTable();
                        OverViewDataTable.TableName = "OverView";
                        OverViewDataTable.Clear();
                        OverViewDataTable.Columns.Add(" ");
                        if (Lang == "ar")
                        {
                            OverViewDataTable.Columns.Add("العدد");
                            OverViewDataTable.Columns.Add("اجمالي المدة");
                            OverViewDataTable.Columns.Add("التكلفه بالريال السعودي");
                        }
                        else
                        {
                            OverViewDataTable.Columns.Add("Count");
                            OverViewDataTable.Columns.Add("Total Duration");
                            OverViewDataTable.Columns.Add("Total Cost (SAR)");
                        }

                        if (Lang == "ar")
                        {
                            object[] CallsObj = { "المكالمات", callCounter.ToString(), call_Sum_Duration.ToString(@"hh\:mm\:ss", System.Globalization.CultureInfo.InvariantCulture), call_Sum_Amount };
                            OverViewDataTable.Rows.Add(CallsObj);

                            object[] SMSObj = { "الرسائل", SMSCounter.ToString(), SMS_Sum_Duration, SMS_Sum_Amount };
                            OverViewDataTable.Rows.Add(SMSObj);

                            object[] DataObj = { "البيانات", DataCounter.ToString(), Data_Sum_Duration, Data_Sum_Amount };
                            OverViewDataTable.Rows.Add(DataObj);

                            object[] RechargeObj = { "اعاده الشحن", RechargeCounter.ToString(), Recharge_Sum_Duration, Recharge_Sum_Amount };
                            OverViewDataTable.Rows.Add(RechargeObj);

                            object[] CreditTransferObj = { "تحويل الرصيد", CreditTransferCounter.ToString(), CreditTransfer_Sum_Duration, CreditTransfer_Sum_Amount };
                            OverViewDataTable.Rows.Add(CreditTransferObj);

                            object[] AdjustmentObj = { "التعديلات", AdjustmentCounter.ToString(), Adjustment_Sum_Duration, Adjustment_Sum_Amount };
                            OverViewDataTable.Rows.Add(AdjustmentObj);

                            object[] EventObj = { "العملية", EventCounter.ToString(), Event_Sum_Duration, Event_Sum_Amount };
                            OverViewDataTable.Rows.Add(EventObj);
                        }
                        else
                        {
                            object[] CallsObj = { "Calls", callCounter.ToString(), call_Sum_Duration.ToString(@"hh\:mm\:ss", System.Globalization.CultureInfo.InvariantCulture), call_Sum_Amount };
                            OverViewDataTable.Rows.Add(CallsObj);

                            object[] SMSObj = { "SMS", SMSCounter.ToString(), SMS_Sum_Duration, SMS_Sum_Amount };
                            OverViewDataTable.Rows.Add(SMSObj);

                            object[] DataObj = { "Data", DataCounter.ToString(), Data_Sum_Duration, Data_Sum_Amount };
                            OverViewDataTable.Rows.Add(DataObj);

                            object[] RechargeObj = { "Recharge", RechargeCounter.ToString(), Recharge_Sum_Duration, Recharge_Sum_Amount };
                            OverViewDataTable.Rows.Add(RechargeObj);

                            object[] CreditTransferObj = { "Credit Transfer", CreditTransferCounter.ToString(), CreditTransfer_Sum_Duration, CreditTransfer_Sum_Amount };
                            OverViewDataTable.Rows.Add(CreditTransferObj);

                            object[] AdjustmentObj = { "Adjustment", AdjustmentCounter.ToString(), Adjustment_Sum_Duration, Adjustment_Sum_Amount };
                            OverViewDataTable.Rows.Add(AdjustmentObj);

                            object[] EventObj = { "Event", EventCounter.ToString(), Event_Sum_Duration, Event_Sum_Amount };
                            OverViewDataTable.Rows.Add(EventObj);
                        }


                        #endregion ---------- OverView DataTable ----------


                        AccountManagement AccountManagementObj = new AccountManagement();
                        CustomerName = AccountManagementObj.GetNameByMSISDN(ClientContext.Instance["MSISDN"]);

                        if (userAccountHistoryResponse.userAccountHistories != null)
                        {
                            #region -----------Filling DataTables-----------

                            List<DataTable> dts = new List<DataTable>();

                            if (eventType != eEventType.all.ToString())
                            {
                                dts.AddRange(AccountManagementObj.Logs(userAccountHistoryResponse.userAccountHistories, eventType, Lang));
                            }
                            else
                            {
                                dts.Add(OverViewDataTable);
                                dts.AddRange(AccountManagementObj.Logs(userAccountHistoryResponse.userAccountHistories, eventType, Lang));
                            }

                            #endregion -----------Filling DataTables-----------

                            MemoryStream memory = null;

                            Document document = new Document(new Rectangle(288f, 144f), 10, 10, 10, 10);
                            document.SetMargins(document.LeftMargin, document.RightMargin, document.TopMargin + 30, document.BottomMargin + 80);
                            memory = new MemoryStream();
                            document.SetPageSize(iTextSharp.text.PageSize.A4);

                            PdfWriter writer = PdfWriter.GetInstance(document, memory);

                            MyEvent eventobj = new MyEvent();
                            eventobj.Lang = Lang;
                            writer.PageEvent = eventobj;

                               
                           
                            iTextSharp.text.Image imageFooter = iTextSharp.text.Image.GetInstance(VM_Footer_URL);
                            writer.PageEvent = new MyPageEventHandler() { ImageFooter = imageFooter };

                            document.Open();

                            #region ---------Fonts----------

                            iTextSharp.text.Font font5 = iTextSharp.text.FontFactory.GetFont("Arial", 5);
                            iTextSharp.text.Font font8 = iTextSharp.text.FontFactory.GetFont("Arial", 10);
                            iTextSharp.text.Font font15 = iTextSharp.text.FontFactory.GetFont("Arial", 15);
                            iTextSharp.text.Font textFont = iTextSharp.text.FontFactory.GetFont("Arial", 10, BaseColor.DARK_GRAY);
                            iTextSharp.text.Font SubjectFont = iTextSharp.text.FontFactory.GetFont("Arial", 18, BaseColor.DARK_GRAY);
                            iTextSharp.text.Font paraFont = iTextSharp.text.FontFactory.GetFont("Arial", 15, BaseColor.RED);
                            iTextSharp.text.Font SubjectTableFont = iTextSharp.text.FontFactory.GetFont("Arial", 12, BaseColor.RED);
                            //iTextSharp.text.Font MSISDNFont = iTextSharp.text.FontFactory.GetFont(FontFactory.TIMES_ROMAN, 20, BaseColor.RED);
                            iTextSharp.text.Font MSISDNFont = iTextSharp.text.FontFactory.GetFont("Arial", 20, BaseColor.RED);
                            MSISDNFont.SetStyle(Font.BOLD);
                            SubjectFont.SetStyle(Font.BOLD);

                            //string ArFontUrl = @"D:\_code\LP.WSC.MiddleWare_Live\LP.WSC.MiddleWare\LP.WSC.WCFHost\bin\arialuni.TTF";   web.config
                            BaseFont bfArialUniCode = BaseFont.CreateFont(ArFontUrl, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

                            iTextSharp.text.Font ArabicSubjectFont = new iTextSharp.text.Font(bfArialUniCode, 18);
                            ArabicSubjectFont.SetStyle(Font.BOLD);
                            ArabicSubjectFont.SetColor(100, 71, 71); // Dark Gray 

                            //iTextSharp.text.Font ArabicMSISDNFont = new iTextSharp.text.Font(bfArialUniCode, 20);
                            //ArabicSubjectFont.SetStyle(Font.BOLD);
                            //ArabicSubjectFont.SetColor(255, 26, 26); // Red


                            iTextSharp.text.Font ArabicRedFont = new iTextSharp.text.Font(bfArialUniCode, 15);
                            ArabicRedFont.SetColor(255, 26, 26); // Red

                            iTextSharp.text.Font ArabicRedFontForCustomerName = new iTextSharp.text.Font(bfArialUniCode, 12);
                            ArabicRedFontForCustomerName.SetColor(255, 0, 0); // Red

                            iTextSharp.text.Font ArabicBlackFont = new iTextSharp.text.Font(bfArialUniCode, 10);

                            iTextSharp.text.Font ArabicGrayFont = new iTextSharp.text.Font(bfArialUniCode, 10);
                            ArabicGrayFont.SetColor(100, 71, 71); // Dark Gray 

                            Font Headfont = font8;
                            Font TitleFont = font15;

                            #endregion ---------Fonts----------

                            #region ---------Logo----------

                            //string LogeUrl = @"D:\_code\LP.WSC.MiddleWare_Live\LP.WSC.MiddleWare\LP.WSC.WCFHost\bin\V_Mobile_Logo.png"; web.config


                            //if  document.SetPageSize(iTextSharp.text.PageSize.A4.Rotate()); -- 
                            //logo.SetAbsolutePosition(document.PageSize.Width - 770f - 42f,
                            //        document.PageSize.Height - 36f - 50.6f);

                            //logo.SetAbsolutePosition(document.PageSize.Width - 36f - 42f,
                            //                                   document.PageSize.Height - 36f - 50.6f);


                            iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(LogeUrl);
                            if (Lang == "ar")
                            {
                                logo.ScalePercent(24f);
                                logo.SetAbsolutePosition(document.PageSize.Width - 535f - 42f,
                                      document.PageSize.Height - 36f - 50.6f);
                                logo.ScaleAbsolute(50, 75);
                            }
                            else
                            {
                                logo.ScalePercent(24f);
                                logo.SetAbsolutePosition(document.PageSize.Width - 20f - 42f,
                                      document.PageSize.Height - 36f - 50.6f);
                                logo.ScaleAbsolute(50, 75);
                            }
                            logo.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            logo.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            logo.BorderWidth = 1f;
                            document.Add(logo);
                            logo.SpacingAfter = 80;

                            #endregion ---------Logo----------


                            #region ---------HeaderImage----------

                            iTextSharp.text.Image HeaderImage;
                            if (Lang == "ar")
                            {
                                HeaderImage = iTextSharp.text.Image.GetInstance(VM_Header_Ar_URL);
                                HeaderImage.ScalePercent(24f);
                                HeaderImage.SetAbsolutePosition(document.PageSize.Width - 110f - 42f,
                                      document.PageSize.Height - 36f - 50.6f);
                                HeaderImage.ScaleAbsolute(150, 75);
                            }
                            else
                            {
                                HeaderImage = iTextSharp.text.Image.GetInstance(VM_Header_En_URL);
                                HeaderImage.ScalePercent(24f);
                                HeaderImage.SetAbsolutePosition(document.PageSize.Width - 553f - 42f,
                                      document.PageSize.Height - 36f - 50.6f);
                                HeaderImage.ScaleAbsolute(150, 75);
                            }
                            HeaderImage.Border = iTextSharp.text.Rectangle.NO_BORDER;
                            HeaderImage.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            HeaderImage.BorderWidth = 1f;
                            document.Add(HeaderImage);
                            HeaderImage.SpacingAfter = 80;

                            #endregion ---------HeaderImage----------p


                            //#region ---------H-line----------

                            ////if  document.SetPageSize(iTextSharp.text.PageSize.A4.Rotate()); -- 
                            ////cb.MoveTo(81, document.Top - 50f);
                            ////cb.LineTo(760, document.Top - 50f);

                            //PdfContentByte cb = writer.DirectContent;
                            //cb.SetLineWidth(2.0f);   // Make a bit thicker than 1.0 default
                            //cb.SetGrayStroke(0.30f); // 1 = black, 0 = white
                            //cb.MoveTo(70, document.Top - 50f);
                            //cb.LineTo(760 - 230, document.Top - 50f);
                            //cb.Stroke();

                            //#endregion ---------H-line----------



                            #region ---------Subject----------

                            Paragraph paragraphSubject = null;
                            paragraphSubject = new Paragraph(string.Empty, paraFont);


                            paragraphSubject.SpacingBefore = 60f;

                            document.Add(paragraphSubject);



                           string SubjectWithPeriod = string.Format("{0}/{1}/{2} - {3}/{4}/{5}", Convert.ToDateTime(fromDate).Month, Convert.ToDateTime(fromDate).Day, Convert.ToDateTime(fromDate).Year, Convert.ToDateTime(toDate).Month, Convert.ToDateTime(toDate).Day, Convert.ToDateTime(toDate).Year);

                            PdfPTable ptable = new PdfPTable(3);
                      
                             if (Convert.ToDateTime(fromDate).Day == Convert.ToDateTime(toDate).Day && Convert.ToDateTime(fromDate).Month == Convert.ToDateTime(toDate).Month && Convert.ToDateTime(fromDate).Year == Convert.ToDateTime(toDate).Year)
                             {
                                 SubjectWithPeriod = string.Format("{0}/{1}/{2}", Convert.ToDateTime(fromDate).Month, Convert.ToDateTime(fromDate).Day, Convert.ToDateTime(fromDate).Year);
                             }
                             else
                             {
                                 SubjectWithPeriod = string.Format("{0}/{1}/{2}-{3}/{4}/{5}", Convert.ToDateTime(fromDate).Month, Convert.ToDateTime(fromDate).Day, Convert.ToDateTime(fromDate).Year, Convert.ToDateTime(toDate).Month, Convert.ToDateTime(toDate).Day, Convert.ToDateTime(toDate).Year);
                             }


                             PdfPTable NameTable=new PdfPTable(5); 
                            
                            iTextSharp.text.Image Name = iTextSharp.text.Image.GetInstance(NameImage_URL);
                            Name.ScaleAbsolute(20,20);
                            PdfPCell nameImage = new PdfPCell(Name);
                            nameImage.Border = 0;
                           // name.Width = 1;
                            nameImage.VerticalAlignment = Element.ALIGN_CENTER;

                            NameTable.AddCell(nameImage);
                          
                            PdfPCell nameText = new PdfPCell(new Phrase(10, CustomerName ?? string.Empty, ArabicRedFontForCustomerName));
                            nameText.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            nameText.HorizontalAlignment = Element.ALIGN_CENTER;
                            nameText.Border = 0;
                            nameText.Colspan = 4;
                            NameTable.AddCell(nameText);


                            PdfPTable DateTable = new PdfPTable(6);

                            iTextSharp.text.Image Date = iTextSharp.text.Image.GetInstance(DateImage_URL);
                            Date.ScaleAbsolute(20, 20);
                            PdfPCell DateImage = new PdfPCell(Date);
                            DateImage.Border = 0;
                            // name.Width = 1;
                            DateImage.VerticalAlignment = Element.ALIGN_CENTER;

                            DateTable.AddCell(DateImage);

                            PdfPCell DateText = new PdfPCell(new Phrase(10, SubjectWithPeriod ?? string.Empty, SubjectTableFont));
                            DateText.Colspan = 5;
                            DateText.Border = 0;
                            DateTable.AddCell(DateText);



                            PdfPTable MSISDNTable = new PdfPTable(4);

                            iTextSharp.text.Image MSISDNimage = iTextSharp.text.Image.GetInstance(PhoneNumberImage_URL);
                            Date.ScaleAbsolute(20, 20);
                            PdfPCell MSISDNImage = new PdfPCell(MSISDNimage);
                            MSISDNImage.Border = 0;
                            // name.Width = 1;
                            MSISDNImage.VerticalAlignment = Element.ALIGN_CENTER;

                            MSISDNTable.AddCell(MSISDNImage);

                            PdfPCell MSISDNText = new PdfPCell(new Phrase (10, "0" + ClientContext.Instance["MSISDN"] ?? string.Empty, SubjectTableFont));
                            MSISDNText.Colspan = 3;
                            MSISDNText.Border = 0;
                            MSISDNTable.AddCell(MSISDNText);

                            ptable.DefaultCell.FixedHeight = 22f;
                            //ptable.DefaultCell.Width = 60f;
                            //ptable.TotalWidth = document.PageSize.Width;
                            ptable.WidthPercentage = 85;
                            ptable.DefaultCell.BorderColor = new iTextSharp.text.BaseColor(255, 0, 0);
                            ptable.AddCell(NameTable);
                            ptable.AddCell(MSISDNTable);
                            ptable.AddCell(DateTable);
                         
                            //PdfPCell pacell = null;
                            //PdfPCell pacellPeriod = null;
                            //if (Lang == "ar")
                            //{
                            //    string Subject = "سجل الاستخدام";
                            //    string SubjectWithPeriod = string.Empty;
                            //    if (Convert.ToDateTime(fromDate).Day == Convert.ToDateTime(toDate).Day && Convert.ToDateTime(fromDate).Month == Convert.ToDateTime(toDate).Month && Convert.ToDateTime(fromDate).Year == Convert.ToDateTime(toDate).Year)
                            //    {
                            //        SubjectWithPeriod = string.Format("{0}/{1}/{2}", Convert.ToDateTime(fromDate).Month, Convert.ToDateTime(fromDate).Day, Convert.ToDateTime(fromDate).Year);
                            //    }
                            //    else
                            //    {
                            //        SubjectWithPeriod = string.Format("من {0}/{1}/{2} الى {3}/{4}/{5}", Convert.ToDateTime(fromDate).Month, Convert.ToDateTime(fromDate).Day, Convert.ToDateTime(fromDate).Year, Convert.ToDateTime(toDate).Month, Convert.ToDateTime(toDate).Day, Convert.ToDateTime(toDate).Year);
                            //    }
                            //    pacell = new PdfPCell(new Phrase(10, Subject, ArabicSubjectFont));
                            //    pacellPeriod = new PdfPCell(new Phrase(10, SubjectWithPeriod, ArabicSubjectFont));
                            //    ptable.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                            //}
                            //else
                            //{
                            //    string Subject = "Detailed usage history";
                            //    string SubjectWithPeriod = string.Empty;
                            //    if (Convert.ToDateTime(fromDate).Day == Convert.ToDateTime(toDate).Day && Convert.ToDateTime(fromDate).Month == Convert.ToDateTime(toDate).Month && Convert.ToDateTime(fromDate).Year == Convert.ToDateTime(toDate).Year)
                            //    {
                            //        SubjectWithPeriod = string.Format("{0}/{1}/{2}", Convert.ToDateTime(fromDate).Month, Convert.ToDateTime(fromDate).Day, Convert.ToDateTime(fromDate).Year);
                            //    }
                            //    else
                            //    {
                            //        SubjectWithPeriod = string.Format("from {0}/{1}/{2} to {3}/{4}/{5}", Convert.ToDateTime(fromDate).Month, Convert.ToDateTime(fromDate).Day, Convert.ToDateTime(fromDate).Year, Convert.ToDateTime(toDate).Month, Convert.ToDateTime(toDate).Day, Convert.ToDateTime(toDate).Year);
                            //    }
                            //    pacell = new PdfPCell(new Phrase(10, Subject, SubjectFont));
                            //    pacellPeriod = new PdfPCell(new Phrase(10, SubjectWithPeriod, SubjectFont));
                            //}
                            //pacell.BorderWidthLeft = 0;
                            //pacell.BorderWidthRight = 0;
                            //pacell.BorderWidthTop = 0;
                            //pacell.BorderWidthBottom = 0;
                            //ptable.AddCell(pacell);

                            //pacellPeriod.BorderWidthLeft = 0;
                            //pacellPeriod.BorderWidthRight = 0;
                            //pacellPeriod.BorderWidthTop = 0;
                            //pacellPeriod.BorderWidthBottom = 0;
                            //ptable.AddCell(pacellPeriod);

                            //document.Add(ptable);


                            ////NOTE :::: Paragraph Does not support arabic lang

                            //Paragraph paragraphMSISDN = new Paragraph("0" + ClientContext.Instance["MSISDN"] ?? string.Empty, MSISDNFont);
                            //if (Lang == "ar")
                            //{
                            //    paragraphMSISDN.Alignment = Element.ALIGN_RIGHT;
                            //    paragraphMSISDN.IndentationRight = 60;
                            //}
                            //else
                            //{
                            //    paragraphMSISDN.Alignment = Element.ALIGN_LEFT;
                            //    paragraphMSISDN.IndentationLeft = 60;
                            //}

                            document.Add(ptable);

                            #endregion ---------Subject----------

                            Paragraph paragraphTable = null;

                            #region ---------Fill Tables----------

                            foreach (DataTable dt in dts)
                            {
                                //start foreach`

                                paragraphTable = new Paragraph(string.Empty, paraFont);

                                //if(dt.TableName == "OverView" || dts.Count == 1) 
                                // paragraphTable.SpacingBefore = 50f;
                                //else
                                paragraphTable.SpacingBefore = 35f;

                                document.Add(paragraphTable);

                                PdfPTable table = new PdfPTable(dt.Columns.Count);

                                if (Lang == "ar")
                                {
                                    table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
                                    table.HorizontalAlignment = Element.ALIGN_RIGHT;
                                }
                                else
                                {
                                    table.HorizontalAlignment = Element.ALIGN_LEFT;
                                }
                                PdfPRow row = null;
                               // table.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                              //  table.HorizontalAlignment = Element.ANCHOR;
                                table.TotalWidth = document.Right - document.Left; 
                                table.WidthPercentage = 65; // 80% from page width 
                                //table.HorizontalAlignment =  Lang == "en" ? Element.ANCHOR : Element.ALIGN_RIGHT ;
                             //   table.DefaultCell.NoWrap = false;


                           

                              iTextSharp.text.Image CallsLogEn = iTextSharp.text.Image.GetInstance(CallLog_En_URL);
                              iTextSharp.text.Image CreditTransferLogEn = iTextSharp.text.Image.GetInstance(CreditTransfer_En_URL);
                              iTextSharp.text.Image DataLogEn = iTextSharp.text.Image.GetInstance(DataLogs_En_URL);
                              iTextSharp.text.Image EventLogEn = iTextSharp.text.Image.GetInstance(EventLogs_En_URL);
                              iTextSharp.text.Image OverviewEn = iTextSharp.text.Image.GetInstance(Overview_En_URL);
                              iTextSharp.text.Image RechargeLogEn = iTextSharp.text.Image.GetInstance(RechargeLogs_En_URL);
                              iTextSharp.text.Image SMSLogEn = iTextSharp.text.Image.GetInstance(SMSLogs_En_URL);
                              iTextSharp.text.Image AdjustmentsLogEn = iTextSharp.text.Image.GetInstance(VM_AdjustmentsLogs_En_URL);

                                

                              iTextSharp.text.Image CallsLogAr = iTextSharp.text.Image.GetInstance(CallLog_Ar_URL);
                              iTextSharp.text.Image CreditTransferLogAr = iTextSharp.text.Image.GetInstance(CreditTransfer_Ar_URL);
                              iTextSharp.text.Image DataLogAr = iTextSharp.text.Image.GetInstance(DataLogs_Ar_URL);
                              iTextSharp.text.Image EventLogAr = iTextSharp.text.Image.GetInstance(EventLogs_Ar_URL);
                              iTextSharp.text.Image OverviewAr = iTextSharp.text.Image.GetInstance(Overview_Ar_URL);
                              iTextSharp.text.Image RechargeLogAr = iTextSharp.text.Image.GetInstance(RechargeLogs_Ar_URL);
                              iTextSharp.text.Image SMSLogAr = iTextSharp.text.Image.GetInstance(SMSLogs_Ar_URL);
                              iTextSharp.text.Image AdjustmentsLogAr = iTextSharp.text.Image.GetInstance(VM_AdjustmentsLogs_Ar_URL);

                                PdfPCell Emptycell = new PdfPCell(new Phrase(" "));
                                Emptycell.BorderWidthLeft = 0;
                                Emptycell.BorderWidthRight = 0;
                                Emptycell.BorderWidthTop = 0;
                                Emptycell.BorderWidthBottom = 0;
                                Emptycell.FixedHeight = 20f;
                                Emptycell.Colspan = dt.Columns.Count;
                                table.AddCell(Emptycell);

                                int iCol = 0;
                                string colname = ""; 
                                PdfPCell cell = null;
                                switch (dt.TableName)
                                {
                                    case "OverView":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(OverviewAr);
                                        else
                                            cell = new PdfPCell(OverviewEn);
                                        break;
                                    case "call":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(CallsLogAr);
                                        else
                                            cell = new PdfPCell(CallsLogEn);
                                        break;
                                    case "sms":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(SMSLogAr);
                                        else
                                            cell = new PdfPCell(SMSLogEn);
                                        break;
                                    case "data":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(DataLogAr);
                                        else
                                            cell = new PdfPCell(DataLogEn);
                                        break;
                                    case "recharge":
                                    case "creditcardrecharge":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(RechargeLogAr);
                                        else
                                            cell = new PdfPCell(RechargeLogEn);
                                        break;
                                    case "credittransfer":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(CreditTransferLogAr);
                                        else
                                            cell = new PdfPCell(CreditTransferLogEn);
                                        break;
                                    case "adjustments":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(AdjustmentsLogAr);
                                        else
                                            cell = new PdfPCell(AdjustmentsLogEn);
                                        break;
                                    case "events":
                                        if (Lang == "ar")
                                            cell = new PdfPCell(EventLogAr);
                                        else
                                            cell = new PdfPCell(EventLogEn);
                                        break;
                                    default:
                                        cell = new PdfPCell(new Phrase(10, dt.TableName, paraFont));
                                        break;
                                }

                                cell.BorderWidthLeft = 0;
                                cell.BorderWidthRight = 0;
                                cell.BorderWidthTop = 0;
                                cell.BorderWidthBottom = 0;
                                cell.FixedHeight = 20f;
                                cell.Colspan = dt.Columns.Count;
                                table.AddCell(cell);

                                //PdfPCell newLine = new PdfPCell(new Phrase(" "));
                                //newLine.Colspan = dt.Columns.Count;
                                //newLine.BorderWidthLeft = 0;
                                //newLine.BorderWidthRight = 0;
                                //newLine.BorderWidthTop = 0;
                                //newLine.BorderWidthBottom = 0;
                                //newLine.BorderWidth = 0;
                                //table.AddCell(newLine);

                                //table.AddCell(cell);
                                //cell = new PdfPCell(new Phrase(0, "", TitleFont));
                                //cell.BorderWidthLeft = 0;
                                //cell.BorderWidthRight = 0;
                                //cell.BorderWidthTop = 0;


                                cell.Colspan = dt.Columns.Count;


                                foreach (DataColumn c in dt.Columns)
                                {     
                                    PdfPCell headCell = null;
                                    if (Lang == "ar")
                                        headCell = new PdfPCell(new Phrase(10, c.ColumnName, ArabicBlackFont));
                                    else
                                        headCell = new PdfPCell(new Phrase(10, c.ColumnName, Headfont));

                                    headCell.NoWrap = false;
                                    //headCell.BackgroundColor = BaseColor.LIGHT_GRAY;
                                    headCell.BorderWidthLeft = 0;
                                    headCell.BorderWidthRight = 0;
                                    headCell.FixedHeight =30f;
                                    headCell.VerticalAlignment = Element.ALIGN_BOTTOM;
                                    headCell.BorderColorTop = iTextSharp.text.BaseColor.RED;
                                    table.AddCell(headCell);
                                }

                                foreach (DataRow r in dt.Rows)
                                {

                                    if (dt.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < dt.Columns.Count; i++)
                                        {
                                            Phrase f = new Phrase();
                                            PdfPCell pcell = null;
                                            if (dt.TableName == "OverView" && Lang == "ar")
                                                pcell = new PdfPCell(new Phrase(r[i].ToString(), ArabicGrayFont));
                                            else
                                                pcell = new PdfPCell(new Phrase(r[i].ToString(), textFont));

                                              if (dt.Rows.IndexOf((DataRow)r) % 2 != 0)
                                                  pcell.BackgroundColor = new BaseColor(220, 220, 220);

                                            pcell.BorderWidthRight = 0;
                                            pcell.BorderWidthLeft = 0;
                                            pcell.FixedHeight = 20f;
                                            if (dt.Rows.IndexOf((DataRow)r) < dt.Rows.Count - 1)
                                                pcell.BorderWidthBottom = 0f;
                                            pcell.VerticalAlignment = Element.ALIGN_MIDDLE;
                                            table.AddCell(pcell);

                                        }
                                    }
                                }
                                //      table.WriteSelectedRows(10, -1, 10, (document.PageSize.Height - 10), writer.DirectContent);
                                document.Add(table);
                            }
                            #endregion ---------Fill Tables----------

                            document.Close();


                            byte[] returnDataBytes = memory.ToArray();//ReadFully(memory);
                            returnData = new MemoryStream(returnDataBytes);

                            outParam.Add("userAccountHistoryResponse", userAccountHistoryResponse);
                            audit.NotifyOutputParameters(outParam, "", "PrintAccountHistoryByType");

                            //Call test method that read the stream and write pdf file iusing itextcharp

                            return returnData;
                            //Document document1 = new Document(new Rectangle(288f, 144f), 10, 10, 10, 10);
                            //document1.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
                            //PdfWriter writer1 = PdfWriter.GetInstance(document1, returnData);
                            // writer1.Open();

                            //document.Open();


                            //FileStream fstr = File.OpenRead(fileName);
                            //fstr.Close();
                            //File.Delete(fileName);
                            //return fstr;
                        }
                        else
                        {
                            return returnData;
                        }

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    ResponseResult resp = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //   resp.Result = resp;
                    //   audit.NotifyError(resp.ErrorMessage);
                    return null; //
                }
                catch (FaultException ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    ResponseResult resp = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    // resp.ErrorMessage = ex.Message;
                    //    resp.Result = resp;
                    //   audit.NotifyError(resp.ErrorMessage);

                    return null;

                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    ResponseResult resp = (new ValidationMsg())[e._ResponseCode].Result;
                    //    resp.Result = resp;
                    //   audit.NotifyError(resp.ErrorMessage);
                    return null; //
                }
                catch (Exception ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    ResponseResult resp = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    resp.ErrorMessage = ex.Message;
                    return null;//
                }
            }
        }


        public GetRelatedMSISDNsResponse GetRelatedMSISDNs()
        {


            GetRelatedMSISDNsResponse GetRelatedMSISDNsResponse = null;
            var param = new Dictionary<string, object>();
            using (Audit audit = new Audit(param, () => null))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {



                        GetRelatedMSISDNsResponse = wscOperation.GetRelatedMSISDNs();


                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return GetRelatedMSISDNsResponse;


                }
                catch (UnAuthorizedException uoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(uoe);
                    GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                    return GetRelatedMSISDNsResponse;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return GetRelatedMSISDNsResponse;
                }
                catch (FaultException ex)
                {
                    GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    GetRelatedMSISDNsResponse.Response.ErrorMessage = ex.Message;

                    return GetRelatedMSISDNsResponse;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    GetRelatedMSISDNsResponse.Response.ErrorMessage = ex.Message;

                    return GetRelatedMSISDNsResponse;
                }
                return GetRelatedMSISDNsResponse;
            }
        }

        public UserAccountHistoryResponse GetPaymentAccountHistory(string fromDate, string toDate)
        {


            UserAccountHistoryResponse PaymentAccountHistoryObj = new UserAccountHistoryResponse();
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(param, () => PaymentAccountHistoryObj))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {



                        PaymentAccountHistoryObj = wscOperation.GetPaymentAccountHistory(fromDate, toDate);
                        outParam.Add("PaymentAccountHistoryObj", PaymentAccountHistoryObj);
                        audit.NotifyOutputParameters(outParam, "", "PaymentAccountHistoryObj");
                        return PaymentAccountHistoryObj;

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    PaymentAccountHistoryObj.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return PaymentAccountHistoryObj;


                }
                catch (UnAuthorizedException uoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(uoe);
                    PaymentAccountHistoryObj.Response = (new ValidationMsg())[ResponseCode.UnauthorizedCall].Result;

                    return PaymentAccountHistoryObj;
                }
                catch (LoginIdExpireException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    PaymentAccountHistoryObj.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return PaymentAccountHistoryObj;
                }
                catch (FaultException ex)
                {
                    PaymentAccountHistoryObj.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //PaymentAccountHistoryObj.Response.ErrorMessage = ex.Message;

                    return PaymentAccountHistoryObj;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    PaymentAccountHistoryObj.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //PaymentAccountHistoryObj.Response.ErrorMessage = ex.Message;

                    return PaymentAccountHistoryObj;
                }
                // return PaymentAccountHistoryObj;
            }
        }

        public Stream PrintPaymentAccountHistory(string fromDate, string toDate)
        {



            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            param.Add("fromDate", fromDate);
            param.Add("toDate", toDate);
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();
            using (Audit audit = new Audit(param, () => userAccountHistoryResponse))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        System.IO.Stream returnData = null;


                        userAccountHistoryResponse = wscOperation.GetPaymentAccountHistory(fromDate, toDate);
                        if (userAccountHistoryResponse.userAccountHistories != null)
                        {
                            DataTable dt = new DataTable();
                            dt.Clear();
                            dt.Columns.Add("event Type");
                            dt.Columns.Add("Event SubCategory");
                            dt.Columns.Add("Event Date Time");
                            dt.Columns.Add("Phone Number");
                            dt.Columns.Add("Currency");
                            dt.Columns.Add("Duration");
                            dt.Columns.Add("Amount");
                            dt.Columns.Add("Data Volume");
                            dt.Columns.Add("Adjustment Type");
                            dt.Columns.Add("Adjustment Reason");
                            dt.Columns.Add("Date Time Ordering");
                            UserAccountHistory usr2 = null;
                            UserAccountHistory usr3 = null;
                            try
                            {
                                foreach (UserAccountHistory usr in userAccountHistoryResponse.userAccountHistories)
                                {

                                    usr2 = usr;
                                    object[] o =
                        {
                         (usr.eventTypeField), usr.eventSubCategoryField.ToString(), usr.eventDateTimeField,
                            usr.phoneNumberField, usr.currencyField, usr.durationField, usr.amountField,usr.dataVolumeField,
                            "","", usr.dateTimeOrdering
                        };
                                    dt.Rows.Add(o);
                                    //string[] test = new string[o.Length];
                                    //for (int i = 0; i < o.Length; i++)
                                    //    test[i] = o.ToString();
                                }
                            }
                            catch (Exception ex)
                            {
                                LP.Core.Utilities.Logging.LPLogger.Error(ex);
                                usr3 = usr2;
                                ex.Message.ToString();
                            }

                            Document document = new Document(new Rectangle(288f, 144f), 10, 10, 10, 10);
                            document.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());


                            MemoryStream memory = new MemoryStream();
                            PdfWriter writer = PdfWriter.GetInstance(document, memory);
                            document.Open();
                            iTextSharp.text.Font font5 = iTextSharp.text.FontFactory.GetFont(FontFactory.TIMES_ROMAN, 5);
                            iTextSharp.text.Font font8 = iTextSharp.text.FontFactory.GetFont(FontFactory.TIMES_ROMAN, 8);
                            iTextSharp.text.Font font15 = iTextSharp.text.FontFactory.GetFont(FontFactory.TIMES_ROMAN, 15);

                            Font Headfont = font8;
                            Font TitleFont = font15;

                            PdfPTable table = new PdfPTable(dt.Columns.Count);
                            PdfPRow row = null;

                            table.WidthPercentage = 100;

                            table.DefaultCell.NoWrap = false;

                            int iCol = 0;
                            string colname = "";
                            PdfPCell cell = new PdfPCell(new Phrase(10, "Account History Details ", TitleFont));
                            cell.Colspan = dt.Columns.Count;

                            table.AddCell(cell);

                            cell.Colspan = dt.Columns.Count;

                            foreach (DataColumn c in dt.Columns)
                            {
                                PdfPCell headCell = new PdfPCell(new Phrase(10, c.ColumnName, Headfont));
                                headCell.NoWrap = false;
                                headCell.BackgroundColor = BaseColor.GRAY;

                                table.AddCell(headCell);
                            }

                            foreach (DataRow r in dt.Rows)
                            {
                                if (dt.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dt.Columns.Count; i++)
                                    {
                                        table.AddCell(new Phrase(r[i].ToString(), font5));
                                    }
                                }
                            } document.Add(table);
                            document.Close();

                            byte[] returnDataBytes = memory.ToArray();//ReadFully(memory);
                            returnData = new MemoryStream(returnDataBytes);

                            outParam.Add("userAccountHistoryResponse", userAccountHistoryResponse);
                            audit.NotifyOutputParameters(outParam, "", "PrintPaymentAccountHistory");

                            //Call test method that read the stream and write pdf file iusing itextcharp

                            return returnData;
                            //Document document1 = new Document(new Rectangle(288f, 144f), 10, 10, 10, 10);
                            //document1.SetPageSize(iTextSharp.text.PageSize.A4.Rotate());
                            //PdfWriter writer1 = PdfWriter.GetInstance(document1, returnData);
                            // writer1.Open();

                            //document.Open();


                            //FileStream fstr = File.OpenRead(fileName);
                            //fstr.Close();
                            //File.Delete(fileName);
                            //return fstr;
                        }
                        return returnData;

                    }


                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    ResponseResult resp = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //   resp.Result = resp;
                    //   audit.NotifyError(resp.ErrorMessage);
                    return null; //
                }
                catch (FaultException ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    ResponseResult resp = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    // resp.ErrorMessage = ex.Message;
                    //    resp.Result = resp;
                    //   audit.NotifyError(resp.ErrorMessage);

                    return null;

                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    ResponseResult resp = (new ValidationMsg())[e._ResponseCode].Result;
                    //    resp.Result = resp;
                    //   audit.NotifyError(resp.ErrorMessage);
                    return null; //
                }
                catch (Exception ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    ResponseResult resp = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    resp.ErrorMessage = ex.Message;
                    return null;//
                }
            }

        }

        #endregion

        public static byte[] ReadFully(Stream input)
        {
            byte[] buffer = new byte[16 * 1024];
            input.Position = 0;
            MemoryStream ms = new MemoryStream();
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                ms.Write(buffer, 0, read);
            }
            return ms.ToArray();
        }

        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }



    }
    public class MyEvent : PdfPageEventHelper
    {
        public string Lang { set; get; }
        private string PanerEnUrl = ConfigurationManager.AppSettings.Get("VM_Paner_En_URL");
        private string PanerArUrl = ConfigurationManager.AppSettings.Get("VM_Paner_Ar_URL");
        
        iTextSharp.text.Image image;

        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            if(Lang == "ar")
                image = iTextSharp.text.Image.GetInstance(PanerArUrl);
            else
                image = iTextSharp.text.Image.GetInstance(PanerEnUrl);
            //  image.SetAbsolutePosition(12, 300);

            image.ScalePercent(44f);
            //     if (document.PageNumber == 1)
            //     {
            //         image.SetAbsolutePosition((document.PageSize.Width - 36f - 72f),
            //   document.PageSize.Height - 36f - 775.6f);
            //         image.ScaleAbsolute(90, 650);
            //     }
            //     else
            //     {
            //         image.SetAbsolutePosition((document.PageSize.Width - 36f - 72f),
            //document.PageSize.Height - 36f - 500.6f);
            //         image.ScaleAbsolute(90, 500);
            //     }

            image.Border = iTextSharp.text.Rectangle.NO_BORDER;
            image.BorderColor = iTextSharp.text.BaseColor.BLACK;
            image.BorderWidth = 1f;
            image.Alignment = iTextSharp.text.Image.ALIGN_RIGHT;

        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            Lang = String.IsNullOrEmpty(Lang) ? "en" : Lang;

            if (Lang == "ar")
            {
                if (document.PageNumber == 1)
                {
                    image.SetAbsolutePosition((document.PageSize.Width - 521f - 65f),
              document.PageSize.Height - 36f - 745.6f);
                    image.ScaleAbsolute(95, 570);
                }
                else
                {
                    image.SetAbsolutePosition((document.PageSize.Width - 521f - 65f),
           document.PageSize.Height - 36f - 645.6f);
                    image.ScaleAbsolute(95, 570);
                }
            }
            else
            {
                if (document.PageNumber == 1)
                {
                    image.SetAbsolutePosition((document.PageSize.Width - 36f - 65f),
              document.PageSize.Height - 36f - 745.6f);
                    image.ScaleAbsolute(95, 570);
                }
                else
                {
                    image.SetAbsolutePosition((document.PageSize.Width - 36f - 65f),
           document.PageSize.Height - 36f - 645f);
                    image.ScaleAbsolute(95, 570);
                }
            }
            writer.DirectContent.AddImage(image);
        }
    }

    public class MyPageEventHandler : PdfPageEventHelper
    {
        //public iTextSharp.text.Image ImageHeader { get; set; }
        public iTextSharp.text.Image ImageFooter { get; set; }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            //var fontintestazione = FontFactory.GetFont("Verdana", 10, Font.BOLD, BaseColor.LIGHT_GRAY);
            //var fontRight = FontFactory.GetFont("Verdana", 8, Font.BOLD, BaseColor.WHITE);
            //var fontFooter = FontFactory.GetFont("Verdana", 6, Font.NORMAL, BaseColor.BLUE);
            //float cellHeight = document.TopMargin;
            //Rectangle page = document.PageSize;
            ////PdfPTable head = new PdfPTable(3);
            ////head.TotalWidth = page.Width;

            ////PdfPCell c = new PdfPCell(ImageHeader, true);
            ////c.HorizontalAlignment = Element.ALIGN_LEFT;
            ////c.FixedHeight = cellHeight;
            ////c.Border = PdfPCell.NO_BORDER;
            ////head.AddCell(c);
            ////c = new PdfPCell(new Phrase("somePhrase", fontintestazione));
            ////c.Border = PdfPCell.NO_BORDER;
            ////head.AddCell(c);
            ////c = new PdfPCell(new Phrase("someTextBlah", fontRight));
            ////c.Border = PdfPCell.NO_BORDER;
            ////c.HorizontalAlignment = 1;
            ////c.BackgroundColor = new BaseColor(70, 130, 180);
            ////head.AddCell(c);
            ////head.WriteSelectedRows(0, -1, 10, page.Height - cellHeight + head.TotalHeight, writer.DirectContent);


            ImageFooter.ScaleAbsolute(600, 50);
            //ImageFooter.SetAbsolutePosition(0, 0);
            PdfPTable footer = new PdfPTable(1);
            footer.TotalWidth =1000f;
            footer.WidthPercentage = 100;
            //float[] cfWidths = new float[] { 100f };
            //footer.SetWidths(cfWidths);
            PdfPCell cf = new PdfPCell(ImageFooter);
            //cf.HorizontalAlignment = Element.ALIGN_CENTER;
            //cf.FixedHeight = cellHeight;
            //cf.Border = PdfPCell.NO_BORDER;
            footer.AddCell(cf);
          //  footer.AddCell(cf);




            //cf = new PdfPCell(new Phrase("", fontFooter));
            //cf.HorizontalAlignment = Element.ALIGN_CENTER;
            //cf.Border = PdfPCell.NO_BORDER;
            //footer.AddCell(cf);
            //footer.DefaultCell.Width = 10f;
          
            footer.WriteSelectedRows(0, -1, 0, footer.TotalHeight, writer.DirectContent);
        }
    }
}
