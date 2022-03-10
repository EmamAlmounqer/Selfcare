using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.DoBumpUp
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
       
    }
    [Serializable]
    [DataContract]
    public enum BumpUpType
    {
        [EnumMember]
        Invitation = 1,
        [EnumMember]
        Share = 2
    }
}
