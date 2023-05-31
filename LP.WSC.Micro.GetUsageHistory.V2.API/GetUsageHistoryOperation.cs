using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Globalization;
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
using LP.WSC.NobillCommunicator.VMNobillAPIs;

using System.IO;
using System.Configuration;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.GetUsageHistory.V2.API
{
    public class GetUsageHistoryOperation : OperationBase
    {
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string FetchDataFromNobillInMin = System.Configuration.ConfigurationManager.AppSettings["FetchDataFromNobillInMin"] ?? "60";
        private static string _planRenewalActions = System.Configuration.ConfigurationManager.AppSettings["PlanRenewalActions"];
        private static List<int> DataSocialServiceIDs = System.Configuration.ConfigurationManager.AppSettings["DataSocialServiceIDs"].Split(',').Select(int.Parse).ToList();
        private static List<string> DataSocialCounterTypeNames = System.Configuration.ConfigurationManager.AppSettings["DataSocialCounterTypeNames"].Split(',').ToList();
        private static bool IsOMAN = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOMAN"]);
        private static bool TakeGrouped = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["TakeGrouped"]);
        private string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
        private string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");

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
            // int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                Registration user = db.Registration.FirstOrDefault(p => p.ID == number.RegId);
                DateTime FromDate = user.DateTime ?? DateTime.Now;
                DateTime ToDate = DateTime.Now;
                DateTime FromDateNew = DateTime.Now;

                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();

                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID);
                if (user.ID == FatherRegidInt || access != null)
                {
                    using (POPlanServices client = new POPlanServices())
                    {
                        renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
                    }
                    List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                        if (IsOMAN)
                        {
                            var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);

                            FromDate = firstDayOfMonth;

                            ToDate = DateTime.Now;
                        }
                        else
                        {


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
                    }
                    int response = 0;
                    Response = GetAccountHistoryByType(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

                    if (Response != null && response == 0)
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    else if (response == 1)
                        Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
                    else
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }
                return Response;
            }
        }

        internal UsageHistorySummaryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string msisdn, string planTypes, out int responseCode)
        {
            responseCode = 0;
            UsageHistorySummaryResponse result = new UsageHistorySummaryResponse();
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
                                () => NobillData = getUsageHistory.GetAccountHistoryByType(NobillRequest, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes))));
            }
            else
            {
                GetDWHData = getUsageHistory.GetDWHData(request);
            }

            #region ---------Remove Duplicate Records----------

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

            #endregion ---------Remove Duplicate Records----------

            List<UsageHistorySummary> UsagePlan = new List<UsageHistorySummary>();
            List<LP.WSC.DataAccess.PlanType> planType = null;
            using (WSCEntities db = new WSCEntities())
            {
                planType = db.PlanType.ToList();
            }
            List<Service> AvailableServices = new List<Service>();
            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode;
                AvailableServices = client.GetServices(new ServiceRequest() { MSISDN = msisdn, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Booster, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Other, eServiceChargingType.PAYG, eServiceChargingType.Promotion, eServiceChargingType.RenewableBundle, eServiceChargingType.StandaloneRenewable } }, out resultCode);
            }

            #region ---------LocalCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_LCL).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, int> GroupedLocalCalls = (GetDWHData.LocalCalls.GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                            .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new { arg1.Calls, ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle })  /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/ }).ToList()
                                                            .GroupBy(l => l.ServiceType.ChargingType)
                                                            .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => (int)Math.Ceiling((decimal)(v.Calls.duration / 1000.0 / 60))));

                if (GroupedLocalCalls.Count > 0)
                {
                    foreach (var item in GroupedLocalCalls)
                    {
                        TimeSpan call_Sum_Duration = TimeSpan.Parse("00:00:00");
                        if (GetDWHData.LocalCalls.Count > 0)
                        {
                            //call_Sum_Duration = TimeSpan.FromMilliseconds((GetDWHData.LocalCalls).Sum(p => p.duration).Value);
                            call_Sum_Duration = TimeSpan.FromMinutes(item.Value);
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                            Unit = "minutes",
                            Value = call_Sum_Duration.TotalMinutes,
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                        Unit = "minutes",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------LocalCalls----------

            #region ---------InternationalCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_INT).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {

                Dictionary<string, int> GroupedInternationalCalls = (GetDWHData.InitCalls.GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new { arg1.Calls, ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/ }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => (int)Math.Ceiling((decimal)(v.Calls.duration / 1000.0 / 60))));
                if (GroupedInternationalCalls.Count > 0)
                {
                    foreach (var item in GroupedInternationalCalls)
                    {
                        TimeSpan Internationalcall_Sum_Duration = TimeSpan.Parse("00:00:00");
                        if (GetDWHData.InitCalls.Count > 0)
                        {
                            //Internationalcall_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.InitCalls.Sum(p => p.duration).Value);
                            Internationalcall_Sum_Duration = TimeSpan.FromMinutes(item.Value);
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                            Unit = "minutes",
                            Value = Internationalcall_Sum_Duration.TotalMinutes,
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_INT).Name,
                        Unit = "minutes",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------InternationalCalls----------

            #region ---------RoamOutCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_OUT_ROM).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, int> GroupedRoamOutCalls = (GetDWHData.RoamOutCalls.GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => (int)Math.Ceiling((decimal)(v.Calls.duration / 1000.0 / 60))));
                if (GroupedRoamOutCalls.Count > 0)
                {
                    foreach (var item in GroupedRoamOutCalls)
                    {
                        TimeSpan Internationalcall_RoamOut_Sum_Duration = TimeSpan.Parse("00:00:00");
                        if (GetDWHData.RoamOutCalls.Count > 0)
                        {
                            //foreach (GetRoamOutCalls_Result item in GetDWHData.RoamOutCalls)
                            //{
                            var duration = (decimal)Math.Ceiling((decimal)(item.Value / 1000.0 / 60));
                            Internationalcall_RoamOut_Sum_Duration += TimeSpan.FromMinutes(Convert.ToDouble(duration));
                            //}
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                            Unit = "minutes",
                            Value = Internationalcall_RoamOut_Sum_Duration.TotalMinutes,
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_OUT_ROM).Name,
                        Unit = "minutes",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------RoamOutCalls----------

            #region ---------RoamInCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_IN_ROM).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, int> GroupedRoamInCalls = (GetDWHData.RoamInCalls.GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => (int)Math.Ceiling((decimal)(v.Calls.duration / 1000.0 / 60))));

                if (GroupedRoamInCalls.Count > 0)
                {
                    foreach (var item in GroupedRoamInCalls)
                    {
                        TimeSpan Internationalcall_RoamIn_Sum_Duration = TimeSpan.Parse("00:00:00");
                        if (GetDWHData.RoamInCalls.Count > 0)
                        {
                            //foreach (GetRoamInCalls_Result item in GetDWHData.RoamInCalls)
                            //{
                            var duration = (decimal)Math.Ceiling((decimal)(item.Value / 1000.0 / 60));
                            Internationalcall_RoamIn_Sum_Duration += TimeSpan.FromMinutes(Convert.ToDouble(duration));
                            //}
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                            Unit = "minutes",
                            Value = Internationalcall_RoamIn_Sum_Duration.TotalMinutes,
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_IN_ROM).Name,
                        Unit = "minutes",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------RoamInCalls----------



            #region ---------NationalSMS----------

            if (planTypes == ((int)Core.Utilites.PlanType.SMS_LCL).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                GetDWHData.LocalSMSs = GetDWHData.LocalSMSs.Where(p => p.localtimestamp.Value.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();
                int SMSCount = 0;
                Dictionary<string, decimal> GroupedLocalSMS = (GetDWHData.LocalSMSs.GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new { arg1.Calls, ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/ }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.amount).Value);
                if (GroupedLocalSMS.Count > 0)
                {
                    foreach (var item in GroupedLocalSMS)
                    {
                        TimeSpan Internationalcall_Sum_Duration = TimeSpan.Parse("00:00:00");
                        if (GetDWHData.LocalSMSs.Count > 0)
                        {
                            //Internationalcall_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.InitCalls.Sum(p => p.duration).Value);
                            Internationalcall_Sum_Duration = TimeSpan.FromMilliseconds(Convert.ToDouble(item.Value));
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                            Unit = "milliseconds",
                            Value = Internationalcall_Sum_Duration.TotalMilliseconds,
                            Source = item.Key,
                            Count = GetDWHData.LocalSMSs.Sum(x => x.SMS) == 0 ? GetDWHData.LocalSMSs.Count() : GetDWHData.LocalSMSs.Sum(x => x.SMS)
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
                        Unit = "sms",
                        Value = 0,
                        Source = ""
                    });
                }
            }


            #endregion ---------NationalSMS----------

            #region ---------InternationalSMS----------
            if (planTypes == ((int)Core.Utilites.PlanType.SMS_INT).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                string InternationalSMS_Count = "0";
                if (GetDWHData.InitSMSs.Count > 0)
                {
                    InternationalSMS_Count = GetDWHData.InitSMSs.Count.ToString();
                }
                UsagePlan.Add(new UsageHistorySummary()
                {
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
                    Unit = "sms",
                    Value = GetDWHData.InitSMSs.Sum(x => x.SMS) == 0 ? GetDWHData.InitSMSs.Count() : GetDWHData.InitSMSs.Sum(x => x.SMS)
                });
            }
            #endregion ---------InternationalSMS----------

            #region ---------RoamingSMS----------

            //string RoamingSMS_Count = "0";
            //if (GetDWHData.RoamSMSs.Count > 0)
            //{
            //    RoamingSMS_Count = GetDWHData.RoamSMSs.Count.ToString();
            //}
            //UsagePlan.Add(new UsageHistorySummary()
            //{
            //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
            //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
            //    Unit = "sms",
            //    Value = Convert.ToDouble(RoamingSMS_Count)
            //});
            #endregion ---------RoamingSMS----------

            #region ---------DataUsage & SocialDataUsage----------

            if (planTypes == ((int)Core.Utilites.PlanType.DATA).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, long> GroupedData = (GetDWHData.Data.Where(p => !DataSocialCounterTypeNames.Contains(p.countertypename ?? "")).GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.usedquota).Value);

                if (GroupedData.Count > 0)
                {
                    foreach (var item in GroupedData)
                    {

                        long Data_Sum_Duration = 0;
                        //long SocialData_Sum_Duration = 0;
                        if (GetDWHData.Data.Count > 0)
                        {
                            Data_Sum_Duration = long.Parse(item.Value.ToString());
                            //    SocialData_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
                        }
                        SizeType data = GetSizeType(Convert.ToDouble(Data_Sum_Duration));
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                            Unit = data.Type,
                            Value = data.Size,
                            Source = item.Key
                        });
                        //SizeType SocialData = GetSizeType(Convert.ToDouble(SocialData_Sum_Duration));
                        //UsagePlan.Add(new UsageHistorySummary()
                        //{
                        //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        //    Unit = SocialData.Type,
                        //    Value = SocialData.Size
                        //});
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                        Unit = "GB",
                        Value = 0,
                        Source = ""
                    });
                }
            }

            if (planTypes == ((int)Core.Utilites.PlanType.DATA_SOCIAL).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, long> GroupedData = (GetDWHData.Data.Where(p => DataSocialCounterTypeNames.Contains(p.countertypename ?? "")).GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.usedquota).Value);

                if (GroupedData.Count > 0)
                {
                    foreach (var item in GroupedData)
                    {

                        long Data_Sum_Duration = 0;
                        //long SocialData_Sum_Duration = 0;
                        if (GetDWHData.Data.Count > 0)
                        {
                            Data_Sum_Duration = long.Parse(item.Value.ToString());
                            //    SocialData_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
                        }
                        SizeType data = GetSizeType(Convert.ToDouble(Data_Sum_Duration));
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                            Unit = data.Type,
                            Value = data.Size,
                            Source = item.Key
                        });
                        //SizeType SocialData = GetSizeType(Convert.ToDouble(SocialData_Sum_Duration));
                        //UsagePlan.Add(new UsageHistorySummary()
                        //{
                        //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        //    Unit = SocialData.Type,
                        //    Value = SocialData.Size
                        //});
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                        Unit = "MB",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------DataUsage & SocialDataUsage----------

            #region ---------GetRoamingDataUsage----------
            if (planTypes == Core.Utilites.PlanType.DATA_ROM.ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, long> GroupedRoamingData = (GetDWHData.RoamData.GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c == null ? (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) : (TakeGrouped && arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.usedquota).Value);
                if (GroupedRoamingData.Count > 0)
                {
                    foreach (var item in GroupedRoamingData)
                    {
                        long RoamingData_Sum_Duration = 0;
                        if (GetDWHData.RoamData.Count > 0)
                        {
                            RoamingData_Sum_Duration = long.Parse(item.Value.ToString());
                        }
                        SizeType RoamingData = GetSizeType(Convert.ToDouble(RoamingData_Sum_Duration));
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                            Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                            Unit = RoamingData.Type,
                            Value = RoamingData.Size,
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                        Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                        Unit = "MB",
                        Value = 0,
                        Source = ""
                    });
                }
                #endregion ---------GetRoamingDataUsage----------

                #region ---------Recharge & CreditTransfer & Adjustment----------

                //UsagePlan.Add(new UsageHistorySummary()
                //{
                //    Name = "Recharge",
                //    Type = "Recharge",
                //    Unit = "dhs",
                //    Value = 0
                //});
                //UsagePlan.Add(new UsageHistorySummary()
                //{
                //    Name = "CreditTransfer",
                //    Type = "CreditTransfer",
                //    Unit = "dhs",
                //    Value = 0
                //});
                //UsagePlan.Add(new UsageHistorySummary()
                //{
                //    Name = "Adjustment",
                //    Type = "Adjustment",
                //    Unit = "Adjustment",
                //    Value = 0
                //});

                #endregion ---------Recharge & CreditTransfer & Adjustment----------
            }
            result.UsageHistorySummary = UsagePlan;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return result;
        }

        public UsageHistorySummaryResponse GetPAYGUsageHistorySummary(string planTypes, string MSISDN, DateTime dateFrom, DateTime dateTo)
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
            // int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                Registration user = db.Registration.FirstOrDefault(p => p.ID == number.RegId);
                //DateTime FromDate = user.DateTime ?? DateTime.Now;
                //DateTime ToDate = DateTime.Now;
                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();
                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID && x.AccessTypeID == 1);
                if (user.ID == FatherRegidInt || access != null)
                {
                    using (POPlanServices client = new POPlanServices())
                    {
                        renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
                    }
                    List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                        //if (filterId == (int)FilterIdType.CurrentMonth && renewalHistoryList.Count >= 1)
                        //{
                        //    FromDate = renewalHistoryList.FirstOrDefault().ActionDateTime;
                        //    ToDate = DateTime.Now;
                        //}
                        //else if (filterId == (int)FilterIdType.LastMonth && renewalHistoryList.Count >= 2)
                        //{
                        //    FromDate = renewalHistoryList.Skip(1).FirstOrDefault().ActionDateTime;
                        //    ToDate = renewalHistoryList.FirstOrDefault().ActionDateTime;
                        //}

                        //else if (filterId == (int)FilterIdType.AllTime)
                        //{
                        //    FromDate = user.DateTime ?? DateTime.Now;
                        //    ToDate = DateTime.Now;
                        //}
                        //else
                        //{
                        //    if (filterId == (int)FilterIdType.LastMonth)
                        //    {
                        //        FromDate = DateTime.Now.AddDays(-1);
                        //        ToDate = DateTime.Now.AddDays(-1);
                        //    }
                        //    else
                        //    {
                        //        FromDate = user.DateTime ?? DateTime.Now;
                        //        ToDate = DateTime.Now;
                        //    }
                        //}
                    }
                    int response = 0;
                    Response = GetPAYGAccountHistoryByType(dateFrom.ToString(DATE_TIME_FORMAT), dateTo.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

                    if (Response != null && response == 0)
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    else if (response == 1)
                        Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
                    else
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }
                return Response;
            }
        }

        internal UsageHistorySummaryResponse GetPAYGAccountHistoryByType(string fromDate, string toDate, string eventType, string msisdn, string planTypes, out int responseCode)
        {
            responseCode = 0;
            UsageHistorySummaryResponse result = new UsageHistorySummaryResponse();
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
                                () => NobillData = getUsageHistory.GetAccountHistoryByType(NobillRequest, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes))));
            }
            else
            {
                GetDWHData = getUsageHistory.GetDWHData(request);
            }

            #region ---------Remove Duplicate Records----------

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

            #endregion ---------Remove Duplicate Records----------

            List<UsageHistorySummary> UsagePlan = new List<UsageHistorySummary>();
            List<LP.WSC.DataAccess.PlanType> planType = null;
            using (WSCEntities db = new WSCEntities())
            {
                planType = db.PlanType.ToList();
            }
            List<Service> AvailableServices = new List<Service>();
            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode;
                AvailableServices = client.GetServices(new ServiceRequest() { MSISDN = msisdn, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Booster, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Other, eServiceChargingType.PAYG, eServiceChargingType.Promotion, eServiceChargingType.RenewableBundle, eServiceChargingType.StandaloneRenewable } }, out resultCode);
            }

            #region ---------LocalCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_LCL).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, decimal> GroupedLocalCalls = (GetDWHData.LocalCalls.Where(c => c.countertypename == "PAYG").ToList().GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                            .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new { arg1.Calls, ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle })  /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/ }).ToList()
                                                            .GroupBy(l => l.ServiceType.ChargingType)
                                                            .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.amount).Value);

                if (GroupedLocalCalls.Count > 0)
                {
                    foreach (var item in GroupedLocalCalls)
                    {
                        decimal call_Sum_Duration = 0;//TimeSpan.Parse("00:00:00");
                        if (GetDWHData.LocalCalls.Count > 0)
                        {
                            //call_Sum_Duration = TimeSpan.FromMilliseconds((GetDWHData.LocalCalls).Sum(p => p.duration).Value);
                            call_Sum_Duration = item.Value;//TimeSpan.FromMilliseconds(item.Value);
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_LCL).Name,
                            Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_LCL).Name,
                            Unit = "milliseconds",
                            Value = double.Parse(call_Sum_Duration.ToString()),
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_LCL).Name,
                        Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_LCL).Name,
                        Unit = "milliseconds",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------LocalCalls----------

            #region ---------InternationalCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_INT).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {

                Dictionary<string, decimal> GroupedInternationalCalls = (GetDWHData.InitCalls.Where(c => c.countertypename == "PAYG").ToList().GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new { arg1.Calls, ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/ }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.amount).Value);
                if (GroupedInternationalCalls.Count > 0)
                {
                    foreach (var item in GroupedInternationalCalls)
                    {
                        decimal Internationalcall_Sum_Duration = 0 /*= TimeSpan.Parse("00:00:00")*/;
                        if (GetDWHData.InitCalls.Count > 0)
                        {
                            //Internationalcall_Sum_Duration = TimeSpan.FromMilliseconds(GetDWHData.InitCalls.Sum(p => p.duration).Value);
                            Internationalcall_Sum_Duration = item.Value;
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_INT).Name,
                            Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_INT).Name,
                            Unit = "milliseconds",
                            Value = double.Parse(Internationalcall_Sum_Duration.ToString()),
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_INT).Name,
                        Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_INT).Name,
                        Unit = "milliseconds",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------InternationalCalls----------

            #region ---------RoamOutCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_OUT_ROM).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, decimal> GroupedRoamOutCalls = (GetDWHData.RoamOutCalls.Where(c => c.countertypename == "PAYG").ToList().GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.amount).Value);
                if (GroupedRoamOutCalls.Count > 0)
                {
                    foreach (var item in GroupedRoamOutCalls)
                    {
                        decimal Internationalcall_RoamOut_Sum_Duration = 0;// TimeSpan.Parse("00:00:00");
                        if (GetDWHData.RoamOutCalls.Count > 0)
                        {
                            //foreach (GetRoamOutCalls_Result item in GetDWHData.RoamOutCalls)
                            //{
                            //decimal duration = item.Value;
                            //duration = (Math.Ceiling(duration / 60000)) * 60000;
                            Internationalcall_RoamOut_Sum_Duration += item.Value;
                            //}
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_IN_ROM).Name,
                            Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_IN_ROM).Name,
                            Unit = "milliseconds",
                            Value = double.Parse(Internationalcall_RoamOut_Sum_Duration.ToString()),
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_OUT_ROM).Name,
                        Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_OUT_ROM).Name,
                        Unit = "milliseconds",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------RoamOutCalls----------

            #region ---------RoamInCalls----------

            if (planTypes == ((int)Core.Utilites.PlanType.VOICE_IN_ROM).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, decimal> GroupedRoamInCalls = (GetDWHData.RoamInCalls.Where(c => c.countertypename == "PAYG").ToList().GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.amount).Value);

                if (GroupedRoamInCalls.Count > 0)
                {
                    foreach (var item in GroupedRoamInCalls)
                    {
                        TimeSpan Internationalcall_RoamIn_Sum_Duration = TimeSpan.Parse("00:00:00");
                        if (GetDWHData.RoamInCalls.Count > 0)
                        {
                            //foreach (GetRoamInCalls_Result item in GetDWHData.RoamInCalls)
                            //{
                            decimal duration = item.Value /*?? 0*/;
                            duration = (Math.Ceiling(duration / 60000)) * 60000;
                            Internationalcall_RoamIn_Sum_Duration += TimeSpan.FromMilliseconds(Convert.ToDouble(duration));
                            //}
                        }
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_IN_ROM).Name,
                            Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_IN_ROM).Name,
                            Unit = "milliseconds",
                            Value = Internationalcall_RoamIn_Sum_Duration.TotalMilliseconds,
                            Source = item.Key
                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_IN_ROM).Name,
                        Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_VOICE_IN_ROM).Name,
                        Unit = "milliseconds",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------RoamInCalls----------

            #region ---------NationalSMS----------

            //string SMS_Count = "0";
            //if (GetDWHData.LocalSMSs.Count > 0)
            //{
            //    SMS_Count = GetDWHData.LocalSMSs.Count.ToString();
            //    GetDWHData.RoamInCalls.Sum(p => Convert.ToDecimal(p.amount)).ToString();
            //}
            //UsagePlan.Add(new UsageHistorySummary()
            //{
            //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
            //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_LCL).Name,
            //    Unit = "sms",
            //    Value = Convert.ToDouble(SMS_Count)
            //});

            #endregion ---------NationalSMS----------

            #region ---------InternationalSMS----------

            //string InternationalSMS_Count = "0";
            //if (GetDWHData.InitSMSs.Count > 0)
            //{
            //    InternationalSMS_Count = GetDWHData.InitSMSs.Count.ToString();
            //}
            //UsagePlan.Add(new UsageHistorySummary()
            //{
            //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
            //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_INT).Name,
            //    Unit = "sms",
            //    Value = Convert.ToDouble(InternationalSMS_Count)
            //});

            #endregion ---------InternationalSMS----------

            #region ---------RoamingSMS----------

            //string RoamingSMS_Count = "0";
            //if (GetDWHData.RoamSMSs.Count > 0)
            //{
            //    RoamingSMS_Count = GetDWHData.RoamSMSs.Count.ToString();
            //}
            //UsagePlan.Add(new UsageHistorySummary()
            //{
            //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
            //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.SMS_ROM).Name,
            //    Unit = "sms",
            //    Value = Convert.ToDouble(RoamingSMS_Count)
            //});
            #endregion ---------RoamingSMS----------

            #region ---------DataUsage & SocialDataUsage----------
            if (planTypes == ((int)Core.Utilites.PlanType.DATA).ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, decimal> GroupedData = (GetDWHData.Data.Where(c => c.countertypename == "PAYG").ToList().GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" && TakeGrouped ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.amount).Value);

                if (GroupedData.Count > 0)
                {
                    foreach (var item in GroupedData)
                    {

                        decimal Data_Sum_Amount = 0;
                        //long SocialData_Sum_Duration = 0;
                        if (GetDWHData.Data.Count > 0)
                        {
                            Data_Sum_Amount = decimal.Parse(item.Value.ToString());
                            //    SocialData_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
                        }
                        //SizeType data = GetSizeType(Convert.ToDouble(Data_Sum_Duration));
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA).Name,
                            Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA).Name,
                            // Unit = data.Type,
                            Value = double.Parse(Data_Sum_Amount.ToString()),
                            Source = item.Key
                        });
                        //SizeType SocialData = GetSizeType(Convert.ToDouble(SocialData_Sum_Duration));
                        //UsagePlan.Add(new UsageHistorySummary()
                        //{
                        //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                        //    Unit = SocialData.Type,
                        //    Value = SocialData.Size
                        //});
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA).Name,
                        Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA).Name,
                        Unit = "MB",
                        Value = 0,
                        Source = ""
                    });
                }
            }
            #endregion ---------DataUsage & SocialDataUsage----------

            #region ---------GetRoamingDataUsage----------
            if (planTypes == Core.Utilites.PlanType.DATA_ROM.ToString() || string.IsNullOrWhiteSpace(planTypes))
            {
                Dictionary<string, decimal> GroupedRoamingData = (GetDWHData.RoamData.Where(c => c.countertypename == "PAYG").ToList().GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types }))
                                                        .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                        {
                                                            arg1.Calls,
                                                            ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                        }).ToList()
                                                        .GroupBy(l => l.ServiceType.ChargingType)
                                                        .ToDictionary(g => Enum.GetName(typeof(eServiceChargingType), g.Key), g => g.Sum(v => v.Calls.amount).Value);
                if (GroupedRoamingData.Count > 0)
                {
                    foreach (var item in GroupedRoamingData)
                    {
                        decimal RoamingData_Sum_Amount = 0;
                        if (GetDWHData.RoamData.Count > 0)
                        {
                            RoamingData_Sum_Amount = decimal.Parse(item.Value.ToString());
                        }
                        //SizeType RoamingData = GetSizeType(Convert.ToDouble(RoamingData_Sum_Amount));
                        UsagePlan.Add(new UsageHistorySummary()
                        {
                            Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA_ROM).Name,
                            Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA_ROM).Name,
                            //Unit = RoamingData.Type,
                            Value = double.Parse(RoamingData_Sum_Amount.ToString()),
                            Source = item.Key

                        });
                    }
                }
                else
                {
                    UsagePlan.Add(new UsageHistorySummary()
                    {
                        Name = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA_ROM).Name,
                        Type = "PAYG_" + planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PAYGPlanType.PAYG_DATA_ROM).Name,
                        Unit = "MB",
                        Value = 0,
                        Source = ""
                    });
                }
                #endregion ---------GetRoamingDataUsage----------

                #region ---------Recharge & CreditTransfer & Adjustment----------

                //UsagePlan.Add(new UsageHistorySummary()
                //{
                //    Name = "Recharge",
                //    Type = "Recharge",
                //    Unit = "dhs",
                //    Value = 0
                //});
                //UsagePlan.Add(new UsageHistorySummary()
                //{
                //    Name = "CreditTransfer",
                //    Type = "CreditTransfer",
                //    Unit = "dhs",
                //    Value = 0
                //});
                //UsagePlan.Add(new UsageHistorySummary()
                //{
                //    Name = "Adjustment",
                //    Type = "Adjustment",
                //    Unit = "Adjustment",
                //    Value = 0
                //});

                #endregion ---------Recharge & CreditTransfer & Adjustment----------
            }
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

        public UsageHistoryDetailsResponse GetUsageHistoryDetails(string planTypes, string MSISDN, int filterId, string Brand = "Virgin")
        {
            DateTime UserActivationDateTime = DateTime.Now;
            UsageHistoryDetailsResponse Response = new UsageHistoryDetailsResponse();
            string Email = string.Empty;
            //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{
            //    Email = ClientContext.Instance["Email"].Trim();
            //}
            //else
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return Response;
            //}
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);

            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                //---------------------------------------------------------Get the Activation data from the Activation instead of reservation time in SC-------------------------------------------
                SubscribtionData subscribtionDetails = null;
                int result = NobillCustomerDetails.GetSubscribtionData(number.BookedNumber, out subscribtionDetails);

                //if (result == 0)
                //{
                //    string accountNumber = subscribtionDetails.account_number;
                //    Micro.GetUsageHistory.API.ActivationServices.ActivationServiceClient Client = new Micro.GetUsageHistory.API.ActivationServices.ActivationServiceClient();
                //    try
                //    {
                //        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                //        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");

                //        Client.ClientCredentials.UserName.UserName = _activationUsername;
                //        Client.ClientCredentials.UserName.Password = _activationPassword;

                //        UserActivationDateTime = Convert.ToDateTime(Client.GetActivationDateByAccountNo(accountNumber));
                //        //-------------------------------------------------- Get The Change Owner Date if it exist -----------------------
                //        ChangeOwnerHistory ChangeOwnerHistoryDetails = db.ChangeOwnerHistory.FirstOrDefault(x => x.MSISDN == MSISDN);
                //        if (ChangeOwnerHistoryDetails != null)
                //        {
                //            if (ChangeOwnerHistoryDetails.CreationDate != null && UserActivationDateTime <= ChangeOwnerHistoryDetails.CreationDate)
                //            {
                //                UserActivationDateTime = ChangeOwnerHistoryDetails.CreationDate ?? DateTime.Now;
                //            }
                //        }
                //        //------------------------------------------------------------------------------------------------------------------------
                //    }
                //    catch
                //    {
                //        LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + number.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + number.BookedNumber);
                //        Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //        return Response;
                //    }
                //}
                //else
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + number.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                //    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    return Response;
                //}

                //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
                Registration user = db.Registration.FirstOrDefault(p => p.ID == number.RegId);
                DateTime FromDate = UserActivationDateTime;
                DateTime ToDate = DateTime.Now;
                DateTime FromDateNew = DateTime.Now;
                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();
                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                //int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                //var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID && x.AccessTypeID == 1);
                //if (user.ID == FatherRegidInt || access != null)
                //{
                //using (POPlanServices client = new POPlanServices())
                //{
                //    renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
                //}
                List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                //if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                //{
                renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                if (filterId == (int)FilterIdType.CurrentMonth /*&& renewalHistoryList.Count >= 1*/)
                {
                    if (IsOMAN || Brand.ToLower() == "friendi")
                    {
                        var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);

                        //FromDate = firstDayOfMonth;
                        FromDate = ToDate.AddDays(-30);
                        ToDate = DateTime.Now;
                    }
                    else
                    {
                        ToDate = DateTime.Now;
                        var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
                        FromDate = firstDayOfMonth;
                    }



                }
                else if (filterId == (int)FilterIdType.LastMonth /*&& renewalHistoryList.Count >= 2*/)
                {
                    var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
                    FromDate = firstDayOfMonth.AddMonths(-1);
                    var lastDayOfMonth = FromDate.AddMonths(1).AddDays(-1);
                    ToDate = lastDayOfMonth;
                }
                else if (filterId == (int)FilterIdType.AllTime)
                {
                    FromDate = UserActivationDateTime;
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
                        FromDate = UserActivationDateTime;
                        ToDate = DateTime.Now;
                    }
                }
                //}
                int response = 0;
                Response = GetAccountHistoryByType_Details(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

                if (Response != null && response == 0)
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (response == 1)
                    Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
                else
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                //}
                //else
                //{
                //    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                //}
                return Response;
            }
        }

        //public UsageDailyDetails_Response GetUsageDailyDetails(string planTypes, string MSISDN, int filterId)
        //{
        //    UsageDailyDetails_Response Response = new UsageDailyDetails_Response();
        //    string Email = string.Empty;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        Email = ClientContext.Instance["Email"].Trim();
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return Response;
        //    }
        //    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    // int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
        //        if (number == null)
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //            return Response;
        //        }
        //        Registration user = db.Registration.FirstOrDefault(p => p.ID == number.RegId);
        //        DateTime FromDate = user.DateTime ?? DateTime.Now;
        //        DateTime ToDate = DateTime.Now;
        //        ResultCode resultCode = new ResultCode();
        //        List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();
        //        string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
        //        string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
        //        int FatherRegidInt = int.Parse(FatherRegid);
        //        var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID);
        //        if (user.ID == FatherRegidInt || access != null)
        //        {
        //            using (POPlanServices client = new POPlanServices())
        //            {
        //                renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
        //            }
        //            List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
        //            if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
        //            {
        //                renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
        //                if (filterId == (int)FilterIdType.CurrentMonth && renewalHistoryList.Count >= 1)
        //                {
        //                    FromDate = renewalHistoryList.FirstOrDefault().ActionDateTime;
        //                    ToDate = DateTime.Now;
        //                }
        //                else if (filterId == (int)FilterIdType.LastMonth && renewalHistoryList.Count >= 2)
        //                {

        //                    FromDate = renewalHistoryList.Skip(1).FirstOrDefault().ActionDateTime;
        //                    ToDate = renewalHistoryList.FirstOrDefault().ActionDateTime;
        //                }
        //                //else if (filterId == (int)FilterIdType.LastHalfHour)
        //                //{
        //                //    UsageHistoryDetailsResponse result = new UsageHistoryDetailsResponse();
        //                //    UserAccountHistoryRequest request = new UserAccountHistoryRequest();
        //                //    UserAccountHistoryRequest NobillRequest = new UserAccountHistoryRequest();
        //                //    GetUsageHistory getUsageHistory = new GetUsageHistory();
        //                //    History NobillData = null;
        //                //    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //                //    request.MSISDN = MSISDN;
        //                //    NobillRequest.MSISDN = request.MSISDN;
        //                //    DateTime varTime = DateTime.Now.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
        //                //    if (varTime < DateTime.Now)
        //                //    {

        //                //        NobillRequest.fromDate = DateTime.Now.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
        //                //        NobillRequest.toDate = DateTime.Now;
        //                //        NobillData = getUsageHistory.GetAccountHistoryByType(NobillRequest, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes)));
        //                //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                //        return Response;
        //                //    }

        //                //}

        //                else if (filterId == (int)FilterIdType.AllTime)
        //                {
        //                    FromDate = user.DateTime ?? DateTime.Now;
        //                    ToDate = DateTime.Now;
        //                }

        //                else
        //                {
        //                    if (filterId == (int)FilterIdType.LastMonth)
        //                    {
        //                        FromDate = DateTime.Now.AddDays(-1);
        //                        ToDate = DateTime.Now.AddDays(-1);
        //                    }
        //                    else
        //                    {
        //                        FromDate = user.DateTime ?? DateTime.Now;
        //                        ToDate = DateTime.Now;
        //                    }
        //                }
        //            }
        //            int response = 0;
        //            Response = GetAccountHistoryByType_DailyDetails(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

        //            if (Response != null && response == 0)
        //                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            else if (response == 1)
        //                Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
        //            else
        //                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //        }
        //        else
        //        {
        //            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //        }
        //        return Response;
        //    }
        //}

        internal UsageHistoryDetailsResponse GetAccountHistoryByType_Details(string fromDate, string toDate, string eventType, string msisdn, string planTypes, out int responseCode)
        {

            int Id = 0;
            responseCode = 0;
            UsageHistoryDetailsResponse result = new UsageHistoryDetailsResponse();
            UserAccountHistoryRequest request = new UserAccountHistoryRequest();
            UserAccountHistoryRequest NobillRequest = new UserAccountHistoryRequest();
            msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
            request.MSISDN = msisdn;
            request.fromDate = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
            request.toDate = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);

            eEventType eventtype = ((eEventType)Enum.Parse(typeof(eEventType), eventType.ToLower()));  // Convert from string to Enum
            request.eventType = eventtype;
            GetUsageHistory getUsageHistory = new GetUsageHistory();
            History_Details GetDWHData = new History_Details();
            History_Details NobillData = null;

            DateTime varTime = DateTime.Now.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
            if (varTime < request.toDate)
            {
                NobillRequest.MSISDN = request.MSISDN;
                NobillRequest.fromDate = request.toDate.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
                NobillRequest.toDate = request.toDate;
                Parallel.Invoke(() => GetDWHData = getUsageHistory.GetDWHData_Details(request, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes))),
                                () => NobillData = getUsageHistory.GetAccountHistoryDetailsByType(NobillRequest, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes))));
            }
            else
            {
                GetDWHData = getUsageHistory.GetDWHData_Details(request, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes)));
            }


            #region ---------Remove Duplicate Records----------
            if (NobillData != null)
            {
                Parallel.Invoke(() =>
                {
                    GetDWHData.Data.AddRange(NobillData.Data);
                    GetDWHData.Data = GetDWHData.Data.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.RoamData.AddRange(NobillData.RoamData);
                    GetDWHData.RoamData = GetDWHData.RoamData.DistinctBy(p => p.internalreferenceid).ToList();
                },
                //() =>
                //{
                //    GetDWHData.RoamData.AddRange(NobillData.RoamData);
                //    GetDWHData.RoamData = GetDWHData.RoamData.DistinctBy(p => p.internalreferenceid).ToList();
                //},
                () =>
                {
                    GetDWHData.CallsHistory.AddRange(NobillData.CallsHistory);
                    GetDWHData.CallsHistory = GetDWHData.CallsHistory.DistinctBy(p => p.internalreferenceid).ToList();
                },
                () =>
                {
                    GetDWHData.SMSHistory.AddRange(NobillData.SMSHistory);
                    GetDWHData.SMSHistory = GetDWHData.SMSHistory.DistinctBy(p => p.internalreferenceid).ToList();
                });
            }
            GetDWHData.Data = GetDWHData.Data.Where(p => p.localtimestamp.Value.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();
            GetDWHData.RoamData = GetDWHData.RoamData.Where(p => p.localtimestamp.Value.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();
            GetDWHData.CallsHistory = GetDWHData.CallsHistory.Where(p => p.localtimestamp.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();
            GetDWHData.SMSHistory = GetDWHData.SMSHistory.Where(p => p.localtimestamp.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();

            #endregion ---------Remove Duplicate Records----------

            List<Service> AvailableServices = new List<Service>();
            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode;
                AvailableServices = client.GetServices(new ServiceRequest() { MSISDN = msisdn, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Booster, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Other, eServiceChargingType.PAYG, eServiceChargingType.Promotion, eServiceChargingType.RenewableBundle, eServiceChargingType.StandaloneRenewable } }, out resultCode);
            }

            List<Calls_Details> Calls_UsagePlan = new List<Calls_Details>();
            List<Calls_INT_Details> INTCalls_UsagePlan = new List<Calls_INT_Details>();
            List<Data_Details> Data_UsagePlan = new List<Data_Details>();
            List<SMS_Details> SMS_UsagePlan = new List<SMS_Details>();
            List<SMS_INT_Details> SMS_INT_Details = new List<SMS_INT_Details>();
            List<LP.WSC.DataAccess.PlanType> planType = null;
            using (WSCEntities db = new WSCEntities())
            {
                planType = db.PlanType.ToList();
            }

            #region ---------Calls History----------

            foreach (GetCallHistory_Result call in GetDWHData.CallsHistory)
            {
                if (call.duration > 0 && (call.CallZone == 1 || call.CallZone == 0 || call.CallZone == null) && call.ano.StartsWith(COUNTRY_CODE))
                {
                    Calls_UsagePlan.Add(new Calls_Details()
                    {
                        //Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                        //Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                        Id = Id + 1,
                        Unit = "milliseconds",
                        Duration = TimeSpan.FromMilliseconds(call.duration).TotalMilliseconds,
                        Timestamp = call.localtimestamp.ToWSCFormat(),
                        TrafficRecordType = call.calltype == 0 ? "OutBound" : "InBound",
                        Destination = call.ano,
                        Cost = call.amount,
                        Source = Enum.GetName(typeof(eServiceChargingType), call.countertypename == "PAYG" ? eServiceChargingType.PAYG : ((AvailableServices.Where(s => s.CounterTypeName == call.countertypename).FirstOrDefault()) != null ? (AvailableServices.Where(s => s.CounterTypeName == call.countertypename).FirstOrDefault().ChargingType) : eServiceChargingType.RenewableBundle)),
                        SourceChannel = "OTHER"



                    });
                    Id = Id + 1;
                }
            }

            #endregion ---------Calls History----------

            #region ---------Calls History----------

            foreach (GetCallHistory_Result call in GetDWHData.CallsHistory)
            {
                if (call.duration > 0 && (call.CallZone == 2 || call.CallZone == 0 || call.CallZone == null) && !call.ano.StartsWith(COUNTRY_CODE))
                {
                    INTCalls_UsagePlan.Add(new Calls_INT_Details()
                    {
                        //Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                        //Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.VOICE_LCL).Name,
                        Id = Id + 1,
                        Unit = "milliseconds",
                        Duration = TimeSpan.FromMilliseconds(call.duration).TotalMilliseconds,
                        Timestamp = call.localtimestamp.ToWSCFormat(),
                        TrafficRecordType = call.calltype == 0 ? "OutBound" : "InBound",
                        Destination = call.ano,
                        Cost = call.amount,
                        Source = Enum.GetName(typeof(eServiceChargingType), call.countertypename == "PAYG" ? eServiceChargingType.PAYG : ((AvailableServices.Where(s => s.CounterTypeName == call.countertypename).FirstOrDefault()) != null ? (AvailableServices.Where(s => s.CounterTypeName == call.countertypename).FirstOrDefault().ChargingType) : eServiceChargingType.RenewableBundle)),
                        SourceChannel = "OTHER"



                    });
                    Id = Id + 1;
                }
            }

            #endregion ---------Calls History----------

            #region ---------SMS----------

            foreach (GetSMSHistory_Result SMS in GetDWHData.SMSHistory)
            {
                if (SMS.ano.StartsWith(COUNTRY_CODE))
                {
                    SMS_UsagePlan.Add(new SMS_Details()
                    {
                        Id = Id + 1,
                        Timestamp = SMS.localtimestamp.ToWSCFormat(),
                        TrafficRecordType = SMS.calltype == 0 ? "OutBound" : "InBound",
                        Destination = SMS.ano,
                        Cost = SMS.amount,
                        Unit = "SMS",
                        Value = 1,
                        Source = Enum.GetName(typeof(eServiceChargingType), SMS.countertypename == "PAYG" ? eServiceChargingType.PAYG : (AvailableServices.Where(s => s.CounterTypeName == SMS.countertypename).FirstOrDefault()) != null ? (AvailableServices.Where(s => s.CounterTypeName == SMS.countertypename).FirstOrDefault().ChargingType) : eServiceChargingType.RenewableBundle),
                        SourceChannel = "OTHER"

                    });
                    Id = Id + 1;
                }
                else
                {
                    SMS_INT_Details.Add(new SMS_INT_Details()
                    {
                        Id = Id + 1,
                        Timestamp = SMS.localtimestamp.ToWSCFormat(),
                        TrafficRecordType = SMS.calltype == 0 ? "OutBound" : "InBound",
                        Destination = SMS.ano,
                        Cost = SMS.amount,
                        Unit = "SMS",
                        Value = 1,
                        Source = Enum.GetName(typeof(eServiceChargingType), SMS.countertypename == "PAYG" ? eServiceChargingType.PAYG : (AvailableServices.Where(s => s.CounterTypeName == SMS.countertypename).FirstOrDefault()) != null ? (AvailableServices.Where(s => s.CounterTypeName == SMS.countertypename).FirstOrDefault().ChargingType) : eServiceChargingType.RenewableBundle),
                        SourceChannel = "OTHER"
                    });
                    Id = Id + 1;
                }
            }
            #endregion ---------SMS----------

            #region ---------DataUsage & SocialDataUsage----------

            long Data_Sum_Duration = 0;
            long SocialData_Sum_Duration = 0;
            //if (GetDWHData.Data.Count > 0)
            //{
            //    Data_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => !DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
            //    SocialData_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
            //}
            //SizeType data = GetSizeType(Convert.ToDouble(Data_Sum_Duration));

            foreach (GetDataUsage_Result record in GetDWHData.Data.Where(p => !DataSocialCounterTypeNames.Contains(p.countertypename ?? "")).ToList())
            {
                SizeType data = GetSizeType(Convert.ToDouble(record.usedquota));
                Data_UsagePlan.Add(new Data_Details()
                {
                    Id = Id + 1,
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name,
                    Unit = data.Type,
                    Value = data.Size,
                    Cost = record.amount,
                    Source = Enum.GetName(typeof(eServiceChargingType), record.countertypename == "PAYG" ? eServiceChargingType.PAYG : (AvailableServices.Where(s => s.CounterTypeName == record.countertypename).FirstOrDefault()) != null ? (AvailableServices.Where(s => s.CounterTypeName == record.countertypename).FirstOrDefault().ChargingType) : eServiceChargingType.RenewableBundle),
                    Timestamp = record.localtimestamp.ToWSCFormat(),
                    SourceChannel = "OTHER"

                });
                Id = Id + 1;
            }
            foreach (GetDataUsage_Result record in GetDWHData.Data.Where(p => DataSocialCounterTypeNames.Contains(p.countertypename ?? "")).ToList())
            {
                SizeType SocialData = GetSizeType(Convert.ToDouble(record.usedquota));
                Data_UsagePlan.Add(new Data_Details()
                {
                    Id = Id + 1,
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                    Unit = SocialData.Type,
                    Value = SocialData.Size,
                    Cost = record.amount,
                    Source = Enum.GetName(typeof(eServiceChargingType), (AvailableServices.Where(s => s.CounterTypeName == record.countertypename).FirstOrDefault()) != null ? (AvailableServices.Where(s => s.CounterTypeName == record.countertypename).FirstOrDefault().ChargingType) : eServiceChargingType.RenewableBundle),
                    Timestamp = record.localtimestamp.ToWSCFormat(),
                    SourceChannel = "OTHER"
                });
                Id = Id + 1;
            }

            #endregion ---------DataUsage & SocialDataUsage----------

            #region ---------GetRoamingDataUsage----------

            long RoamingData_Sum_Duration = 0;
            //if (GetDWHData.RoamData.Count > 0)
            //{
            //    RoamingData_Sum_Duration = long.Parse(GetDWHData.RoamData.Sum(p => p.usedquota).ToString());
            //}

            foreach (GetRoamingDataUsage_Result record in GetDWHData.RoamData)
            {
                SizeType RoamingData = GetSizeType(Convert.ToDouble(record.usedquota));
                Data_UsagePlan.Add(new Data_Details()
                {
                    Id = Id + 1,
                    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                    Unit = RoamingData.Type,
                    Value = RoamingData.Size,
                    Cost = record.amount,
                    Source = Enum.GetName(typeof(eServiceChargingType), (AvailableServices.Where(s => s.CounterTypeName == record.countertypename).FirstOrDefault()) != null ? (AvailableServices.Where(s => s.CounterTypeName == record.countertypename).FirstOrDefault().ChargingType) : eServiceChargingType.RenewableBundle),
                    Timestamp = record.localtimestamp.ToWSCFormat(),
                    SourceChannel = "OTHER"

                });
            }

            #endregion ---------GetRoamingDataUsage---------

            result.Calls = Calls_UsagePlan;
            result.Data = Data_UsagePlan;
            result.SMS = SMS_UsagePlan;
            result.InternationalCalls = INTCalls_UsagePlan;
            result.InternationalSMS = SMS_INT_Details;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return result;
        }

        internal UsageDailyDetails_ResponseV2 GetAccountHistoryByType_DailyDetails(string fromDate, string toDate, string eventType, string msisdn, string planTypes, out int responseCode)
        {
            responseCode = 0;
            UsageDailyDetails_ResponseV2 result = new UsageDailyDetails_ResponseV2();
            UserAccountHistoryRequest request = new UserAccountHistoryRequest();
            UserAccountHistoryRequest NobillRequest = new UserAccountHistoryRequest();
            msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
            request.MSISDN = msisdn;
            request.fromDate = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
            request.toDate = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);

            eEventType eventtype = ((eEventType)Enum.Parse(typeof(eEventType), eventType.ToLower()));  // Convert from string to Enum
            request.eventType = eventtype;
            GetUsageHistory getUsageHistory = new GetUsageHistory();
            History_Details GetDWHData = new History_Details();
            History_Details NobillData = null;

            DateTime varTime = DateTime.Now.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
            if (varTime < request.toDate)
            {
                NobillRequest.MSISDN = request.MSISDN;
                NobillRequest.fromDate = request.toDate.AddMinutes(Convert.ToInt32(FetchDataFromNobillInMin) * -1);
                NobillRequest.toDate = request.toDate;
                Parallel.Invoke(() => GetDWHData = getUsageHistory.GetDWHData_Details(request, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes))),
                                () => NobillData = getUsageHistory.GetAccountHistoryDetailsByType(NobillRequest, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes))));
            }
            else
            {
                GetDWHData = getUsageHistory.GetDWHData_Details(request, Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes)));
            }

            #region ---------Remove Duplicate Records----------

            if (NobillData != null)
            {

                Parallel.Invoke(() =>
                {
                    GetDWHData.Data.AddRange(NobillData.Data);
                    GetDWHData.Data = GetDWHData.Data.DistinctBy(p => p.internalreferenceid).ToList();

                },
                () =>
                {
                    GetDWHData.RoamData.AddRange(NobillData.RoamData);
                    GetDWHData.RoamData = GetDWHData.RoamData.DistinctBy(p => p.internalreferenceid).ToList();

                },
                () =>
                {
                    GetDWHData.CallsHistory.AddRange(NobillData.CallsHistory);
                    GetDWHData.CallsHistory = GetDWHData.CallsHistory.DistinctBy(p => p.internalreferenceid).ToList();

                },
                () =>
                 {
                     GetDWHData.SMSHistory.AddRange(NobillData.SMSHistory);
                     GetDWHData.SMSHistory = GetDWHData.SMSHistory.DistinctBy(p => p.internalreferenceid).ToList();

                 });
                //() =>
                //{
                //    GetDWHData.RoamInCalls.AddRange(NobillData.RoamInCalls);
                //    GetDWHData.RoamInCalls = GetDWHData.RoamInCalls.DistinctBy(p => p.internalreferenceid).ToList();
                //},
                //() =>
                //{
                //    GetDWHData.RoamOutCalls.AddRange(NobillData.RoamOutCalls);
                //    GetDWHData.RoamOutCalls = GetDWHData.RoamOutCalls.DistinctBy(p => p.internalreferenceid).ToList();
                //}
            }
            GetDWHData.Data = GetDWHData.Data.Where(p => p.localtimestamp.Value.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();
            GetDWHData.RoamData = GetDWHData.RoamData.Where(p => p.localtimestamp.Value.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();
            GetDWHData.CallsHistory = GetDWHData.CallsHistory.Where(p => p.localtimestamp.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();
            GetDWHData.SMSHistory = GetDWHData.SMSHistory.Where(p => p.localtimestamp.Date.ToUniversalTime() >= DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture)).ToList();

            #endregion ---------Remove Duplicate Records----------

            List<Service> AvailableServices = new List<Service>();
            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode;
                AvailableServices = client.GetServices(new ServiceRequest() { MSISDN = msisdn, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Booster, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Other, eServiceChargingType.PAYG, eServiceChargingType.Promotion, eServiceChargingType.RenewableBundle, eServiceChargingType.StandaloneRenewable } }, out resultCode);
            }

            List<UsageDailyDetailsV2> Calls_UsagePlan = new List<UsageDailyDetailsV2>();
            //List<Data_Details> Data_UsagePlan = new List<Data_Details>();
            //List<SMS_Details> SMS_UsagePlan = new List<SMS_Details>();
            List<LP.WSC.DataAccess.PlanType> planType = null;
            using (WSCEntities db = new WSCEntities())
            {
                planType = db.PlanType.ToList();
            }

            #region ---------Calls History----------
            foreach (var call in GetDWHData.CallsHistory.Where(p => p.calltype == 0).GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types })
                                                            .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                            {
                                                                arg1.Calls,
                                                                ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                            }).ToList()
                                                            .GroupBy(p => new { p.ServiceType.ChargingType, p.Calls.localtimestamp.Date }).Select(p => new
                                                            {
                                                                timestamp = p.Key.Date,
                                                                value = p.Sum(x => x.Calls.duration),
                                                                ChargingType = Enum.GetName(typeof(eServiceChargingType), p.Key.ChargingType),
                                                                unit = "milliseconds"

                                                            }).ToList())
            {

                var index = Calls_UsagePlan.FindIndex(p => p.Timestamp == call.timestamp.ToWSCFormat(localTime: true));
                if (call.value > 0)
                {
                    if (index == -1)
                    {

                        Calls_UsagePlan.Add(new UsageDailyDetailsV2()
                        {
                            Timestamp = call.timestamp.ToWSCFormat(),
                            Usage = new List<DailyDetails_DataV2>
                    {
                        new DailyDetails_DataV2()
                            {
                                Source = call.ChargingType,
                                Value = call.value,
                                Unit = call.unit
                            }
                    }
                        });
                    }
                    else
                    {
                        Calls_UsagePlan[index].Usage.Add(new DailyDetails_DataV2()
                        {
                            Source = call.ChargingType,
                            Value = call.value,
                            Unit = call.unit
                        });
                    }
                }


            }


            #endregion ---------Calls History----------

            #region ---------SMS----------

            foreach (var call in GetDWHData.SMSHistory.Where(p => p.calltype == 0).GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types })
                                                            .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                            {
                                                                arg1.Calls,
                                                                ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                            }).ToList()
                                                            .GroupBy(p => new { p.ServiceType.ChargingType, p.Calls.localtimestamp.Date }).Select(p => new
                                                            {
                                                                timestamp = p.Key.Date,
                                                                value = p.Count(),
                                                                ChargingType = Enum.GetName(typeof(eServiceChargingType), p.Key.ChargingType),
                                                                unit = "SMS"

                                                            }).ToList())
            {

                var index = Calls_UsagePlan.FindIndex(p => p.Timestamp == call.timestamp.ToWSCFormat(localTime: true));
                if (call.value > 0)
                {
                    if (index == -1)
                    {
                        Calls_UsagePlan.Add(new UsageDailyDetailsV2()
                        {
                            Timestamp = call.timestamp.ToWSCFormat(),
                            Usage = new List<DailyDetails_DataV2>
                    {
                        new DailyDetails_DataV2()
                            {
                                Source = call.ChargingType,
                                Value = call.value,
                                Unit = call.unit
                            }
                    }
                        });
                    }
                    else
                    {
                        Calls_UsagePlan[index].Usage.Add(new DailyDetails_DataV2()
                        {
                            Source = call.ChargingType,
                            Value = call.value,
                            Unit = call.unit
                        });
                    }
                }
                //SMS_UsagePlan.Add(new SMS_Details()
                //{
                //    Timestamp = call.localtimestamp,
                //    //TrafficRecordType = call.calltype == 0 ? "InBound" : "OutBound",
                //    Destination = call.ano,
                //    Cost = call.amount

                //});
            }
            #endregion ---------SMS----------

            #region ---------DataUsage & SocialDataUsage----------

            long Data_Sum_Duration = 0;
            long SocialData_Sum_Duration = 0;
            //if (GetDWHData.Data.Count > 0)
            //{
            //    Data_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => !DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
            //    SocialData_Sum_Duration = long.Parse(GetDWHData.Data.Where(p => DataSocialServiceIDs.Contains(p.serviceid ?? 0)).Sum(p => p.usedquota).ToString());
            //}
            //SizeType data = GetSizeType(Convert.ToDouble(Data_Sum_Duration));
            if (Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes)) == Core.Utilites.PlanType.DATA.ToString())
            {
                foreach (var record in GetDWHData.Data.Where(p => !DataSocialCounterTypeNames.Contains(p.countertypename ?? "")).GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types })
                                                                .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                                {
                                                                    arg1.Calls,
                                                                    ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /* { ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                                }).ToList()
                                                                .GroupBy(p => new { p.ServiceType.ChargingType, DateTime.Parse(p.Calls.localtimestamp.ToString()).Date }).Select(p => new
                                                                {
                                                                    timestamp = p.Key.Date,
                                                                    value = p.Sum(X => X.Calls.usedquota),
                                                                    ChargingType = Enum.GetName(typeof(eServiceChargingType), p.Key.ChargingType),

                                                                }).ToList())
                {
                    SizeType data = GetSizeType(Convert.ToDouble(record.value));

                    if (data.Size > 0)
                    {
                        var index = Calls_UsagePlan.FindIndex(p => p.Timestamp == record.timestamp.ToWSCFormat(localTime: true));

                        if (index == -1)
                        {
                            Calls_UsagePlan.Add(new UsageDailyDetailsV2()
                            {
                                Timestamp = record.timestamp.ToWSCFormat(),
                                Usage = new List<DailyDetails_DataV2>
                        {
                            new DailyDetails_DataV2()
                            {
                                 Source = record.ChargingType,
                                Unit = data.Type,
                                Value = data.Size
                            }
                        }
                            });
                        }
                        else
                        {
                            Calls_UsagePlan[index].Usage.Add(new DailyDetails_DataV2()
                            {
                                Source = record.ChargingType,
                                Unit = data.Type,
                                Value = data.Size
                            });
                        }
                    }
                }
            }
            else if (Enum.GetName(typeof(Core.Utilites.PlanType), Enum.Parse(typeof(Core.Utilites.PlanType), planTypes)) == Core.Utilites.PlanType.DATA_SOCIAL.ToString())
            {
                foreach (var record in GetDWHData.Data.Where(p => DataSocialCounterTypeNames.Contains(p.countertypename ?? "")).GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types })
                                                            .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                            {
                                                                arg1.Calls,
                                                                ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                            }).ToList()
                                                            .GroupBy(p => new { p.ServiceType.ChargingType, DateTime.Parse(p.Calls.localtimestamp.ToString()).Date }).Select(p => new
                                                            {
                                                                timestamp = p.Key.Date,
                                                                value = p.Sum(X => X.Calls.usedquota),
                                                                ChargingType = Enum.GetName(typeof(eServiceChargingType), p.Key.ChargingType)

                                                            }).ToList())
                {
                    SizeType data = GetSizeType(Convert.ToDouble(record.value));

                    if (data.Size > 0)
                    {
                        var index = Calls_UsagePlan.FindIndex(p => p.Timestamp == record.timestamp.ToWSCFormat(localTime: true));
                        if (index == -1)
                        {
                            Calls_UsagePlan.Add(new UsageDailyDetailsV2()
                            {
                                Timestamp = record.timestamp.ToWSCFormat(),
                                Usage = new List<DailyDetails_DataV2>
                        {
                            new DailyDetails_DataV2()
                            {
                                Source = record.ChargingType,
                                Unit = data.Type,
                                Value = data.Size
                            }
                        }
                            });
                        }
                        else
                        {
                            Calls_UsagePlan[index].Usage.Add(new DailyDetails_DataV2()
                            {
                                Source = record.ChargingType,
                                Unit = data.Type,
                                Value = data.Size
                            });
                        }
                    }
                    //SizeType SocialData = GetSizeType(Convert.ToDouble(record.usedquota));
                    //Data_UsagePlan.Add(new Data_Details()
                    //{
                    //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                    //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name,
                    //    Unit = SocialData.Type,
                    //    Value = SocialData.Size,
                    //    Cost = record.amount
                    //});
                }
            }

            #endregion ---------DataUsage & SocialDataUsage----------

            #region ---------GetRoamingDataUsage----------

            long RoamingData_Sum_Duration = 0;
            //if (GetDWHData.RoamData.Count > 0)
            //{
            //    RoamingData_Sum_Duration = long.Parse(GetDWHData.RoamData.Sum(p => p.usedquota).ToString());
            //}

            foreach (var record in GetDWHData.RoamData.GroupJoin(AvailableServices, calls => calls.countertypename, types => types.CounterTypeName, (calls, types) => new { Calls = calls, ServiceTypes = types })
                                                            .SelectMany(arg => arg.ServiceTypes.DefaultIfEmpty(), (arg1, c) => new
                                                            {
                                                                arg1.Calls,
                                                                ServiceType = c ?? (arg1.Calls.countertypename == "PAYG" ? new Service() { ChargingType = eServiceChargingType.PAYG } : new Service() { ChargingType = eServiceChargingType.RenewableBundle }) /*{ ChargingType = eServiceChargingType.NonRenewableBundle }*/
                                                            }).ToList()
                                                            .GroupBy(p => new { p.ServiceType.ChargingType, DateTime.Parse(p.Calls.localtimestamp.ToString()).Date }).Select(p => new
                                                            {
                                                                timestamp = p.Key.Date,
                                                                value = p.Sum(X => X.Calls.usedquota),
                                                                ChargingType = Enum.GetName(typeof(eServiceChargingType), p.Key.ChargingType)

                                                            }).ToList())
            {
                //SizeType RoamingData = GetSizeType(Convert.ToDouble(record.value));
                SizeType data = GetSizeType(Convert.ToDouble(record.value));
                if (data.Size > 0)
                {
                    var index = Calls_UsagePlan.FindIndex(p => p.Timestamp == record.timestamp.ToWSCFormat(localTime: true));

                    if (index == -1)
                    {
                        Calls_UsagePlan.Add(new UsageDailyDetailsV2()
                        {
                            Timestamp = record.timestamp.ToWSCFormat(),
                            Usage = new List<DailyDetails_DataV2>
                        {
                            new DailyDetails_DataV2()
                            {
                                Source = record.ChargingType,
                                Unit = data.Type,
                                Value = data.Size
                            }
                        }
                        });
                    }
                    else
                    {
                        Calls_UsagePlan[index].Usage.Add(new DailyDetails_DataV2()
                        {
                            Source = record.ChargingType,
                            Unit = data.Type,
                            Value = data.Size
                        });
                    }
                }
                //Data_UsagePlan.Add(new Data_Details()
                //{
                //    Name = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                //    Type = planType.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_ROM).Name,
                //    Unit = RoamingData.Type,
                //    Value = RoamingData.Size,
                //    Cost = record.amount
                //});
            }

            #endregion ---------GetRoamingDataUsage----------



            result.DailyHistory = Calls_UsagePlan;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return result;
        }


        public UsageDailyDetails_ResponseV2 GetUsageDailyDetails(string planTypes, string MSISDN, int filterId)
        {
            UsageDailyDetails_ResponseV2 Response = new UsageDailyDetails_ResponseV2();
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
            // int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                DateTime UserActivationDateTime = DateTime.Now;
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                //---------------------------------------------------------Get the Activation data from the Activation instead of reservation time in SC-------------------------------------------
                SubscribtionData subscribtionDetails = null;
                int result = NobillCustomerDetails.GetSubscribtionData(number.BookedNumber, out subscribtionDetails);



                //if (result == 0)
                //{
                //    string accountNumber = subscribtionDetails.account_number;
                //    Micro.GetUsageHistory.API.ActivationServices.ActivationServiceClient Client = new Micro.GetUsageHistory.API.ActivationServices.ActivationServiceClient();
                //    try
                //    {
                //        Client.ClientCredentials.UserName.UserName = _activationUsername;
                //        Client.ClientCredentials.UserName.Password = _activationPassword;

                //        UserActivationDateTime = Convert.ToDateTime(Client.GetActivationDateByAccountNo(accountNumber));

                //        //-------------------------------------------------- Get The Change Owner Date if it exist -----------------------
                //        //ChangeOwnerHistory ChangeOwnerHistoryDetails = db.ChangeOwnerHistory.FirstOrDefault(x => x.MSISDN == MSISDN);
                //        //if (ChangeOwnerHistoryDetails != null)
                //        //{
                //        //    if (ChangeOwnerHistoryDetails.CreationDate != null && UserActivationDateTime <= ChangeOwnerHistoryDetails.CreationDate)
                //        //    {
                //        //        UserActivationDateTime = ChangeOwnerHistoryDetails.CreationDate ?? DateTime.Now;
                //        //    }
                //        //}
                //        //------------------------------------------------------------------------------------------------------------------------
                //    }
                //    catch(Exception e)
                //    {
                //        LP.WSC.Core.Logs.Logs.IntegrationError("ActivationServices, in GetActivationDateByAccountNo API , Email=" + number.Email, "ErrorCode: " + "0" + " message: " + "Error from GetActivationDateByAccountNo for Nobill Account Number = " + "" + accountNumber + "Booked Number =" + "" + number.BookedNumber);
                //        Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //        return Response;
                //    }

                //}
                //else
                //{
                //    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + number.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                //    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //    return Response;
                //}
                //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
                Registration user = db.Registration.FirstOrDefault(p => p.ID == number.RegId);

                DateTime FromDate = /*UserActivationDateTime*/number.RedemptionTime ?? DateTime.Now;
                DateTime FromDateNew = DateTime.Now;
                DateTime ToDate = DateTime.Now;
                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();
                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID && x.AccessTypeID == 1);
                if (user.ID == FatherRegidInt || access != null)
                {
                    //using (POPlanServices client = new POPlanServices())
                    //{
                    //    renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
                    //}
                    List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                    //if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    //{
                    renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                    if (filterId == (int)FilterIdType.CurrentMonth/* && renewalHistoryList.Count >= 1*/)
                    {
                        if (IsOMAN)
                        {
                            ToDate = DateTime.Now;
                            FromDate = ToDate.AddDays(-30);
                        }
                        else
                        {
                            var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);

                            FromDate = firstDayOfMonth;

                            ToDate = DateTime.Now;
                        }
                    }
                    else if (filterId == (int)FilterIdType.LastMonth)
                    {
                        var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
                        FromDate = firstDayOfMonth.AddMonths(-1);
                        var lastDayOfMonth = FromDate.AddMonths(1).AddDays(-1);
                        ToDate = lastDayOfMonth;
                    }
                    else if (filterId == (int)FilterIdType.AllTime)
                    {
                        FromDate = number.RedemptionTime ?? DateTime.Now;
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
                            FromDate = UserActivationDateTime;
                            ToDate = DateTime.Now;
                        }
                    }
                    //}
                    int response = 0;
                    Response = GetAccountHistoryByType_DailyDetails(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

                    if (Response != null && response == 0)
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    else if (response == 1)
                        Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
                    else
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }
                return Response;
            }
        }

        public UsageSummaryResponse UsageSummary(string MSISDN)
        {
            List<UsageHistorySummaryResponse> UsageDailyDetailsRespons = new List<UsageHistorySummaryResponse>();
            DateTime UserActivationDateTime = DateTime.Now;
            UsageSummaryResponse Response = new UsageSummaryResponse();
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

            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                SubscribtionData subscribtionDetails = null;

                int result = NobillCustomerDetails.GetSubscribtionData(number.BookedNumber, out subscribtionDetails);

                if (result != 0)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("NobillCustomerDetails, in GetSubscribtionData API , Email=" + number.Email, "ErrorCode: " + subscribtionDetails.response_code + " message: " + subscribtionDetails.response_description);
                    Response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return Response;
                }

                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID);
                string brand = HttpClientContext.Get("Virgin-Brand");

                if (number.RegId == FatherRegidInt || access != null)
                {
                    Parallel.Invoke(() =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistorySummary("1", MSISDN, 2, FatherRegidInt, brand));
                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistorySummary("2", MSISDN, 2, FatherRegidInt, brand));
                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistorySummary("3", MSISDN, 2, FatherRegidInt, brand));
                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistorySummary("4", MSISDN, 2, FatherRegidInt, brand));
                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistorySummary("5", MSISDN, 2, FatherRegidInt, brand));
                    }
                    );
                    Response.ServicesSummary = new List<ServiceSummary>();
                    foreach (UsageHistorySummaryResponse DailyDetails in UsageDailyDetailsRespons)
                    {
                        if (DailyDetails.UsageHistorySummary != null)
                        {
                            foreach (var item in DailyDetails.UsageHistorySummary)
                            {
                                ServiceSummary Summary = new ServiceSummary();
                                //foreach (var details in item)
                                //{
                                if (item.Name == "SMS-LCL")
                                {
                                    Summary.Value = item.Count;
                                    Summary.Unit = "sms";
                                }

                                else
                                {
                                    Summary.Unit = item.Unit;
                                    Summary.Value = Convert.ToInt64(item.Value);
                                }



                                Summary.ServiceType = item.Name;

                                //}
                                //var Day_Sum_Duration = TimeSpan.FromMilliseconds(Convert.ToDouble(item.Timestamp));
                                //Summary.PeriodInDays = Day_Sum_Duration.TotalDays;
                                Summary.PeriodInDays = 30;
                                Response.ServicesSummary.Add(Summary);


                            }

                            //Response.ServicesSummary.OrderByDescending(x => x.i);



                        }


                    }


                    Response.ServicesSummary = Response.ServicesSummary.OrderByDescending(x => x.ServiceType).ToList();

                }
            }
            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;
        }

        public UsageHistoryDetailsResponse GetUsageHistoryDetailsForOman(string planTypes, string MSISDN, int filterId)
        {
            List<UsageHistoryDetailsResponse> UsageDailyDetailsRespons = new List<UsageHistoryDetailsResponse>();
            DateTime UserActivationDateTime = DateTime.Now;
            UsageHistoryDetailsResponse Response = new UsageHistoryDetailsResponse();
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

            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }

                int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID);

                if (number.RegId == FatherRegidInt || access != null)
                {
                    Parallel.Invoke(() =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistoryDetailsForOmanwithRegId("1", MSISDN, 2, FatherRegidInt));

                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistoryDetailsForOmanwithRegId("2", MSISDN, 2, FatherRegidInt));
                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistoryDetailsForOmanwithRegId("3", MSISDN, 2, FatherRegidInt));
                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistoryDetailsForOmanwithRegId("4", MSISDN, 2, FatherRegidInt));
                    },
                    () =>
                    {
                        UsageDailyDetailsRespons.Add(GetUsageHistoryDetailsForOmanwithRegId("5", MSISDN, 2, FatherRegidInt));
                    }
                    );
                    Response.Calls = new List<Calls_Details>();
                    Response.SMS = new List<SMS_Details>();
                    Response.Data = new List<Data_Details>();
                    Response.InternationalCalls = new List<Calls_INT_Details>();
                    Response.InternationalSMS = new List<SMS_INT_Details>();
                    foreach (UsageHistoryDetailsResponse UsageDailyDetailsRespon in UsageDailyDetailsRespons)
                    {
                        if (UsageDailyDetailsRespon.Calls.Count != 0)
                        {
                            foreach (var Calls in UsageDailyDetailsRespon.Calls)
                            {
                                Calls_Details calldetails = new Calls_Details();
                                calldetails.Cost = Calls.Cost;
                                calldetails.Id = Calls.Id;

                                calldetails.Destination = Calls.Destination;
                                calldetails.Duration = Calls.Duration;
                                calldetails.Source = Calls.Source;
                                calldetails.SourceChannel = Calls.SourceChannel;
                                calldetails.Timestamp = Calls.Timestamp;
                                calldetails.TrafficRecordType = Calls.TrafficRecordType;
                                calldetails.Unit = Calls.Unit;
                                Response.Calls.Add(calldetails);

                            }

                        }
                        if (UsageDailyDetailsRespon.SMS.Count != 0)
                        {
                            foreach (var SMS in UsageDailyDetailsRespon.SMS)
                            {
                                SMS_Details smsdetails = new SMS_Details();
                                smsdetails.Cost = SMS.Cost;
                                smsdetails.Id = SMS.Id;
                                smsdetails.Destination = SMS.Destination;
                                smsdetails.Duration = SMS.Duration;
                                smsdetails.Source = SMS.Source;
                                smsdetails.SourceChannel = SMS.SourceChannel;
                                smsdetails.Timestamp = SMS.Timestamp;
                                smsdetails.TrafficRecordType = SMS.TrafficRecordType;
                                smsdetails.Unit = SMS.Unit;
                                Response.SMS.Add(smsdetails);
                            }
                        }
                        if (UsageDailyDetailsRespon.Data.Count != 0)
                        {
                            foreach (var Data in UsageDailyDetailsRespon.Data)
                            {
                                Data_Details datadetails = new Data_Details();
                                datadetails.Cost = Data.Cost ?? 0;
                                datadetails.Id = Data.Id;
                                datadetails.Name = Data.Name;
                                datadetails.Value = Data.Value;
                                datadetails.Duration = Data.Duration;
                                datadetails.Source = Data.Source;
                                datadetails.SourceChannel = Data.SourceChannel;
                                datadetails.Timestamp = Data.Timestamp;
                                datadetails.Unit = Data.Unit;
                                Response.Data.Add(datadetails);
                            }

                        }
                        if (UsageDailyDetailsRespon.InternationalCalls.Count != 0)
                        {
                            foreach (var IntCall in UsageDailyDetailsRespon.InternationalCalls)
                            {
                                Calls_INT_Details intcalldetails = new Calls_INT_Details();
                                intcalldetails.Cost = IntCall.Cost;
                                intcalldetails.Id = IntCall.Id;

                                intcalldetails.Destination = IntCall.Destination;
                                intcalldetails.Duration = IntCall.Duration;
                                intcalldetails.Source = IntCall.Source;
                                intcalldetails.SourceChannel = IntCall.SourceChannel;
                                intcalldetails.Timestamp = IntCall.Timestamp;
                                intcalldetails.TrafficRecordType = IntCall.TrafficRecordType;
                                intcalldetails.Unit = IntCall.Unit;
                                Response.InternationalCalls.Add(intcalldetails);
                            }

                        }
                        if (UsageDailyDetailsRespon.InternationalSMS.Count != 0)
                        {
                            foreach (var SMS in UsageDailyDetailsRespon.InternationalSMS)
                            {
                                SMS_INT_Details smsdetails = new SMS_INT_Details();
                                smsdetails.Cost = SMS.Cost;
                                smsdetails.Id = SMS.Id;
                                smsdetails.Destination = SMS.Destination;
                                smsdetails.Duration = SMS.Duration;
                                smsdetails.Source = SMS.Source;
                                smsdetails.SourceChannel = SMS.SourceChannel;
                                smsdetails.Timestamp = SMS.Timestamp;
                                smsdetails.TrafficRecordType = SMS.TrafficRecordType;
                                smsdetails.Unit = SMS.Unit;
                                Response.InternationalSMS.Add(smsdetails);
                            }
                        }
                    }

                }
            }
            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Response;
        }

        public UsageSummaryPDFResponse DownloadUsageSummary(string MSISDN, string Brand)
        {
            List<UsageHistoryDetailsResponse> UsageDailyDetailsRespons = new List<UsageHistoryDetailsResponse>();
            var Details = new Micro.GetUsageHistory.API.DocumentsGeneratorService.UsageSummaryPDFDetails();
            UsageSummaryPDFResponse response = new UsageSummaryPDFResponse();

            Parallel.Invoke(() =>
            {
                UsageDailyDetailsRespons.Add(GetUsageHistoryDetails("1", MSISDN, 2, Brand));

            },
            () =>
            {
                UsageDailyDetailsRespons.Add(GetUsageHistoryDetails("2", MSISDN, 2, Brand));
            },
            () =>
            {
                UsageDailyDetailsRespons.Add(GetUsageHistoryDetails("3", MSISDN, 2, Brand));
            },
            () =>
            {
                UsageDailyDetailsRespons.Add(GetUsageHistoryDetails("5", MSISDN, 2, Brand));
            }
            );
            //UsageDailyDetailsRespons = new List<UsageHistoryDetailsResponse>()
            //{
            //    new UsageHistoryDetailsResponse()
            //    {
            //        Calls= new List<Calls_Details>()
            //        {
            //            new Calls_Details()
            //            {
            //                Cost=10,
            //                SourceChannel="tes",
            //                Destination="966571234567",
            //                Duration=10,
            //                Source="calls",
            //                Timestamp="10000",
            //                TrafficRecordType="",
            //                Unit="test",

            //            },
            //              new Calls_Details()
            //            {
            //                Cost=20,
            //                SourceChannel="tes",
            //                Destination="966571234567",
            //                Duration=10,
            //                Source="calls",
            //                Timestamp="10000",
            //                TrafficRecordType="",
            //                Unit="test",

            //            }
            //        },
            //        SMS = new List<SMS_Details>()
            //        {
            //            new SMS_Details()
            //            {
            //                Cost=100,
            //                SourceChannel="tes",
            //                Destination="966571234567",
            //                Duration=10,
            //                Source="calls",
            //                Timestamp="10000",
            //                TrafficRecordType="",
            //                Unit="SMS",
            //                Value=100,
            //            },

            //            new SMS_Details()
            //            {
            //                Cost=1545,
            //                SourceChannel="tes",
            //                Destination="966571234567",
            //                Duration=10,
            //                Source="calls",
            //                Timestamp="10000",
            //                TrafficRecordType="",
            //                Unit="SMSwwwww",
            //                Value=100,
            //            },

            //        },
            //        Data= new List<Data_Details>()
            //        {
            //            new Data_Details()
            //            {
            //                Cost=1545,
            //                SourceChannel="tes",
            //                Name="test",
            //                Duration=10,
            //                Source="calls",
            //                Timestamp="10000",
            //                Type="whatsup",
            //                Unit="SMSwwwww",
            //                Value=100,
            //            }
            //        }

            //    }
            //};
            foreach (UsageHistoryDetailsResponse UsageDailyDetailsRespon in UsageDailyDetailsRespons)
            {
                if (UsageDailyDetailsRespon.Calls.Count != 0)
                {
                    Details.Calls = UsageDailyDetailsRespon.Calls.ToArray();

                }
                //else
                //{
                //    Details.Calls = new Calls_Details[0];
                //}
                if (UsageDailyDetailsRespon.SMS.Count != 0)
                {
                    Details.SMS = UsageDailyDetailsRespon.SMS.ToArray();

                }
                if (UsageDailyDetailsRespon.InternationalSMS.Count != 0)
                {
                    foreach (SMS_INT_Details item in UsageDailyDetailsRespon.InternationalSMS)
                    {
                        SMS_Details oLocalSMS = new SMS_Details();
                        oLocalSMS.Id = item.Id++;
                        oLocalSMS.Source = item.Source;
                        oLocalSMS.Cost = item.Cost;
                        oLocalSMS.Destination = item.Destination;
                        oLocalSMS.Duration = item.Duration;
                        oLocalSMS.SourceChannel = item.SourceChannel;
                        oLocalSMS.Timestamp = item.Timestamp;
                        oLocalSMS.TrafficRecordType = item.TrafficRecordType;
                        oLocalSMS.Unit = item.Unit;
                        oLocalSMS.Value = item.Value;
                        UsageDailyDetailsRespon.SMS.Add(oLocalSMS);
                    }
                    Details.SMS = UsageDailyDetailsRespon.SMS.ToArray();
                }
                //else
                //{
                //    Details.SMS = new SMS_Details[0];
                //}
                if (UsageDailyDetailsRespon.Data.Count != 0)
                {
                    Details.Data = UsageDailyDetailsRespon.Data.ToArray();

                }
                //else
                //{
                //    Details.Data = new Data_Details[0];
                //}
            }


            using (Micro.GetUsageHistory.API.DocumentsGeneratorService.DocumentsGeneratorServiceClient client = new Micro.GetUsageHistory.API.DocumentsGeneratorService.DocumentsGeneratorServiceClient())
            {
                var Results = client.UsageSummarypdf(Details);
                response.dataBytes = Results.dataBytes;
            }

            return response;
        }



        //this Api for internal Call only 
        public UsageDailyDetails_ResponseV2 GetUsageDailyDetailsForOmanwithRegId(string planTypes, string MSISDN, int filterId, int regId)
        {
            UsageDailyDetails_ResponseV2 Response = new UsageDailyDetails_ResponseV2();
            string Email = string.Empty;

            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);

            using (WSCEntities db = new WSCEntities())
            {
                DateTime UserActivationDateTime = DateTime.Now;
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                //---------------------------------------------------------Get the Activation data from the Activation instead of reservation time in SC-------------------------------------------


                Registration user = db.Registration.FirstOrDefault(p => p.ID == number.RegId);

                DateTime FromDate = /*UserActivationDateTime*/number.RedemptionTime ?? DateTime.Now;
                DateTime FromDateNew = DateTime.Now;
                DateTime ToDate = DateTime.Now;
                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();

                int FatherRegidInt = regId;
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID);
                if (user.ID == FatherRegidInt || access != null)
                {

                    List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();

                    renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                    if (filterId == (int)FilterIdType.CurrentMonth/* && renewalHistoryList.Count >= 1*/)
                    {
                        if (IsOMAN)
                        {
                            var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);

                            FromDate = firstDayOfMonth;

                            ToDate = DateTime.Now;
                        }
                        else
                        {
                            ToDate = DateTime.Now;
                            FromDate = ToDate.AddDays(-30);
                        }
                    }
                    else if (filterId == (int)FilterIdType.LastMonth)
                    {
                        var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
                        FromDate = firstDayOfMonth.AddMonths(-1);
                        var lastDayOfMonth = FromDate.AddMonths(1).AddDays(-1);
                        ToDate = lastDayOfMonth;
                    }


                    else if (filterId == (int)FilterIdType.AllTime)
                    {
                        FromDate = UserActivationDateTime;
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
                            FromDate = UserActivationDateTime;
                            ToDate = DateTime.Now;
                        }
                    }

                    int response = 0;
                    Response = GetAccountHistoryByType_DailyDetails(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

                    if (Response != null && response == 0)
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    else if (response == 1)
                        Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
                    else
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }
                return Response;
            }
        }



        public UsageHistoryDetailsResponse GetUsageHistoryDetailsForOmanwithRegId(string planTypes, string MSISDN, int filterId, int regId)
        {
            DateTime UserActivationDateTime = DateTime.Now;
            UsageHistoryDetailsResponse Response = new UsageHistoryDetailsResponse();
            string Email = string.Empty;

            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);

            using (WSCEntities db = new WSCEntities())
            {
                //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
                Registration user = db.Registration.FirstOrDefault(p => p.ID == regId);
                DateTime FromDate = UserActivationDateTime;
                DateTime ToDate = DateTime.Now;
                DateTime FromDateNew = DateTime.Now;
                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();

                int FatherRegidInt = regId;
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == regId);
                if (user.ID == FatherRegidInt || access != null)
                {
                    //using (POPlanServices client = new POPlanServices())
                    //{
                    //    renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
                    //}
                    List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                    //if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    //{
                    renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                    if (filterId == (int)FilterIdType.CurrentMonth /*&& renewalHistoryList.Count >= 1*/)
                    {
                        string brand = HttpClientContext.Get("Virgin-Brand");
                        if (IsOMAN || (brand != null && brand.ToLower() == "friendi"))
                        {
                            var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);

                            //FromDate = firstDayOfMonth;

                            FromDate = DateTime.Now.AddDays(-30);

                            ToDate = DateTime.Now;
                        }
                        else
                        {
                            ToDate = DateTime.Now;
                            FromDate = ToDate.AddDays(-30);
                        }



                    }
                    else if (filterId == (int)FilterIdType.LastMonth /*&& renewalHistoryList.Count >= 2*/)
                    {
                        var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
                        FromDate = firstDayOfMonth.AddMonths(-1);
                        var lastDayOfMonth = FromDate.AddMonths(1).AddDays(-1);
                        ToDate = lastDayOfMonth;
                    }
                    else if (filterId == (int)FilterIdType.AllTime)
                    {
                        FromDate = DateTime.Now.AddMonths(-3);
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
                            FromDate = DateTime.Now.AddDays(-3);
                            ToDate = DateTime.Now;
                        }
                    }
                    //}
                    int response = 0;
                    Response = GetAccountHistoryByType_Details(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

                    if (Response != null && response == 0)
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    else if (response == 1)
                        Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
                    else
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }
                return Response;
            }
        }


        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, int filterId, int regId, string brand)
        {

            UsageHistorySummaryResponse Response = new UsageHistorySummaryResponse();
            string Email = string.Empty;
            //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{
            //    Email = ClientContext.Instance["Email"].Trim();
            //}
            //else
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return Response;
            //}
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            // int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Response;
                }
                Registration user = db.Registration.FirstOrDefault(p => p.ID == number.RegId);
                DateTime FromDate = user.DateTime ?? DateTime.Now;
                DateTime ToDate = DateTime.Now;
                DateTime FromDateNew = DateTime.Now;

                ResultCode resultCode = new ResultCode();
                List<SubscriptionActionHistory> renewalHistoryList = new List<SubscriptionActionHistory>();

                int FatherRegidInt = regId;
                var access = db.Access.FirstOrDefault(x => x.RegID == FatherRegidInt && x.BookedNumberID == number.ID);
                if (user.ID == FatherRegidInt || access != null)
                {
                    using (POPlanServices client = new POPlanServices())
                    {
                        renewalHistoryList = client.GetSubscriptionActionHistory(MSISDN, user.DateTime ?? DateTime.Now, DateTime.Now, false, false, out resultCode);
                    }
                    List<string> planRenewalActionsList = _planRenewalActions.Split(',').ToList();
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        renewalHistoryList = renewalHistoryList.Where(p => planRenewalActionsList.Contains(p.Action)).OrderByDescending(p => p.ActionDateTime).ToList();
                        if (IsOMAN || (brand != null && brand.ToLower() == "friendi"))
                        {
                            //var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);

                            //FromDate = firstDayOfMonth;
                            FromDate = DateTime.Now.AddDays(-30);


                            ToDate = DateTime.Now;
                        }
                        else
                        {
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
                                FromDate = DateTime.Now.AddMonths(-3);
                                ToDate = DateTime.Now;
                            }
                            else
                            {
                                if (filterId == (int)FilterIdType.LastMonth)
                                {
                                    FromDate = DateTime.Now.AddMonths(-3);
                                    ToDate = DateTime.Now.AddDays(-1);
                                }
                                else
                                {
                                    FromDate = user.DateTime ?? DateTime.Now;
                                    ToDate = DateTime.Now;
                                }
                            }
                        }
                    }
                    int response = 0;
                    Response = GetAccountHistoryByType(FromDate.ToString(DATE_TIME_FORMAT), ToDate.ToString(DATE_TIME_FORMAT), eEventType.all.ToString(), MSISDN, planTypes, out response);

                    if (Response != null && response == 0)
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    else if (response == 1)
                        Response.Response = (new ValidationMsg())[ResponseCode.theDifferenceBetweenFromDateAndToDateMoreThan90Day].Result;
                    else
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }
                return Response;
            }
        }



    }
}