using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.NBO.GetNumbers;

namespace LP.WSC.Micro.NBO.GetNumbers
{
    public class NBOGetNumbersOperation : OperationBase
    {
        internal SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageNumber, int pageSize, bool containClosetNumbers = false)
        {
            SearchNumbersWithVanityLevelResponse searchNumberObj = new SearchNumbersWithVanityLevelResponse();
            NumberManager NumberManagerObj = new NumberManager();
            searchNumberObj = NumberManagerObj.SearchNumber(searchPattern, MNCCode, pageNumber, pageSize, containClosetNumbers);
            searchNumberObj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return searchNumberObj;
        }
    }
}