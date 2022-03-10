using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.DataAccess;

namespace LP.WSC.WindowsHost.Classes
{
    public interface IServiceHandlerFactory
    {
        IServiceHandler CreateService(int serviceID, WSCEntities dbContext, PaymentTransactions paymenttransaction);
    }
}
