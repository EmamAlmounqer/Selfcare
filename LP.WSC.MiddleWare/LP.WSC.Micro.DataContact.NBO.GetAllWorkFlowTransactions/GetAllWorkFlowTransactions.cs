using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContact.NBO.GetAllWorkFlowTransactions
{
    [Serializable]
    [DataContract]
    public class WorkFlowTransactions
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int BookedNumberId { get; set; }
        [DataMember]
        public bool IsSent { get; set; }


    }

    [Serializable]
    [DataContract]
    public class WorkFlowTransactionsResponse : ReturnResponse
    {
        [DataMember]
        public List<WorkFlowTransactions> result { get; set; }
    }
}
