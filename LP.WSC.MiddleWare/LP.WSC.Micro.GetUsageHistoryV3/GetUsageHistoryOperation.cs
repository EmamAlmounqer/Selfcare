using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.GetUsageHistory;
using LP.WSC.NobillCommunicator;
using System.Threading.Tasks;

namespace LP.WSC.Micro.GetUsageHistoryV3
{
    public class GetUsageHistoryOperation : OperationBase
    {
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string FetchDataFromNobillInMin = System.Configuration.ConfigurationManager.AppSettings["FetchDataFromNobillInMin"] ?? "60";
        private static string _planSuccessRenewal = System.Configuration.ConfigurationManager.AppSettings["PlanSuccessRenewal"];
        private static string _planRenewalActions = System.Configuration.ConfigurationManager.AppSettings["PlanRenewalActions"];
        private static List<int> DataSocialServiceIDs = System.Configuration.ConfigurationManager.AppSettings["DataSocialServiceIDs"].Split(',').Select(int.Parse).ToList();

        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN,int filterId)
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

                GetUsageHistory getUsageHistoryObj = new GetUsageHistory();
                Registration user = db.Registration.FirstOrDefault(p => p.ID == regId);
                DateTime FromDate = user.DateTime??DateTime.Now;
                DateTime ToDate = DateTime.Now;
                PlanServices.ResultCode resultCode;
               List<PlanServices.RenewalHistory> renewalHistory=new List<PlanServices.RenewalHistory>();
                List<PlanServices.RenewalHistory> renewalHistoryList;
                using (PlanServices.PlanServicesClient client= new PlanServices.PlanServicesClient())
                {
                     resultCode = client.GetRenewalsHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, out renewalHistory);
                }
                List<string> planSuccessRenewalList = _planSuccessRenewal.Split(',').ToList();
                List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                {
                    renewalHistoryList = renewalHistory.Where(p => planSuccessRenewalList.Contains(p.Status) && planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.RenewalDate).ToList();
                    if (filterId == (int)FilterIdType.CurrentMonth && renewalHistoryList.Count >= 1)
                    {
                        FromDate = renewalHistoryList.FirstOrDefault().RenewalDate;
                        ToDate = DateTime.Now;
                    }
                    else if (filterId == (int)FilterIdType.LastMonth && renewalHistoryList.Count >= 2)
                    {
                        FromDate = renewalHistoryList.Skip(1).FirstOrDefault().RenewalDate;
                        ToDate = renewalHistoryList.FirstOrDefault().RenewalDate;
                    }
                    else if (filterId == (int)FilterIdType.AllTime)
                    {
                        FromDate = user.DateTime ?? DateTime.Now;
                        ToDate = DateTime.Now;
                    }
                    else
                    {
                        if (filterId == (int)FilterIdType.LastMonth)
                        {
                            FromDate =  DateTime.Now.AddDays(-1);
                            ToDate = DateTime.Now.AddDays(-1);
                        }
                        else
                        {

                            FromDate = user.DateTime ?? DateTime.Now;
                            ToDate = DateTime.Now;
                        }

                    }

                }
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
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            request.MSISDN = MSISDN;
            request.fromDate = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
            request.toDate = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);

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
                Parallel.Invoke(() =>
                {
                    GetDWHData.Data.AddRange(NobillData.Data);
                    GetDWHData.Data = GetDWHData.Data.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.InitCalls.AddRange(NobillData.InitCalls);
                    GetDWHData.InitCalls = GetDWHData.InitCalls.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.InitSMSs.AddRange(NobillData.InitSMSs);
                    GetDWHData.InitSMSs = GetDWHData.InitSMSs.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.LocalCalls.AddRange(NobillData.LocalCalls);
                    GetDWHData.LocalCalls = GetDWHData.LocalCalls.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.LocalSMSs.AddRange(NobillData.LocalSMSs);
                    GetDWHData.LocalSMSs = GetDWHData.LocalSMSs.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.RoamData.AddRange(NobillData.RoamData);
                    GetDWHData.RoamData = GetDWHData.RoamData.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.RoamInCalls.AddRange(NobillData.RoamInCalls);
                    GetDWHData.RoamInCalls = GetDWHData.RoamInCalls.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.RoamOutCalls.AddRange(NobillData.RoamOutCalls);
                    GetDWHData.RoamOutCalls = GetDWHData.RoamOutCalls.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.RoamSMSs.AddRange(NobillData.RoamSMSs);
                    GetDWHData.RoamSMSs = GetDWHData.RoamSMSs.DistinctBy(p => p.internalreferenceid).ToList();
                });
            }



            List<Plan> s1 = new List<Plan>();
            List<LP.WSC.DataAccess.PlanType> planType = null;
            using (WSCEntities db = new WSCEntities())
            {
                planType = db.PlanType.ToList();
            }
            #region ---------- Declare Summary Vars ----------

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

            int SocialDataCounter = 0;
            long SocialData_Sum_Duration = 0;
            string SocialData_Sum_Amount = "0.00";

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
                call_Sum_Duration = TimeSpan.FromMilliseconds((GetDWHData.LocalCalls).Sum(p => p.duration).Value);
                call_Sum_Amount = (GetDWHData.LocalCalls).Sum(p => Convert.ToDecimal(p.amount)).ToString();
            }

            if (GetDWHData.InitCalls.Count > 0)
            {
                Internationalcall_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.InitCalls.Sum(p => p.duration).Value);
                Internationalcall_Sum_Amount = GetDWHData.InitCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();
            }

                if (GetDWHData.RoamOutCalls.Count > 0)
            {
                foreach (GetRoamOutCalls_Result item in GetDWHData.RoamOutCalls)
                {
                    decimal duration = item.duration ?? 0;
                    duration = (Math.Ceiling(duration / 60000)) * 60000;
                    Internationalcall_RoamOut_Sum_Duration += TimeSpan.FromMilliseconds(Convert.ToDouble(duration));
                }
                Internationalcall_RoamOut_Sum_Amount = GetDWHData.RoamOutCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();
            }

            Internationalcall_RoamIn_Counter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingCall_In.ToString()).Count();
            if (Internationalcall_RoamIn_Counter > 0 || GetDWHData.RoamInCalls.Count > 0)
            {
                foreach (GetRoamInCalls_Result item in GetDWHData.RoamInCalls)
                {
                    decimal duration = item.duration ?? 0;
                    duration = (Math.Ceiling(duration / 60000))* 60000;
                    Internationalcall_RoamIn_Sum_Duration += TimeSpan.FromMilliseconds(Convert.ToDouble(duration));
                }
                Internationalcall_RoamIn_Sum_Amount = GetDWHData.RoamInCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();
            }

            if (GetDWHData.LocalSMSs.Count > 0)
            {
                SMS_Sum_Amount = GetDWHData.LocalSMSs.Count.ToString();
            }
            if (GetDWHData.InitSMSs.Count > 0)
            {
                InternationalSMS_Sum_Amount = GetDWHData.InitSMSs.Count.ToString();
            }
            if (GetDWHData.RoamSMSs.Count > 0)
            {
                RoamingSMS_Sum_Amount = GetDWHData.RoamSMSs.Count.ToString();
            }
            DataCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.data.ToString()).Count();
            if (DataCounter > 0 || GetDWHData.Data.Count > 0)
            {
                Data_Sum_Duration = long.Parse(GetDWHData.Data.Where(p=>!DataSocialServiceIDs.Contains(p.serviceid??0)).Sum(p => p.usedquota).ToString());
                // Data_Sum_Amount = GetDWHData.Data.Sum(p => Convert.ToDecimal(p.amount)).ToString();
                SocialData_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());

            }

            RoamingDataCounter = userAccountHistoryResponse.userAccountHistories.Where(x => x.eventTypeField == eEventType.RoamingData.ToString()).Count();
            if (RoamingDataCounter > 0 || GetDWHData.RoamData.Count > 0)
            {
                RoamingData_Sum_Duration = long.Parse(GetDWHData.RoamData.Sum(p => p.usedquota).ToString());
                RoamingData_Sum_Amount = GetDWHData.RoamData.Sum(p => Convert.ToDecimal(p.amount)).ToString();
            }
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

            object[] SocialDataObj = { "SocialData", SocialDataCounter.ToString(), SocialData_Sum_Duration, SocialData_Sum_Amount };
            OverViewDataTable.Rows.Add(SocialDataObj);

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
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,

                        Unit = "milliseconds",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalMilliseconds)
                    });
                }

                if ((string)OverViewDataTable.Rows[i][0] == "InternationalCalls")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                        Unit = "milliseconds",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalMilliseconds)
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "RoamingCall_Out")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                        Unit = "milliseconds",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalMilliseconds)
                    });
                }
                if (OverViewDataTable.Rows[i][0] == "RoamingCall_In")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                        Unit = "milliseconds",
                        Value = Math.Ceiling(TimeSpan.Parse(OverViewDataTable.Rows[i][2].ToString()).TotalMilliseconds)
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "SMS")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                        Unit = "sms",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "InternationalSMS")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
                        Unit = "sms",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "RoamingSMS")
                {
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
                        Unit = "sms",
                        Value = Convert.ToDouble(OverViewDataTable.Rows[i][3])
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "Data" && OverViewDataTable.Rows[i][2] != "")
                {
                    SizeType data = GetSizeType(Convert.ToDouble(OverViewDataTable.Rows[i][2]));
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                        Unit = data.Type,
                        Value = data.Size
                    });
                }

                if (OverViewDataTable.Rows[i][0] == "SocialData" && OverViewDataTable.Rows[i][2] != "")
                {
                    SizeType data = GetSizeType(Convert.ToDouble(OverViewDataTable.Rows[i][2]));
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        Unit = data.Type,
                        Value = data.Size
                    });
                }


                if (OverViewDataTable.Rows[i][0] == "RoamingData" && OverViewDataTable.Rows[i][2] != "")
                {
                    SizeType data = GetSizeType(Convert.ToDouble(OverViewDataTable.Rows[i][2]));
                    s1.Add(new DataContract.GetPlans.Plan()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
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
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }

    }
}