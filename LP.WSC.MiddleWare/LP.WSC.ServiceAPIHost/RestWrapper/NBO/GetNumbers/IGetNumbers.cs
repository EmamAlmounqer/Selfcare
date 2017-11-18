using LP.WSC.Micro.DataContact.NBO.GetNumbersV2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.GetNumbers
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetNumbers/V1")]
    public interface IGetNumbers
    {
    


        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SearchNumber?searchPattern={searchPattern}&MNCCode={MNCCode}&pageSize={pageSize}&pageNumber={pageNumber}&containClosetNumbers={containClosetNumbers}")]

        SearchNumbersResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, bool containClosetNumbers = false);

    }
}
