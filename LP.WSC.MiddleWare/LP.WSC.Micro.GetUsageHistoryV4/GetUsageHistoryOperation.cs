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
using LP.WSC.Core.POPlanServices;
using static LP.WSC.Core.POPlanServices.POPlanServicesDataContract;

namespace LP.WSC.Micro.GetUsageHistoryV4
{
    public class GetUsageHistoryOperation : OperationBase
    {
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string FetchDataFromNobillInMin = System.Configuration.ConfigurationManager.AppSettings["FetchDataFromNobillInMin"] ?? "60";
        private static string _planRenewalActions = System.Configuration.ConfigurationManager.AppSettings["PlanRenewalActions"];
        private static List<int> DataSocialServiceIDs = System.Configuration.ConfigurationManager.AppSettings["DataSocialServiceIDs"].Split(',').Select(int.Parse).ToList();

        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, int filterId)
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
                DateTime FromDate = user.DateTime ?? DateTime.Now;
                DateTime ToDate = DateTime.Now;
                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();
                using (POPlanServices client = new POPlanServices())
                {
                    renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
                }
                List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                    if (filterId == (int)FilterIdType.CurrentMonth && renewalHistoryList.Count >= 1)
                    {
                        FromDate = renewalHistoryList.FirstOrDefault().ActionDateTime;
                        ToDate = DateTime.Now;
                    }
                    else if (filterId == (int)FilterIdType.LastMonth && renewalHistoryList.Count >= 2)
                    {
                        FromDate = renewalHistoryList.Skip(1).FirstOrDefault().ActionDateTime;
                        ToDate = renewalHistoryList.FirstOrDefault().ActionDateTime;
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
                            FromDate = DateTime.Now.AddDays(-1);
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

        internal UsageHistorySummaryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string msisdn, out int responseCode)
        {
            responseCode = 0;
            UsageHistorySummaryResponse result = new UsageHistorySummaryResponse();
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse() { userAccountHistories = new List<NobilAccountHistory.UserAccountHistory>() };

            UserAccountHistoryRequest request = new UserAccountHistoryRequest();
            UserAccountHistoryRequest NobillRequest = new UserAccountHistoryRequest();
            msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
            request.MSISDN = msisdn;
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

            List<Plan> UsagePlan = new List<Plan>();
            List<LP.WSC.DataAccess.PlanType> planType = null;
            using (WSCEntities db = new WSCEntities())
            {
                planType = db.PlanType.ToList();
            }
            Parallel.Invoke(() =>
            {
                #region ---------LocalCalls----------

                TimeSpan call_Sum_Duration = TimeSpan.Parse("00:00:00");
                if (GetDWHData.LocalCalls.Count > 0)
                {
                    call_Sum_Duration = TimeSpan.FromMilliseconds((GetDWHData.LocalCalls).Sum(p => p.duration).Value);
                }
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                    Unit = "milliseconds",
                    Value = call_Sum_Duration.TotalMilliseconds
                });

                #endregion ---------LocalCalls----------
            }, () =>
            {
                #region ---------InternationalCalls----------

                TimeSpan Internationalcall_Sum_Duration = TimeSpan.Parse("00:00:00");
                if (GetDWHData.InitCalls.Count > 0)
                {
                    Internationalcall_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.InitCalls.Sum(p => p.duration).Value);
                }
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                    Unit = "milliseconds",
                    Value = Internationalcall_Sum_Duration.TotalMilliseconds
                });
                #endregion ---------InternationalCalls----------
            }, () =>
            {
                #region ---------RoamOutCalls----------

                TimeSpan Internationalcall_RoamOut_Sum_Duration = TimeSpan.Parse("00:00:00");
                if (GetDWHData.RoamOutCalls.Count > 0)
                {
                    foreach (GetRoamOutCalls_Result item in GetDWHData.RoamOutCalls)
                    {
                        decimal duration = item.duration ?? 0;
                        duration = (Math.Ceiling(duration / 60000)) * 60000;
                        Internationalcall_RoamOut_Sum_Duration += TimeSpan.FromMilliseconds(Convert.ToDouble(duration));
                    }
                }
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                    Unit = "milliseconds",
                    Value = Internationalcall_RoamOut_Sum_Duration.TotalMilliseconds
                });

                #endregion ---------RoamOutCalls----------
            }, () =>
            {
                #region ---------RoamInCalls----------

                TimeSpan Internationalcall_RoamIn_Sum_Duration = TimeSpan.Parse("00:00:00");
                if (GetDWHData.RoamInCalls.Count > 0)
                {
                    foreach (GetRoamInCalls_Result item in GetDWHData.RoamInCalls)
                    {
                        decimal duration = item.duration ?? 0;
                        duration = (Math.Ceiling(duration / 60000)) * 60000;
                        Internationalcall_RoamIn_Sum_Duration += TimeSpan.FromMilliseconds(Convert.ToDouble(duration));
                    }
                }
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                    Unit = "milliseconds",
                    Value = Internationalcall_RoamIn_Sum_Duration.TotalMilliseconds
                });

                #endregion ---------RoamInCalls----------
            }, () =>
            {
                #region ---------NationalSMS----------

                string SMS_Count = "0";
                if (GetDWHData.LocalSMSs.Count > 0)
                {
                    SMS_Count = GetDWHData.LocalSMSs.Count.ToString();
                    GetDWHData.RoamInCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();
                }
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                    Unit = "sms",
                    Value = Convert.ToDouble(SMS_Count)
                });

                #endregion ---------NationalSMS----------
            }, () =>
            {
                #region ---------InternationalSMS----------

                string InternationalSMS_Count = "0";
                if (GetDWHData.InitSMSs.Count > 0)
                {
                    InternationalSMS_Count = GetDWHData.InitSMSs.Count.ToString();
                }
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
                    Unit = "sms",
                    Value = Convert.ToDouble(InternationalSMS_Count)
                });

                #endregion ---------InternationalSMS----------
            }, () =>
            {
                #region ---------RoamingSMS----------

                string RoamingSMS_Count = "0";
                if (GetDWHData.RoamSMSs.Count > 0)
                {
                    RoamingSMS_Count = GetDWHData.RoamSMSs.Count.ToString();
                }
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
                    Unit = "sms",
                    Value = Convert.ToDouble(RoamingSMS_Count)
                });
                #endregion ---------RoamingSMS----------
            }, () =>
            {
                #region ---------DataUsage & SocialDataUsage----------

                long Data_Sum_Duration = 0;
                long SocialData_Sum_Duration = 0;
                if (GetDWHData.Data.Count > 0)
                {
                    Data_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => !DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
                    SocialData_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
                }
                SizeType data = GetSizeType(Convert.ToDouble(Data_Sum_Duration));
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                    Unit = data.Type,
                    Value = data.Size
                });
                SizeType SocialData = GetSizeType(Convert.ToDouble(SocialData_Sum_Duration));
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                    Unit = SocialData.Type,
                    Value = SocialData.Size
                });

                #endregion ---------DataUsage & SocialDataUsage----------
            }, () =>
            {
                #region ---------GetRoamingDataUsage----------

                long RoamingData_Sum_Duration = 0;
                if (GetDWHData.RoamData.Count > 0)
                {
                    RoamingData_Sum_Duration = long.Parse(GetDWHData.RoamData.Sum(p => p.usedquota).ToString());
                }
                SizeType RoamingData = GetSizeType(Convert.ToDouble(RoamingData_Sum_Duration));
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                    Unit = RoamingData.Type,
                    Value = RoamingData.Size
                });

                #endregion ---------GetRoamingDataUsage----------
            }, () =>
            {
                #region ---------Recharge & CreditTransfer & Adjustment----------

                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = "Recharge",
                    Type = "Recharge",
                    Unit = "dhs",
                    Value = 0
                });
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = "CreditTransfer",
                    Type = "CreditTransfer",
                    Unit = "dhs",
                    Value = 0
                });
                UsagePlan.Add(new DataContract.GetPlans.Plan()
                {
                    Name = "Adjustment",
                    Type = "Adjustment",
                    Unit = "Adjustment",
                    Value = 0
                });

                #endregion ---------Recharge & CreditTransfer & Adjustment----------
            });
                result.UsageHistorySummary = UsagePlan;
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