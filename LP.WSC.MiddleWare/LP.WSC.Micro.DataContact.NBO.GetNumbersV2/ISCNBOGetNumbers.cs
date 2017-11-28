using System.ServiceModel;
using System.ServiceModel.Web;


namespace LP.WSC.Micro.DataContact.NBO.GetNumbersV2
{
 

    [ServiceContract]
    public interface ISCNBOGetNumbersV2
    {
        [OperationContract]
        SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, string vanityLevelIDs, bool containClosetNumbers = false);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetNumbers/V2")]
    public interface IGetNumbersV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SearchNumber?searchPattern={searchPattern}&MNCCode={MNCCode}&pageSize={pageSize}&pageNumber={pageNumber}&vanityLevelIDs={vanityLevelIDs}&containClosetNumbers={containClosetNumbers}")]
        SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, string vanityLevelIDs, bool containClosetNumbers = false);
    }
}
