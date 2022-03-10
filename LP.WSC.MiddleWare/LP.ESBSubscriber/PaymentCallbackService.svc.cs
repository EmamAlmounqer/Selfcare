using System.Text;
using LP.PaymentManagement.DataContracts;
using Microsoft.ServiceBus.Messaging;
using System.ServiceModel.Activation;

using System;
using System.ServiceModel;
using LP.WSC.Micro.NBO.CommitReservation;

namespace LP.ESBSubscriber
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
    public class PaymentCallbackService : IPaymentCallbackService
    {
        public void NotifyPaymentStatusChange(int paymentTransactionID, string orderNumber, string callbackData, ePaymentStatus status, eServiceTypes serviceType)
        {

            int response;
            LP.WSC.Core.Utilites.ePaymentStatus WSCPaymentStatus;
            ePaymentStatus paymentstatus;
            paymentstatus = status == PaymentManagement.DataContracts.ePaymentStatus.COMPLETED ? ePaymentStatus.COMPLETED : ePaymentStatus.DECLINED;

            if (paymentstatus == PaymentManagement.DataContracts.ePaymentStatus.COMPLETED)
            {
                WSCPaymentStatus = LP.WSC.Core.Utilites.ePaymentStatus.COMPLETED;
            }
            else
            {
                WSCPaymentStatus = LP.WSC.Core.Utilites.ePaymentStatus.DECLINED;
            }
            ConfirmPayfortPayment confirmPayfortPayment = new ConfirmPayfortPayment();
            if (string.IsNullOrEmpty(callbackData))
            {
                callbackData = "-99";
            }
            bool result;

            try
            {

                var incomingProperties = OperationContext.Current.IncomingMessageProperties;
                BrokeredMessageProperty property = (BrokeredMessageProperty)incomingProperties[BrokeredMessageProperty.Name];
                result = confirmPayfortPayment._ConfirmPayfortPayment(paymentTransactionID, callbackData, orderNumber, WSCPaymentStatus, callbackData, property.DeliveryCount, out response);

            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("NotifyPaymentStatusChange", " paymentTransactionId: " + paymentTransactionID.ToString(), ex);
                result = false;
            }

            if (result)
            {
                var incomingProperties = OperationContext.Current.IncomingMessageProperties;
                BrokeredMessageProperty property = (BrokeredMessageProperty)incomingProperties[BrokeredMessageProperty.Name];
                property.Message.Complete();
            }
        }




    }

}
