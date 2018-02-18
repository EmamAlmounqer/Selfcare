using LP.WSC.Micro.DataContract.CallBackService;
using LP.WSC.Micro.DataContract.NBO.CheckDeliveryStatus;
using Microsoft.ServiceBus.Messaging;
using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.Micro.NBO.esbAddToQueue
{
    public class CheckDeliveryStatusOpreation
    {
        public bool AddNewDeliveryToCheck(string deliverybookingID,string regId)
        {
            MessageSession message = null;
            OperationContextScope scope = null;
            ISCCheckDeliveryStatus channel = GetChannel<ISCCheckDeliveryStatus>(out message, out scope);
            BrokeredMessageProperty property = new BrokeredMessageProperty();
            OperationContext.Current.OutgoingMessageProperties.Add(BrokeredMessageProperty.Name, property);
            channel.CheckStatus(deliverybookingID, regId);
            ((IChannel)channel).Close();
            return true;
        }

        public bool AddScheduleAccountTermination(string email, DateTime scheduleDate)
        {
            MessageSession message = null;
            OperationContextScope scope = null;
            ISCCallBackService channel = GetChannel<ISCCallBackService>(out message, out scope);
            BrokeredMessageProperty property = new BrokeredMessageProperty();
            property.ScheduledEnqueueTimeUtc=scheduleDate;
            //property.MessageId = email;
            OperationContext.Current.OutgoingMessageProperties.Add(BrokeredMessageProperty.Name, property);
            channel.TerminationAccount(email);
            ((IChannel)channel).Close();
            return true;
        }

        public T GetChannel<T>(out MessageSession message, out OperationContextScope scope)
        {
            message = null;
            scope = null;
            ChannelFactory<T> _Onewayfactory = null;

            if (typeof(T) == typeof(ISCCheckDeliveryStatus))
            {
                _Onewayfactory = new ChannelFactory<T>("Subscriber");
            }
            else if(typeof(T) == typeof(ISCCallBackService))
            {
                _Onewayfactory = new ChannelFactory<T>("TerminationSubscriber");
            }

            var clientChannel = _Onewayfactory.CreateChannel();
            ((IChannel)clientChannel).Open();

            scope = new OperationContextScope((IContextChannel)clientChannel);

            message = null;

            return clientChannel;
        }
    }
}