using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContact.WebComplaints
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class CategoiresResponse : ReturnResponse
    {
        [DataMember]
        public string Id { set; get; }
        [DataMember]
        public string Category { set; get; }

        [DataMember]
        public List<SubCategory> SubCategory { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SubCategory
    {
        [DataMember]
        public string Id { set; get; }
        [DataMember]
        public string Category { set; get; }

        [DataMember]
        public List<Method> Method { set; get; }


    }

    [Serializable]
    [DataContract]
    public class Method
    {
        [DataMember]
        public string Id { set; get; }
        [DataMember]
        public string Category { set; get; }


    }


    [Serializable]
    [DataContract]
    public class SubmitTicketResponse : ReturnResponse
    {
        [DataMember]
        public string TicketId { set; get; }
    }


    [Serializable]
    [DataContract]
    public enum eBrand
    {
        [EnumMember]
        FA = 1,
        [EnumMember]
        VM = 2,
        [EnumMember]
        NONVirgin = 3,

    }



    [Serializable]
    [DataContract]
    public class CheckCustomerWithOTPResponse : ReturnResponse
    {
        [DataMember]
        public string ContactNumber { set; get; }

        [DataMember]
        public string MaskContactNumber { get; set; }

        [DataMember]
        public bool ISHBB { set; get; }
    }


    [Serializable]
    [DataContract]
    public class HBBResponseAPIResponse
    {
        [DataMember]
        public string email { get; set; }

        [DataMember]
        public string contactNumber { get; set; }
    }

}
