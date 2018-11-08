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
    public interface IScheduledRecharge
    {
        [OperationContract(IsOneWay = true, Action = "Recharge")]
        //[ReceiveContextEnabled(ManualControl = true)]
        void Recharge(string msisdn,int rechargeTypeId);
    }
}
