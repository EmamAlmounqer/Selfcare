using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.IDUpdate
{


    [Serializable]
    [DataContract]
    public class UpdateCustomerIdResult : ReturnResponse
    {
        [DataMember]
        public int ReviewType { set; get; }
    }

    [Serializable]
    [DataContract]
    public class UpdateIDForMNPResubmissionResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class Documents
    {
        [DataMember]
        public int ScannedDocumentPageID { set; get; }
        [DataMember]
        public string ContentBase64 { set; get; }
    }


    public enum IDType
    {
        emiratesid = 1,
        passport = 2,
        gccid = 3
    }

}
