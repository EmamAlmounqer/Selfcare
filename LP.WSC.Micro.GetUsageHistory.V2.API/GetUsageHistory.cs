using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using System.Data;
using System.Data.SqlClient;

namespace LP.WSC.Micro.GetUsageHistory.V2.API
{
    public class GetUsageHistory
    {
        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static bool _includeLocalCalls = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeLocalCalls"]);
        private static bool _includeInternationalCalls = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeInternationalCalls"]);
        private static bool _includeRoamInCalls = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeRoamInCalls"]);
        private static bool _includeRoamOutCalls = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeRoamOutCalls"]);
        private static bool _includeNationalSMS = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeNationalSMS"]);
        private static bool _includeInternationalSMS = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeInternationalSMS"]);
        private static bool _includeRoamingSMS = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeRoamingSMS"]);
        private static bool _includeDataUsage = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeDataUsage"]);
        private static bool _includeRoamingDataUsage = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IncludeRoamingDataUsage"]);
        private static bool UseTestNumber = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["UseTestNumber"]);
        private static string TestNumber = System.Configuration.ConfigurationManager.AppSettings["TestNumber"];

        private static bool IsOMAN = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOMAN"]);



        public History GetAccountHistoryByType(UserAccountHistoryRequest request, string type)
        {

            request.MSISDN = request.MSISDN.StartsWith(COUNTRY_CODE) ? request.MSISDN : COUNTRY_CODE + request.MSISDN;
            List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> finalData = NobilAccountHistory.GetTransactionsDataWithStaticCounterRecordIndexs(request).ToList();
            finalData = finalData.OrderByDescending(x => x.dateTimeOrdering).ToList();
            History DataHistory = new History();
            DataHistory.Data = new List<GetDataUsage_Result>();
            DataHistory.InitCalls = new List<GetInternationalCalls_Result>();
            DataHistory.InitSMSs = new List<GetInternationalSMS_Result>();
            DataHistory.LocalCalls = new List<GetLocalCalls_Result>();
            DataHistory.LocalSMSs = new List<GetNationalSMS_Result>();
            DataHistory.RoamData = new List<GetRoamingDataUsage_Result>();
            DataHistory.RoamInCalls = new List<GetRoamInCalls_Result>();
            DataHistory.RoamOutCalls = new List<GetRoamOutCalls_Result>();
            DataHistory.RoamSMSs = new List<GetRoamingSMS_Result>();

            var final = finalData.Where(p => p.eventTypeField == getEventType(type).ToString());

            if (final != null)
            {
                foreach (NobilAccountHistory.UserAccountHistory item in final)
                {
                    if (item.eventTypeField == eEventType.call.ToString())
                    {
                        DataHistory.LocalCalls.Add(new GetLocalCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.InternationalCall.ToString())
                    {
                        DataHistory.InitCalls.Add(new GetInternationalCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingCall_In.ToString())
                    {
                        DataHistory.RoamInCalls.Add(new GetRoamInCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingCall_Out.ToString())
                    {
                        DataHistory.RoamOutCalls.Add(new GetRoamOutCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.sms.ToString())
                    {
                        DataHistory.LocalSMSs.Add(new GetNationalSMS_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.InternationalSMS.ToString())
                    {
                        DataHistory.InitSMSs.Add(new GetInternationalSMS_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingSMS.ToString())
                    {
                        DataHistory.RoamSMSs.Add(new GetRoamingSMS_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.data.ToString())
                    {
                        DataHistory.Data.Add(new GetDataUsage_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), usedquota = Convert.ToInt32(item.dataVolumeField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, serviceid = item.ServiceID, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingData.ToString())
                    {
                        DataHistory.RoamData.Add(new GetRoamingDataUsage_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), usedquota = Convert.ToInt32(item.dataVolumeField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId, serviceid = item.ServiceID, countertypename = item.CounterTypeName });
                    }
                }
                return DataHistory;
            }
            return null;
        }


        public History_Details GetAccountHistoryDetailsByType(UserAccountHistoryRequest request, string type)
        {
            if (UseTestNumber)
            {
                request.MSISDN = TestNumber;
            }
            request.MSISDN = request.MSISDN.StartsWith(COUNTRY_CODE) ? request.MSISDN : COUNTRY_CODE + request.MSISDN;
            List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> finalData = NobilAccountHistory.GetTransactionsDataWithStaticCounterRecordIndexs(request).ToList();
            finalData = finalData.OrderByDescending(x => x.dateTimeOrdering).ToList();
            History_Details DataHistory = new History_Details();
            DataHistory.Data = new List<GetDataUsage_Result>();
            DataHistory.SMSHistory = new List<GetSMSHistory_Result>();
            DataHistory.CallsHistory = new List<GetCallHistory_Result>();
            DataHistory.RoamData = new List<GetRoamingDataUsage_Result>();
            DataHistory.RoamInCalls = new List<GetRoamInCalls_Result>();
            DataHistory.RoamOutCalls = new List<GetRoamOutCalls_Result>();
            DataHistory.RoamSMSs= new List<GetRoamingSMS_Result>();

            var final = finalData.Where(p => p.eventTypeField == getEventType(type).ToString());

            if (final != null)
            {
                foreach (NobilAccountHistory.UserAccountHistory item in final)
                {
                    if (item.eventTypeField == eEventType.call.ToString())
                    {
                        DataHistory.CallsHistory.Add(new GetCallHistory_Result() { amount = Convert.ToDecimal(item.amountField)/*, currency = item.currencyField,*/, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.InternationalCall.ToString())
                    {
                        DataHistory.CallsHistory.Add(new GetCallHistory_Result() { amount = Convert.ToDecimal(item.amountField)/*, currency = item.currencyField,*/, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingCall_In.ToString())
                    {
                        DataHistory.RoamInCalls.Add(new GetRoamInCalls_Result() { amount = Convert.ToDecimal(item.amountField)/*, currency = item.currencyField,*/, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingCall_Out.ToString())
                    {
                        DataHistory.RoamOutCalls.Add(new GetRoamOutCalls_Result() { amount = Convert.ToDecimal(item.amountField)/*, currency = item.currencyField,*/, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.sms.ToString())
                    {
                        DataHistory.SMSHistory.Add(new GetSMSHistory_Result() { amount = Convert.ToDecimal(item.amountField)/*, currency = item.currencyField,*/, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.InternationalSMS.ToString())
                    {
                        DataHistory.SMSHistory.Add(new GetSMSHistory_Result() { amount = Convert.ToDecimal(item.amountField)/*, currency = item.currencyField,*/, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingSMS.ToString())
                    {
                        DataHistory.RoamSMSs.Add(new GetRoamingSMS_Result() { amount = Convert.ToDecimal(item.amountField)/*, currency = item.currencyField,*/, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.data.ToString())
                    {
                        DataHistory.Data.Add(new GetDataUsage_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), usedquota = Convert.ToInt32(item.dataVolumeField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, serviceid = item.ServiceID, countertypename = item.CounterTypeName });
                    }
                    else if (item.eventTypeField == eEventType.RoamingData.ToString())
                    {
                        DataHistory.RoamData.Add(new GetRoamingDataUsage_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), usedquota = Convert.ToInt32(item.dataVolumeField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.phoneNumberField, internalreferenceid = item.InternalReferenceId, serviceid = item.ServiceID, countertypename = item.CounterTypeName });
                    }
                }
                return DataHistory;
            }
            return null;
        }

        /// <summary>
        /// Get data from data warehouse
        /// </summary>
        /// <param name="request">object specify the data needed from data warehouse</param>
        /// <returns></returns>
        public History GetDWHData(UserAccountHistoryRequest request)
        {

            //TODO: Aham to remove the following line on the time of provisioning integration
            //request.MSISDN = "966570001122";

            if (UseTestNumber)
            {
                request.MSISDN = TestNumber;
            }
            string PlanType = request.PlanType;
            History DataHistory = new History();
            DataHistory.Data = new List<GetDataUsage_Result>();
            DataHistory.InitCalls = new List<GetInternationalCalls_Result>();
            DataHistory.InitSMSs = new List<GetInternationalSMS_Result>();
            DataHistory.LocalCalls = new List<GetLocalCalls_Result>();
            DataHistory.LocalSMSs = new List<GetNationalSMS_Result>();
            DataHistory.RoamData = new List<GetRoamingDataUsage_Result>();
            DataHistory.RoamInCalls = new List<GetRoamInCalls_Result>();
            DataHistory.RoamOutCalls = new List<GetRoamOutCalls_Result>();
            DataHistory.RoamSMSs = new List<GetRoamingSMS_Result>();

            System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] {
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.VOICE_LCL.ToString() && _includeLocalCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.LocalCalls = db.Database.SqlQuery<GetLocalCalls_Result>("exec GetLocalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.VOICE_INT.ToString() &_includeInternationalCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.InitCalls = db.Database.SqlQuery<GetInternationalCalls_Result>("exec GetInternationalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE  ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.VOICE_IN_ROM.ToString() &_includeRoamInCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamInCalls = db.Database.SqlQuery<GetRoamInCalls_Result>("exec GetRoamInCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.VOICE_OUT_ROM.ToString() &_includeRoamOutCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamOutCalls = db.Database.SqlQuery<GetRoamOutCalls_Result>("exec GetRoamOutCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.SMS_LCL.ToString() &_includeNationalSMS){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.LocalSMSs = db.Database.SqlQuery<GetNationalSMS_Result>("exec GetNationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.SMS_INT.ToString() &_includeInternationalSMS){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.InitSMSs = db.Database.SqlQuery<GetInternationalSMS_Result>("exec GetInternationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.SMS_ROM.ToString() &_includeRoamingSMS){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamSMSs = db.Database.SqlQuery<GetRoamingSMS_Result>("exec GetRoamingSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.DATA.ToString() &_includeDataUsage){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.Data = db.Database.SqlQuery<GetDataUsage_Result>("exec GetDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(PlanType == Core.Utilites.PlanType.DATA_ROM.ToString() &_includeRoamingDataUsage){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamData = db.Database.SqlQuery<GetRoamingDataUsage_Result>("exec GetRoamingDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } })
        });
            return DataHistory;
        }

        public History_Details GetDWHData_Details(UserAccountHistoryRequest request, string type)
        {
            //TODO: Aham to remove the following line on the time of provisioning integration
            //request.MSISDN = "";
            if (UseTestNumber)
            {
                request.MSISDN = TestNumber;
            }

            History_Details DataHistory = new History_Details();
            DataHistory.Data = new List<GetDataUsage_Result>();
            DataHistory.RoamData = new List<GetRoamingDataUsage_Result>();
            DataHistory.CallsHistory = new List<GetCallHistory_Result>();
            DataHistory.SMSHistory = new List<GetSMSHistory_Result>();
            DataHistory.RoamOutCalls = new List<GetRoamOutCalls_Result>();
            DataHistory.RoamInCalls = new List<GetRoamInCalls_Result>(); 
            DataHistory.RoamSMSs= new List<GetRoamingSMS_Result>();



            System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] {
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeLocalCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.LocalCalls = db.Database.SqlQuery<GetLocalCalls_Result>("exec GetLocalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeInternationalCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.InitCalls = db.Database.SqlQuery<GetInternationalCalls_Result>("exec GetInternationalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE  ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                 System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="VOICE_IN_ROM"||type=="VOICE_OUT_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.CallsHistory = db.Database.SqlQuery<GetCallHistory_Result>("exec GetCallHistory @msisdn,@fromDate,@toDate,@ServiceType WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate), new SqlParameter("ServiceType", type)).ToList(); } } }),
                 

                 //System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="VOICE_IN_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamInCalls = db.Database.SqlQuery<GetRoamInCalls_Result>("exec GetRoamInCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                 //System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="VOICE_OUT_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamOutCalls = db.Database.SqlQuery<GetRoamOutCalls_Result>("exec GetRoamOutCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeNationalSMS){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.LocalSMSs = db.Database.SqlQuery<GetNationalSMS_Result>("exec GetNationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeInternationalSMS){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.InitSMSs = db.Database.SqlQuery<GetInternationalSMS_Result>("exec GetInternationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="SMS_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamSMSs = db.Database.SqlQuery<GetRoamingSMS_Result>("exec GetRoamingSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="DATA" ||type=="DATA_SOCIAL" ){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.Data = db.Database.SqlQuery<GetDataUsage_Result>("exec GetDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="DATA_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamData = db.Database.SqlQuery<GetRoamingDataUsage_Result>("exec GetRoamingDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type =="VOICE_LCL" || type =="VOICE_INT") using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.CallsHistory = db.Database.SqlQuery<GetCallHistory_Result>("exec GetCallHistory @msisdn,@fromDate,@toDate,@ServiceType WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate), new SqlParameter("ServiceType", type)).ToList(); } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type =="SMS_LCL" || type =="SMS_INT") using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.SMSHistory = db.Database.SqlQuery<GetSMSHistory_Result>("exec GetSMSHistory @msisdn,@fromDate,@toDate,@ServiceType WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate), new SqlParameter("ServiceType", type)).ToList(); } })
                //System.Threading.Tasks.Task.Factory.StartNew(() =>{if(type=="VOICE_INT" && IsOMAN ){using (DWHStagingDataEntities db = new DWHStagingDataEntities()) DataHistory.CallsHistory = db.Database.SqlQuery<GetCallHistory_Result>("exec GetCallHistory @msisdn,@fromDate,@toDate,@ServiceType WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate), new SqlParameter("ServiceType", type)).ToList(); } })
        }); 
            return DataHistory;
        }

        public History GetDWHData_V2(UserAccountHistoryRequest request)
        {

            //TODO: Aham to remove the following line on the time of provisioning integration
            //request.MSISDN = "966570001122";

            if (UseTestNumber)
            {
                request.MSISDN = TestNumber;
            }
            History DataHistory = new History();
            DataHistory.Data = new List<GetDataUsage_Result>();
            DataHistory.InitCalls = new List<GetInternationalCalls_Result>();
            DataHistory.InitSMSs = new List<GetInternationalSMS_Result>();
            DataHistory.LocalCalls = new List<GetLocalCalls_Result>();
            DataHistory.LocalSMSs = new List<GetNationalSMS_Result>();
            DataHistory.RoamData = new List<GetRoamingDataUsage_Result>();
            DataHistory.RoamInCalls = new List<GetRoamInCalls_Result>();
            DataHistory.RoamOutCalls = new List<GetRoamOutCalls_Result>();
            DataHistory.RoamSMSs = new List<GetRoamingSMS_Result>();

            System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] {
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeLocalCalls){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.LocalCalls = db.Database.SqlQuery<GetLocalCalls_Result>("exec GetLocalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeInternationalCalls){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.InitCalls = db.Database.SqlQuery<GetInternationalCalls_Result>("exec GetInternationalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE  ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeRoamInCalls){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.RoamInCalls = db.Database.SqlQuery<GetRoamInCalls_Result>("exec GetRoamInCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeRoamOutCalls){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.RoamOutCalls = db.Database.SqlQuery<GetRoamOutCalls_Result>("exec GetRoamOutCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeNationalSMS){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.LocalSMSs = db.Database.SqlQuery<GetNationalSMS_Result>("exec GetNationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeInternationalSMS){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.InitSMSs = db.Database.SqlQuery<GetInternationalSMS_Result>("exec GetInternationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeRoamingSMS){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.RoamSMSs = db.Database.SqlQuery<GetRoamingSMS_Result>("exec GetRoamingSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeDataUsage){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.Data = db.Database.SqlQuery<GetDataUsage_Result>("exec GetDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeRoamingDataUsage){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.RoamData = db.Database.SqlQuery<GetRoamingDataUsage_Result>("exec GetRoamingDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } })
        });
            return DataHistory;
        }
        public History_Details GetDWHData_Details_V2(UserAccountHistoryRequest request, string type)
        {
            //TODO: Aham to remove the following line on the time of provisioning integration
            //request.MSISDN = "";
            if (UseTestNumber)
            {
                request.MSISDN = TestNumber;
            }

            History_Details DataHistory = new History_Details();
            DataHistory.Data = new List<GetDataUsage_Result>();
            DataHistory.RoamData = new List<GetRoamingDataUsage_Result>();
            DataHistory.CallsHistory = new List<GetCallHistory_Result>();
            DataHistory.SMSHistory = new List<GetSMSHistory_Result>();
            DataHistory.RoamSMSs = new List<GetRoamingSMS_Result>();
            DataHistory.RoamInCalls = new List<GetRoamInCalls_Result>();
            DataHistory.RoamOutCalls = new List<GetRoamOutCalls_Result>();

            System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] {
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeLocalCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.LocalCalls = db.Database.SqlQuery<GetLocalCalls_Result>("exec GetLocalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeInternationalCalls){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.InitCalls = db.Database.SqlQuery<GetInternationalCalls_Result>("exec GetInternationalCalls @msisdn,@fromDate,@toDate WITH RECOMPILE  ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="VOICE_IN_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamInCalls = db.Database.SqlQuery<GetRoamInCalls_Result>("exec GetRoamInCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="VOICE_OUT_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamOutCalls = db.Database.SqlQuery<GetRoamOutCalls_Result>("exec GetRoamOutCalls @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } }}),
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeNationalSMS){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.LocalSMSs = db.Database.SqlQuery<GetNationalSMS_Result>("exec GetNationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                //System.Threading.Tasks.Task.Factory.StartNew(() => {if(_includeInternationalSMS){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.InitSMSs = db.Database.SqlQuery<GetInternationalSMS_Result>("exec GetInternationalSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="SMS_ROM"){ using (DWHStagingDataEntities db = new DWHStagingDataEntities()) { DataHistory.RoamSMSs = db.Database.SqlQuery<GetRoamingSMS_Result>("exec GetRoamingSMS @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="DATA" ||type=="DATA_SOCIAL" ){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.Data = db.Database.SqlQuery<GetDataUsage_Result>("exec GetDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type=="DATA_ROM"){ using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.RoamData = db.Database.SqlQuery<GetRoamingDataUsage_Result>("exec GetRoamingDataUsage @msisdn,@fromDate,@toDate WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate)).ToList(); } } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type =="VOICE_LCL" || type =="VOICE_INT") using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.CallsHistory = db.Database.SqlQuery<GetCallHistory_Result>("exec GetCallHistory @msisdn,@fromDate,@toDate,@ServiceType WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate), new SqlParameter("ServiceType", type)).ToList(); } }),
                System.Threading.Tasks.Task.Factory.StartNew(() => {if(type =="SMS_LCL" || type =="SMS_INT") using (FMDWHStagingDataEntities db = new FMDWHStagingDataEntities()) { DataHistory.SMSHistory = db.Database.SqlQuery<GetSMSHistory_Result>("exec GetSMSHistory @msisdn,@fromDate,@toDate,@ServiceType WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate), new SqlParameter("ServiceType", type)).ToList(); } })
                //System.Threading.Tasks.Task.Factory.StartNew(() =>{if(type=="VOICE_INT" && IsOMAN ){using (DWHStagingDataEntities db = new DWHStagingDataEntities()) DataHistory.CallsHistory = db.Database.SqlQuery<GetCallHistory_Result>("exec GetCallHistory @msisdn,@fromDate,@toDate,@ServiceType WITH RECOMPILE ", new SqlParameter("msisdn", request.MSISDN), new SqlParameter("fromDate", request.fromDate), new SqlParameter("toDate", request.toDate), new SqlParameter("ServiceType", type)).ToList(); } })
                
        });
            return DataHistory;
        }

        public eEventType getEventType(string planType)
        {
            if (planType == "SMS_LCL")
            {
                return eEventType.sms;
            }
            else if (planType == "DATA")
            {
                return eEventType.data;
            }
            else if (planType == "VOICE_LCL")
            {
                return eEventType.call;
            }
            else if (planType == "VOICE_INT")
            {
                return eEventType.InternationalCall;
            }
            else if (planType == "SMS_INT")
            {
                return eEventType.InternationalSMS;
            }
            else if (planType == "VOICE_OUT_ROM")
            {
                return eEventType.RoamingCall_Out;
            }
            else if (planType == "VOICE_IN_ROM")
            {
                return eEventType.RoamingCall_In;
            }
            else if (planType == "SMS_ROM")
            {
                return eEventType.RoamingSMS;
            }
            else
            {
                return eEventType.RoamingData;
            }
        }

    }


    public class History
    {
        public List<GetLocalCalls_Result> LocalCalls { get; set; }
        public List<GetInternationalCalls_Result> InitCalls { get; set; }
        public List<GetRoamInCalls_Result> RoamInCalls { get; set; }
        public List<GetRoamOutCalls_Result> RoamOutCalls { get; set; }
        public List<GetNationalSMS_Result> LocalSMSs { get; set; }
        public List<GetInternationalSMS_Result> InitSMSs { get; set; }
        public List<GetRoamingSMS_Result> RoamSMSs { get; set; }
        public List<GetDataUsage_Result> Data { get; set; }
        public List<GetRoamingDataUsage_Result> RoamData { get; set; }
    }

    public class History_Details
    {
        public List<GetDataUsage_Result> Data { get; set; }
        public List<GetRoamingDataUsage_Result> RoamData { get; set; }
        public List<GetCallHistory_Result> CallsHistory { get; set; }
        public List<GetSMSHistory_Result> SMSHistory { get; set; }
        public List<GetLocalCalls_Result> LocalCalls { get; set; }
        public List<GetInternationalCalls_Result> InitCalls { get; set; }
        public List<GetRoamInCalls_Result> RoamInCalls { get; set; }
        public List<GetRoamOutCalls_Result> RoamOutCalls { get; set; }
        public List<GetNationalSMS_Result> LocalSMSs { get; set; }
        public List<GetInternationalSMS_Result> InitSMSs { get; set; }
        public List<GetRoamingSMS_Result> RoamSMSs { get; set; }

    }
}
