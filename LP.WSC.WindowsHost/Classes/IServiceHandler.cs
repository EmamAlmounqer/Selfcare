using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;

namespace LP.WSC.WindowsHost.Classes
{
    public interface IServiceHandler
    {
        bool IsCheckPaymentDue();

        void Extended_PaymentUncertain();

        void Extended_IncompleteInvalid();

        void CancelTransaction();

        booleanResult CallRequest(string ORDERID, string STATUS);
    }       
}
