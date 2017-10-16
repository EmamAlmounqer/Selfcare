using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.IsCustomerVerified
{
    [Serializable]
    [DataContract]
    public class CheckCustomerVerifiedResponse : ReturnResponse
    {
        [DataMember]
        public bool IsCustomerVerified { set; get; }
    }
}
