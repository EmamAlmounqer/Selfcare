using LP.WSC.Micro.Inbox.DataContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using SocialMediaProxy;
using System.Configuration;
using System.ServiceModel;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.PlanServices;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.POPlanServices;
using System.Runtime.Remoting.Messaging;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Core.NotificationIntegration;
using System.Threading.Tasks;
using LP.WSC.Micro.Inbox.V1.DataContract;
using MessagesStatusCount = LP.WSC.Micro.Inbox.DataContract.MessagesStatusCount;

namespace LP.WSC.Micro.Inbox.API.V1
{
    public class InboxOperation : OperationBase
    {
        public MessagesSummaryResponse MessagesSummary(int page, int pageCount)
        {
            NotificationWrapper notification = new NotificationWrapper();
            MessagesSummaryResponse messagesSummaryResponse = new MessagesSummaryResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            int responseCode = 1;
            //DataContract.Message MassegeResponse = new DataContract.Message();

            using (WSCEntities db = new WSCEntities())
            {
                Registration UesrDetails = db.Registration.FirstOrDefault(x => x.ID == regId);
                string userNumber = UesrDetails.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true).BookedNumber;
                if (string.IsNullOrEmpty(UesrDetails.Email))
                {
                    messagesSummaryResponse.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                    return messagesSummaryResponse;
                }

                List<InboxMessagesList> inboxMessagesList = new List<InboxMessagesList>();

                inboxMessagesList = notification.GetMessagesList(userNumber, UesrDetails.Email, null, DataContract.InboxMessagesStatus.All.ToString(), true, pageCount, page);


                MessagesStatusCountResponse messagesStatusCountResponse = new MessagesStatusCountResponse();
                messagesStatusCountResponse = GetTotalMessagesByStatuses(regId, UesrDetails.Email, DataContract.InboxMessagesStatus.Unseen.ToString(), null, out responseCode);


                if (inboxMessagesList.Count != 0)
                {
                    foreach (var masseges in inboxMessagesList)
                    {
                        foreach (var massege in masseges.messages)
                        {
                            DataContract.Message MassegeResponse = new DataContract.Message();
                            MassegeResponse.messageId = massege.ID;
                            MassegeResponse.Summary = massege.description_en;
                            MassegeResponse.Title = massege.title_en;
                            if (massege.statusId == (int)DataContract.InboxMessagesStatus.Read)
                            {
                                MassegeResponse.isRead = true;
                            }

                            messagesSummaryResponse.Messages.Add(MassegeResponse);


                        }

                    }

                    messagesSummaryResponse.unreadCount = messagesStatusCountResponse.StatusCount.Count;
                    messagesSummaryResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }
                else
                {

                    messagesSummaryResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }


            }

            return messagesSummaryResponse;

        }

        public MessagesStatusCountResponse GetTotalMessagesByStatuses(int regId, string email, string statuses, string categories, out int responseCode)
        {
            string msisdn = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);
                if (number != null)
                {
                    msisdn = number.BookedNumber;
                }
            }
            NotificationWrapper notification = new NotificationWrapper();
            MessagesStatusCountResponse messagesStatusCount = new MessagesStatusCountResponse();
            messagesStatusCount.StatusCount = new List<MessagesStatusCount>();
            InboxMessagesCount inboxMessagesCount = notification.GetTotalMessagesByStatus(msisdn, email, statuses, categories);
            if (inboxMessagesCount != null && inboxMessagesCount.StatusCount != null)
            {
                foreach (Core.NotificationIntegration.MessagesStatusCount item in inboxMessagesCount.StatusCount)
                {
                    messagesStatusCount.StatusCount.Add(new MessagesStatusCount() { Count = item.count, StatusId = item.statusId, StatusName = item.Strstatus });
                }
            }
            responseCode = 0;
            return messagesStatusCount;
        }
        public MessagesDetailsResponse GetMessageDetails(int messageId)
        {
            MessagesDetailsResponse messageDetails = new MessagesDetailsResponse();
            NotificationWrapper notification = new NotificationWrapper();
            InboxMessage inboxMessage = notification.GetMessageDetails(messageId, false);
            if (inboxMessage != null)
            {
                messageDetails.MessagesHTML = inboxMessage.message_Body_en;
                messageDetails.Response.Code = 8;


            }
            return messageDetails;
        }



    }

}
