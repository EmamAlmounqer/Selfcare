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
    public interface IScheduledRecharge
    {
        [OperationContract(IsOneWay = true, Action = "Recharge")]
        //[ReceiveContextEnabled(ManualControl = true)]
        void Recharge(string msisdn, int rechargeTypeId);
    }
}
