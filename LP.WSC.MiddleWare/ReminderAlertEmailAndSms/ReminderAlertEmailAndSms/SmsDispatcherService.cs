//**************************************************************************************//
//*Class Name    :  SmsDispatcherService.cs                                            *//
//*Created By    :  Osama alkhalaf [abu zaid]                                          *//
//*Creation Date  :  15/04/2015                                                        *//
//*Comment       : SmsDispatcherService windows services                               *//
//**************************************************************************************//

using System;
using System.Configuration;
using LP.Core.Utilities.IO;
using LP.Core.Utilities.Logging;
using ReminderDb;

namespace ReminderAlertEmailAndSms
{
    internal class SmsDispatcherService : FileSystemWatcherService
    {


        protected override string ServiceConfigurationName
        {
            get { return "SmsDispatcherService"; }
        }

        protected override void Deinitialize()
        {
        }

        protected override void Initialize()
        {
        }

        protected override void OnBadFileException(BadFileException bfEx)
        {
        }

        protected override void OnFileAbortException(FileAbortException faEx)
        {
        }

        protected override void OnGenericException(Exception ex, string fileName)
        {
        }

        protected override bool PeriodicCheck()
        {
            try
            {
                //LPLogger.Information("SmsDispatcherService starting .....................");
                DateTime startTime = DateTime.Now.Date.AddHours(Convert.ToInt32(ConfigurationManager.AppSettings.Get("starttime")));
                DateTime endTime = DateTime.Now.Date.AddHours(Convert.ToInt32(ConfigurationManager.AppSettings.Get("endtime")));
                if (DateTime.Now > startTime && DateTime.Now < endTime)
                {
                    var smsOpertation = new SmsOperation();
                    smsOpertation.SendSmsBatch();
                  
                }
                //LPLogger.Information("SmsDispatcherService starting .....................");
                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }
            return true;
        }



        protected override void ProcessFile(LPFileInfo lpFileInfo)
        {
        }
    }
}