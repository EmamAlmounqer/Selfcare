using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.GetUsageHistory;
using LP.WSC.NobillCommunicator;
using System.Threading;
using System.Threading.Tasks;

namespace LP.WSC.Micro.GetUsageHistory
{
    public class GetUsageHistoryOperation : OperationBase
    {
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string FetchDataFromNobillInMin = System.Configuration.ConfigurationManager.AppSettings["FetchDataFromNobillInMin"] ?? "60";
        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate)
        {
            UsageHistorySummaryResponse Response = new UsageHistorySummaryResponse();

            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.RegId == regId);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
            }
            GetUsageHistory getUsageHistoryObj = new GetUsageHistory();

            DateTime FromDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(fromDate));

            DateTime ToDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(toDate));
            //ToDate = ToDate.AddDays(1);

            //   if(fromDate==NULL && toDate==null) get all UsageHistory
            //  Response.UsageHistorySummary = getUsageHistoryObj.GetUsageHistorySummary(planTypes, MSISDN, FromDate, ToDate, out responseCode);
            int response = 0;
            Response = GetAccountHistoryByType(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, out response);

            if (Response != null && response == 0)
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (response == 1)
                Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
            else
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return Response;
        }

        internal UsageHistorySummaryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string MSISDN, out int responseCode)
        {
            responseCode = 0;
            UsageHistorySummaryResponse result = new UsageHistorySummaryResponse();

            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();
            userAccountHistoryResponse.userAccountHistories = new List<NobilAccountHistory.UserAccountHistory>();
            System.TimeSpan diff = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture).Subtract(DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture));
            UserAccountHistoryRequest request = new UserAccountHistoryRequest();
            UserAccountHistoryRequest NobillRequest = new UserAccountHistoryRequest();
            while (MSISDN.StartsWith("0"))
                MSISDN = MSISDN.Remove(0, 1);
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = COUNTRY_CODE + MSISDN;
            }
            request.MSISDN = MSISDN;
            request.fromDate = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture).ToLocalTime();
            request.toDate = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture).ToLocalTime();

            eEventType eventtype = ((eEventType)Enum.Parse(typeof(eEventType), eventType.ToLower()));  // Convert from string to Enum
            request.eventType = eventtype;
            GetUsageHistory getUsageHistory = new GetUsageHistory();
            History GetDWHData = new History();
            History NobillData = null;

            DateTime varTime = DateTime.Now.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
            if (varTime < request.toDate)
            {
                NobillRequest.MSISDN = request.MSISDN;
                NobillRequest.fromDate = request.toDate.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
                NobillRequest.toDate = request.toDate;
                Parallel.Invoke(() => GetDWHData = getUsageHistory.GetDWHData(request),
                                () => NobillData = getUsageHistory.GetAccountHistoryByType(NobillRequest));
            }
            else
            {
                GetDWHData = getUsageHistory.GetDWHData(request);
            }
            if (NobillData != null)
            {
                GetDWHData.Data.AddRange(NobillData.Data);
                GetDWHData.Data = GetDWHData.Data.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.InitCalls.AddRange(NobillData.InitCalls);
                GetDWHData.InitCalls = GetDWHData.InitCalls.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.InitSMSs.AddRange(NobillData.InitSMSs);
                GetDWHData.InitSMSs = GetDWHData.InitSMSs.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.LocalCalls.AddRange(NobillData.LocalCalls);
                GetDWHData.LocalCalls = GetDWHData.LocalCalls.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.LocalSMSs.AddRange(NobillData.LocalSMSs);
                GetDWHData.LocalSMSs = GetDWHData.LocalSMSs.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.RoamData.AddRange(NobillData.RoamData);
                GetDWHData.RoamData = GetDWHData.RoamData.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.RoamInCalls.AddRange(NobillData.RoamInCalls);
                GetDWHData.RoamInCalls = GetDWHData.RoamInCalls.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.RoamOutCalls.AddRange(NobillData.RoamOutCalls);
                GetDWHData.RoamOutCalls = GetDWHData.RoamOutCalls.DistinctBy(p => p.internalreferenceid).ToList();

                GetDWHData.RoamSMSs.AddRange(NobillData.RoamSMSs);
                GetDWHData.RoamSMSs = GetDWHData.RoamSMSs.DistinctBy(p => p.internalreferenceid).ToList();

            }



            List<Plan> s1 = new List<Plan>();
            List<LP.WSC.DataAccess.PlanType> planType = null;
            using (WSCEntities db = new WSCEntities())
            {
                planType = db.PlanType.ToList();
            }
            #region ---------- Declare Summary Vars ----------

            // overView Table values 

            int callCounter = 0;
            TimeSpan call_Sum_Duration = TimeSpan.Parse("00:00:00");
            string call_Sum_Amount = "0.00";

            int InternationalcallCounter = 0;
            TimeSpan Internationalcall_Sum_Duration = TimeSpan.Parse("00:00:00");
            string Internationalcall_Sum_Amount = "0.00";

            int Internationalcall_RoamOut_Counter = 0;
            TimeSpan Internationalcall_RoamOut_Sum_Duration = TimeSpan.Parse("00:00:00");
            string Internationalcall_RoamOut_Sum_Amount = "0.00";

            int Internationalcall_RoamIn_Counter = 0;
            TimeSpan Internationalcall_RoamIn_Sum_Duration = TimeSpan.Parse("00:00:00");
            string Internationalcall_RoamIn_Sum_Amount = "0.00";

            int SMSCounter = 0;
            string SMS_Sum_Duration = string.Empty;
            string SMS_Sum_Amount = "0.00";

            int InternationalSMSCounter = 0;
            string InternationalSMS_Sum_Duration = string.Empty;
            string InternationalSMS_Sum_Amount = "0.00";

            int RoamingSMSCounter = 0;
            string RoamingSMS_Sum_Duration = string.Empty;
            string RoamingSMS_Sum_Amount = "0.00";

            int RechargeCounter = 0;
            string Recharge_Sum_Duration = string.Empty;
            string Recharge_Sum_Amount = "0.00";

            int DataCounter = 0;
            long Data_Sum_Duration = 0;
            string Data_Sum_Amount = "0.00";

            int RoamingDataCounter = 0;
            long RoamingData_Sum_Duration = 0;
            string RoamingData_Sum_Amount = "0.00";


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

            #region ---------- Fill Summary(overView) Vars From Obj ----------

            if (GetDWHData.LocalCalls.Count > 0)
            {
                //DWH
                call_Sum_Duration = TimeSpan.FromMilliseconds((GetDWHData.LocalCalls).Sum(p => p.duration).Value);
                call_Sum_Amount = (GetDWHData.LocalCalls).Sum(p => Convert.ToDecimal(p.amount)).ToString();

                ////nobill
                //call_Sum_Duration=call_Sum_Duration.Add(TimeSpan.FromMilliseconds(Convert.ToInt32(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.call.ToString() && x.durationField != null).Sum(y => Convert.ToDecimal(y.durationField)))));
                //call_Sum_Amount = (Convert.ToDecimal(call_Sum_Amount) + userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.call.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }

            if ( GetDWHData.InitCalls.Count > 0)
            {
                //DWH
                Internationalcall_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.InitCalls.Sum(p => p.duration).Value);
                Internationalcall_Sum_Amount = GetDWHData.InitCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();

                ////nobill
                //Internationalcall_Sum_Duration = Internationalcall_Sum_Duration.Add(TimeSpan.FromMilliseconds(Convert.ToInt32(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.InternationalCall.ToString() && x.durationField != null).Sum(y => Convert.ToDecimal(y.durationField)))));
                //Internationalcall_Sum_Amount = (Convert.ToDecimal(Internationalcall_Sum_Amount) + userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.InternationalCall.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }

            if ( GetDWHData.RoamOutCalls.Count > 0)
            {
                //DWH
                Internationalcall_RoamOut_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.RoamOutCalls.Sum(p => p.duration).Value);
                Internationalcall_RoamOut_Sum_Amount = GetDWHData.RoamOutCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();

                ////nobill
                //Internationalcall_RoamOut_Sum_Duration = Internationalcall_RoamOut_Sum_Duration.Add(TimeSpan.FromMilliseconds(Convert.ToInt32(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingCall_Out.ToString() && x.durationField != null).Sum(y => Convert.ToDecimal(y.durationField)))));
                //Internationalcall_RoamOut_Sum_Amount = (Convert.ToDecimal(Internationalcall_Sum_Amount) + userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingCall_Out.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }

            Internationalcall_RoamIn_Counter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingCall_In.ToString()).Count();
            if (Internationalcall_RoamIn_Counter > 0 || GetDWHData.RoamInCalls.Count > 0)
            {
                //DWH
                Internationalcall_RoamIn_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.RoamInCalls.Sum(p => p.duration).Value);
                Internationalcall_RoamIn_Sum_Amount = GetDWHData.RoamInCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();

                ////nobill
                //Internationalcall_RoamIn_Sum_Duration = Internationalcall_RoamIn_Sum_Duration.Add(TimeSpan.FromMilliseconds(Convert.ToInt32(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingCall_In.ToString() && x.durationField != null).Sum(y => Convert.ToDecimal(y.durationField)))));
                //Internationalcall_RoamIn_Sum_Amount = (Internationalcall_RoamIn_Sum_Amount + userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingCall_In.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }

            if ( GetDWHData.LocalSMSs.Count > 0)
            {
                //DWH
                SMS_Sum_Amount = GetDWHData.LocalSMSs.Count.ToString();

                ////nobill
                //SMS_Sum_Amount = (Convert.ToUInt32(SMS_Sum_Amount)+ userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.sms.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }
            if ( GetDWHData.InitSMSs.Count > 0)
            {
                //DWH
                InternationalSMS_Sum_Amount = GetDWHData.InitSMSs.Count.ToString();
                ////nobill
                //InternationalSMS_Sum_Amount = (Convert.ToInt32(InternationalSMS_Sum_Amount) + userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.InternationalSMS.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }
            if (GetDWHData.RoamSMSs.Count > 0)
            {
                //DWH
                RoamingSMS_Sum_Amount = GetDWHData.RoamSMSs.Count.ToString();
                ////nobill
                //RoamingSMS_Sum_Amount = (Convert.ToInt32(RoamingSMS_Sum_Amount) + userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingSMS.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }

            //            RechargeCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.recharge.ToString() || x.eventTypeField == eEventType.creditcardrecharge.ToString()).Count();
            //if (RechargeCounter > 0 || (GetDWHData.FirstOrDefault(p => p.Key == "Recharge").Value as List<adjustment_details>).Count > 0)
            //{
            //    //DWH
            //    Recharge_Sum_Amount = (GetDWHData.FirstOrDefault(p => p.Key == "Recharge").Value as List<adjustment_details>).Sum(x => x.amount).ToString();
            //    //nobill
            //    Recharge_Sum_Amount = (Convert.ToDecimal(Recharge_Sum_Amount) + userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && (x.eventTypeField == eEventType.recharge.ToString() || x.eventTypeField == eEventType.creditcardrecharge.ToString())).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            //}

            DataCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.data.ToString()).Count();
            if (DataCounter > 0 || GetDWHData.Data.Count > 0)
            {
                //DWH
                Data_Sum_Duration = long.Parse(GetDWHData.Data.Sum(p => p.usedquota).ToString());
                Data_Sum_Amount = GetDWHData.Data.Sum(p => Convert.ToDecimal(p.amount)).ToString();

                //nobill
                //Data_Sum_Duration = Data_Sum_Duration+(long.Parse(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.data.ToString() && x.dataVolumeField != null).Sum(y => Convert.ToDouble(y.dataVolumeField)).ToString()));
                //Data_Sum_Amount = (Convert.ToDecimal(Data_Sum_Amount)+ Convert.ToDecimal(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.data.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField)).ToString())).ToString();
            }

            RoamingDataCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingData.ToString()).Count();
            if (RoamingDataCounter > 0 || GetDWHData.RoamData.Count > 0)
            {
                //DWH
                RoamingData_Sum_Duration = long.Parse(GetDWHData.RoamData.Sum(p => p.usedquota).ToString());
                RoamingData_Sum_Amount = GetDWHData.RoamData.Sum(p => Convert.ToDecimal(p.amount)).ToString();

                ////nobill
                //RoamingData_Sum_Duration = RoamingData_Sum_Duration+(long.Parse(userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingData.ToString() && x.dataVolumeField != null).Sum(y => Convert.ToDouble(y.dataVolumeField)).ToString()));
                //RoamingData_Sum_Amount = (Convert.ToDecimal(RoamingData_Sum_Amount) + userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingData.ToString() && x.amountField != null).Sum(y => Convert.ToDecimal(y.amountField))).ToString();
            }

            //CreditTransferCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.credittransfer.ToString()).Count();
            //if (CreditTransferCounter > 0)
            //{
            //    CreditTransfer_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && x.eventTypeField == eEventType.credittransfer.ToString()).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
            //}

            //AdjustmentCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.adjustments.ToString()).Count();
            //if (AdjustmentCounter > 0)
            //{
            //    Adjustment_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && x.eventTypeField == eEventType.adjustments.ToString()).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
            //}

            //EventCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.events.ToString()).Count();
            //if (EventCounter > 0)
            //{
            //    Event_Sum_Amount = userAccountHistoryResponse.userAccountHistories.Where(x => x.amountField != null && x.eventTypeField == eEventType.events.ToString()).Sum(y => Convert.ToDecimal(y.amountField)).ToString();
            //}

            #endregion ---------- Fill Summary(overView) Vars From Obj ----------

            #region ---------- OverView DataTable ----------

            DataTable OverViewDataTable = new DataTable();
            OverViewDataTable.TableName = "OverView";
            OverViewDataTable.Clear();
            OverViewDataTable.Columns.Add(" ");

            OverViewDataTable.Columns.Add("Count");
            OverViewDataTable.Columns.Add("Total Duration");
            OverViewDataTable.Columns.Add("Total Cost (SAR)");


            object[] CallsObj = { "Calls", callCounter.ToString(), call_Sum_Duration, call_Sum_Amount };
            OverViewDataTable.Rows.Add(CallsObj);

            object[] InternationalCallsObj = { "InternationalCalls", InternationalcallCounter.ToString(), Internationalcall_Sum_Duration, Internationalcall_Sum_Amount };
            OverViewDataTable.Rows.Add(InternationalCallsObj);


            object[] InternationalCalls_RoamOutObj = { "RoamingCall_Out", Internationalcall_RoamOut_Counter.ToString(), Internationalcall_RoamOut_Sum_Duration, Internationalcall_RoamOut_Sum_Amount };
            OverViewDataTable.Rows.Add(InternationalCalls_RoamOutObj);

            object[] InternationalCalls_RoamInObj = { "RoamingCall_In", Internationalcall_RoamIn_Counter.ToString(), Internationalcall_RoamIn_Sum_Duration, Internationalcall_RoamIn_Sum_Amount };
            OverViewDataTable.Rows.Add(InternationalCalls_RoamInObj);


            object[] SMSObj = { "SMS", SMSCounter.ToString(), SMS_Sum_Duration, SMS_Sum_Amount };
            OverViewDataTable.Rows.Add(SMSObj);

            object[] InternationalSMSObj = { "InternationalSMS", InternationalSMSCounter.ToString(), InternationalSMS_Sum_Duration, InternationalSMS_Sum_Amount };
            OverViewDataTable.Rows.Add(InternationalSMSObj);

            object[] RoamingSMSObj = { "RoamingSMS", RoamingSMSCounter.ToString(), RoamingSMS_Sum_Duration, RoamingSMS_Sum_Amount };
            OverViewDataTable.Rows.Add(RoamingSMSObj);

            object[] DataObj = { "Data", DataCounter.ToString(), Data_Sum_Duration, Data_Sum_Amount };
            OverViewDataTable.Rows.Add(DataObj);

            object[] RoamingDataObj = { "RoamingData", RoamingDataCounter.ToString(), RoamingData_Sum_Duration, RoamingData_Sum_Amount };
            OverViewDataTable.Rows.Add(RoamingDataObj);

            object[] RechargeObj = { "Recharge", RechargeCounter.ToString(), Recharge_Sum_Duration, Recharge_Sum_Amount };
            OverViewDataTable.Rows.Add(RechargeObj);

            object[] CreditTransferObj = { "Credit Transfer", CreditTransferCounter.ToString(), CreditTransfer_Sum_Duration, CreditTransfer_Sum_Amount };
            OverViewDataTable.Rows.Add(CreditTransferObj);

            object[] AdjustmentObj = { "Adjustment", AdjustmentCounter.ToString(), Adjustment_Sum_Duration, Adjustment_Sum_Amount };
            OverViewDataTable.Rows.Add(AdjustmentObj);

            object[] EventObj = { "Event", EventCounter.ToString(), Event_Sum_Duration, Event_Sum_Amount };
            OverViewDataTable.Rows.Add(EventObj);
            #endregion ---------- OverView DataTable ----------

            for (int i = 0; i < OverViewDataTable.Rows.Count; i++)
            {
                if (OverViewDataTable.Rows[i][0] == "Calls")
                {
                    //string[] Time=OverViewDataTable.Rows[i][2].ToString().Split(':');
                    //TimeSpan time=new TimeSpan(Convert.ToInt32(Time[0]),Convert.ToInt32(Time[1]),Convert.ToInt32(Time[2]))
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "VOICE-LCL").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "VOICE-LCL").Name,
                        Unit = "sec",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalSeconds)
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "InternationalCalls")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "VOICE-INT").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "VOICE-INT").Name,
                        Unit = "sec",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalSeconds)
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "RoamingCall_Out")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "VOICE-OUT-ROM").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "VOICE-OUT-ROM").Name,
                        Unit = "sec",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalSeconds)
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "RoamingCall_In")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "VOICE-IN-ROM").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "VOICE-IN-ROM").Name,
                        Unit = "sec",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalSeconds)
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "SMS")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "SMS-LCL").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "SMS-LCL").Name,
                        Unit = "sms",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "InternationalSMS")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "SMS-INT").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "SMS-INT").Name,
                        Unit = "sms",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "RoamingSMS")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "SMS-ROM").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "SMS-ROM").Name,
                        Unit = "sms",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "Data" && OverViewDataTable.Rows[i][2] != "")
                {
                    SizeType data = GetSizeType(Convert.ToDouble(OverViewDataTable.Rows[i][2]));
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "DATA").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "DATA").Name,
                        Unit = data.Type,
                        Value = data.Size
                    });
                }


                if (OverViewDataTable.Rows[i][0] == "RoamingData" && OverViewDataTable.Rows[i][2] != "")
                {
                    SizeType data = GetSizeType(Convert.ToDouble(OverViewDataTable.Rows[i][2]));
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.Name == "DATA-ROM").Name,
                        Type = planType.FirstOrDefault(p => p.Name == "DATA-ROM").Name,
                        Unit = data.Type,
                        Value = data.Size
                    });
                }



                if (OverViewDataTable.Rows[i][0] == "Recharge")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = "Recharge",
                        Type = "Recharge",
                        Unit = "dhs",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }
                if (OverViewDataTable.Rows[i][0] == "Credit Transfer")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = "CreditTransfer",
                        Type = "CreditTransfer",
                        Unit = "dhs",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }
                if (OverViewDataTable.Rows[i][0] == "Adjustment")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = "Adjustment",
                        Type = "Adjustment",
                        Unit = "Adjustment",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }
            }
            result.UsageHistorySummary = s1;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;


            return result;
        }

        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "MB", Size = 0 };
            string size = "0 Bytes";
            size = String.Format("{0:000.00}", byteCount / 1048576.0) + " MB";
            data.Size = Convert.ToDouble(String.Format("{0:000.00}", byteCount / 1048576.0));
            data.Type = "MB";
            return data;
        }

        public long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(milliseconds).TotalSeconds));
        }
    }
}