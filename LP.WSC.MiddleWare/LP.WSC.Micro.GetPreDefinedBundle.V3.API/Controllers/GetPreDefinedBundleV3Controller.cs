using System;
using System.Collections.Generic;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using VMSA.Common.AuditLog;
using System.Net;
using System.Linq;

namespace LP.WSC.Micro.GetPreDefinedBundle.v3.API.Controllers
{
    [RoutePrefix("")]
    public class GetPreDefinedBundleV3Controller : ApiControllerMaster
    {
        [Route("PreDefined")]
        [HttpGet]
        public GetPreDefinedBundlesByProductCodeV3Response PreDefined(string productCodes, string MSISDN, bool? isIncludePromotion = false)
        {
            var param = new Dictionary<string, object>();

            param.Add("productCode", productCodes);
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesByProductCodeV3Response getPreDefinedBundlesResponse = new GetPreDefinedBundlesByProductCodeV3Response();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                         getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundlesByProductCode(productCodes, MSISDN);

                        getPreDefinedBundlesResponse.PreDefinedBundles = new List<GetPreDefinedBundlesByProductCodeV3>()
                        {
                            new GetPreDefinedBundlesByProductCodeV3
                            {
                                PreDefinedBundle= new List<PreDefinedBundleV3>()
                                {
                                    new PreDefinedBundleV3
                                    {
                                        ID= 1,
                                        Name="Hero",
                                        IsPopular= true,
                                        OriginalPrice= 140.000m,
                                        DiscountPercentage= 0.0m,
                                        DiscountedPrice= 70.000m,
                                        DiscountValue=0.0m,
                                        VATPercentage= 0.0m,
                                        DiscountedPriceVATExc= 70.0m,
                                        OriginalPriceVATExc= 140.0m,
                                        PaymentFrequency="Monthly",
                                        PlanCode="Hero",
                                        Plan=new List<PreDefinedPlan>()
                                        {
                                            new PreDefinedPlan
                                            {

                                              Name="10GB",
                                              Type= "DATA",
                                              Value= 10737418240.0,
                                              Unit= "bytes",
                                              PlanID= 54,
                                              ChargingType="RenewableBundle"

                                            },
                                            new PreDefinedPlan
                                            {
                                              Name="500Min",
                                              Type= "VOICE-LCL",
                                              Value= 30000000.0,
                                              Unit= "milliseconds",
                                              PlanID= 8,
                                              ChargingType="RenewableBundle"
                                            }
                                        },
                                        Promotions=new List<PackagePromotion>()
                                        {
                                            new PackagePromotion
                                            {
                                                PromotionCode="9_",
                                                Type="FreePlan",
                                                Value="{\"ID\":108,\"Type\":\"VOICE-ON-NET\",\"Unit\":\"MilliSeconds\",\"Value\":180000000,\"Duration\":0.0,\"Commitment\":0,\"PromotionDuration\":0,\"AlreadyUsed\":false,\"AlreadyStarted\":false,\"Worth\":0.0,\"IsOptional\":false,\"IsSelected\":false,\"GroupName\":null,\"WalletTopupTriggerValue\":null,\"IsDouble\":false}"
                                            },
                                              new PackagePromotion
                                            {
                                                PromotionCode="2_",
                                                Type="FreePlan",
                                                Value="{\"ID\":187,\"Type\":\"DATA\",\"Unit\":\"BYTES\",\"Value\":107374182400,\"Duration\":0.0,\"Commitment\":0,\"PromotionDuration\":0,\"AlreadyUsed\":false,\"AlreadyStarted\":false,\"Worth\":0.0,\"IsOptional\":false,\"IsSelected\":false,\"GroupName\":\"\",\"WalletTopupTriggerValue\":0.0,\"IsDouble\":true}"
                                            },
                                        }

                                    },
                                      new PreDefinedBundleV3
                                    {
                                        ID= 116,
                                        Name="Superstar100",
                                        IsPopular= false,
                                        OriginalPrice= 183.000m,
                                        DiscountPercentage= 0.0m,
                                        DiscountedPrice= 100.000m,
                                        DiscountValue=83.000m,
                                        VATPercentage= 0.0m,
                                        DiscountedPriceVATExc= 100.0m,
                                        OriginalPriceVATExc= 183.0m,
                                        PaymentFrequency="Monthly",
                                        PlanCode="Superstar100",
                                        Plan=new List<PreDefinedPlan>()
                                        {
                                            new PreDefinedPlan
                                            {

                                              Name="25GB",
                                              Type= "DATA",
                                              Value= 26843545600.0,
                                              Unit= "bytes",
                                              PlanID= 210,
                                              ChargingType="RenewableBundle"

                                            },
                                            new PreDefinedPlan
                                            {
                                              Name="750Min",
                                              Type= "VOICE-LCL",
                                              Value= 45000000.0,
                                              Unit= "milliseconds",
                                              PlanID= 211,
                                              ChargingType="RenewableBundle"
                                            }
                                        },
                                        Promotions=null,


                                    },
                                       new PreDefinedBundleV3
                                    {
                                        ID= 119,
                                        Name="Superstar150",
                                        IsPopular= false,
                                        OriginalPrice= 324.000m,
                                        DiscountPercentage= 0.0m,
                                        DiscountedPrice= 150.000m,
                                        DiscountValue=174.000m,
                                        VATPercentage= 0.0m,
                                        DiscountedPriceVATExc= 150.0m,
                                        OriginalPriceVATExc= 324.0m,
                                        PaymentFrequency="Monthly",
                                        PlanCode="Superstar150",
                                        Plan=new List<PreDefinedPlan>()
                                        {
                                            new PreDefinedPlan
                                            {

                                              Name="20GB",
                                              Type= "DATA",
                                              Value= 21474836480.0,
                                              Unit= "bytes",
                                              PlanID= 55,
                                              ChargingType="RenewableBundle"

                                            },
                                            new PreDefinedPlan
                                            {
                                              Name="3000 Min",
                                              Type= "VOICE-LCL",
                                              Value= 180000000.0,
                                              Unit= "milliseconds",
                                              PlanID= 213,
                                              ChargingType="RenewableBundle"
                                            }
                                        },
                                        Promotions=new List<PackagePromotion>()
                                        {
                                            new PackagePromotion
                                            {
                                                PromotionCode="9_",
                                                Type="FreePlan",
                                                Value="{\"ID\":108,\"Type\":\"VOICE-ON-NET\",\"Unit\":\"MilliSeconds\",\"Value\":180000000,\"Duration\":0.0,\"Commitment\":0,\"PromotionDuration\":0,\"AlreadyUsed\":false,\"AlreadyStarted\":false,\"Worth\":0.0,\"IsOptional\":false,\"IsSelected\":false,\"GroupName\":null,\"WalletTopupTriggerValue\":null,\"IsDouble\":false}"
                                            },
                                            new PackagePromotion
                                            {
                                                PromotionCode="2_Anghami6M",
                                                Type="FreePlan",
                                                Value="{\"ID\":185,\"Type\":\"ANGHAMI\",\"Unit\":\"BYTES\",\"Value\":0,\"Duration\":30.0,\"Commitment\":1,\"PromotionDuration\":180,\"AlreadyUsed\":false,\"AlreadyStarted\":false,\"Worth\":18.500,\"IsOptional\":true,\"IsSelected\":false,\"GroupName\":\"Content6M\",\"WalletTopupTriggerValue\":0.0,\"IsDouble\":false}"
                                            },
                                             new PackagePromotion
                                            {
                                                PromotionCode="2_USocial_20GB3K",
                                                Type="FreePlan",
                                                Value="{\"ID\":187,\"Type\":\"DATA-SOCIAL\",\"Unit\":\"BYTES\",\"Value\":107374182400,\"Duration\":0.0,\"Commitment\":0,\"PromotionDuration\":0,\"AlreadyUsed\":false,\"AlreadyStarted\":false,\"Worth\":0.0,\"IsOptional\":false,\"IsSelected\":false,\"GroupName\":\"\",\"WalletTopupTriggerValue\":0.0,\"IsDouble\":false}"
                                            },
                                              new PackagePromotion
                                            {
                                                PromotionCode="2_StarzPlay6M",
                                                Type="FreePlan",
                                                Value="{\"ID\":194,\"Type\":\"STARZPLAY\",\"Unit\":\"BYTES\",\"Value\":0,\"Duration\":30.0,\"Commitment\":1,\"PromotionDuration\":180,\"AlreadyUsed\":false,\"AlreadyStarted\":false,\"Worth\":7.000,\"IsOptional\":true,\"IsSelected\":false,\"GroupName\":\"Content6M\",\"WalletTopupTriggerValue\":0.0,\"IsDouble\":false}"
                                            }
                                        }

                                    }
                                },
                                ProductCode=1

                            }
                        };
                        getPreDefinedBundlesResponse.Response.Code = 8;
                        outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPreDefinedBundlesByProductCode");
                        return getPreDefinedBundlesResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }



                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (getPreDefinedBundlesResponse.Response.Code == 8)
                    return SendResponse(getPreDefinedBundlesResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getPreDefinedBundlesResponse;
                }

            }
        }
    }
}


