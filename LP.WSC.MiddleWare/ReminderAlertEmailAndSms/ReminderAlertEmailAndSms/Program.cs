
using System.ServiceProcess;

namespace ReminderAlertEmailAndSms
{
    internal static class Program
    {
        /// <summary>
        ///     The main entry point for the application.
        /// </summary>
        private static void Main()
        {
            //#if(!DEBUG)
            //ServiceBase[] ServicesToRun;
            //ServicesToRun = new ServiceBase[] 
            //  { 
            //   new EmailAndSmsReminderWinServices() 
            //  };
            //ServiceBase.Run(ServicesToRun);

            // #else
            var reminderServices = new EmailAndSmsReminderWinServices();

            reminderServices.start();
            while (true)
            {
            }

            //#endif
        }
    }
}