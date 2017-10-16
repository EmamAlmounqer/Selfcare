using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace PaymentCallback
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IPaymentCallbackService" in both code and config file together.
    [ServiceContract]
    public interface IPaymentCallbackService
    {
        [OperationContract(IsOneWay = true)]
        [ReceiveContextEnabled(ManualControl = true)]
        void NotifyPaymentStatusChange(int paymentTransactionID, string orderNumber, string callbackData, ePaymentStatus status, eServiceTypes serviceType);
    }
}
