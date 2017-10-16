using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Web;
using Microsoft.ServiceBus.Messaging;

namespace PaymentCallback
{
        [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class RechargePaymentCallbackService : IPaymentCallbackService
    {

        public void NotifyPaymentStatusChange(int paymentTransactionID, string orderNumber, string callbackData, ePaymentStatus status, eServiceTypes serviceType)
        {
            int response;
            ePaymentStatus paymentstatus;
            paymentstatus = status == ePaymentStatus.COMPLETED ? ePaymentStatus.COMPLETED : ePaymentStatus.DECLINED;

            var creditemng = new CreditManagement();
            if (string.IsNullOrEmpty(callbackData))
            {
                callbackData = "-99";
            }
            bool result = creditemng.ConfirmPayfortPayment(paymentTransactionID, Convert.ToInt32(callbackData), orderNumber, paymentstatus, out response);

            if (result)
            {
                var incomingProperties = OperationContext.Current.IncomingMessageProperties;
                BrokeredMessageProperty property = (BrokeredMessageProperty)incomingProperties[BrokeredMessageProperty.Name];
                property.Message.Complete();
            }
        }

    }
}