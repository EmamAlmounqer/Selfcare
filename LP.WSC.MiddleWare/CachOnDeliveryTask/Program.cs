using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.Core.Utilities.Logging;

namespace CachOnDeliveryTask
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ShipmentManagement ShipmentManagementObj = new ShipmentManagement();
                ShipmentManagementObj.ShipmentManagementTask();
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }
        }
    }
}
