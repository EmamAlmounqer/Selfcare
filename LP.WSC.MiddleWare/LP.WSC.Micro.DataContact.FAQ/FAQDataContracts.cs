using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.WSC.Micro.DataContract.FAQ
{
    [Serializable]
    [DataContract]
    public class CreateTroubleTicketResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class ReportCoverageIssueResult : ReturnResponse
    {

    }
    [DataContract]
    [Serializable]
    public class ProvinceObject
    {
        [DataMember]
        public Result[] results { get; set; }
        [DataMember]
        public string status { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Result
    {
        [DataMember]
        public Address_Components[] address_components { get; set; }
        [DataMember]
        public string formatted_address { get; set; }
        [DataMember]
        public Geometry geometry { get; set; }
        [DataMember]
        public string place_id { get; set; }
        [DataMember]
        public string[] types { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Geometry
    {
        [DataMember]
        public Location bounds { get; set; }
        [DataMember]
        public Location location { get; set; }
        [DataMember]
        public string location_type { get; set; }
        [DataMember]
        public Viewport viewport { get; set; }
    }

    [DataContract]
    [Serializable]
    public class Location
    {
        [DataMember]
        public float lat { get; set; }
        [DataMember]
        public float lng { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Viewport
    {
        [DataMember]
        public Location northeast { get; set; }
        [DataMember]
        public Location southwest { get; set; }
    }

    [DataContract]
    [Serializable]
    public class Address_Components
    {
        [DataMember]
        public string long_name { get; set; }
        [DataMember]
        public string short_name { get; set; }
        [DataMember]
        public string[] types { get; set; }
    }

}
