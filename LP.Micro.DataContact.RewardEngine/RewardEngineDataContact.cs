using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.Micro.DataContact.RewardEngine
{


    [Serializable]
    [DataContract]
    public abstract class ReturnResponse
    {


        [DataMember]
        public ResponseResult Response { get; set; }

        public ReturnResponse()
        {
            Response = new ResponseResult();
        }


    }


    [DataContract]
    public class ResponseResult
    {
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public string SuccessMessage { get; set; }
        [DataMember]
        public int Code { get; set; }
        [DataMember]
        public string ErrorMessage { get; set; }

        public ResponseResult()
        {

            IsSuccess = false;
            SuccessMessage = string.Empty;
            Code = 0;
            ErrorMessage = string.Empty;
        }


    }


    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }


    [Serializable]
    [DataContract]
    public class GetRewardListWithChancesResponse : ReturnResponse
    {
        [DataMember]
        public List<RewardItem> RewardList { get; set; }

        
    }


    [Serializable]
    [DataContract]
    public class RewardItem
    {
        [DataMember]
        public int RewardID { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public decimal Chance { get; set; }
    }

}
