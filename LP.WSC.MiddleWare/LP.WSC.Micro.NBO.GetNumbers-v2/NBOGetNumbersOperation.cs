using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.NBO.GetNumbersV2;

namespace LP.WSC.Micro.NBO.GetNumbersV2
{
    public class NBOGetNumbersOperation : OperationBase
    {
        internal SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageNumber, int pageSize,string vanityLevelIDs, bool containClosetNumbers = false)
        {
            SearchNumbersWithVanityLevelResponse searchNumberObj = new SearchNumbersWithVanityLevelResponse();
            NumberManager NumberManagerObj = new NumberManager();
            searchNumberObj = NumberManagerObj.SearchNumber(searchPattern, MNCCode, vanityLevelIDs, pageNumber, pageSize, containClosetNumbers);
            searchNumberObj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return searchNumberObj;
        }
    }
}