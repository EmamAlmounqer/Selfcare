using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.NobillServiceManagement
{

    [Serializable]
    [DataContract]
    public class CustomerServiceDataResult : ReturnResponse
    {


    }


    [Serializable]
    [DataContract]
    public class CustomerServiceResult : ReturnResponse
    {
        [DataMember]
        public List<CustomerServiceInfo> CustomerServiceInfo { get; set; }

    }


    [Serializable]
    [DataContract]
    public class CustomerServiceInfo
    {

        [DataMember]
        public string ServiceType { get; set; }

        [DataMember]
        public bool IsActivate { get; set; }

    }

    [Serializable]
    [DataContract]
    public class ServiceInfo
    {

        [DataMember]
        public string Key { get; set; }

        [DataMember]
        public string Value { get; set; }



    }
}
