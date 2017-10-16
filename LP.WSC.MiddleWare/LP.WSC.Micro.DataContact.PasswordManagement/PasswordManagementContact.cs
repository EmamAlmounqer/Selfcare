using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.PasswordManagement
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
