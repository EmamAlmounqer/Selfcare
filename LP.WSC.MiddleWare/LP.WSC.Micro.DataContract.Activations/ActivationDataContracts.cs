using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContract.Activations
{
   
        [Serializable]
        [DataContract]
        public class ModulesResponse : ReturnResponse
        {
            [DataMember]
            public List<modules> Modules { get; set; }

        }

        [Serializable]
        [DataContract]
        public class modules : ReturnResponse
        {
            [DataMember]
            public int ID  { get; set; }
            [DataMember]
            public string Name { get; set; }
            [DataMember]
            public string Code { get; set; }
            [DataMember]
            public string ProcessName { get; set; }
            [DataMember]
            public List<Fulfuilments> Fulfuilments { get; set; }


        }
        [Serializable]
        [DataContract]
        public class Fulfuilments : ReturnResponse
        {
            [DataMember]
            public string Key { get; set; }

            [DataMember]
            public bool Mandatory { get; set; }

            [DataMember]
            public List<data> Data { get; set; }

        }
        [Serializable]
        [DataContract]
        public class data : ReturnResponse
        {
            [DataMember]
            public bool IsESimSelected { get; set; }
            [DataMember]
            public string IMSI { get; set; }
            [DataMember]
            public double TotalCost { get; set; }
            [DataMember]
            public string CardNumber { get; set; }
            [DataMember]
            public string CardExpiry { get; set; }
            [DataMember]
            public bool IsPaid { get; set; }
            [DataMember]
            public string Token { get; set; }
            [DataMember]
            public string ExpiryDate { get; set; }
            [DataMember]
            public bool IsValid { get; set; }


        }
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class TokenResponse : ReturnResponse
    {
        [DataMember]
        public string Token { get; set; }

        [DataMember]
        public string ExpiryData { get; set; }

       

    }

    [Serializable]
    [DataContract]
    public class SIMResponse : ReturnResponse
    {
        [DataMember]
        public bool IsESIM { get; set; }

        [DataMember]
        public bool IsIMSI { get; set; }



    }

}

