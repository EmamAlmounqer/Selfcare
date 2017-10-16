using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.NBO.SocialSharingBumpUp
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
