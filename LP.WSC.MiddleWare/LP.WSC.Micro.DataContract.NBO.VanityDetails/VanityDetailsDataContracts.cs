using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.NBO.VanityDetails
{
    [Serializable]
    [DataContract]
    public class VanityDetailsData
    {
        #region Public Constructors

        public VanityDetailsData()
        {
            Plans = new List<VanityPlansDetails>();

        }

        #endregion Public Constructors

        #region Public Properties

        [DataMember]
        public string Commitment { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public List<VanityPlansDetails> Plans { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public int VanityID { get; set; }

        #endregion Public Properties
    }

    [Serializable]
    [DataContract]
    public class VanityDetailsResponse : ReturnResponse
    {

        #region Public Constructors

        public VanityDetailsResponse()
        {
            VanityDetailsDataContracts = new List<NBO.VanityDetails.VanityDetailsData>();

        }

        #endregion Public Constructors

        #region Public Properties

        [DataMember]
        public List<VanityDetailsData> VanityDetailsDataContracts { set; get; }

        #endregion Public Properties
    }

    [Serializable]
    [DataContract]
    public class VanityPlansDetails 
    {

        #region Public Properties

        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public bool IsChangeBase { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public int SubscriptionID { get; set; }

        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public string Validity { get; set; }

        [DataMember]
        public int Value { get; set; }

        #endregion Public Properties

    }
}