using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.FamilyOffers.DataContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.Micro.FamilyOffers
{
    public class FamilyOffersOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        public FamilyOffersListResponse OffersList(string MSISDN,bool Is5G)
        {
            FamilyOffersListResponse Response = new FamilyOffersListResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = null;
            List<CustomersOffers> ApplayedOffer = null;
            ESimDetails SimType;
            UserSelectedPlan UserPlan = null;
            int[] serviceIds = { };
            string ListOffPAYGPlan = "2,1";
            bool PromoUsed = false;
            bool isApplied = false;
            System.Collections.Generic.Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
            PromotionService.PromotionBenefit promotionBenefit = new PromotionService.PromotionBenefit();
            Response.Offers = new List<FamilyOffer>();
            if (ClientContext.Instance != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                CustomerAgeRange pendingNumber = null;
                using (WSCEntities db = new WSCEntities())
                {
                    List<OffersDetail> OffersList = null;
                    if (Is5G==false)
                     OffersList = db.OffersDetail.Where(x=>x.PreRequisite!="5G").ToList();
                    else
                        OffersList = db.OffersDetail.Where(x => x.PreRequisite == "5G").ToList();

                    if (MSISDN != null)
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }

                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                        if (NumbersDetails != null)
                            ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == NumbersDetails.RegId && x.BookedNumberId == NumbersDetails.ID).ToList();
                    }



                    if (NumbersDetails != null)
                    {
                        pendingNumber = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == RegID);
                        SimType = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == NumbersDetails.ID && x.IsValid == true);
                        if (NumbersDetails.BookingStatus != 1)
                            UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == NumbersDetails.ID);
                        else if (NumbersDetails.IsPrimary == false)
                        {
                            serviceIds = Array.ConvertAll<string, int>(ListOffPAYGPlan.Split(',').ToArray(), int.Parse);
                        }
                        else
                        {
                            POPlanServices POclient = new POPlanServices();
                            var currents = POclient.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                            if (resultCode.ErrorCode == "000")
                            {

                                if (currents.CustomerServices.Any(y => y.FreePlanSubscription != null))
                                    PromoUsed = currents.CustomerServices.Any(x => x.FreePlanSubscription?.PluginCode == OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode);
                            }

                        }
                    }
                    else
                    {
                        pendingNumber = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == RegID);
                        if (pendingNumber == null)
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.youDonthavependingRequest].Result;
                            return Response;
                        }
                        if (pendingNumber.SubRegId != RegID)
                        {
                            ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == pendingNumber.SubRegId).ToList();
                            SimType = db.ESimDetails.FirstOrDefault(x => x.RegID == pendingNumber.SubRegId && x.IsValid == true);

                            UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == pendingNumber.SubRegId);
                        }
                        else
                        {
                            if (pendingNumber.BookedNumberId != null && pendingNumber.Booked_Numbers != null && (pendingNumber.Booked_Numbers.ReservationStatus == (int)ReservationType.commit || pendingNumber.Booked_Numbers.ReservationStatus == (int)ReservationType.initial) && pendingNumber.Booked_Numbers.BookingStatus == 0)
                            {
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == pendingNumber.MainRegId && x.BookedNumberId == pendingNumber.BookedNumberId).ToList();
                                SimType = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == pendingNumber.BookedNumberId && x.IsValid == true);

                                UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == pendingNumber.BookedNumberId);
                            }
                            else
                            {
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == pendingNumber.MainRegId && x.BookedNumberId == null).ToList();
                                SimType = db.ESimDetails.FirstOrDefault(x => x.RegID == RegID && x.IsValid == true && x.BookedNumberID == null);

                                UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == RegID && x.BookedNumberId == null);

                            }

                        }

                    }



                    if (UserPlan != null)
                    {
                        serviceIds = Array.ConvertAll<string, int>(UserPlan.SubscriptionTypeIDs.Split(',').ToArray(), int.Parse);

                    }
                    else
                    {
                        serviceIds = Array.ConvertAll<string, int>(ListOffPAYGPlan.Split(',').ToArray(), int.Parse);
                    }

                    if (SimType != null)
                    {
                        if (SimType.IsESIM == true)
                        {
                            promotionDetails = new Dictionary<string, string> { { "SimType", "eSim" } };
                            isApplied = true;
                        }
                        else
                        {
                            promotionDetails = new Dictionary<string, string> { { "SimType", "Nourmal" } };
                        }
                    }
                    else
                    {
                        promotionDetails = new Dictionary<string, string> { { "SimType", "" } };
                    }

                    PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                    int ProductCode = 1;
                    if (NumbersDetails != null)
                        ProductCode = GetProductCodeByMSISDN(RegID, MSISDN);
                    else
                        ProductCode = GetProductCodeByRegid(pendingNumber.SubRegId ?? 0);



                    if (OffersList.Any(x => x.PreRequisite == "Esim"))
                    {
                        if (!PromoUsed)
                        {

                            bool _IsApplied = false;
                            if (ApplayedOffer != null && ApplayedOffer.Count() > 0)
                            {
                                int? Promo = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId;

                                if (ApplayedOffer.Where(x => x.PromotionId == Promo) != null && ApplayedOffer.Where(x => x.PromotionId == Promo).Count() > 0)
                                {
                                    _IsApplied = true;
                                }
                            }
                            else
                            {
                                _IsApplied = false;
                            }
                            if (!(SimType != null && SimType.IMSI != null))
                            {
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode, MSISDN, serviceIds, promotionDetails);
                                }
                                if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                                {

                                    Response.Offers = new List<FamilyOffer>()
                            {
                                new FamilyOffer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey="",
                                    OfferType=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").OfferType,
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=_IsApplied,//promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising?? true,
                                    GroupName =OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").GroupName,
                                    PromoCode = null,
                                    IsAdvertising = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                }
                            };
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                else
                                {
                                    Response.Offers = new List<FamilyOffer>()
                            {
                                new FamilyOffer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey="",
                                    OfferType=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").OfferType,
                                    Name = "eSim Double Plan",
                                    Unit = "BYTES",
                                    Value=0,
                                    IsApplied=_IsApplied,//SimType?.IsESIM??false,
                                    IsEligible=true,
                                    IsOfferRemovable = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising??true,
                                    GroupName=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").GroupName,
                                    PromoCode = null,
                                    IsAdvertising = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                }
                            };
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                            }
                            else
                            {
                                if (NumbersDetails != null && NumbersDetails.BookingStatus == 1)
                                {
                                    using (new OperationContextScope(client.InnerChannel))
                                    {
                                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                        promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode, MSISDN, serviceIds, promotionDetails);
                                    }
                                    if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                                    {

                                        Response.Offers = new List<FamilyOffer>()
                            {
                                new FamilyOffer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey="",
                                    OfferType=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").OfferType,
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan?.Unit,
                                    Value=0,//promotionBenefit.FreePlan?.Value,
                                    IsApplied=_IsApplied,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising??true,
                                    GroupName = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").GroupName,
                                    PromoCode = null,
                                    IsAdvertising = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                }
                            };
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                    else
                                    {
                                        Response.Offers = new List<FamilyOffer>();

                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    promotionDetails = new Dictionary<string, string> { { "SimType", "eSim" } };
                                    using (new OperationContextScope(client.InnerChannel))
                                    {
                                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                        promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode, MSISDN, serviceIds, promotionDetails);
                                    }



                                    if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                                    {

                                        Response.Offers = new List<FamilyOffer>()
                            {
                                new FamilyOffer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").NavigationKey,
                                    OfferType=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").OfferType,
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=_IsApplied,//SimType?.IsESIM ?? false,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising??true,
                                    GroupName=OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").GroupName,
                                    PromoCode = null,
                                    IsAdvertising = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                }
                            };

                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                    }
                                    else
                                    {
                                        Response.Offers = new List<FamilyOffer>();

                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                    }
                                }

                            }
                        }
                        else
                        {
                            Response.Offers = new List<FamilyOffer>();
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }

                    }

                    if (OffersList.Any(x => x.PreRequisite != "Esim"))
                    {
                        bool _IsApplied = false;
                        OffersList.Remove(OffersList.FirstOrDefault(x => x.PreRequisite == "Esim"));
                        LP.WSC.Micro.FamilyOffers.PromotionService.PromotionBenefit oPromotionDetails = new LP.WSC.Micro.FamilyOffers.PromotionService.PromotionBenefit();
                        foreach (var Offer in OffersList)
                        {

                            if (ApplayedOffer != null && ApplayedOffer.Count() > 0)
                            {
                                if (ApplayedOffer.Where(x => x.PromotionId == Offer.PromotionId && x.PluginCode == Offer.PluginCode) != null && ApplayedOffer.Where(x => x.PromotionId == Offer.PromotionId && x.PluginCode == Offer.PluginCode).Count() > 0)
                                {
                                    _IsApplied = true;
                                }
                                else
                                {
                                    _IsApplied = false;
                                }
                            }
                            else
                            {
                                _IsApplied = false;

                            }
                            if (MSISDN != null && NumbersDetails.BookingStatus == 0)
                            {
                                //PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {

                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, null, null);
                                }
                            }
                            else
                            {
                                //PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {

                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, null, null, promotionDetails);
                                }
                            }

                            if (oPromotionDetails != null && (oPromotionDetails.IsApplicable == true || (MSISDN == null || NumbersDetails.BookingStatus == 0)))
                            {
                                if (Response.Offers == null)
                                {
                                    Response.Offers = new List<FamilyOffer>();
                                }
                                FamilyOffer oNewFamilyOffer = new FamilyOffer();
                                oNewFamilyOffer.PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode;
                                if (Offer.OfferType == "UNLIMITED_MINUTES")
                                {
                                    oNewFamilyOffer.Name = "UnlimitedLocalMin";
                                }
                                else
                                {
                                    oNewFamilyOffer.Name = oPromotionDetails.Name;
                                }
                                oNewFamilyOffer.Unit = "";//oPromotionDetails.PromotionBenefit.FreePlan.Unit;
                                oNewFamilyOffer.Value = 0;//oPromotionDetails.PromotionBenefit.FreePlan.Value;
                                oNewFamilyOffer.NavigationKey = "";

                                oNewFamilyOffer.IsApplied = Offer.OfferType == "Amount_Discount" ? oPromotionDetails.IsAllowed : _IsApplied;
                                oNewFamilyOffer.IsEligible = Offer.OfferType == "Amount_Discount" ? oPromotionDetails.IsAllowed : true;

                                oNewFamilyOffer.OfferType = Offer.OfferType;
                                oNewFamilyOffer.IsOfferRemovable = Offer.IsAdvertising ?? true;
                                oNewFamilyOffer.GroupName = Offer.GroupName;
                                oNewFamilyOffer.PromoCode = null;
                                oNewFamilyOffer.IsAdvertising = Offer.IsAdvertising ?? false;
                                oNewFamilyOffer.PromotionDuration = oPromotionDetails?.FreePlan?.Duration ?? 30;
                                if ((ApplayedOffer == null || ApplayedOffer.Count() == 0) && Offer.OfferType == "DOUBLE_DATA")
                                    oNewFamilyOffer.IsApplied = true;
                                Response.Offers.Add(oNewFamilyOffer);

                            }
                        }


                    }

                    //---- Add BTL Promo To the List 
                    List<PromoCode> BTLPromotions = db.PromoCode.ToList();
                    List<PromoForLater> SelectedBTLPromo = null;
                    if (NumbersDetails != null && NumbersDetails.BookingStatus == 1)
                    {
                        SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == pendingNumber.SubRegId && x.IsReserved == true && x.BookedNumberID == NumbersDetails.ID).ToList();
                    }
                    else
                    {
                        if (NumbersDetails != null)
                            SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == pendingNumber.SubRegId && x.IsReserved == true && (x.BookedNumberID == 0 || x.BookedNumberID == NumbersDetails.ID)).ToList();
                        else
                        {

                            if (pendingNumber.BookedNumberId != null)
                                SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == pendingNumber.SubRegId && x.IsReserved == true && x.BookedNumberID == pendingNumber.BookedNumberId).ToList();
                            else
                                SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == pendingNumber.SubRegId && x.IsReserved == true /*&& x.BookedNumberID == 0*/).ToList();


                        }
                    }
                    if (SelectedBTLPromo != null && SelectedBTLPromo.Count > 0)
                    {
                        if(NumbersDetails == null)
                        {
                            NumbersDetails = new Booked_Numbers();
                            NumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.ID == pendingNumber.BookedNumberId);
                        }
                        List<RedeemedPromotion> _redeemedPromotion = db.RedeemedPromotion.Where(x => x.RegID == pendingNumber.MainRegId).ToList();
                        foreach (var promo in SelectedBTLPromo)
                        {
                            bool isPromoUsed = false;

                            if (_redeemedPromotion != null && _redeemedPromotion.Count > 0 && _redeemedPromotion.Any(x => x.PromoCodeID == promo.PromoCodeID))
                            {
                                isPromoUsed = true;
                            }

                            if (!isPromoUsed)
                            {
                                var promoDetails = BTLPromotions.FirstOrDefault(x => x.ID == promo.PromoCodeID && x.ExpiryDate >= DateTime.Now);


                                bool _IsApplied = false;
                                if (ApplayedOffer != null && ApplayedOffer.Count() > 0)
                                {
                                    if (ApplayedOffer.Where(x => (int)x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode) != null && ApplayedOffer.Where(x => (int)x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode).Count() > 0)
                                    {
                                        _IsApplied = true;
                                    }
                                    else
                                    {
                                        if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                                        {
                                            foreach (var applayedOffer in ApplayedOffer)
                                            {
                                                isApplied = promoDetails.ExtraPromoCode.Any(x => x.PromoID == applayedOffer.PromotionId && x.PluginCode == applayedOffer.PluginCode);
                                                if (isApplied) break;

                                            }

                                        }
                                        _IsApplied = false;
                                    }
                                }
                                else
                                {
                                    _IsApplied = false;

                                }

                                PromotionService.PromotionServiceClient Poclient = new PromotionService.PromotionServiceClient();
                                LP.WSC.Micro.FamilyOffers.PromotionService.PromotionDetails oPromotionDetails = new LP.WSC.Micro.FamilyOffers.PromotionService.PromotionDetails();
                                POPlanServices POClient = new POPlanServices();
                                var POProducts = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? "commitment");
                                var ProductsCodes = POProducts.ConvertAll<int>(y => y.ProductCode);
                                foreach (int productCode in ProductsCodes)
                                {
                                    oPromotionDetails = client.GetPromotionDetails(productCode, promoDetails.PromoID, promoDetails.PluginCode);
                                    if (oPromotionDetails != null)
                                        break;
                                }
                                var Offer = OffersList.FirstOrDefault(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode);
                                if (Offer != null/* && (oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityPercentDiscount" && oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityAmountDiscount")*/)
                                {
                                    FamilyOffer oNewOffer = new FamilyOffer();
                                    oNewOffer.PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode;

                                    oNewOffer.Name = oPromotionDetails.PromotionBenefit.Name;


                                    oNewOffer.Unit = "";
                                    oNewOffer.Value = 0;
                                    oNewOffer.NavigationKey = "";
                                    oNewOffer.IsApplied = _IsApplied;
                                    oNewOffer.IsEligible = true;
                                    oNewOffer.OfferType = Offer.OfferType;
                                    oNewOffer.IsOfferRemovable = promoDetails.IsRemovable ?? false;
                                    oNewOffer.GroupName = Offer.GroupName;
                                    oNewOffer.PromoCode = promoDetails.Code;
                                    oNewOffer.IsAdvertising = Offer.IsAdvertising ?? false;
                                    oNewOffer.PromotionDuration = oPromotionDetails.PromotionBenefit?.FreePlan?.Duration ?? 30;

                                    if (NumbersDetails != null && oPromotionDetails.PromotionBenefit != null && (oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityPercentDiscount" || oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityAmountDiscount"))
                                        oNewOffer.VanityId = NumbersDetails.VanityLevelId ?? 0;

                                    Response.Offers.Add(oNewOffer);
                                }
                                else /*if((oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityPercentDiscount" && oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityAmountDiscount"))*/
                                {
                                    FamilyOffer oNewOffer = new FamilyOffer();
                                    oNewOffer.PromotionId = promoDetails.PromoID.ToString() + '_' + promoDetails.PluginCode;

                                    oNewOffer.Name = promoDetails.PluginCode;//oPromotionDetails.PromotionBenefit.Name;


                                    oNewOffer.Unit = "";
                                    oNewOffer.Value = 0;
                                    oNewOffer.NavigationKey = "";
                                    oNewOffer.IsApplied = _IsApplied;

                                    oNewOffer.IsEligible = true;
                                    oNewOffer.OfferType = oPromotionDetails.PromotionBenefit.PromotionDTO.Type;//promoDetails.PromoType.TypeDescription;
                                    oNewOffer.IsOfferRemovable = promoDetails.IsRemovable ?? false;
                                    oNewOffer.GroupName = null;
                                    oNewOffer.PromoCode = promoDetails.Code ?? null;
                                    oNewOffer.IsAdvertising = false;
                                    oNewOffer.PromotionDuration = oPromotionDetails.PromotionBenefit?.FreePlan?.Duration ?? 30;


                                    //if ( SelectedBTLPromo.Count == 1 && OffersList.Count() == 0 && (ApplayedOffer == null || ApplayedOffer.Count() == 0))
                                    //{

                                    //    oNewOffer.IsApplied = true;

                                    //    CustomersOffers AddCustomerOffer = new CustomersOffers();

                                    //    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                                    //    if (bookednumber != null)
                                    //        AddCustomerOffer.BookedNumberId = bookednumber.ID;
                                    //    else
                                    //        AddCustomerOffer.BookedNumberId = null;

                                    //    AddCustomerOffer.RegId = RegID;
                                    //    AddCustomerOffer.PromotionId = promoDetails.PromoID;
                                    //    AddCustomerOffer.GroupName = null;

                                    //    db.CustomersOffers.Add(AddCustomerOffer);
                                    //    db.SaveChanges();
                                    //}
                                    if (NumbersDetails != null && oPromotionDetails.PromotionBenefit != null && (oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityPercentDiscount" || oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityAmountDiscount"))
                                        oNewOffer.VanityId = NumbersDetails.VanityLevelId ?? 0;

                                    Response.Offers.Add(oNewOffer);
                                }
                                if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                                {
                                    foreach (var extraprom in promoDetails.ExtraPromoCode)
                                    {

                                        if (ApplayedOffer != null && ApplayedOffer.Count() > 0)
                                        {
                                            if (ApplayedOffer.Where(x => (int)x.PromotionId == extraprom.PromoID && x.PluginCode == promoDetails.PluginCode) != null && ApplayedOffer.Where(x => (int)x.PromotionId == extraprom.PromoID && x.PluginCode == extraprom.PluginCode).Count() > 0)
                                            {
                                                _IsApplied = true;
                                            }
                                            else
                                            {
                                                if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                                                {
                                                    foreach (var applayedOffer in ApplayedOffer)
                                                    {
                                                        isApplied = promoDetails.ExtraPromoCode.Any(x => x.PromoID == applayedOffer.PromotionId && x.PluginCode == applayedOffer.PluginCode);
                                                        if (isApplied) break;

                                                    }

                                                }
                                                _IsApplied = false;
                                            }
                                        }
                                        else
                                        {
                                            _IsApplied = false;

                                        }
                                        foreach (int productCode in ProductsCodes)
                                        {
                                            oPromotionDetails = client.GetPromotionDetails(ProductCode, extraprom.PromoID ?? 0, extraprom.PluginCode);
                                            if (oPromotionDetails != null)
                                                break;
                                        }
                                        //if (oPromotionDetails != null && oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityPercentDiscount" && oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityAmountDiscount")
                                        //{
                                        FamilyOffer oNewOffer = new FamilyOffer();
                                        oNewOffer.PromotionId = extraprom.PromoID.ToString() + '_' + extraprom.PluginCode;


                                        oNewOffer.Name = extraprom.PluginCode;//oPromotionDetails.PromotionBenefit.Name;


                                        oNewOffer.Unit = "";
                                        oNewOffer.Value = 0;
                                        oNewOffer.NavigationKey = "";
                                        oNewOffer.IsApplied = _IsApplied;

                                        oNewOffer.IsEligible = true;
                                        if (oPromotionDetails != null)
                                            oNewOffer.OfferType = oPromotionDetails.PromotionBenefit.PromotionDTO.Type;//promoDetails.PromoType.TypeDescription;
                                        oNewOffer.IsOfferRemovable = promoDetails.IsRemovable ?? false;
                                        oNewOffer.GroupName = null;
                                        if (extraprom.PromoID == 29)
                                        {
                                            oNewOffer.GroupName = "Group_A";
                                        }
                                        else
                                        {
                                            oNewOffer.GroupName = null;
                                        }
                                        oNewOffer.PromoCode = promoDetails.Code;
                                        oNewOffer.IsAdvertising = false;
                                        if (oPromotionDetails != null)
                                            oNewOffer.PromotionDuration = oPromotionDetails.PromotionBenefit?.FreePlan?.PromotionDuration ?? 30;
                                        else oNewOffer.PromotionDuration = 30;

                                        //if ((ApplayedOffer == null || ApplayedOffer.Count() == 0) && Offer != null && Offer.OfferType == DefaultPromo)
                                        //    oNewOffer.IsApplied = true;
                                        //Response.Offers.Add(oNewOffer);
                                        //}

                                        if (NumbersDetails != null && oPromotionDetails.PromotionBenefit != null && (oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityPercentDiscount" || oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityAmountDiscount"))
                                            oNewOffer.VanityId = NumbersDetails.VanityLevelId ?? 0;


                                        Response.Offers.Add(oNewOffer);
                                    }
                                }
                            }

                        }
                    }


                    //----------------------------------------------------------------------------------------------------------------------

                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Response;
                }
            }

            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public FamilyRemoveOfferResponse Remove(string MSISDN, string PromotionId)
        {
            FamilyRemoveOfferResponse Response = new FamilyRemoveOfferResponse();
            ResponseCode responseCode;
            if (ClientContext.Instance != null)
            {
                int nRegID = Convert.ToInt32(ClientContext.Instance["RegId"]);


                string[] strList = PromotionId.Split(',');
                List<string> PromosList = new List<string>();
                for (int i = 0; i < strList.Length; i++)
                {
                    PromosList.Add(strList[i].Trim());
                }
                using (WSCEntities db = new WSCEntities())
                {
                    List<OffersDetail> offerDetails = db.OffersDetail.ToList();
                    List<PromoCode> BTLPromotiones = db.PromoCode.ToList();
                    OffersDetail SelectedOffer = new OffersDetail();
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        foreach (string Promo in PromosList)
                        {
                            string[] strPromo = Promo.Split('_');

                            List<string> PromoDetailsList = new List<string>();
                            for (int i = 0; i < strPromo.Length; i++)
                            {
                                PromoDetailsList.Add(strPromo[i].Trim());
                            }
                            if (!MSISDN.StartsWith(COUNTRY_CODE))
                            {
                                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                            }
                            Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) /*&& x.RegId == nRegID*/);
                            if (oBooked_Numbers != null)
                            {
                                int PromoId = Convert.ToInt16(PromoDetailsList[0]);
                                string plugincode = PromoDetailsList[1];
                                CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == oBooked_Numbers.RegId && x.BookedNumberId == oBooked_Numbers.ID && x.PromotionId == PromoId && x.PluginCode == plugincode);
                                ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == oBooked_Numbers.RegId && x.IsValid == true && x.BookedNumberID == oBooked_Numbers.ID);
                                if (OffersDetails != null)
                                    SelectedOffer = offerDetails.FirstOrDefault(x => x.PromotionId == OffersDetails.PromotionId && x.PluginCode == OffersDetails.PluginCode);
                                if (oESimDetails != null && OffersDetails != null && SelectedOffer != null && SelectedOffer.PreRequisite == "Esim")
                                {
                                    oESimDetails.IsValid = false;
                                    db.CustomersOffers.Remove(OffersDetails);
                                    db.SaveChanges();
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                                else if (OffersDetails != null)
                                {
                                    PromoForLater BTLPromo = null;
                                    var SelectedBtlPromo = BTLPromotiones.FirstOrDefault(x => x.PromoID == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1]);
                                    if (SelectedBtlPromo != null)
                                        BTLPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == oBooked_Numbers.RegId && x.PromoCodeID == SelectedBtlPromo.ID);

                                    db.CustomersOffers.Remove(OffersDetails);
                                    //if (BTLPromo != null)
                                    //    db.PromoForLater.Remove(BTLPromo);

                                    db.SaveChanges();

                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                return Response;
                            }
                        }
                    }
                    else
                    {
                        CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == nRegID);
                        if (oCustomerAgeRange != null)
                        {
                            if (oCustomerAgeRange.Booked_Numbers != null && oCustomerAgeRange.Booked_Numbers.BookingStatus != 1)
                            {
                                foreach (string Promo in PromosList)
                                {
                                    string[] strPromo = Promo.Split('_');

                                    List<string> PromoDetailsList = new List<string>();
                                    for (int i = 0; i < strPromo.Length; i++)
                                    {
                                        PromoDetailsList.Add(strPromo[i].Trim());
                                    }
                                    int promocode = Convert.ToInt16(PromoDetailsList[0]);
                                    string plugincode = PromoDetailsList[1];
                                    CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && x.BookedNumberId == oCustomerAgeRange.Booked_Numbers.ID && x.PromotionId == promocode && x.PluginCode == plugincode);
                                    ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == oCustomerAgeRange.SubRegId && x.IsValid == true && x.BookedNumberID == oCustomerAgeRange.Booked_Numbers.ID);
                                    if (OffersDetails != null)
                                        SelectedOffer = offerDetails.FirstOrDefault(x => x.PromotionId == OffersDetails.PromotionId && x.PluginCode == OffersDetails.PluginCode);
                                    if (oESimDetails != null && OffersDetails != null && SelectedOffer.PreRequisite == "Esim")
                                    {
                                        oESimDetails.IsValid = false;
                                        if (OffersDetails != null /*&& OffersDetails.PromotionId == 24*/)
                                        {
                                            db.CustomersOffers.Remove(OffersDetails);
                                        }

                                        db.SaveChanges();
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        //return Response;
                                    }
                                    else
                                    {

                                        PromoForLater BTLPromo = null;
                                        var SelectedBtlPromo = BTLPromotiones.Where(x => x.PromoID == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1]).ToList();
                                        //if (SelectedBtlPromo != null && SelectedBtlPromo.Count > 0)
                                        //{
                                        //    foreach (PromoCode SelectedPromo in SelectedBtlPromo)
                                        //    {
                                        //        BTLPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == nRegID && x.PromoCodeID == SelectedPromo.ID);
                                        //        if (BTLPromo != null)
                                        //            db.PromoForLater.Remove(BTLPromo);
                                        //    }
                                        //}
                                        if (OffersDetails != null)
                                            db.CustomersOffers.Remove(OffersDetails);

                                        db.SaveChanges();
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        //return Response;
                                    }
                                }
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;
                            }
                            else
                            {

                                foreach (string Promo in PromosList)
                                {
                                    string[] strPromo = Promo.Split('_');

                                    List<string> PromoDetailsList = new List<string>();
                                    for (int i = 0; i < strPromo.Length; i++)
                                    {
                                        PromoDetailsList.Add(strPromo[i].Trim());
                                    }
                                    int? nPromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    string nplugincode = PromoDetailsList[1];
                                    CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && x.BookedNumberId == null && x.PromotionId == nPromotionId && x.PluginCode == nplugincode);
                                    ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == null && x.RegID == oCustomerAgeRange.SubRegId && x.IsValid == true && x.IsESIM == true);
                                    if (OffersDetails != null)
                                        SelectedOffer = offerDetails.FirstOrDefault(x => x.PromotionId == OffersDetails.PromotionId && x.PluginCode == OffersDetails.PluginCode);
                                    if (oESimDetails != null && OffersDetails != null && SelectedOffer?.PreRequisite?.ToLower() == "esim")
                                    {
                                        oESimDetails.IsValid = false;
                                        if (OffersDetails != null/* && OffersDetails.PromotionId == 24*/)
                                        {
                                            db.CustomersOffers.Remove(OffersDetails);
                                        }
                                        db.SaveChanges();
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Response;
                                    }
                                    else
                                    {
                                        PromoForLater BTLPromo = null;
                                        var SelectedBtlPromo = BTLPromotiones.Where(x => x.PromoID == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1]).ToList();
                                        //if (SelectedBtlPromo != null && SelectedBtlPromo.Count > 0)
                                        //{
                                        //    foreach (PromoCode SelectedPromo in SelectedBtlPromo)
                                        //    {
                                        //        BTLPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == nRegID && x.PromoCodeID == SelectedPromo.ID);
                                        //        if (BTLPromo != null)
                                        //            db.PromoForLater.Remove(BTLPromo);
                                        //    }
                                        //}
                                        if (OffersDetails != null)
                                            db.CustomersOffers.Remove(OffersDetails);

                                        db.SaveChanges();
                                    }
                                }
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            }
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.youDonthavependingRequest].Result;
                            return Response;
                        }

                    }
                }
            }

            return Response;
        }

        public FamilyApplyOfferResponse Apply(string MSISDN, string PromotionId)
        {
            FamilyApplyOfferResponse Response = new FamilyApplyOfferResponse();
            ResponseCode responseCode;
            ESimDetails oESimDetails;
            string COUNTRY_CODE = "";
            if (ClientContext.Instance != null)
            {
                CustomersOffers SelectedOffers = new CustomersOffers();
                UserSelectedPlan oUserSelectedPlan = new UserSelectedPlan();
                string[] strList = PromotionId.Split(',');
                List<string> PromosList = new List<string>();
                for (int i = 0; i < strList.Length; i++)
                {
                    PromosList.Add(strList[i].Trim());
                }
                int MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN/* && x.RegId == MainRegId*/ && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial));
                        if (oBooked_Numbers != null)
                        {
                            List<OffersDetail> offersList = db.OffersDetail.ToList();
                            SelectedOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == MainRegId && x.BookedNumberId == oBooked_Numbers.ID);
                            oUserSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == (int)oBooked_Numbers.RegId && x.BookedNumberId == oBooked_Numbers.ID);
                            foreach (string promo in PromosList)
                            {
                                string[] strPromo = promo.Split('_');

                                List<string> PromoDetailsList = new List<string>();
                                for (int i = 0; i < strPromo.Length; i++)
                                {
                                    PromoDetailsList.Add(strPromo[i].Trim());
                                }

                                OffersDetail offer = offersList.FirstOrDefault(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1]);
                                if (SelectedOffers != null && offer != null)
                                {

                                    if (SelectedOffers.GroupName == offer.GroupName)
                                    {
                                        SelectedOffers.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                        SelectedOffers.PluginCode = PromoDetailsList[1];
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        CustomersOffers AddCustomerOffer = new CustomersOffers();
                                        AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                        AddCustomerOffer.RegId = oBooked_Numbers.RegId ?? 0;
                                        AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                        AddCustomerOffer.PluginCode = PromoDetailsList[1];
                                        AddCustomerOffer.GroupName = offer.GroupName;
                                        db.CustomersOffers.Add(AddCustomerOffer);
                                        if (oUserSelectedPlan != null)
                                            oUserSelectedPlan.PromotionIDs = PromotionId;
                                        db.SaveChanges();
                                    }
                                }

                                else if (offer != null)
                                {

                                    CustomersOffers AddCustomerOffer = new CustomersOffers();
                                    AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                    AddCustomerOffer.RegId = oBooked_Numbers.RegId ?? 0;
                                    AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    AddCustomerOffer.PluginCode = PromoDetailsList[1];
                                    AddCustomerOffer.GroupName = offer.GroupName;
                                    db.CustomersOffers.Add(AddCustomerOffer);
                                    if (oUserSelectedPlan != null)
                                        oUserSelectedPlan.PromotionIDs = PromotionId;
                                    db.SaveChanges();
                                }
                                else if (offer == null)
                                {
                                    CustomersOffers AddCustomerOffer = new CustomersOffers();
                                    AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                    AddCustomerOffer.RegId = oBooked_Numbers.RegId ?? 0;
                                    AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    AddCustomerOffer.PluginCode = PromoDetailsList[1];
                                    AddCustomerOffer.GroupName = null;
                                    db.CustomersOffers.Add(AddCustomerOffer);
                                    if (oUserSelectedPlan != null)
                                        oUserSelectedPlan.PromotionIDs = PromotionId;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidPromoCode].Result;
                                    return Response;
                                }
                                if (offer != null && offer.PreRequisite != null && offer.PreRequisite == "Esim")
                                {
                                    oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == oBooked_Numbers.RegId && x.IsValid == true && x.BookedNumberID == oBooked_Numbers.ID);
                                    if (oESimDetails != null)
                                    {
                                        if (oESimDetails.IsESIM == false)
                                        {
                                            oESimDetails.IsValid = false;
                                            ESimDetails oNewESimDetails = new ESimDetails();
                                            oNewESimDetails.RegID = (int)oBooked_Numbers.RegId;
                                            oNewESimDetails.BookedNumberID = oBooked_Numbers.ID;
                                            oNewESimDetails.IsValid = true;
                                            oNewESimDetails.IsESIM = true;
                                            oNewESimDetails.IsQSA = false;
                                            db.ESimDetails.Add(oNewESimDetails);
                                            db.SaveChanges();
                                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Response;
                                        }
                                        else
                                        {
                                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Response;
                                        }
                                    }
                                    else
                                    {
                                        oESimDetails = new ESimDetails();
                                        oESimDetails.RegID = (int)oBooked_Numbers.RegId;
                                        oESimDetails.BookedNumberID = oBooked_Numbers.ID;
                                        oESimDetails.IsValid = true;
                                        oESimDetails.IsESIM = true;
                                        oESimDetails.IsQSA = false;
                                        db.ESimDetails.Add(oESimDetails);
                                        db.SaveChanges();
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Response;
                                    }
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                }
                            }
                            return Response;

                        }
                    }
                    else
                    {

                        CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);
                        oUserSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == (int)oCustomerAgeRange.SubRegId && x.BookedNumberId == oCustomerAgeRange.BookedNumberId);
                        if (oCustomerAgeRange != null)
                        {
                            List<OffersDetail> offersList = db.OffersDetail.ToList();
                            List<CustomersOffers> lstSelectedOffers = db.CustomersOffers.Where(x => x.RegId == oCustomerAgeRange.SubRegId).ToList();
                            foreach (var item in lstSelectedOffers)
                            {
                                if (item.BookedNumberId != null)
                                {
                                    bool bIsBooked_NumbersActive = db.Booked_Numbers.Any(x => x.ID == item.BookedNumberId && x.BookingStatus == 1);
                                    if (!bIsBooked_NumbersActive)
                                    {
                                        SelectedOffers = new CustomersOffers();
                                        SelectedOffers = item;
                                    }
                                }
                            }
                            if (oCustomerAgeRange.BookedNumberId == null)
                            {
                                var promoforlater = db.PromoForLater.FirstOrDefault(x => x.RegID == oCustomerAgeRange.MainRegId);
                                if (promoforlater != null)
                                {
                                    promoforlater.RegID = (int)oCustomerAgeRange.SubRegId;
                                    if(promoforlater!=null)
                                    {
                                        Booked_Numbers numberdetails = db.Booked_Numbers.FirstOrDefault(x => x.ID == promoforlater.BookedNumberID && x.RegId == (int)oCustomerAgeRange.SubRegId);
                                        if (numberdetails == null)
                                            promoforlater.BookedNumberID = null;
                                    }
                                    db.SaveChanges();
                                }
                            }
                            foreach (string promo in PromosList)
                            {
                                string[] strPromo = promo.Split('_');

                                List<string> PromoDetailsList = new List<string>();
                                for (int i = 0; i < strPromo.Length; i++)
                                {
                                    PromoDetailsList.Add(strPromo[i].Trim());
                                }
                                OffersDetail offer = offersList.FirstOrDefault(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1]);
                                if (SelectedOffers.PromotionId != null && offer != null)
                                {

                                    if (SelectedOffers.GroupName == offer.GroupName)
                                    {
                                        SelectedOffers.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        CustomersOffers AddCustomerOffer = new CustomersOffers();
                                        AddCustomerOffer.BookedNumberId = null;
                                        AddCustomerOffer.RegId = oCustomerAgeRange.SubRegId ?? 0;
                                        AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                        AddCustomerOffer.PluginCode = PromoDetailsList[1];
                                        AddCustomerOffer.GroupName = offer.GroupName;
                                        if (oCustomerAgeRange.Booked_Numbers != null)
                                            AddCustomerOffer.BookedNumberId = oCustomerAgeRange.BookedNumberId;
                                        db.CustomersOffers.Add(AddCustomerOffer);
                                        if (oUserSelectedPlan != null)
                                            oUserSelectedPlan.PromotionIDs = PromotionId;
                                        db.SaveChanges();
                                    }
                                }

                                else if (offer != null)
                                {

                                    CustomersOffers AddCustomerOffer = new CustomersOffers();
                                    AddCustomerOffer.BookedNumberId = null;
                                    AddCustomerOffer.RegId = oCustomerAgeRange.SubRegId ?? 0;
                                    AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    AddCustomerOffer.PluginCode = PromoDetailsList[1];
                                    AddCustomerOffer.GroupName = offer.GroupName;
                                    if (oCustomerAgeRange.Booked_Numbers != null)
                                        AddCustomerOffer.BookedNumberId = oCustomerAgeRange.BookedNumberId;
                                    db.CustomersOffers.Add(AddCustomerOffer);
                                    if (oUserSelectedPlan != null)
                                        oUserSelectedPlan.PromotionIDs = PromotionId;
                                    db.SaveChanges();
                                }
                                else if (offer == null)
                                {
                                    CustomersOffers AddCustomerOffer = new CustomersOffers();
                                    AddCustomerOffer.BookedNumberId = null;
                                    AddCustomerOffer.RegId = oCustomerAgeRange.SubRegId ?? 0;
                                    AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    AddCustomerOffer.PluginCode = PromoDetailsList[1];
                                    AddCustomerOffer.GroupName = null;
                                    if (oCustomerAgeRange.Booked_Numbers != null)
                                        AddCustomerOffer.BookedNumberId = oCustomerAgeRange.BookedNumberId;
                                    db.CustomersOffers.Add(AddCustomerOffer);
                                    if (oUserSelectedPlan != null)
                                        oUserSelectedPlan.PromotionIDs = PromotionId;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidPromoCode].Result;
                                    return Response;
                                }
                                if (offer != null && offer.PreRequisite != null && offer.PreRequisite == "Esim")
                                {
                                    if (oCustomerAgeRange.Booked_Numbers != null && oCustomerAgeRange.Booked_Numbers.BookingStatus != 1)
                                    {
                                        oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == oCustomerAgeRange.SubRegId && x.IsValid == true && x.BookedNumberID == oCustomerAgeRange.Booked_Numbers.ID);
                                        if (oESimDetails != null)
                                        {
                                            if (oESimDetails.IsESIM == false)
                                            {
                                                oESimDetails.IsValid = false;
                                                ESimDetails oNewESimDetails = new ESimDetails();
                                                oNewESimDetails.RegID = (int)oCustomerAgeRange.SubRegId;
                                                oNewESimDetails.BookedNumberID = oCustomerAgeRange.Booked_Numbers.ID;
                                                oNewESimDetails.IsValid = true;
                                                oNewESimDetails.IsESIM = true;
                                                oNewESimDetails.IsQSA = false;
                                                db.ESimDetails.Add(oNewESimDetails);
                                                db.SaveChanges();
                                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Response;
                                            }
                                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Response;
                                        }
                                        else
                                        {
                                            oESimDetails = new ESimDetails();
                                            oESimDetails.RegID = (int)oCustomerAgeRange.SubRegId; ;
                                            oESimDetails.BookedNumberID = oCustomerAgeRange.Booked_Numbers.ID;
                                            oESimDetails.IsValid = true;
                                            oESimDetails.IsESIM = true;
                                            oESimDetails.IsQSA = false;
                                            db.ESimDetails.Add(oESimDetails);
                                            db.SaveChanges();
                                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Response;
                                        }
                                    }
                                    else
                                    {
                                        ESimDetails esimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == oCustomerAgeRange.SubRegId && x.IsValid && x.BookedNumberID == null);

                                        if (esimDetails != null)
                                        {
                                            if (esimDetails.IsESIM == false)
                                            {
                                                esimDetails.IsValid = false;
                                                ESimDetails oNewESimDetails = new ESimDetails();
                                                oNewESimDetails.RegID = (int)oCustomerAgeRange.SubRegId;
                                                //oNewESimDetails.BookedNumberID = oCustomerAgeRange.Booked_Numbers.ID;
                                                oNewESimDetails.IsValid = true;
                                                oNewESimDetails.IsESIM = true;
                                                oNewESimDetails.IsQSA = false;
                                                db.ESimDetails.Add(oNewESimDetails);
                                                db.SaveChanges();
                                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Response;
                                            }
                                            else
                                            {
                                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                return Response;
                                            }

                                        }
                                        else
                                        {
                                            oESimDetails = new ESimDetails();
                                            oESimDetails.RegID = (int)oCustomerAgeRange.SubRegId; ;
                                            //oESimDetails.BookedNumberID = oCustomerAgeRange.Booked_Numbers.ID;
                                            oESimDetails.IsValid = true;
                                            oESimDetails.IsESIM = true;
                                            oESimDetails.IsQSA = false;
                                            db.ESimDetails.Add(oESimDetails);
                                            db.SaveChanges();
                                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Response;
                                        }
                                    }
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                            }
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.youDonthavependingRequest].Result;
                        }
                    }
                }
            }
            return Response;
        }

        public int GetProductCodeByMSISDN(int regId, string MSISDN)
        {
            int DefaultProduct = 1;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (BookedNumberDetails != null && BookedNumberDetails.ProductCode != null)
                    return Convert.ToInt32(BookedNumberDetails.ProductCode);
                else
                    return DefaultProduct;
            }

        }

        public int GetProductCodeByRegid(int regId)
        {
            int DefaultProduct = 1;
            using (WSCEntities db = new WSCEntities())
            {
                Registration rege = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (rege != null && rege.ProductCode != null)
                    return Convert.ToInt32(rege.ProductCode);
                else
                    return DefaultProduct;
            }

        }

    }

}