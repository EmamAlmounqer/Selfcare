using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.DataTransfer
{
    [Serializable]
    [DataContract]
    public class DenominationsResponse : ReturnResponse
    {
        [DataMember]
        public List<Denomination> Denominations { set; get; }

    }

    [Serializable]
    [DataContract]
    public class Denomination
    {

        [DataMember]
        public int Id { set; get; }
        [DataMember]
        public long Value { set; get; }
        [DataMember]
        public decimal Fee { set; get; }
        [DataMember]
        public double ValidatyInDays { set; get; }
        [DataMember]
        public bool IsCurrentDataEnough { set; get; }
        [DataMember]
        public string Unit { set; get; }
            
    }


    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class HistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<string> TransferHistory { set; get; }

    }

    public class ValidateDataTransferDestinationResponse : ReturnResponse
    {
        [DataMember]
        public bool IsValidForDataTransfer { set; get; }

    }

    public class SubmitDataTransferDestinationResponse : ReturnResponse
    {
       

    }


}
