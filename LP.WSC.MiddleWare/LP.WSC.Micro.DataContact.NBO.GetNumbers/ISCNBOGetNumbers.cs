using System.ServiceModel;
using System.ServiceModel.Web;


namespace LP.WSC.Micro.DataContact.NBO.GetNumbers
{
    [ServiceContract]
    public interface ISCNBOGetNumbers
    {
        [OperationContract]
        SearchNumbersResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, bool containClosetNumbers = false);     
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetNumbers/V1")]
    public interface IGetNumbers
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SearchNumber?searchPattern={searchPattern}&MNCCode={MNCCode}&pageSize={pageSize}&pageNumber={pageNumber}&containClosetNumbers={containClosetNumbers}")]
        SearchNumbersResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, bool containClosetNumbers = false);
    }


    [ServiceContract]
    public interface ISCNBOGetNumbersV2
    {
        [OperationContract]
        SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, bool containClosetNumbers = false);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetNumbers/V2")]
    public interface IGetNumbersV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SearchNumber?searchPattern={searchPattern}&MNCCode={MNCCode}&pageSize={pageSize}&pageNumber={pageNumber}&containClosetNumbers={containClosetNumbers}")]
        SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, bool containClosetNumbers = false);
    }
}
