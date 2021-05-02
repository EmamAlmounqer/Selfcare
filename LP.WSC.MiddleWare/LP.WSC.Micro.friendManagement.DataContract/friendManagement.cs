using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.friendManagement.DataContract
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class confirmtionWithDataShareResponse : ReturnResponse
    {
        [DataMember]
        public bool IsPlanSharedSuccessfully { set; get; }
        [DataMember]
        public List<IneligibilityObj> IneligibilityReasons { set; get; }
       
    }

    [Serializable]
    [DataContract]
    public class IneligibilityObj
    {
        [DataMember]
        public string Key { set; get; }

        [DataMember]
        public string Action { set; get; }


    }
}
