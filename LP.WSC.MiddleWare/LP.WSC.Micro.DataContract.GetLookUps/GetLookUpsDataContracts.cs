using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.GetLookUps
{
    public class CountryTranslation
    {
        public string Name { set; get; }
        public string ISO3 { set; get; }
        public string Language { set; get; }
    }
 
    [Serializable]
    [DataContract]
    public class GetCountryResponse : ReturnResponse
    {
        [DataMember]
       public List<GetCountry> Country { set; get; }
    }


    [Serializable]
    [DataContract]
    public class GetCountry 
    {
        [DataMember]
        public string CountryName { set; get; }
        [DataMember]
        public string CountryCode { set; get; }
        [DataMember]
        public Translation Translation { set; get; }
        [DataMember]
        public string ISO_2Code { set; get; }
        [DataMember]
        public string ISO_3Code { set; get; }
        [DataMember]
        public List<int> ZoneIDs { set; get; }
        [DataMember]
        public decimal PAYGRatesSMS { set; get; }
        [DataMember]
        public decimal PAYGRatesCalls { set; get; }
        [DataMember]
        public decimal RoamingRatesSMS { set; get; }
        [DataMember]
        public decimal RoamingRatesCalls { set; get; }

        [DataMember]
        public object[] Translations { set; get; }

    }

    [Serializable]
    [DataContract]
    public class Translation : ReturnResponse
    {
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public int languageID { set; get; }

    }

    [Serializable]
    [DataContract]
    public class GetChangeNumberFeesResponse : ReturnResponse
    {
        [DataMember]
        public string ChangeNumberFees { set; get; }

    }

    [Serializable]
    [DataContract]
    public class GetdeliveryCancellationFeesResponse : ReturnResponse
    {
        [DataMember]
        public string deliveryCancellationFee { set; get; }

    }
    [Serializable]
    [DataContract]
    public class GetCurrentDateTimeResponse : ReturnResponse
    {
        [DataMember]
        public string LocalDateTime { set; get; }
        [DataMember]
        public string UTCDateTime { set; get; }

    }

    [Serializable]
    [DataContract]
    public class GetzonesResponse : ReturnResponse
    {
        [DataMember]
        public List<GetZones> Zones { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetZones
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string Key { set; get; }
        [DataMember]
        public List<string> CountryCodes { set; get; }

    }

}
