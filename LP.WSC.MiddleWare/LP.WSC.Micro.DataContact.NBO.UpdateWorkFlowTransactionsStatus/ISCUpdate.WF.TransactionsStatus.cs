using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.NBO.UpdateWFTransactionsStatus
{
    [ServiceContract]
    public interface ISCUpdateWFTransactionsStatus
    {
        [OperationContract]
        booleanResult UpdateWorkFlowTransactionsStatus(int recordid, bool status);
    }
}
