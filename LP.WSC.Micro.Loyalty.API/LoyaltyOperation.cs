using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.Loyalty;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;

namespace LP.WSC.Micro.Loyalty.API
{
    public class LoyaltyOperation : OperationBase
    {
        private string BaseURL = ConfigurationManager.AppSettings["BasicAuthURL"].ToString();
        private string Username = ConfigurationManager.AppSettings["BasicAuthUsername"].ToString();
        private string Password = ConfigurationManager.AppSettings["BasicAuthPassword"].ToString();
        private string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public async Task<dynamic> getDashboardDataAsync(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            getDashboardDataResponse Result = new getDashboardDataResponse();

            var param = new Dictionary<string, object>();
            param.Add("xAction", "getDashboardData");
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);

            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = "0";
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //if (responseData.categoryData != null)
            //{
            //    Result.categoryData = responseData.categoryData.ToObject<List<CategoryDataObj>>();
            //}
            //else
            //{
            //    Result.categoryData = new List<CategoryDataObj>();
            //}

            //if (responseData.homesliderData != null)
            //{
            //    Result.homesliderData = responseData.homesliderData.ToObject<List<HomesliderDataObj>>();
            //}
            //else
            //{
            //    Result.homesliderData = new List<HomesliderDataObj>();
            //}

            //if (responseData.popularOffers != null)
            //{
            //    Result.popularOffers = responseData.popularOffers.ToObject<List<PopularOffersObj>>();
            //}
            //else
            //{
            //    Result.popularOffers = new List<PopularOffersObj>();
            //}


            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> getMyVoucherListAsync(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            getMyVoucherListResponse Result = new getMyVoucherListResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getMyVoucherList");
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);

            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.data = new List<VoucherListDataObj>();
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<VoucherListDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<VoucherListDataObj>();
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> totalSavingsAsync(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            totalSavingsResponse Result = new totalSavingsResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "totalSavings");
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.data = new List<TotalSavingsDataObj>();
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<TotalSavingsDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<TotalSavingsDataObj>();
            //}
            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //if (responseData.totalSavings != null)
            //{
            //    Result.totalSavings = responseData.totalSavings;
            //}

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> saveFeedbackAsync(string MSISDN, string feedbackContent, string Latitude, string Longitude, string apikey)
        {
            saveFeedbackResponse Result = new saveFeedbackResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "saveFeedback");
            param.Add("MSISDN", MSISDN);
            param.Add("feedbackContent", feedbackContent);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> addToFavoriteAsync(string MSISDN, int offerID, int favStatus, string Latitude, string Longitude, string apikey)
        {
            addToFavoriteResponse Result = new addToFavoriteResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "addToFavorite");
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("favStatus", favStatus);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;
            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<addToFavoriteDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<addToFavoriteDataObj>();
            //}

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> getOffersAsync(string MSISDN, int categoryID, int offerFilter, int offerSort, string pageNumber, string noOfRecords, string Latitude, string Longitude, string apikey)
        {
            getOffersResponse Result = new getOffersResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getOffers");
            param.Add("MSISDN", MSISDN);
            param.Add("categoryID", categoryID);
            param.Add("offerFilter", offerFilter);
            param.Add("offerSort", offerSort);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            if (!(string.IsNullOrEmpty(pageNumber) || pageNumber.Trim() == "0"))
            {
                param.Add("pageNumber", pageNumber);
            }
            if (!(string.IsNullOrEmpty(noOfRecords) || noOfRecords.Trim() == "0"))
            {
                param.Add("noOfRecords", noOfRecords);
            }

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<OffersDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<OffersDataObj>();
            //}

            //if (responseData.categoryData != null)
            //{
            //    Result.categoryData = responseData.categoryData.ToObject<List<OffersCategoryDataObj>>();
            //}
            //else
            //{
            //    Result.categoryData = new List<OffersCategoryDataObj>();
            //}

            //if (responseData.categoryFilterData != null)
            //{
            //    Result.categoryFilterData = responseData.categoryFilterData.ToObject<List<OffersCategoryFilterDataObj>>();
            //}
            //else
            //{
            //    Result.categoryFilterData = new List<OffersCategoryFilterDataObj>();
            //}

            //if (responseData.sortData != null)
            //{
            //    Result.sortData = responseData.sortData.ToObject<List<Dictionary<object, object>>>();
            //}
            //else
            //{
            //    Result.sortData = new List<Dictionary<object, object>>();
            //}


            //Result.msg = responseData.msg;

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> getCategoryOfferDetailsAsync(string MSISDN, int offerID, string Latitude, string Longitude, string apikey)
        {
            getCategoryOfferDetailsResponse Result = new getCategoryOfferDetailsResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getCategoryOfferDetails");
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //if (responseData.relatedOffers != null)
            //{
            //    Result.relatedOffers = responseData.relatedOffers.ToObject<List<OffersDataObj>>();
            //}
            //else
            //{
            //    Result.relatedOffers = new List<OffersDataObj>();
            //}

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<CategoryOfferDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<CategoryOfferDataObj>();
            //}

            //if (responseData.menuImages != null)
            //{
            //    Result.menuImages = responseData.menuImages.ToObject<List<string>>();
            //}
            //else
            //{
            //    Result.menuImages = new List<string>();
            //}

            //if (responseData.popUpMenuImages != null)
            //{
            //    Result.popUpMenuImages = responseData.popUpMenuImages.ToObject<List<CategoryOfferPopUpMenuImagesObj>>();
            //}
            //else
            //{
            //    Result.popUpMenuImages = new List<CategoryOfferPopUpMenuImagesObj>();
            //}

            //if (responseData.isAppMenu != null)
            //{
            //    Result.isAppMenu = responseData.isAppMenu;
            //}

            //if (responseData.reviewRating != null)
            //{
            //    Result.reviewRating = responseData.reviewRating.ToObject<List<CategoryOfferReviewRatingObj>>();
            //}
            //else
            //{
            //    Result.reviewRating = new List<CategoryOfferReviewRatingObj>();
            //}

            //if (responseData.isReviewSubmit != null)
            //{
            //    Result.isReviewSubmit = responseData.isReviewSubmit;
            //}
            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> getFavouriteOfferAsync(string MSISDN, string pageNumber, string noOfRecords, string Latitude, string Longitude, string apikey)
        {
            getFavouriteOfferResponse Result = new getFavouriteOfferResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getFavouriteOffer");
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            if (!(string.IsNullOrEmpty(pageNumber) || pageNumber.Trim() == "0"))
            {
                param.Add("pageNumber", pageNumber);
            }
            if (!(string.IsNullOrEmpty(noOfRecords) || noOfRecords.Trim() == "0"))
            {
                param.Add("noOfRecords", noOfRecords);
            }

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<OffersDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<OffersDataObj>();
            //}



            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> getNearByOffersAsync(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            getNearByOffersResponse Result = new getNearByOffersResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getNearByOffers");
            param.Add("MSISDN", MSISDN);
            param.Add("latitude", Latitude);
            param.Add("longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}
            //if (responseData.count == 0)
            //{
            //    Result.count = responseData.count;
            //    Result.msg = responseData.msg;
            //}

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<NearByOffersDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<NearByOffersDataObj>();
            //}

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> searchOffersAsync(string MSISDN, string searchKey, string pageNumber, string noOfRecords, string Latitude, string Longitude, string apikey)
        {
            searchOffersResponse Result = new searchOffersResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "searchOffers");
            param.Add("MSISDN", MSISDN);
            param.Add("searchKey", searchKey);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            if (!(string.IsNullOrEmpty(pageNumber) || pageNumber.Trim() == "0"))
            {
                param.Add("pageNumber", pageNumber);
            }
            if (!(string.IsNullOrEmpty(noOfRecords) || noOfRecords.Trim() == "0"))
            {
                param.Add("noOfRecords", noOfRecords);
            }

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<SearchOffersDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<SearchOffersDataObj>();
            //}



            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> getAppVoucherAsync(string MSISDN, int offerID, string Latitude, string Longitude, string apikey)
        {
            getAppVoucherResponse Result = new getAppVoucherResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getAppVoucher");
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);


            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.data = new List<AppVoucherDataObj>();
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<AppVoucherDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<AppVoucherDataObj>();
            //}


            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> appVoucherRedeemAsync(string MSISDN, int offerID, string couponCode, int outletPin, string Latitude, string Longitude, string apikey, bool redeemNow)
        {
            appVoucherRedeemResponse Result = new appVoucherRedeemResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "appVoucherRedeem");
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("couponCode", couponCode);
            param.Add("outletPin", outletPin);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);
            param.Add("redeemNow", redeemNow);


            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.data = new List<VoucherRedeemDataObj>();
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<VoucherRedeemDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<VoucherRedeemDataObj>();
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> getCountryListAsync(string MSISDN, string Latitude, string Longitude, string apikey)
        {
            getCountryListResponse Result = new getCountryListResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getCountryList");
            param.Add("MSISDN", MSISDN);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.data = new List<CountryListDataObj>();
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<CountryListDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<CountryListDataObj>();
            //}

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }

        public async Task<dynamic> addReviewRatingAsync(string MSISDN, int offerID, int rating, string review, string Latitude, string Longitude, string apikey)
        {
            addReviewRatingResponse Result = new addReviewRatingResponse();
            if (!string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = !MSISDN.StartsWith(COUNTRY_CODE) ? CommonUtilites.AddCountryCodeToMSISDN(MSISDN) : MSISDN;
            }
            var param = new Dictionary<string, object>();
            param.Add("xAction", "addReviewRating");
            param.Add("MSISDN", MSISDN);
            param.Add("offerID", offerID);
            param.Add("rating", rating);
            param.Add("review", review);
            param.Add("Latitude", Latitude);
            param.Add("Longitude", Longitude);
            param.Add("apiKey", apikey);

            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }


        public async Task<string> PostURL(Dictionary<string, object> postData)
        {
            try
            {
                var formString = string.Join("&", postData.Select(x => string.Format("{0}={1}", x.Key, x.Value)));
                var bytes = Encoding.UTF8.GetBytes(formString);

                var request = WebRequest.CreateHttp(BaseURL);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(Username + ":" + Password));
                request.Headers.Add("Authorization", "Basic " + encoded);

                using (var reqStream = await request.GetRequestStreamAsync())
                {
                    await reqStream.WriteAsync(bytes, 0, bytes.Length);
                }

                WebResponse response = await request.GetResponseAsync();

                //HttpWebResponse webresponse = (HttpWebResponse)response;
                //var statusCode = webresponse.StatusCode;

                using (var respStream = response.GetResponseStream())
                {
                    using (var reader = new StreamReader(respStream))
                    {
                        return await reader.ReadToEndAsync();
                    }
                }
            }
            catch (WebException e)
            {
                return e.Message;
            }
        }

        public async Task<dynamic> getSavedVoucher(string apiKey, string MSISDN)
        {
           
            var param = new Dictionary<string, object>();
            param.Add("xAction", "getSavedVoucher");
            param.Add("apiKey", apiKey);
            //param.Add("userID", userID);
            param.Add("MSISDN", MSISDN);
            string response = await PostURL(param);
            dynamic responseData = JsonConvert.DeserializeObject(response);
            return responseData;
            //if (responseData.status != null)
            //{
            //    switch ((string)responseData.status)
            //    {
            //        case "401":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyMissingAPIKey].Result;
            //            return Result;

            //        case "402":
            //            Result.Response = (new ValidationMsg())[ResponseCode.LoyaltyInvalidAPIKey].Result;
            //            return Result;

            //        case "800":
            //            Result.data = new List<CountryListDataObj>();
            //            Result.count = 0;
            //            Result.msg = responseData.msg;
            //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //            return Result;
            //    }
            //}

            //Result.count = responseData.count;
            //Result.msg = responseData.msg;

            //if (responseData.data != null)
            //{
            //    Result.data = responseData.data.ToObject<List<CountryListDataObj>>();
            //}
            //else
            //{
            //    Result.data = new List<CountryListDataObj>();
            //}

            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //return Result;
        }
    }
}