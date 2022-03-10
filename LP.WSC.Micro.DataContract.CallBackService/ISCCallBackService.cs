using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using System.ServiceModel.Web;
using LP.WSC.Micro.DataContract.CallBackService;

namespace LP.WSC.Micro.DataContract.CallBackService
{

    [ServiceContract]
    public interface ISCCallBackService
    {
        [OperationContract(IsOneWay = true, Action = "TerminationAccount")]
        [ReceiveContextEnabled(ManualControl = true)]
        void TerminationAccount(string email);
    }



}
