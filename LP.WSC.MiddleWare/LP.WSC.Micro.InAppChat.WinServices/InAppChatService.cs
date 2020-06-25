using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LP.WSC.Micro.InAppChat.WinServices
{
    public partial class InAppChatService : ServiceBase
    {
        private bool _isServiceRunning = false;
        private static string _waitTimeInSconds = ConfigurationManager.AppSettings["ServiceWaitTimeInSeconds"]; 
        private static string _LogToEventViewer = ConfigurationManager.AppSettings["LogToEventViewer"];
        private static string _InformativeLog = ConfigurationManager.AppSettings["InfromativeLog"];

        private bool IsEventLogger
        {
            get
            {
                bool isEventLogger;
                bool.TryParse(_LogToEventViewer, out isEventLogger);
                return isEventLogger;
            }
        }
        public InAppChatService()
        {
            InitializeComponent();
        }

        public void start()
        {
            OnStart(null);
        }

        protected override void OnStart(string[] args)
        {
            _isServiceRunning = true;
            LP.WSC.Micro.InAppChat.API.Utilities.LogToEvent("In App Chat Windows Service start", IsEventLogger);
            Informative("In App Chat Windows Service start");
            try
            {
                var _manager = new Thread(InAppChatManagerController);
                _manager.Start();
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                LP.WSC.Micro.InAppChat.API.Utilities.LogToEvent($"Exception : {ex.Message}", IsEventLogger);
            }
        }

        protected override void OnStop()
        {
            _isServiceRunning = false;
            LP.WSC.Micro.InAppChat.API.Utilities.LogToEvent("In App Chat Windows Service stopped", IsEventLogger);
            Informative("In App Chat Windows Service stopped");
        }

        private void InAppChatManagerController()
        {
            try
            {
                LP.WSC.Micro.InAppChat.API.Utilities.LogToEvent("InAppChatManagerController Thread has been started", IsEventLogger);
                Informative("InAppChatManagerController Thread has been started");
                

                while (_isServiceRunning)
                {
                    var _manager = new InAppChatManager();
                    _manager.ManageMemeory();

                    Thread.Sleep(int.Parse(_waitTimeInSconds) * 1000);

                }
            }
            catch (Exception ex)
            {
                try
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    LP.WSC.Micro.InAppChat.API.Utilities.LogToEvent($"Exception : {ex.Message}", IsEventLogger);
                }
                catch
                {
                }
                //Wait one mintue and then try agian
                Thread.Sleep(60000);
                InAppChatManagerController();
            }
        }
        private void Informative(string message, bool writeLog = false)
        {
            bool _write;
            bool.TryParse(_InformativeLog, out _write);
            if (_write)
            {
                LP.WSC.Core.Logs.Logs.Information(message,"InAppChatWinService");
            }
        }

    }
}
