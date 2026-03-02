using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// The class will include operation logic related to Tygo plans to orchestrate logic between controller and business layer in the future.

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoPlansOperation : IDisposable
    {
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        public GetTygoPreDefinedBundlesByProductCodeResponse GetPreDefinedBundlesByProductCode(string productCodes, string MSISDN = null)
        {
            GetTygoPreDefinedBundlesByProductCodeResponse Response = new GetTygoPreDefinedBundlesByProductCodeResponse();
            TygoPlans TygoPlansObj = new TygoPlans();

            string responseCode = "-1";
          
            var singleBundle = TygoPlansObj.GetPreDefinedBundlesByProductCode(productCodes, MSISDN, out responseCode);
            Response.PreDefinedBundles = new List<GetTygoPreDefinedBundlesByProductCode> { singleBundle };
            
            if (responseCode == "-1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
            }
            else if (responseCode == "-100")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidServiceTypesFormat].Result;
                Response.Response.ErrorMessage = "Only product code 1 is supported";
            }
            else if (responseCode == "000")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public PlansStandardResponse MapToPlansStandardResponse(TygoPreDefinedBundle bundle)
        {
            var plan = bundle.Plan?.FirstOrDefault();
            var dataPlan = bundle.Plan?.FirstOrDefault(p => p.Type.ToString() == eServiceType.DATA.ToString());
            var socialDataPlan = bundle.Plan?.FirstOrDefault(p => p.Type.ToString() == eServiceType.DATA_SOCIAL.ToString());
            // Use VOICE_LCL first (local), fallback to VOICE_FLEXI (Flexi/roaming)
            var minutesPlan = bundle.Plan?.FirstOrDefault(p => p.Type.ToString() == eServiceType.VOICE_LCL.ToString())
                ?? bundle.Plan?.FirstOrDefault(p => p.Type.ToString() == eServiceType.VOICE_FLEXI.ToString());
            var smsPlan = bundle.Plan?.FirstOrDefault(p => p.Type.ToString() == eServiceType.SMS_LCL.ToString());

            double minutesInSideProvider = minutesPlan?.Value ?? 0;
            double smSForCurrentProvider = smsPlan?.Value ?? (minutesInSideProvider >= 0 ? minutesInSideProvider * 2 : minutesInSideProvider);

            int validityTimeInDays = plan?.Validity ?? 0;

            return new PlansStandardResponse
            {
                id = bundle.ID,
                name = bundle.Name ?? "",
                planTypeId = 3,
                simTypeId = 2,
                contractTypeId = 1,
                localInternt = (int)(dataPlan?.Value ?? 0),
                simTypeName = "eSIM",
                contractTypeName = "Prepaid",
                socialMedia = (int)(socialDataPlan?.Value ?? 0),
                price = bundle.OriginalPriceVATExc,
                priceVATInclDiscountIncl = bundle.PlanCardPrice,
                priceVATExcDiscountIncl = bundle.DiscountedPriceVATExc,
                priceVATInclDiscountExc = bundle.PriceWithVATExcDiscount,
                discountRate = (bundle.DiscountPercentage / 100m).ToString("0.00"),
                minutesInSideProvider = minutesInSideProvider,
                minutesOutSideProvider = minutesInSideProvider,
                validityTimeInDays = validityTimeInDays,
                isAutoRenew = false,
                isSupportFiveG = true,
                isVisitor = false,
                requiresPayment = true,
                localCallsAfterFreeMinutes = 0,
                dataAfterConsumingThePackage = 0,
                smSForCurrentProvider = smSForCurrentProvider,
                smSForOtherProvider = smSForCurrentProvider,
                internationalCalls = 0,
                internationalCallCountries = null,
                numberOfMultipleSims = 0,
                features = null,
                multipleSims = new MultipleSimsStandardResponse { isApplicable = 0, count = 0 },
                fairUsage = new FairUsageStandardResponse { isApplicable = 0, allowedUsageBeforeDowngrade = " ", speedAfterFairUsage = " " },
                dataRoaming = new DataRoamingStandardResponse { isApplicable = 0, value = 0 },
                dataRollover = new DataRolloverStandardResponse { isApplicable = 0, value = 0 },
                socialNetworks = ConvertSocialNetworks(bundle.Plan)
            };
        }


        private List<SocialNetworkStandardResponse> ConvertSocialNetworks(List<TygoPreDefinedPlan> plans)
        {
            List<SocialNetworkStandardResponse> list = new List<SocialNetworkStandardResponse>();
            foreach (var plan in plans)
            {
                foreach (var socialNetwork in plan.SocialChannels)
                {
                    SocialNetworkStandardResponse item = new SocialNetworkStandardResponse();                    
                    item.name = string.Equals(socialNetwork.Code, "INSTA", StringComparison.OrdinalIgnoreCase)
                                ? "INSTAGRAM" : socialNetwork.Code;
                    item.IsLimited = socialNetwork.IsLimited;

                    list.Add(item);
                }
            }
            return list;
        }
    }
}