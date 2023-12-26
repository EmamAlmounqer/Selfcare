using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.PAYGManagement
{

    [Serializable]
    [DataContract]
    public class PAYGManagementDataResult : ReturnResponse
    {


    }



    [Serializable]
    [DataContract]
    public class PAYGDataResult : ReturnResponse
    {
        [DataMember]
        public bool IsPAYGDataActive { get; set; }

    }


    [Serializable]
    [DataContract]
    public class PAYGRatesResult : ReturnResponse
    {
        [DataMember]
        public PAYGRates Data { get; set; }
    }


    [Serializable]
    [DataContract]
    public class PAYGRates
    {
        [DataMember]
        public decimal Rates { get; set; }

    }
}
