using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.MNPIntegration
{
    public class MNPBroadcastRequest
    {
        public string msisdn { get; set; }
    }

    public class MNPBroadcastResponse
    {
        public string routingNumber { get; set; }
        public string phoneNumberStart { get; set; }
        public string phoneNumberEnd { get; set; }
        public long messageId { get; set; }
        public string senderId { get; set; }
        public long npOrderId { get; set; }
        public string recipientId { get; set; }
        public string donorId { get; set; }
        public string portingTime { get; set; }
        public string createdDate { get; set; }
        public string modifiedDate { get; set; }
    }
}
