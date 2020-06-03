using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContact.SimReplacement
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }
    [DataContract]
    [Serializable]
    public class SummaryResponse : ReturnResponse
    {
        [DataMember]
        public double Price { set; get; }

        [DataMember]
        public bool isPaid { get; set; }

    }


}
