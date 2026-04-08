using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.StoreFront.Core.DataContract
{
    [ServiceContract]
    public interface IStoreFrontServices
    {
        [OperationContract]
        GetMainCategoriesResponse GetMainCategories(int brandId);
        [OperationContract]
        AddResponse AddMainCategory(MainCategoryRequest request);
        [OperationContract]
        DeleteMainCategoriesResponse DeleteMainCategory(int mainCategoryId);
        [OperationContract]
        booleanResult UpdateMainCategory(MainCategoryRequest request);
        [OperationContract]
        booleanResult SortMainCategories(List<int> mainCategoryList);
        [OperationContract]
        booleanResult ChangeMainCategoryVisibility(int mainCategoryId);
        [OperationContract]
        booleanResult RestoreMainCategory(int mainCategoryId);
        [OperationContract]
        booleanResult AttachToMainCategory(int mainCategoryId, List<int> subCategoryIds);
        [OperationContract]
        booleanResult AttachToListOfMainCategory(List<int> mainCategoryIds, int subCategoryId);
        // subcategories
        [OperationContract]
        GetSubCategoriesResponse GetSubCategories(int brandId);
        [OperationContract]
        AddResponse AddSubCategory(SubCategoryRequest request);
        [OperationContract]
        booleanResult UpdateSubCategory(SubCategoryRequest request);
        [OperationContract]
        DeleteSubCategoryResponse DeleteSubCategory(int subCategoryId);
        [OperationContract]
        booleanResult RestoreSubCategory(int subCategoryId);
        [OperationContract]
        booleanResult ChangeSubCategoryVisibility(int subCategoryId);
        [OperationContract]
        booleanResult SortSubCategories(List<int> subCategoryList, int mainCtegoryId);
        [OperationContract]
        booleanResult AttachToSubCategory(int subCategoryId, List<int> cardIds);
        [OperationContract]
        booleanResult AttachToListOfSubCategory(List<int> subCategoryIds, int cardId);
        // cards
        [OperationContract]
        GetCardsResponse GetCards(int brandId);
        [OperationContract]
        AddResponse AddCard(CardRequest request);
        [OperationContract]
        booleanResult UpdateCard(CardRequest request);
        [OperationContract]
        booleanResult ChangeCardVisibility(int cardId);
        [OperationContract]
        booleanResult SortCards(List<int> cardList, int subCategoryId);
        [OperationContract]
        booleanResult DeleteCard(int cardId);
        [OperationContract]
        booleanResult RestoreCard(int cardId);
        [OperationContract]
        LookupsReponse GetLookups(int brandId);
        [OperationContract]
        StoreFrontTreeResponse GetStoreFrontTree(int brandId, string codes, int? visibilityType, string TypeCodes, bool displayToNonLoggedInUsers);
        [OperationContract]
        GetChangePlanCardsResponse GetChangePlanCards(int brandId);
        [OperationContract]
        GetWebHomePageCardsResponse GetWebHomePageCards(int brandId);
        [OperationContract]
        GetChannelConfigurationsResponse GetChannelConfigurations();
        [OperationContract]
        booleanResult UpdateConfigurations(ConfigurationRequest request);
        [OperationContract]
        GetVanityDetailsResponse GetVanityDetails();
        [OperationContract]
        GetSubCategoryByIdResponse GetSubCategoryById(int id, string codes, int? visibilityType);
        [OperationContract]
        GetCardShapesResponse GetCardShapes(int brandId);
        [OperationContract]
        GetLastMainIdResponse GetLastMainId();
        [OperationContract]
        GetAttachedListByIdResponse GetAttachedSubByCardId(int id);
        [OperationContract]
        GetAttachedListByIdResponse GetAttachedMainBySubId(int id);
        [OperationContract]
        GetChannelsResponse GetChannels(int brandId);
        [OperationContract]
        GetPrepaidPlanCardsResponse GetPrepaidPlans(int brandId, string codes);
        [OperationContract]
        EligibleProductCodesResponse EligibleProductCodes(int code);
        [OperationContract]
        GetPostpaidPlanCardsResponse GetPostpaidPlans(int brandId, string codes);
        [OperationContract]
        GetBannersResponse GetBannersList();
        [OperationContract]
        GetBrowsePlansResponse GetBrowsePlansList();
        [OperationContract]
        GetPopularPlansResponse GetPopularPlansList(int screenId);
    }
}
