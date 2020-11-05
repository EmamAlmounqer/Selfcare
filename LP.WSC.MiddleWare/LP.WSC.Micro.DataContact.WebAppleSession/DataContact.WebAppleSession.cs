using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Runtime.Serialization;

using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContact.WebAppleSession
{
    [Serializable]
    [DataContract]
    public class StartAppleSessionForWebResponse : ReturnResponse
    {
        [DataMember]
        public string SessionTokenId { set; get; }
    }
    [Serializable]
    [DataContract]
    public class body 
    {
        [DataMember]
        public string merchantIdentifier { set; get; }
        [DataMember]
        public string displayName { set; get; }
        [DataMember]
        public string initiative { set; get; }
        [DataMember]
        public string initiativeContext { set; get; }
    }
    
}
