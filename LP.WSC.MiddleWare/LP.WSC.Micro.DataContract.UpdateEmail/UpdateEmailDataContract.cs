using System;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.UpdateEmail
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }
    [Serializable]
    [DataContract]
    public enum MonitoredProcesses
    {
        [EnumMember]
        resetPassword = 1,
        [EnumMember]
        changePassword = 2,
        [EnumMember]
        login = 3,
        [EnumMember]
        UpadateEamil = 4,
    }
}
