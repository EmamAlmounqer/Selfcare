using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContact.BusinessSettings
{
    [Serializable]
    [DataContract]
    public class settings
    {
        [DataMember]
        public string key { set; get; }
        [DataMember]
        public string value { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SettingsResponse : ReturnResponse
    {
        [DataMember]
        public List<settings> result { get; set; }
    }

}
