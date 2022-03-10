using System;
using System.Configuration;
using LP.Core.Utilities.Logging;
using VMWSCReminderWFInitiatorService.clientNumberBookingProxy;

namespace VMWSCReminderWFInitiatorService
{
   public class WorkFlowAlertStarter:LP.Core.Utilities.IO.FileSystemWatcherService
    {
        protected override string ServiceConfigurationName
        {
            get { return "WorkFlowAlertStarter"; }
        }

        private readonly static int NumberOfRecord = Convert.ToInt32(ConfigurationManager.AppSettings.Get("numberofrecord").ToString());
        protected override void Deinitialize()
        {

        }

        protected override void Initialize()
        {

        }

        protected override void OnBadFileException(LP.Core.Utilities.IO.BadFileException bfEx)
        {

        }

        protected override void OnFileAbortException(LP.Core.Utilities.IO.FileAbortException faEx)
        {

        }

        protected override void OnGenericException(Exception ex, string fileName)
        {

        }

        public WorkFlowTransactionsResponse ListFlowTransactionsResponse(int numberOfRecord)
        {

                using (var client = new NumberBookingProxyClient())
                {
                    return client.GetAllFlowTransactionses(numberOfRecord);
                }

        }


        protected override bool PeriodicCheck()
        {
            try
            {
                using (var client = new ReminderWorkFlow.RemindersWorkFlowServiceClient())
                using (var clientNumberBooking = new NumberBookingProxyClient())
                {
                    booleanResult Result = new booleanResult();
                    var list = this.ListFlowTransactionsResponse(NumberOfRecord).result;
                    foreach (var item in list)
                    {
                        Result = clientNumberBooking.UpdateWorkFlowTransactionsesStatus(item.Id, true);
                        if (Result.Response.IsSuccess)
                        {
                            client.StartRemindersWorkFlow(item.BookedNumberId);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }
        }

        protected override void ProcessFile(LP.Core.Utilities.IO.LPFileInfo lpFileInfo)
        {

        }

    }
}
