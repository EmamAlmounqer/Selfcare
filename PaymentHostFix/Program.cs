using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace PaymentHostFix
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {




            ////#if(!DEBUG)
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
              {
               new WSCWebAPI()
              };
            ServiceBase.Run(ServicesToRun);


            //   #else
            //WSCWebAPI myServ = new WSCWebAPI();
            //myServ.start();
            //while (true) { }


            //#endif


        }
    }
}
