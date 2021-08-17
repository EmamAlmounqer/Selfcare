using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.Loyalty
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class getDashboardDataResponse : ReturnResponse
    {
        [DataMember]
        public string count { set; get; }
        [DataMember]
        public string msg { set; get; }
        [DataMember]
        public List<CategoryDataObj> categoryData { set; get; }
        [DataMember]
        public List<HomesliderDataObj> homesliderData { set; get; }
        [DataMember]
        public List<PopularOffersObj> popularOffers { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CategoryDataObj
    {
        [DataMember]
        public string offerCategoryID { set; get; }

        [DataMember]
        public string categoryID { set; get; }

        [DataMember]
        public string categoryTitle { set; get; }

        [DataMember]
        public string categoryImage { set; get; }
    }

    [Serializable]
    [DataContract]
    public class HomesliderDataObj
    {
        [DataMember]
        public string sliderID { set; get; }

        [DataMember]
        public string sliderTitle { set; get; }

        [DataMember]
        public string sliderImage { set; get; }

        [DataMember]
        public string redirectPageID { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PopularOffersObj
    {
        [DataMember]
        public string isDelivery { set; get; }
        [DataMember]
        public string isDeliveryText { set; get; }
        [DataMember]
        public int favStatus { set; get; }
        [DataMember]
        public string merchantName { set; get; }
        [DataMember]
        public string offerID { set; get; }
        [DataMember]
        public string merchantID { set; get; }
        [DataMember]
        public string outletID { set; get; }
        [DataMember]
        public string offerCategoryID { set; get; }
        [DataMember]
        public string tncID { set; get; }
        [DataMember]
        public string offerTitle { set; get; }
        [DataMember]
        public string offerTagline { set; get; }
        [DataMember]
        public string offerDesc { set; get; }
        [DataMember]
        public string offerFromDate { set; get; }
        [DataMember]
        public string offerToDate { set; get; }
        [DataMember]
        public string offerImage { set; get; }
        [DataMember]
        public string offerListingImage { set; get; }
        [DataMember]
        public string popularImage { set; get; }
        [DataMember]
        public string discountValue { set; get; }
        [DataMember]
        public string estimatedSaving { set; get; }
        [DataMember]
        public string downloadLimit { set; get; }
        [DataMember]
        public string couponCodeQty { set; get; }
        [DataMember]
        public string isPopular { set; get; }
        [DataMember]
        public string estimatedSavingText { set; get; }
        [DataMember]
        public string avgRating { set; get; }
        [DataMember]
        public string searchTags { set; get; }
        [DataMember]
        public string minDistance { set; get; }
    }



    [Serializable]
    [DataContract]
    public class getMyVoucherListResponse : ReturnResponse
    {
        [DataMember]
        public List<VoucherListDataObj> data { set; get; }

        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }
    }
    [Serializable]
    [DataContract]
    public class VoucherListDataObj
    {
        [DataMember]
        public string dateRedemption { set; get; }
        [DataMember]
        public string ccExpiredDate { set; get; }
        [DataMember]
        public string couponCode { set; get; }
        [DataMember]
        public string offerID { set; get; }
        [DataMember]
        public string offerTitle { set; get; }
        [DataMember]
        public string redeemBy { set; get; }
        [DataMember]
        public string outletName { set; get; }
        [DataMember]
        public string outletAddress { set; get; }
    }




    [Serializable]
    [DataContract]
    public class totalSavingsResponse : ReturnResponse
    {
        [DataMember]
        public List<TotalSavingsDataObj> data { set; get; }
        
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }

        [DataMember]
        public int totalSavings { set; get; }
    }

    [Serializable]
    [DataContract]
    public class TotalSavingsDataObj
    {
        [DataMember]
        public string categoryTitle { set; get; }
        [DataMember]
        public string categoryImage { set; get; }
        [DataMember]
        public int saving { set; get; }
    }



    [Serializable]
    [DataContract]
    public class saveFeedbackResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }
    }



    [Serializable]
    [DataContract]
    public class addToFavoriteResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }

        [DataMember]
        public List<addToFavoriteDataObj> data { set; get; }
    }

    [Serializable]
    [DataContract]
    public class addToFavoriteDataObj
    {
        [DataMember]
        public string offerID { set; get; }
        [DataMember]
        public string userID { set; get; }
        [DataMember]
        public int favStatus { set; get; }
    }




    [Serializable]
    [DataContract]
    public class getOffersResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }
        [DataMember]
        public List<OffersDataObj> data { set; get; }
        [DataMember]
        public List<OffersCategoryDataObj> categoryData { set; get; }
        [DataMember]
        public List<OffersCategoryFilterDataObj> categoryFilterData { set; get; }
        [DataMember]
        public List<Dictionary<object, object>> sortData { set; get; }
        [DataMember]
        public string msg { set; get; }
    }

    [Serializable]
    [DataContract]
    public class OffersDataObj
    {
        [DataMember]
        public string isAppMenu { set; get; }
        [DataMember]
        public string isDelivery { set; get; }
        [DataMember]
        public string isDeliveryText { set; get; }
        [DataMember]
        public string displayOrder { set; get; }
        [DataMember]
        public string searchTags { set; get; }
        [DataMember]
        public string offerID { set; get; }
        [DataMember]
        public int favStatus { set; get; }
        [DataMember]
        public string enableLaunchTag { set; get; }
        [DataMember]
        public string offerDesc { set; get; }
        [DataMember]
        public string launchTag { set; get; }
        [DataMember]
        public string isInformative { set; get; }
        [DataMember]
        public string merchantID { set; get; }
        [DataMember]
        public string outletID { set; get; }
        [DataMember]
        public string offerCategoryID { set; get; }
        [DataMember]
        public string tncID { set; get; }
        [DataMember]
        public string offerTitle { set; get; }
        [DataMember]
        public string offerTagline { set; get; }
        [DataMember]
        public string offerFromDate { set; get; }
        [DataMember]
        public string offerToDate { set; get; }
        [DataMember]
        public string offerImage { set; get; }
        [DataMember]
        public string offerListingImage { set; get; }
        [DataMember]
        public int discountValue { set; get; }
        [DataMember]
        public string estimatedSaving { set; get; }
        [DataMember]
        public string estimatedSavingText { set; get; }
        [DataMember]
        public string downloadLimit { set; get; }
        [DataMember]
        public string couponCodeQty { set; get; }
        [DataMember]
        public string isPercentage { set; get; }
        [DataMember]
        public string isFeatured { set; get; }
        [DataMember]
        public string isActive { set; get; }
        [DataMember]
        public string status { set; get; }
        [DataMember]
        public string offerDetailTemplate { set; get; }
        [DataMember]
        public string offerBannerTitleOne { set; get; }
        [DataMember]
        public string offerBannerTitleTwo { set; get; }
        [DataMember]
        public string merchantName { set; get; }
        [DataMember]
        public string merchantImage { set; get; }
        [DataMember]
        public string merchantDescription { set; get; }
        [DataMember]
        public string avgRating { set; get; }
        [DataMember]
        public string searchString { set; get; }
        [DataMember]
        public string minDistance { set; get; }
        [DataMember]
        public string location { set; get; }
        [DataMember]
        public List<string> offerImageArr { set; get; }
        [DataMember]
        public string tncDescription { set; get; }
    }
    //[Serializable]
    //[DataContract]
    //public class OfferImageArrObj
    //{
    //    [DataMember]
    //    public string offerImage { set; get; }
    //}
    [Serializable]
    [DataContract]
    public class OffersCategoryDataObj
    {
        [DataMember]
        public string offerCategoryID { set; get; }
        [DataMember]
        public string categoryID { set; get; }
        [DataMember]
        public string categoryTitle { set; get; }
    }
    [Serializable]
    [DataContract]
    public class OffersCategoryFilterDataObj
    {
        [DataMember]
        public string catFilterID { set; get; }
        [DataMember]
        public string filterTitle { set; get; }
    }
    //[Serializable]
    //[DataContract]
    //public class OffersSortDataObj
    //{
    //    [DataMember]
    //    public string sortData1 { set; get; }
    //    [DataMember]
    //    public string sortData2 { set; get; }
    //    [DataMember]
    //    public string sortData3 { set; get; }
    //    [DataMember]
    //    public string sortData4 { set; get; }
    //}






    [Serializable]
    [DataContract]
    public class getCategoryOfferDetailsResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }

        [DataMember]
        public List<OffersDataObj> relatedOffers { set; get; }
        [DataMember]
        public List<CategoryOfferDataObj> data { set; get; }
        [DataMember]
        public List<string> menuImages { set; get; }
        [DataMember]
        public List<CategoryOfferPopUpMenuImagesObj> popUpMenuImages { set; get; }
        [DataMember]
        public int isAppMenu { set; get; }
        [DataMember]
        public List<CategoryOfferReviewRatingObj> reviewRating { set; get; }
        [DataMember]
        public int isReviewSubmit { set; get; }
    }

    //[Serializable]
    //[DataContract]
    //public class CategoryOfferRelatedOffersObj
    //{
    //    [DataMember]
    //    public string isAppMenu { set; get; }
    //    [DataMember]
    //    public string isDelivery { set; get; }
    //    [DataMember]
    //    public string isDeliveryText { set; get; }
    //    [DataMember]
    //    public string displayOrder { set; get; }
    //    [DataMember]
    //    public string searchTags { set; get; }
    //    [DataMember]
    //    public string offerID { set; get; }
    //    [DataMember]
    //    public int favStatus { set; get; }
    //    [DataMember]
    //    public string enableLaunchTag { set; get; }
    //    [DataMember]
    //    public string offerDesc { set; get; }
    //    [DataMember]
    //    public string launchTag { set; get; }
    //    [DataMember]
    //    public string isInformative { set; get; }
    //    [DataMember]
    //    public string merchantID { set; get; }
    //    [DataMember]
    //    public string outletID { set; get; }
    //    [DataMember]
    //    public string offerCategoryID { set; get; }
    //    [DataMember]
    //    public string tncID { set; get; }
    //    [DataMember]
    //    public string offerTitle { set; get; }
    //    [DataMember]
    //    public string offerTagline { set; get; }
    //    [DataMember]
    //    public string offerFromDate { set; get; }
    //    [DataMember]
    //    public string offerToDate { set; get; }
    //    [DataMember]
    //    public string offerImage { set; get; }
    //    [DataMember]
    //    public string offerListingImage { set; get; }
    //    [DataMember]
    //    public int discountValue { set; get; }
    //    [DataMember]
    //    public string estimatedSaving { set; get; }
    //    [DataMember]
    //    public string estimatedSavingText { set; get; }
    //    [DataMember]
    //    public string downloadLimit { set; get; }
    //    [DataMember]
    //    public string couponCodeQty { set; get; }
    //    [DataMember]
    //    public string isPercentage { set; get; }
    //    [DataMember]
    //    public string isFeatured { set; get; }
    //    [DataMember]
    //    public string isActive { set; get; }
    //    [DataMember]
    //    public string status { set; get; }
    //    [DataMember]
    //    public string offerDetailTemplate { set; get; }
    //    [DataMember]
    //    public string offerBannerTitleOne { set; get; }
    //    [DataMember]
    //    public string offerBannerTitleTwo { set; get; }
    //    [DataMember]
    //    public string merchantName { set; get; }
    //    [DataMember]
    //    public string merchantImage { set; get; }
    //    [DataMember]
    //    public string merchantDescription { set; get; }
    //    [DataMember]
    //    public string avgRating { set; get; }
    //    [DataMember]
    //    public string searchString { set; get; }
    //    [DataMember]
    //    public string minDistance { set; get; }
    //    [DataMember]
    //    public string location { set; get; }
    //    [DataMember]
    //    public List<OfferImageArrObj> offerImageArr { set; get; }
    //    [DataMember]
    //    public string tncDescription { set; get; }
    //}
    [Serializable]
    [DataContract]
    public class CategoryOfferDataObj
    {
        [DataMember]
        public string offerObject { set; get; }
        [DataMember]
        public List<CategoryOfferLocationObj> location { set; get; }
        [DataMember]
        public List<string> offerImageArr { set; get; }
        [DataMember]
        public string tncDescription { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CategoryOfferLocationObj
    {
        [DataMember]
        public string otherDescription { set; get; }
        [DataMember]
        public string outletTitle { set; get; }

        [DataMember]
        public List<CategoryOfferLocationOutletContactNoObj> outletContactNo { set; get; }
        [DataMember]
        public string outletAddress { set; get; }
        [DataMember]
        public string latitude { set; get; }
        [DataMember]
        public string longitude { set; get; }
        [DataMember]
        public string distance { set; get; }
        [DataMember]
        public string outletImage { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CategoryOfferLocationOutletContactNoObj
    {
        [DataMember]
        public string contactNo { set; get; }
    }


    //[Serializable]
    //[DataContract]
    //public class CategoryOfferMenuImagesObj
    //{
    //    [DataMember]
    //    public string menuImages { set; get; }
    //}
    [Serializable]
    [DataContract]
    public class CategoryOfferPopUpMenuImagesObj
    {
        [DataMember]
        public string url { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CategoryOfferReviewRatingObj
    {
        [DataMember]
        public string offerID { set; get; }
        [DataMember]
        public string reviewRatingID { set; get; }
        [DataMember]
        public string userID { set; get; }
        [DataMember]
        public string dateAdded { set; get; }
        [DataMember]
        public string rating { set; get; }
        [DataMember]
        public string review { set; get; }
        [DataMember]
        public string offerTitle { set; get; }
        [DataMember]
        public string merchantName { set; get; }
        [DataMember]
        public string userName { set; get; }
    }



    [Serializable]
    [DataContract]
    public class getFavouriteOfferResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }

        [DataMember]
        public List<OffersDataObj> data { set; get; }
    }


    [Serializable]
    [DataContract]
    public class getNearByOffersResponse : ReturnResponse
    {
        [DataMember]
        public List<NearByOffersDataObj> data { set; get; }

        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }
    }
    [Serializable]
    [DataContract]
    public class NearByOffersDataObj
    {
        [DataMember]
        public List<OfferDetailsObj> offerDetails { set; get; }

        [DataMember]
        public OutletData outletData { set; get; }
    }
    [Serializable]
    [DataContract]
    public class OfferDetailsObj
    {
        [DataMember]
        public string offerID { set; get; }
        [DataMember]
        public string offerTitle { set; get; }
        [DataMember]
        public string offerTagline { set; get; }
    }
    [Serializable]
    [DataContract]
    public class OutletData
    {
        [DataMember]
        public string outletName { set; get; }
        [DataMember]
        public string outletAddress { set; get; }
        [DataMember]
        public string latitude { set; get; }
        [DataMember]
        public string longitude { set; get; }
        [DataMember]
        public string minDistance { set; get; }
        [DataMember]
        public string merchantName { set; get; }
        [DataMember]
        public string merchantImage { set; get; }
    }


    [Serializable]
    [DataContract]
    public class searchOffersResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }

        [DataMember]
        public List<SearchOffersDataObj> data { set; get; }
    }
    [Serializable]
    [DataContract]
    public class SearchOffersDataObj
    {
        [DataMember]
        public string offerDesc { set; get; }
        [DataMember]
        public string merchantID { set; get; }
        [DataMember]
        public string offerCategoryID { set; get; }
        [DataMember]
        public string offerTitle { set; get; }
        [DataMember]
        public string offerTagline { set; get; }
        [DataMember]
        public string offerFromDate { set; get; }
        [DataMember]
        public string offerToDate { set; get; }
        [DataMember]
        public string offerImage { set; get; }
        [DataMember]
        public string offerListingImage { set; get; }
        [DataMember]
        public int discountValue { set; get; }
        [DataMember]
        public string estimatedSaving { set; get; }
        [DataMember]
        public string estimatedSavingText { set; get; }
        [DataMember]
        public string couponCodeQty { set; get; }
        [DataMember]
        public string offerDetailTemplate { set; get; }
        [DataMember]
        public string offerBannerTitleOne { set; get; }
        [DataMember]
        public string offerBannerTitleTwo { set; get; }
        [DataMember]
        public string merchantName { set; get; }
        [DataMember]
        public string merchantImage { set; get; }
        [DataMember]
        public string merchantDescription { set; get; }
        [DataMember]
        public string avgRating { set; get; }
        [DataMember]
        public string searchString { set; get; }
        [DataMember]
        public string minDistance { set; get; }
        [DataMember]
        public string location { set; get; }
        [DataMember]
        public List<string> offerImageArr { set; get; }
        [DataMember]
        public string tncDescription { set; get; }
    }



    [Serializable]
    [DataContract]
    public class getAppVoucherResponse : ReturnResponse
    {
        [DataMember]
        public List<AppVoucherDataObj> data { set; get; }
        [DataMember]
        public int count { set; get; }
        [DataMember]
        public string msg { set; get; }
    }
    [Serializable]
    [DataContract]
    public class AppVoucherDataObj
    {
        [DataMember]
        public string couponGenerationType { set; get; }
        [DataMember]
        public string offerTitle { set; get; }
        [DataMember]
        public string offerToDate { set; get; }
        [DataMember]
        public string merchantPin { set; get; }
        [DataMember]
        public string userID { set; get; }
        [DataMember]
        public string merchantName { set; get; }
        [DataMember]
        public string merchantImage { set; get; }
        [DataMember]
        public string couponCode { set; get; }
        [DataMember]
        public string barCode { set; get; }
    }




    [Serializable]
    [DataContract]
    public class appVoucherRedeemResponse : ReturnResponse
    {
        [DataMember]
        public List<VoucherRedeemDataObj> data { set; get; }
        [DataMember]
        public int count { set; get; }
        [DataMember]
        public string msg { set; get; }

    }
    [Serializable]
    [DataContract]
    public class VoucherRedeemDataObj
    {
        
    }

    [Serializable]
    [DataContract]
    public class getCountryListResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }

        [DataMember]
        public List<CountryListDataObj> data { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CountryListDataObj
    {
        [DataMember]
        public string countryID { set; get; }
        [DataMember]
        public string countryName { set; get; }
        [DataMember]
        public string countryCode { set; get; }
        [DataMember]
        public string isdCode { set; get; }
        [DataMember]
        public string countryImage { set; get; }
    }



    [Serializable]
    [DataContract]
    public class addReviewRatingResponse : ReturnResponse
    {
        [DataMember]
        public int count { set; get; }

        [DataMember]
        public string msg { set; get; }
    }
}
