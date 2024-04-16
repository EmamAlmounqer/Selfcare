using LP.WSC.Core.General;
using LP.WSC.Micro.StoreFront.DataContract;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.StoreFront.API.Controllers
{
    [RoutePrefix("")]
    public class StoreFrontController : ApiControllerMaster
    {
        [APIResponse(-29, "General error.")]
        [HttpGet]
        [Route("Categories")]
        public CategoryListResponse CategoryList(string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            CategoryListResponse returnParam = new CategoryListResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (StoreFrontOperation frontOperation = new StoreFrontOperation())
                    {
                        CategoryListResponse result = frontOperation.CategoryList(msisdn);
                        returnParam = result;
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CategoryList");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        [APIResponse(-29, "General error.")]
        [HttpGet]
        [Route("HomePageCards")]
        public HomePageCardsResponse HomePageCards()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            HomePageCardsResponse returnParam = new HomePageCardsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (StoreFrontOperation frontOperation = new StoreFrontOperation())
                    {
                        returnParam = frontOperation.HomePageCards();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "HomePageCards");

                    }
                }

                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [APIResponse(-29, "General error.")]
        [HttpGet]
        [Route("ChangePlanCards")]
        public ChangePlanCardsResponse ChangePlanCards(string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            ChangePlanCardsResponse returnParam = new ChangePlanCardsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (StoreFrontOperation frontOperation = new StoreFrontOperation())
                    {
                        returnParam = frontOperation.ChangePlanCards(msisdn);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ChangePlanCards");

                    }
                }

                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [APIResponse(-29, "General error.")]
        [HttpGet]
        [Route("GetSubCategoryById")]
        public GetSubCategoryByIdResponse GetSubCategoryById(int id, string msisdn)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "subCategoryId", id } };
            GetSubCategoryByIdResponse returnParam = new GetSubCategoryByIdResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (StoreFrontOperation frontOperation = new StoreFrontOperation())
                    {
                        returnParam = frontOperation.GetSubCategoryById(id, msisdn);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetSubCategoryById");

                    }
                }

                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [APIResponse(-29, "General error.")]
        [HttpGet]
        [Route("PrepaidPlans")]
        public PrepaidPlansExplorerResponse PrepaidPlans()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            PrepaidPlansExplorerResponse returnParam = new PrepaidPlansExplorerResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (StoreFrontOperation storefrontOperation = new StoreFrontOperation())
                    {
                        returnParam = storefrontOperation.ChangePrepaidPlanCards();
                        //     returnParam.Cards = new List<Card>() {
                        //    new Card(){
                        //              Order=1,
                        //              Shape="VerticalCard",
                        //              CardList=new List<CardDetails>()
                        //              {
                        //                new CardDetails(){
                        //                Type = "PlanInformationBanner",
                        //               PlanName = "Virgin150",
                        //ProductCode =  1,
                        // ImageSize = "Medium",
                        // WebImage= false,
                        // ImageKey =  "card_1377_image",
                        //Order = 1,
                        //CTA = "plans_card_tap",
                        //ExtraDetails = "{\"ID\":2528,\"Name\":\"Virgin150\",\"IsPopular\":false,\"OriginalPrice\":150.000,\"DiscountPercentage\":0.0,\"DiscountedPrice\":150.000,\"DiscountValue\":0.0,\"VATPercentage\":0.0,\"DiscountedPriceVATExc\":150.0,\"OriginalPriceVATExc\":187.0,\"PaymentFrequency\":\"Monthly\",\"PlanCode\":\"Virgin150\",\"Plan\":[{\"Name\":\"55GB\",\"Type\":\"DATA\",\"Value\":59055800320.0,\"Unit\":\"bytes\",\"PlanID\":925,\"ChargingType\":\"RenewableBundle\",\"Validity\":30},{\"Name\":\"3000Min-NEW\",\"Type\":\"VOICE-LCL\",\"Value\":180000000.0,\"Unit\":\"milliseconds\",\"PlanID\":926,\"ChargingType\":\"RenewableBundle\",\"Validity\":30}],\"Promotions\":[{\"Type\":\"FreePlan\",\"Value\":\"{\\\"ID\\\":194,\\\"Type\\\":\\\"STARZPLAY\\\",\\\"Unit\\\":\\\"BYTES\\\",\\\"Value\\\":0,\\\"Duration\\\":30.0,\\\"Commitment\\\":1,\\\"PromotionDuration\\\":180,\\\"AlreadyUsed\\\":false,\\\"AlreadyStarted\\\":false,\\\"Worth\\\":40.000,\\\"IsOptional\\\":true,\\\"IsSelected\\\":false,\\\"GroupName\\\":\\\"Content6M\\\",\\\"WalletTopupTriggerValue\\\":0.0,\\\"IsDouble\\\":false,\\\"WalletTopupTriggerValueV2\\\":0.0,\\\"PromotionClass\\\":null,\\\"ExtensionPeriodInDays\\\":0,\\\"IsMetrics\\\":false,\\\"SelectedPackages\\\":null,\\\"DiscountAmount\\\":0.0,\\\"IsCVM\\\":false,\\\"IsStandAlone\\\":false}\",\"PromotionCode\":\"2_StarzPlay6M\",\"IsMetrics\":false,\"ExtendedValidity\":0,\"Validity\":0},{\"Type\":\"FreePlan\",\"Value\":\"{\\\"ID\\\":517,\\\"Type\\\":\\\"DATA-SOCIAL\\\",\\\"Unit\\\":\\\"BYTES\\\",\\\"Value\\\":-1,\\\"Duration\\\":30.0,\\\"Commitment\\\":0,\\\"PromotionDuration\\\":0,\\\"AlreadyUsed\\\":false,\\\"AlreadyStarted\\\":false,\\\"Worth\\\":0.0,\\\"IsOptional\\\":false,\\\"IsSelected\\\":true,\\\"GroupName\\\":null,\\\"WalletTopupTriggerValue\\\":0.0,\\\"IsDouble\\\":false,\\\"WalletTopupTriggerValueV2\\\":0.0,\\\"PromotionClass\\\":null,\\\"ExtensionPeriodInDays\\\":0,\\\"IsMetrics\\\":false,\\\"SelectedPackages\\\":null,\\\"DiscountAmount\\\":0.0,\\\"IsCVM\\\":false,\\\"IsStandAlone\\\":false}\",\"PromotionCode\":\"2_UnlimitedSocial_55GB3000Min\",\"IsMetrics\":false,\"ExtendedValidity\":0,\"Validity\":0},{\"Type\":\"FreePlan\",\"Value\":\"{\\\"ID\\\":964,\\\"Type\\\":\\\"STC\\\",\\\"Unit\\\":\\\"BYTES\\\",\\\"Value\\\":0,\\\"Duration\\\":30.0,\\\"Commitment\\\":1,\\\"PromotionDuration\\\":180,\\\"AlreadyUsed\\\":false,\\\"AlreadyStarted\\\":false,\\\"Worth\\\":5.000,\\\"IsOptional\\\":true,\\\"IsSelected\\\":false,\\\"GroupName\\\":\\\"Content6M\\\",\\\"WalletTopupTriggerValue\\\":0.0,\\\"IsDouble\\\":false,\\\"WalletTopupTriggerValueV2\\\":0.0,\\\"PromotionClass\\\":null,\\\"ExtensionPeriodInDays\\\":0,\\\"IsMetrics\\\":false,\\\"SelectedPackages\\\":null,\\\"DiscountAmount\\\":0.0,\\\"IsCVM\\\":false,\\\"IsStandAlone\\\":false}\",\"PromotionCode\":\"2_STCTV6M\",\"IsMetrics\":false,\"ExtendedValidity\":0,\"Validity\":0}],\"MonthlyNetCost\":150.000,\"MonthlyDiscountedPrice\":150.000,\"simType\":\"both\"}"
                        //                }

                        //              }

                        //    },
                        //    new Card(){
                        //              Order=2,
                        //              Shape="VerticalCard",
                        //              CardList=new List<CardDetails>()
                        //              {
                        //                new CardDetails(){
                        //                Type = "PlanInformationBanner",
                        //               PlanName = "Virgin150",
                        //ProductCode =  1,
                        // ImageSize = "Medium",
                        // WebImage= false,
                        // ImageKey =  "card_1378_image",
                        //Order = 1,
                        //CTA = "plans_card_tap",
                        //ExtraDetails = "{\"ID\":2528,\"Name\":\"Virgin150\",\"IsPopular\":false,\"OriginalPrice\":150.000,\"DiscountPercentage\":0.0,\"DiscountedPrice\":150.000,\"DiscountValue\":0.0,\"VATPercentage\":0.0,\"DiscountedPriceVATExc\":150.0,\"OriginalPriceVATExc\":187.0,\"PaymentFrequency\":\"Monthly\",\"PlanCode\":\"Virgin150\",\"Plan\":[{\"Name\":\"55GB\",\"Type\":\"DATA\",\"Value\":59055800320.0,\"Unit\":\"bytes\",\"PlanID\":925,\"ChargingType\":\"RenewableBundle\",\"Validity\":30},{\"Name\":\"3000Min-NEW\",\"Type\":\"VOICE-LCL\",\"Value\":180000000.0,\"Unit\":\"milliseconds\",\"PlanID\":926,\"ChargingType\":\"RenewableBundle\",\"Validity\":30}],\"Promotions\":[{\"Type\":\"FreePlan\",\"Value\":\"{\\\"ID\\\":194,\\\"Type\\\":\\\"STARZPLAY\\\",\\\"Unit\\\":\\\"BYTES\\\",\\\"Value\\\":0,\\\"Duration\\\":30.0,\\\"Commitment\\\":1,\\\"PromotionDuration\\\":180,\\\"AlreadyUsed\\\":false,\\\"AlreadyStarted\\\":false,\\\"Worth\\\":40.000,\\\"IsOptional\\\":true,\\\"IsSelected\\\":false,\\\"GroupName\\\":\\\"Content6M\\\",\\\"WalletTopupTriggerValue\\\":0.0,\\\"IsDouble\\\":false,\\\"WalletTopupTriggerValueV2\\\":0.0,\\\"PromotionClass\\\":null,\\\"ExtensionPeriodInDays\\\":0,\\\"IsMetrics\\\":false,\\\"SelectedPackages\\\":null,\\\"DiscountAmount\\\":0.0,\\\"IsCVM\\\":false,\\\"IsStandAlone\\\":false}\",\"PromotionCode\":\"2_StarzPlay6M\",\"IsMetrics\":false,\"ExtendedValidity\":0,\"Validity\":0},{\"Type\":\"FreePlan\",\"Value\":\"{\\\"ID\\\":517,\\\"Type\\\":\\\"DATA-SOCIAL\\\",\\\"Unit\\\":\\\"BYTES\\\",\\\"Value\\\":-1,\\\"Duration\\\":30.0,\\\"Commitment\\\":0,\\\"PromotionDuration\\\":0,\\\"AlreadyUsed\\\":false,\\\"AlreadyStarted\\\":false,\\\"Worth\\\":0.0,\\\"IsOptional\\\":false,\\\"IsSelected\\\":true,\\\"GroupName\\\":null,\\\"WalletTopupTriggerValue\\\":0.0,\\\"IsDouble\\\":false,\\\"WalletTopupTriggerValueV2\\\":0.0,\\\"PromotionClass\\\":null,\\\"ExtensionPeriodInDays\\\":0,\\\"IsMetrics\\\":false,\\\"SelectedPackages\\\":null,\\\"DiscountAmount\\\":0.0,\\\"IsCVM\\\":false,\\\"IsStandAlone\\\":false}\",\"PromotionCode\":\"2_UnlimitedSocial_55GB3000Min\",\"IsMetrics\":false,\"ExtendedValidity\":0,\"Validity\":0},{\"Type\":\"FreePlan\",\"Value\":\"{\\\"ID\\\":964,\\\"Type\\\":\\\"STC\\\",\\\"Unit\\\":\\\"BYTES\\\",\\\"Value\\\":0,\\\"Duration\\\":30.0,\\\"Commitment\\\":1,\\\"PromotionDuration\\\":180,\\\"AlreadyUsed\\\":false,\\\"AlreadyStarted\\\":false,\\\"Worth\\\":5.000,\\\"IsOptional\\\":true,\\\"IsSelected\\\":false,\\\"GroupName\\\":\\\"Content6M\\\",\\\"WalletTopupTriggerValue\\\":0.0,\\\"IsDouble\\\":false,\\\"WalletTopupTriggerValueV2\\\":0.0,\\\"PromotionClass\\\":null,\\\"ExtensionPeriodInDays\\\":0,\\\"IsMetrics\\\":false,\\\"SelectedPackages\\\":null,\\\"DiscountAmount\\\":0.0,\\\"IsCVM\\\":false,\\\"IsStandAlone\\\":false}\",\"PromotionCode\":\"2_STCTV6M\",\"IsMetrics\":false,\"ExtendedValidity\":0,\"Validity\":0}],\"MonthlyNetCost\":150.000,\"MonthlyDiscountedPrice\":150.000,\"simType\":\"both\"}"
                        //                }

                        //              }

                        //    },

                        //     };
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PrepaidPlansExplorer");

                    }
                }

                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
    }
}
