using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using LP.WSC.Micro.DataContract.GetUsageHistory;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using System.Data;

namespace LP.WSC.Micro.GetUsageHistory
{
    public class GetUsageHistory
    {

        private static string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public History GetAccountHistoryByType(UserAccountHistoryRequest request)
        {
            UserAccountHistoryResponse resopnse = new UserAccountHistoryResponse();
            request.MSISDN = request.MSISDN.StartsWith(COUNTRY_CODE) ? request.MSISDN : COUNTRY_CODE + request.MSISDN;
            List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> finalData = NobilAccountHistory.GetTransactionData(request).ToList();
            finalData = finalData.OrderByDescending(x => x.dateTimeOrdering).ToList();
            resopnse.userAccountHistories = finalData;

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

            foreach (NobilAccountHistory.UserAccountHistory item in finalData)
            {
                if (item.eventTypeField == eEventType.call.ToString())
                {
                    DataHistory.LocalCalls.Add(new GetLocalCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.InternationalCall.ToString())
                {
                    DataHistory.InitCalls.Add(new GetInternationalCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.RoamingCall_In.ToString())
                {
                    DataHistory.RoamInCalls.Add(new GetRoamInCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.RoamingCall_Out.ToString())
                {
                    DataHistory.RoamOutCalls.Add(new GetRoamOutCalls_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.sms.ToString())
                {
                    DataHistory.LocalSMSs.Add(new GetNationalSMS_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.InternationalSMS.ToString())
                {
                    DataHistory.InitSMSs.Add(new GetInternationalSMS_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.RoamingSMS.ToString())
                {
                    DataHistory.RoamSMSs.Add(new GetRoamingSMS_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.data.ToString())
                {
                    DataHistory.Data.Add(new GetDataUsage_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), quotaunit = Convert.ToInt32(item.dataVolumeField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
                else if (item.eventTypeField == eEventType.data.ToString())
                {
                    DataHistory.RoamData.Add(new GetRoamingDataUsage_Result() { amount = Convert.ToDecimal(item.amountField), currency = item.currencyField, duration = Convert.ToInt32(item.durationField), quotaunit = Convert.ToInt32(item.dataVolumeField), localtimestamp = Convert.ToDateTime(item.dateTimeOrdering), ano = item.SourceMSISDN, internalreferenceid = item.InternalReferenceId });
                }
            }
            return DataHistory;
            //  return resopnse;
        }
        public History GetDWHData(UserAccountHistoryRequest request)
        {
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
          
            using (DWHStagingDataEntities db = new DWHStagingDataEntities())
            {
                DataHistory.LocalCalls = db.GetLocalCalls(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory.InitCalls = db.GetInternationalCalls(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory.RoamInCalls = db.GetRoamInCalls(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory.RoamOutCalls = db.GetRoamOutCalls(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory.LocalSMSs = db.GetNationalSMS(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory. InitSMSs = db.GetInternationalSMS(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory.RoamSMSs = db.GetRoamingSMS(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory.Data = db.GetDataUsage(request.MSISDN, request.fromDate, request.toDate).ToList();
                DataHistory.RoamData = db.GetRoamingDataUsage(request.MSISDN, request.fromDate, request.toDate).ToList();
             
                return DataHistory;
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
}