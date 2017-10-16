using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.AddToQueue
{
    [ServiceContract]
    public interface ISCAddToQueue
    {
        [OperationContract]
        booleanResult AddToQueue(int regId, string MSISDN,string email);
    }
}
