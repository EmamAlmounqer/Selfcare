using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NBO.AvailableNumbers
{
    [ServiceContract]
    public interface ISCAvailableNumbers
    {
        [OperationContract]
        AvailableNumbersResponse GetAvailableNumbers(int pageSize);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/AvailableNumbers/V1")]
    public interface IAvailableNumbers
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailableNumbers?pageSize={pageSize}")]
        AvailableNumbersResponse GetAvailableNumbers(int pageSize);
    }



    [ServiceContract]
    public interface ISCAvailableNumbersV2
    {
        [OperationContract]
        AvailableNumbersWithVanityLevelResponse GetAvailableNumbers(int pageSize,string vanityLevelIDs);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/AvailableNumbers/V2")]
    public interface IAvailableNumbersV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailableNumbers?pageSize={pageSize}&vanityLevelIDs={vanityLevelIDs}")]
        AvailableNumbersWithVanityLevelResponse GetAvailableNumbers(int pageSize, string vanityLevelIDs);
    }
}
