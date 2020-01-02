using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.GetCountryTranslation
{
	[Serializable]
	[DataContract]
	public class GetCountryTranslationResponse : ReturnResponse
	{
		[DataMember]
		public string LocalizedName { get; set; }
	}
}