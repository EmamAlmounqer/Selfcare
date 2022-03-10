using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContact.NBO.UpdateWFTransactionsStatus
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        [DataMember]
        public bool result { set; get; }
    }
}
