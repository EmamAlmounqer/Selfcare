using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;
namespace LP.WSC.Micro.DataContact.ScheduledActions
{

    [Serializable]
    [DataContract]
    public class ScheduledActions : ReturnResponse
    {
        [DataMember]
        public int ScheduledAction { get; set; }
        [DataMember]
        public string ScheduledActionDate { get; set; }
        
    }
  
}
