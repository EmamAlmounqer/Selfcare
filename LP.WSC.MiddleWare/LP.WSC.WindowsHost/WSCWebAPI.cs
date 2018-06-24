using LP.Core.Utilities.Exceptions;
using LP.Core.Utilities.Logging;
//using LP.WSC.BusinessServices;
//using LP.WSC.DataAccess;
using LP.WSC.WindowsHost;
using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Configuration;
//using System.Data;
//using System.Diagnostics;
//using System.Linq;
//using System.ServiceModel;
using System.ServiceProcess;
//using System.Text;
using System.Threading;

namespace VMKSAWSCWindowsHost
{
    public partial class WSCWebAPI : ServiceBase
    {
    

        readonly SessionManagmentThread _sessionManagmentThread = new SessionManagmentThread();
        readonly NumberBooking _sessionperationNumberBooking = new NumberBooking();
        readonly SocialUpdate _sessionSocialUpdate = new SocialUpdate();



        #region Constructors of WSCWebAPI (1)

        public WSCWebAPI()
        {
            InitializeComponent();
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        #endregion Constructors of WSCWebAPI (1)

        #region Methods of WSCWebAPI (4)

        void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;

            LPLogger.Error(ServiceName + " AppDomain Unhandled Exception caught, review next error for more information!");
            LPLogger.Error(ex);
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                _sessionSocialUpdate.Start();

              //  _sessionManagmentThread.Start();
         

            // _sessionperationNumberBooking.Start();

                LPLogger.Information(ServiceName + " Started successfully.");


            }
            catch (LPBizException lpBizException)
            {
                LPLogger.Error(ServiceName + " failed while initializing, review next error for more information!");
                LPLogger.Error(lpBizException);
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
                ExitCode = 1; // Assume an error
                #region -------------Stop Services -------------------------------
                const int shutdownGracePeriodInMilliseconds = 25000;
                _sessionManagmentThread.Stop(shutdownGracePeriodInMilliseconds);
               // _sessionSocialUpdate.Stop(shutdownGracePeriodInMilliseconds);
                _sessionperationNumberBooking.Stop(shutdownGracePeriodInMilliseconds);
                #endregion

                if (WaitHandle.WaitAll(new WaitHandle[]
                {
                   
                    _sessionManagmentThread.ShutdownCompletedEvent.WaitHandle,
                    _sessionperationNumberBooking.ShutdownCompletedEvent.WaitHandle,
                //    _sessionSocialUpdate.ShutdownCompletedEvent.WaitHandle,
                  },
                   shutdownGracePeriodInMilliseconds + 2000))
                {
                    ExitCode = 0;
                    LPLogger.Information(ServiceName + " stopped successfully.");
                }
                else
                {
                   
                  _sessionManagmentThread.Abort();
                 //   _sessionSocialUpdate.Abort();
                   _sessionperationNumberBooking.Abort();
               
                    LPLogger.Information(ServiceName + " could not stop in a timely manner. It was forced to terminate in the allowed timeframe.");
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ServiceName + " had errors while stopping, consult the next error for details. Please restart the service after fixing the problem.");
                LPLogger.Error(ex);
            }
        }

        internal void start()
        {
            OnStart(null);
        }

        #endregion Methods of WSCWebAPI (4)
    }
}
