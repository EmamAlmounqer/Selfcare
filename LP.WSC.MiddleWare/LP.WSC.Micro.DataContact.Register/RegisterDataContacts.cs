using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.Register
{
    [Serializable]
    [DataContract]
    public enum MonitoredProcesses
    {
        [EnumMember]
        resetPassword = 1,
        [EnumMember]
        changePassword = 2,
        [EnumMember]
        login = 3
    }

    public class booleanResult : ReturnResponse
    {
    }
    [Serializable]
    [DataContract]
    public enum StatusCode
    {
        [EnumMember]
        Undefined = -1,
        [EnumMember]
        Valid = 0,
        [EnumMember]
        Invalid = 1,
        [EnumMember]
        RegisteredInWSC = 2,
        [EnumMember]
        NotRegisteredInWSC = 3,
        [EnumMember]
        ValidVirginUser = 4,
        [EnumMember]
        InvalidVirginUser = 5,
        [EnumMember]
        VirginAccountActive = 6,
        [EnumMember]
        VirginAccountNotActive = 7,
        [EnumMember]
        Blocked = 8,
        [EnumMember]
        Unblocked = 9,
        [EnumMember]
        LoggedIn = 10,
        [EnumMember]
        LoggedOut = 11,
        [EnumMember]
        Success = 12,
        [EnumMember]
        Failure = 13,
        [EnumMember]
        RegisteredInWSC_Uncompleted = 14,
    }
}
