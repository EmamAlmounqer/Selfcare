using System.ServiceModel;

namespace LP.WSC.Micro.DataContract.NBO.CheckDeliveryStatus
{
    [ServiceContract]
    public interface ISCCheckDeliveryStatus
    {
        [OperationContract(IsOneWay = true)]
        [ReceiveContextEnabled(ManualControl = true)]
        void CheckStatus(string DeliveryBookingId,string regId);
    }
}
