//**************************************************************************************//
//*Class Name    :  EmailDispatcherService.cs                                          *//
//*Created By    :  Osama alkhalaf [abu zaid]                                          *//
//*Creation Date  :  15/04/2015                                                        *//
//*Comment       : EmailDispatcherService windows services                             *//
//**************************************************************************************//
using System;
using System.Configuration;
using LP.Core.Utilities.IO;
using LP.Core.Utilities.Logging;

namespace ReminderAlertEmailAndSms
{
    internal class EmailDispatcherService : FileSystemWatcherService
    {
        protected override string ServiceConfigurationName
        {
            get { return "EmailDispatcherService"; }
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
                //LPLogger.Information("EmailDispatcherService starting .....................");
                DateTime startTime = DateTime.Now.Date.AddHours(Convert.ToInt32(ConfigurationManager.AppSettings.Get("starttime")));
                DateTime endTime = DateTime.Now.Date.AddHours(Convert.ToInt32(ConfigurationManager.AppSettings.Get("endtime")));
                if (DateTime.Now > startTime && DateTime.Now < endTime)
                {
                    //LPLogger.Information("1");
                    var emailOperation = new EmailOperation();
                    emailOperation.SendBatch();
                }
               // LPLogger.Information("EmailDispatcherService endinging .....................");
                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }
        }

        protected override void ProcessFile(LPFileInfo lpFileInfo)
        {
        }
    }
}