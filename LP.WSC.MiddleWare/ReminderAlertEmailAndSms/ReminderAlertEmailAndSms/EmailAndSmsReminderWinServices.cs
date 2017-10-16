using System;
using System.ServiceProcess;
using System.Threading;
using LP.Core.Utilities.Logging;

namespace ReminderAlertEmailAndSms
{
    partial class EmailAndSmsReminderWinServices : ServiceBase
    {
        private readonly EmailDispatcherService _emailReminder = new EmailDispatcherService();
       // private readonly SmsDispatcherService _smsReminder = new SmsDispatcherService();
        //private readonly WorkFlowAlertStarter _workFlowAlertStarter= new WorkFlowAlertStarter();



        public EmailAndSmsReminderWinServices()
        {
            InitializeComponent();
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        protected override void OnStart(string[] args)
        {

            try
            {
              //   _smsReminder.Start();
                 _emailReminder.Start();
                // _workFlowAlertStarter.Start();
            }
            catch (Exception ex)
            {
                LPLogger.Error(ServiceName + " failed while initializing, review next error for more information!");
                LPLogger.Error(ex);
            }
        }

        protected override void OnStop()
        {
            try
            {
                RequestAdditionalTime(5000);
                const int shutdownGracePeriodInMilliseconds = 25000;
                //   var exitCode = 1;
             //   _smsReminder.Stop(shutdownGracePeriodInMilliseconds);
                _emailReminder.Stop(shutdownGracePeriodInMilliseconds);
                //_workFlowAlertStarter.Stop(shutdownGracePeriodInMilliseconds);
                if (WaitHandle.WaitAll(new[]
                {
             //       _smsReminder.ShutdownCompletedEvent.WaitHandle,
                     _emailReminder.ShutdownCompletedEvent.WaitHandle
                     //, _workFlowAlertStarter.ShutdownCompletedEvent.WaitHandle
                },
                    shutdownGracePeriodInMilliseconds + 2000))
                {
                    // exitCode = 0;
                    LPLogger.Information(ServiceName + " stopped successfully.");
                }
                else
                {
                  //  _smsReminder.Abort();
                    _emailReminder.Abort();
                    //_workFlowAlertStarter.Abort();
                    LPLogger.Information(ServiceName +
                                         " could not stop in a timely manner. It was forced to terminate in the allowed timeframe.");
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ServiceName +
                               " had errors while stopping, consult the next error for details. Please restart the service after fixing the problem.");
                LPLogger.Error(ex);
            }
        }

        public void start()
        {
            OnStart(null);
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = (Exception)e.ExceptionObject;
            LPLogger.Error(ServiceName +
                           " AppDomain Unhandled Exception caught, review next error for more information!");
            LPLogger.Error(ex);
        }
    }
}