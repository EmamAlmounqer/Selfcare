using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.AppRating
{

    [Serializable]
    [DataContract]
    public class SubmitUserRateResponse : ReturnResponse
    {
        [DataMember]
        public bool ShowRatingPopup { get; set; }
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
       
    }
}
