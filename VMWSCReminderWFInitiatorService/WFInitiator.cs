using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LP.Core.Utilities.Logging;

namespace VMWSCReminderWFInitiatorService
{
    public partial class WFInitiator : ServiceBase
    {
        private readonly WorkFlowAlertStarter _workFlowAlertStarter= new WorkFlowAlertStarter();
        public WFInitiator()
        {
            InitializeComponent();
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        protected override void OnStart(string[] args)
        {

            try
            {
                 _workFlowAlertStarter.Start();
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
                _workFlowAlertStarter.Stop(shutdownGracePeriodInMilliseconds);
                if (WaitHandle.WaitAll(new[]
                {
               _workFlowAlertStarter.ShutdownCompletedEvent.WaitHandle
                },
                    shutdownGracePeriodInMilliseconds + 2000))
                {
                    // exitCode = 0;
                    LPLogger.Information(ServiceName + " stopped successfully.");
                }
                else
                {
                    _workFlowAlertStarter.Abort();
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
