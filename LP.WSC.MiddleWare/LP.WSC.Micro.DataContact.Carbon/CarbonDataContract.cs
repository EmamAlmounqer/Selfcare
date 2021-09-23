using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Carbon
{
   

        [Serializable]
        [DataContract]
        public class CarbonDetailsResponse : ReturnResponse
        {
            [DataMember]
            public double Cost { get; set; }
            [DataMember]
            public string Status { get; set; }
        }

        [Serializable]
        [DataContract]
        public class SetCarbonResponse : ReturnResponse
        {

        }

        [Serializable]
        [DataContract]
        public class DeleteCarbonResponse : ReturnResponse
        {

        }
    }

