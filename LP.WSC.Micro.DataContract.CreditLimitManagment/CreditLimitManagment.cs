using LP.WSC.Core;
using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.CreditLimitManagment
{
    [Serializable]
    [DataContract]
    public class CreditLimitDetailsResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }


    [Serializable]
    [DataContract]
    public class IncreaseCreditLimitResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }
}
