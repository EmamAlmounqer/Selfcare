using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace LP.WSC.Micro.Recharge.Callback
{

    [ServiceContract]
    public interface IDeliveryShipaCallBackServes
    {
        [OperationContract(IsOneWay = true, Action = "Recharge")]
        //[ReceiveContextEnabled(ManualControl = true)]
        void ShipaCallBackServes();
    }
}
