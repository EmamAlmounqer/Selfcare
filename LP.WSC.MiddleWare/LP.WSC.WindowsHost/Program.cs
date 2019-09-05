
using System.ServiceProcess;
namespace VMKSAWSCWindowsHost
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
