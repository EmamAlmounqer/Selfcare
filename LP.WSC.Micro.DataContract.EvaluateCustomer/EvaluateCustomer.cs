using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.EvaluateCustomer
{
        [Serializable]
        [DataContract]
        public class booleanResult : ReturnResponse
        {

        }

        [Serializable]
        [DataContract]
        public class ScoringResponse : ReturnResponse
        {
        }
}
