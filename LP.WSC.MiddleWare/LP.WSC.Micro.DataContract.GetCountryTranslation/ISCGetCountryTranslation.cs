using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.GetCountryTranslation
{
	[ServiceContract]
	public interface ISCGetCountryTranslation
	{
		[OperationContract]
		GetCountryTranslationResponse GetCountryTranslation(string iso3);
	}

	[ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetCountryTranslation/V1")]
	public interface IGetCountryTranslation
	{
		[OperationContract()]
		[WebInvoke(Method = "GET",
		ResponseFormat = WebMessageFormat.Json,
		BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCountryTranslation?iso3={iso3}")]
		GetCountryTranslationResponse GetCountryTranslation(string iso3);
	}
}