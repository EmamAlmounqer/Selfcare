using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Extras
{
    [Serializable]
    [DataContract]
    public class ExtrasRequest
    {
    }
   
    [Serializable]
    [DataContract]
    public class ListResult : ReturnResponse
    {


    }

    [Serializable]
    [DataContract]
    public class SelectionResult : ReturnResponse
    {


    }
    [Serializable]
    [DataContract]
    public class SummaryResult : ReturnResponse
    {


    }

    [Serializable]
    [DataContract]
    public class PaymentResult : ReturnResponse
    {


    }


}
