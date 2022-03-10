using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.UpdateDeliveryStatus
{
    [ServiceContract]
    public interface ISCUpdateDeliveryStatus
    {
        [OperationContract]
        booleanResult UpdateDeliveryStatus(int regId, BookingQueueStatus status);
    }
}
