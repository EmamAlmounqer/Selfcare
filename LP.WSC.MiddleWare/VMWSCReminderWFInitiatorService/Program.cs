using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace VMWSCReminderWFInitiatorService
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            //#if(!DEBUG)
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[] 
              { 
               new WFInitiator() 
              };
            ServiceBase.Run(ServicesToRun);

            // #else
            //var wfInitiatorServices = new WFInitiator();

            //wfInitiatorServices.start();
            //while (true)
            //{
            //}

            //#endif
    
        }
    }
}
