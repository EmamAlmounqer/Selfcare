using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.GetQueueStatus
{
    [ServiceContract]
    public interface ISCGetQueueStatus
    {
        [OperationContract]
        GetQueueStatusResult GetQueueStatus(int queuelevel);
    }
}
