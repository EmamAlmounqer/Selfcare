using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.DoBumpUp
{
    [ServiceContract]
    public interface ISCDoBumpUp
    {
        [OperationContract]
        booleanResult DoBumpUp(int regId, BumpUpType bumpUpType);
    }
}
