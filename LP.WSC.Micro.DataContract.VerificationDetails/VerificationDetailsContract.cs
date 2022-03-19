using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.VerificationDetails
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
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

    [Serializable]
    [DataContract]
    public class SignatureId
    {
        [DataMember]
        public string ContentBase64 { set; get; }
    }
}
