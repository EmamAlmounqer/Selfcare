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
        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private bool AddPromoForLater = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AddPromoForLater"]);
        private List<int> FiveGPromotionIds = System.Configuration.ConfigurationManager.AppSettings["5GPromotionIds"].ToIntegerList();
        public FamilyOffersListResponse OffersList(string MSISDN, bool Is5g)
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
                    //List<OffersDetail_preprod> OffersList = new List<OffersDetail_preprod>();



                    List<OfferListOb> OffersList = new List<OfferListOb>();
                    if (EnablePreProdOffers)
                    {
                        if (Is5g == false)
                        {

                            List<OffersDetail_preprod> DBOffer_preprod = db.OffersDetail_preprod.Where(x => x.PreRequisite != "5G").ToList();



                            foreach (var Offer in DBOffer_preprod)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }
                        }
                        else
                        {
                            List<OffersDetail_preprod> DBOffer_preprod = db.OffersDetail_preprod.Where(x => x.PreRequisite == "5G").ToList();



                            foreach (var Offer in DBOffer_preprod)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }
                        }

                    }
                    else
                    {
                        if (Is5g == false)
                        {


                            List<OffersDetail> DBOffer = db.OffersDetail.Where(x => x.PreRequisite != "5G").ToList();
                            foreach (var Offer in DBOffer)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }
                        }
                        else
                        {
                            List<OffersDetail> DBOffer = db.OffersDetail.Where(x => x.PreRequisite == "5G").ToList();
                            foreach (var Offer in DBOffer)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }
                        }
                    }

                    if (MSISDN != null)
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }

                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                        ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == NumbersDetails.RegId && (x.BookedNumberId == NumbersDetails.ID || x.BookedNumberId == null)).ToList();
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
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == pendingNumber.SubRegId && (x.BookedNumberId == pendingNumber.BookedNumberId || x.BookedNumberId == null)).ToList();
                                SimType = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == pendingNumber.BookedNumberId && x.IsValid == true);

                                UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == pendingNumber.BookedNumberId);
                            }
                            else
                            {
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == pendingNumber.SubRegId && x.BookedNumberId == null).ToList();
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
                            if (Response.Offers == null)
                                Response.Offers = new List<FamilyOffer>();
                            OffersList = OffersList.Where(y => y.PreRequisite == "Esim").ToList();
                            foreach (var Offer in OffersList)
                            {
                                bool _IsApplied = false;
                                if (ApplayedOffer != null && ApplayedOffer.Count() > 0)
                                {
                                    int? Promo = Offer.PromotionId;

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
                                        promotionBenefit = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, serviceIds, promotionDetails);
                                    }
                                    if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                                    {

                                        Response.Offers.Add(

                                new FamilyOffer()
                                {
                                    PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode,
                                    NavigationKey = "",
                                    OfferType = Offer.OfferType,
                                    Name = promotionBenefit.Name,
                                    Unit = "",//promotionBenefit.FreePlan.Unit,
                                    Value = 0,//promotionBenefit.FreePlan.Value,
                                    IsApplied = _IsApplied,//promotionBenefit.IsApplicable,
                                    IsEligible = promotionBenefit.IsAllowed,
                                    IsOfferRemovable = true,
                                    GroupName = Offer.GroupName,
                                    PromoCode = null,
                                    IsAdvertising = Offer.IsAdvertising ?? false,
                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                }

                            );
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                    else
                                    {
                                        Response.Offers.Add(

                                new FamilyOffer()
                                {
                                    PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode,
                                    NavigationKey = "",
                                    OfferType = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").OfferType,
                                    Name = "eSim Double Plan",
                                    Unit = "BYTES",
                                    Value = 0,
                                    IsApplied = _IsApplied,//SimType?.IsESIM??false,
                                    IsEligible = true,
                                    IsOfferRemovable = true,
                                    GroupName = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").GroupName,
                                    PromoCode = null,
                                    IsAdvertising = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising ?? false,
                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                }
                            );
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
                                            promotionBenefit = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, serviceIds, promotionDetails);
                                        }
                                        if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                                        {

                                            Response.Offers.Add(


                                new FamilyOffer()
                                {
                                    PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode,
                                    NavigationKey = "",
                                    OfferType = Offer.OfferType,
                                    Name = promotionBenefit.Name,
                                    Unit = "",//promotionBenefit.FreePlan?.Unit,
                                    Value = 0,//promotionBenefit.FreePlan?.Value,
                                    IsApplied = _IsApplied,
                                    IsEligible = promotionBenefit.IsAllowed,
                                    IsOfferRemovable = true,
                                    GroupName = Offer.GroupName,
                                    PromoCode = null,
                                    IsAdvertising = OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").IsAdvertising ?? false,

                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                }
                            );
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
                                            promotionBenefit = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, serviceIds, promotionDetails);
                                        }



                                        if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                                        {

                                            Response.Offers.Add(

                                new FamilyOffer()
                                {
                                    PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode,
                                    NavigationKey = Offer.NavigationKey,
                                    OfferType = Offer.OfferType,
                                    Name = promotionBenefit.Name,
                                    Unit = "",//promotionBenefit.FreePlan.Unit,
                                    Value = 0,//promotionBenefit.FreePlan.Value,
                                    IsApplied = _IsApplied,//SimType?.IsESIM ?? false,
                                    IsEligible = promotionBenefit.IsAllowed,
                                    IsOfferRemovable = true,
                                    GroupName = Offer.GroupName,
                                    PromoCode = null,
                                    IsAdvertising = Offer.IsAdvertising ?? false,

                                    PromotionDuration = promotionBenefit?.FreePlan?.Duration ?? 30,

                                });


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
                                if (ApplayedOffer.Where(x => x.PromotionId == Offer.PromotionId) != null && ApplayedOffer.Where(x => x.PromotionId == Offer.PromotionId).Count() > 0)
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
                            if (MSISDN != null)
                            {
                                //PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {

                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, serviceIds, promotionDetails);
                                }
                            }
                            else
                            {
                                //PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {

                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, null, serviceIds, promotionDetails);
                                }
                            }

                            if (oPromotionDetails != null && (oPromotionDetails.IsApplicable == true || MSISDN == null))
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
                                oNewFamilyOffer.IsOfferRemovable = true;
                                oNewFamilyOffer.GroupName = Offer.GroupName;
                                oNewFamilyOffer.PromoCode = null;
                                oNewFamilyOffer.IsAdvertising = Offer.IsAdvertising ?? false;
                                if (Offer.OfferType == "DOUBLE_DATA" || Offer.OfferType == "Multi3M50Discount215" || Offer.OfferType == "Multi3M50Discount150" || Offer.OfferType == "ESIMDoubleBenefits")
                                    oNewFamilyOffer.PromotionDuration = oPromotionDetails?.FreePlan?.Duration ?? 90;
                                else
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
                    if (NumbersDetails != null /*&& NumbersDetails.BookingStatus == 1*/)
                    {
                        SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == pendingNumber.SubRegId && x.IsReserved == true && x.BookedNumberID == NumbersDetails.ID).ToList();
                    }
                    else
                    {
                        SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == pendingNumber.SubRegId && x.IsReserved == true && (x.BookedNumberID == 0)).ToList();
                    }
                    if (SelectedBTLPromo != null && SelectedBTLPromo.Count > 0)
                    {

                        foreach (var promo in SelectedBTLPromo)
                        {
                            var promoDetails = BTLPromotions.FirstOrDefault(x => x.ID == promo.PromoCodeID && x.ExpiryDate >= DateTime.Now);
                            bool _IsApplied = false;
                            if (ApplayedOffer != null && ApplayedOffer.Count() > 0)
                            {
                                if (ApplayedOffer.Where(x => (int)x.PromotionId == promoDetails.PromoID) != null && ApplayedOffer.Where(x => (int)x.PromotionId == promoDetails.PromoID).Count() > 0)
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

                            PromotionService.PromotionServiceClient Poclient = new PromotionService.PromotionServiceClient();
                            LP.WSC.Micro.FamilyOffers.PromotionService.PromotionDetails oPromotionDetails = new LP.WSC.Micro.FamilyOffers.PromotionService.PromotionDetails();
                            oPromotionDetails = Poclient.GetPromotionDetails(ProductCode, promoDetails.PromoID, promoDetails.PluginCode);

                            var Offer = OffersList.FirstOrDefault(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode);
                            if (Offer != null)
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



                                Response.Offers.Add(oNewOffer);
                            }
                            else
                            {
                                FamilyOffer oNewOffer = new FamilyOffer();
                                oNewOffer.PromotionId = promoDetails.PromoID.ToString() + '_' + promoDetails.PluginCode;

                                oNewOffer.Name = promoDetails.PluginCode;//oPromotionDetails.PromotionBenefit.Name;


                                oNewOffer.Unit = "";
                                oNewOffer.Value = 0;
                                oNewOffer.NavigationKey = "";
                                oNewOffer.IsApplied = _IsApplied;
                                oNewOffer.IsOfferRemovable = true;
                                oNewOffer.IsEligible = true;
                                oNewOffer.OfferType = null;//promoDetails.PromoType.TypeDescription;
                                oNewOffer.IsOfferRemovable = promoDetails.IsRemovable ?? false;
                                oNewOffer.GroupName = null;
                                oNewOffer.PromoCode = promoDetails.Code ?? null;
                                oNewOffer.IsAdvertising = false;
                                oNewOffer.PromotionDuration = oPromotionDetails.PromotionBenefit?.FreePlan?.Duration ?? 30;


                                //if (SelectedBTLPromo.Count == 1 && OffersList.Count() == 0 && (ApplayedOffer == null || ApplayedOffer.Count() == 0))
                                //{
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


                                Response.Offers.Add(oNewOffer);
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
                    List<OfferListOb> OffersList = new List<OfferListOb>();
                    if (EnablePreProdOffers)
                    {
                        List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                        List<OffersDetail_preprod> DBOffer_preprod = db.OffersDetail_preprod.ToList();

                        foreach (var Offer in DBOffer)
                        {
                            OfferListOb ObOffer = new OfferListOb()
                            {
                                Id = Offer.Id,
                                PromotionId = Offer.PromotionId,
                                PluginCode = Offer.PluginCode,
                                OfferType = Offer.OfferType,
                                NavigationKey = Offer.NavigationKey,
                                PreRequisite = Offer.PreRequisite,
                                GroupName = Offer.GroupName,
                                IsAdvertising = Offer.IsAdvertising
                            };
                            OffersList.Add(ObOffer);
                        }

                        foreach (var Offer in DBOffer_preprod)
                        {
                            OfferListOb ObOffer = new OfferListOb()
                            {
                                Id = Offer.Id,
                                PromotionId = Offer.PromotionId,
                                PluginCode = Offer.PluginCode,
                                OfferType = Offer.OfferType,
                                NavigationKey = Offer.NavigationKey,
                                PreRequisite = Offer.PreRequisite,
                                GroupName = Offer.GroupName,
                                IsAdvertising = Offer.IsAdvertising
                            };
                            OffersList.Add(ObOffer);
                        }

                    }
                    else
                    {
                        List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                        foreach (var Offer in DBOffer)
                        {
                            OfferListOb ObOffer = new OfferListOb()
                            {
                                Id = Offer.Id,
                                PromotionId = Offer.PromotionId,
                                PluginCode = Offer.PluginCode,
                                OfferType = Offer.OfferType,
                                NavigationKey = Offer.NavigationKey,
                                PreRequisite = Offer.PreRequisite,
                                GroupName = Offer.GroupName,
                                IsAdvertising = Offer.IsAdvertising
                            };
                            OffersList.Add(ObOffer);
                        }
                    }
                    List<PromoCode> BTLPromotiones = db.PromoCode.ToList();
                    OfferListOb SelectedOffer = new OfferListOb();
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
                                CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == oBooked_Numbers.RegId && (x.BookedNumberId == oBooked_Numbers.ID || x.BookedNumberId == null) && x.PromotionId == PromoId);
                                ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == oBooked_Numbers.RegId && x.IsValid == true && x.BookedNumberID == oBooked_Numbers.ID);
                                if (OffersDetails != null)
                                    SelectedOffer = OffersList.FirstOrDefault(x => x.PromotionId == OffersDetails.PromotionId);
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
                                        BTLPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == nRegID && x.PromoCodeID == SelectedBtlPromo.ID);

                                    db.CustomersOffers.Remove(OffersDetails);
                                    if (BTLPromo != null && !FiveGPromotionIds.Contains(SelectedBtlPromo.PromoID))
                                        db.PromoForLater.Remove(BTLPromo);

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
                                    int promoID = Convert.ToInt16(PromoDetailsList[0]);
                                    CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && (x.BookedNumberId == oCustomerAgeRange.Booked_Numbers.ID || x.BookedNumberId == null) && x.PromotionId == promoID);
                                    ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == oCustomerAgeRange.SubRegId && x.IsValid == true && x.BookedNumberID == oCustomerAgeRange.Booked_Numbers.ID);
                                    if (OffersDetails != null)
                                        SelectedOffer = OffersList.FirstOrDefault(x => x.PromotionId == OffersDetails.PromotionId);
                                    if (oESimDetails != null && OffersDetails != null && SelectedOffer.PreRequisite == "Esim")
                                    {
                                        oESimDetails.IsValid = false;
                                        if (OffersDetails != null /*&& OffersDetails.PromotionId == 24*/)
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
                                        if (SelectedBtlPromo != null && SelectedBtlPromo.Count > 0)
                                        {
                                            foreach (PromoCode SelectedPromo in SelectedBtlPromo)
                                            {
                                                BTLPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == nRegID && x.PromoCodeID == SelectedPromo.ID);
                                                if (BTLPromo != null && !FiveGPromotionIds.Contains(SelectedPromo.PromoID))
                                                    db.PromoForLater.Remove(BTLPromo);
                                            }
                                        }
                                        if (OffersDetails != null)
                                            db.CustomersOffers.Remove(OffersDetails);
                                        db.SaveChanges();
                                    }
                                }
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
                                    CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId && x.BookedNumberId == null && x.PromotionId == nPromotionId);
                                    ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == null && x.RegID == oCustomerAgeRange.SubRegId && x.IsValid == true && x.IsESIM == true);
                                    if (OffersDetails != null)
                                        SelectedOffer = OffersList.FirstOrDefault(x => x.PromotionId == OffersDetails.PromotionId);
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
                                        if (SelectedBtlPromo != null && SelectedBtlPromo.Count > 0)
                                        {
                                            foreach (PromoCode SelectedPromo in SelectedBtlPromo)
                                            {
                                                BTLPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == nRegID && x.PromoCodeID == SelectedPromo.ID);
                                                if (BTLPromo != null && !FiveGPromotionIds.Contains(SelectedPromo.PromoID))
                                                    db.PromoForLater.Remove(BTLPromo);
                                            }
                                        }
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
                PromoForLater oPromoForLater = new PromoForLater();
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
                        var CustomerOfferForCheck = db.CustomersOffers.Where(x => x.RegId == MainRegId).ToList();
                        var PromoForLaterForCheck = db.PromoForLater.Where(x => x.RegID == MainRegId).ToList();
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN/* && x.RegId == MainRegId*/ && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus != 0) || x.ReservationStatus == (int)ReservationType.initial));
                      
                        if (oBooked_Numbers != null)
                        {
                            List<OfferListOb> OffersList = new List<OfferListOb>();
                            if (EnablePreProdOffers)
                            {
                                List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                                List<OffersDetail_preprod> DBOffer_preprod = db.OffersDetail_preprod.ToList();

                                    foreach (var Offer in DBOffer)
                                    {
                                        OfferListOb ObOffer = new OfferListOb()
                                        {
                                            Id = Offer.Id,
                                            PromotionId = Offer.PromotionId,
                                            PluginCode = Offer.PluginCode,
                                            OfferType = Offer.OfferType,
                                            NavigationKey = Offer.NavigationKey,
                                            PreRequisite = Offer.PreRequisite,
                                            GroupName = Offer.GroupName,
                                            IsAdvertising = Offer.IsAdvertising
                                        };
                                        OffersList.Add(ObOffer);
                                    }

                                    foreach (var Offer in DBOffer_preprod)
                                    {
                                        OfferListOb ObOffer = new OfferListOb()
                                        {
                                            Id = Offer.Id,
                                            PromotionId = Offer.PromotionId,
                                            PluginCode = Offer.PluginCode,
                                            OfferType = Offer.OfferType,
                                            NavigationKey = Offer.NavigationKey,
                                            PreRequisite = Offer.PreRequisite,
                                            GroupName = Offer.GroupName,
                                            IsAdvertising = Offer.IsAdvertising
                                        };
                                        OffersList.Add(ObOffer);
                                    }

                            }
                            else
                            {
                                List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                                foreach (var Offer in DBOffer)
                                {
                                    OfferListOb ObOffer = new OfferListOb()
                                    {
                                        Id = Offer.Id,
                                        PromotionId = Offer.PromotionId,
                                        PluginCode = Offer.PluginCode,
                                        OfferType = Offer.OfferType,
                                        NavigationKey = Offer.NavigationKey,
                                        PreRequisite = Offer.PreRequisite,
                                        GroupName = Offer.GroupName,
                                        IsAdvertising = Offer.IsAdvertising
                                    };
                                    OffersList.Add(ObOffer);
                                }
                            }
                            SelectedOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == MainRegId && x.BookedNumberId == oBooked_Numbers.ID);
                            oPromoForLater = db.PromoForLater.FirstOrDefault(x => x.RegID == MainRegId && x.BookedNumberID == oBooked_Numbers.ID);
                            if (SelectedOffers == null)
                            {
                                SelectedOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == MainRegId && x.BookedNumberId == null);
                                oPromoForLater = db.PromoForLater.FirstOrDefault(x => x.RegID == MainRegId && x.BookedNumberID == null);

                            }

                            foreach (string promo in PromosList)
                            {
                                string[] strPromo = promo.Split('_');

                                List<string> PromoDetailsList = new List<string>();
                                for (int i = 0; i < strPromo.Length; i++)
                                {
                                    PromoDetailsList.Add(strPromo[i].Trim());
                                }
                                int nPromoID = Convert.ToInt16(PromoDetailsList[0]);
                                string sPluginCode = PromoDetailsList[1];
                                OfferListOb offer = OffersList.FirstOrDefault(x => x.PromotionId == nPromoID);
                                PromoCode oPromoCode = db.PromoCode.FirstOrDefault(x => x.PromoID == nPromoID && x.PluginCode == sPluginCode);
                                if (SelectedOffers != null && offer != null)
                                {

                                    if (SelectedOffers.GroupName == offer.GroupName)
                                    {
                                        SelectedOffers.PromotionId = nPromoID;
                                        SelectedOffers.PluginCode = offer.PluginCode;
                                        if (AddPromoForLater && oPromoForLater != null && oPromoCode != null)
                                        {
                                            oPromoForLater.PromoCodeID = oPromoCode.ID;
                                        }
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        if (!CustomerOfferForCheck.Exists(x => x.PromotionId == nPromoID && x.PluginCode == (offer.PluginCode ?? "") && x.BookedNumberId== oBooked_Numbers.ID))
                                        {
                                            CustomersOffers AddCustomerOffer = new CustomersOffers();
                                            AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                            AddCustomerOffer.RegId = MainRegId;
                                            AddCustomerOffer.PromotionId = nPromoID;
                                            AddCustomerOffer.GroupName = offer.GroupName;
                                            AddCustomerOffer.PluginCode = offer.PluginCode ?? "";
                                            db.CustomersOffers.Add(AddCustomerOffer);
                                        }
                                        if (AddPromoForLater && oPromoCode != null)
                                        {
                                            if (!PromoForLaterForCheck.Exists(x => x.PromoCodeID == oPromoCode.ID &&  x.BookedNumberID == oBooked_Numbers.ID))
                                            {
                                                PromoForLater UserPromoDetails = new PromoForLater()
                                                {
                                                    BookedNumberID = oBooked_Numbers.ID,
                                                    PromoCodeID = oPromoCode.ID,
                                                    IsReserved = true,
                                                    RegID = MainRegId

                                                };
                                                db.PromoForLater.Add(UserPromoDetails);
                                            }
                                        }
                                        db.SaveChanges();
                                    }
                                }

                                else if (offer != null)
                                {
                                    if (!CustomerOfferForCheck.Exists(x => x.PromotionId == nPromoID && x.PluginCode == (offer.PluginCode ?? "") && x.BookedNumberId == oBooked_Numbers.ID))
                                    {
                                        CustomersOffers AddCustomerOffer = new CustomersOffers();
                                        AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                        AddCustomerOffer.RegId = (int)oBooked_Numbers.RegId;
                                        AddCustomerOffer.PromotionId = nPromoID;
                                        AddCustomerOffer.GroupName = offer.GroupName;
                                        AddCustomerOffer.PluginCode = offer.PluginCode ?? "";
                                        db.CustomersOffers.Add(AddCustomerOffer);
                                    }
                                    if (AddPromoForLater && oPromoCode != null)
                                    {
                                        if (!PromoForLaterForCheck.Exists(x => x.PromoCodeID == oPromoCode.ID && x.BookedNumberID == oBooked_Numbers.ID))
                                        {
                                            PromoForLater UserPromoDetails = new PromoForLater()
                                            {
                                                BookedNumberID = oBooked_Numbers.ID,
                                                PromoCodeID = oPromoCode.ID,
                                                IsReserved = true,
                                                RegID = (int)oBooked_Numbers.RegId

                                        };
                                            db.PromoForLater.Add(UserPromoDetails);
                                        }
                                    }
                                    db.SaveChanges();
                                }
                                else if (offer == null)
                                {
                                    if (!CustomerOfferForCheck.Exists(x => x.PromotionId == nPromoID && x.PluginCode == "" && x.BookedNumberId == oBooked_Numbers.ID))
                                    {
                                        CustomersOffers AddCustomerOffer = new CustomersOffers();
                                        AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                        AddCustomerOffer.RegId = (int)oBooked_Numbers.RegId;
                                        AddCustomerOffer.PromotionId = nPromoID;
                                        AddCustomerOffer.GroupName = null;
                                        AddCustomerOffer.PluginCode = "";
                                        db.CustomersOffers.Add(AddCustomerOffer);
                                    }
                                    if (AddPromoForLater && oPromoCode != null)
                                    {
                                        if (!PromoForLaterForCheck.Exists(x => x.PromoCodeID == oPromoCode.ID && x.BookedNumberID == oBooked_Numbers.ID))
                                        {
                                            PromoForLater UserPromoDetails = new PromoForLater()
                                            {
                                                BookedNumberID = oBooked_Numbers.ID,
                                                PromoCodeID = oPromoCode.ID,
                                                IsReserved = true,
                                                RegID = (int)oBooked_Numbers.RegId

                                        };
                                            db.PromoForLater.Add(UserPromoDetails);
                                        }
                                    }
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
                                    return Response;
                                }
                            }

                            }
                        }
                    }
                    else
                    {
                        bool HaveActiveNumber = false;
                        CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);
                        //if (oCustomerAgeRange != null)
                        //{
                        if (oCustomerAgeRange != null && oCustomerAgeRange.BookedNumberId != null && oCustomerAgeRange.BookedNumberId != 0)
                        {
                            HaveActiveNumber = db.Booked_Numbers.Any(x => x.ID == oCustomerAgeRange.BookedNumberId && x.ReservationStatus == 3);
                        }
                        var ReqIDForCheck = !HaveActiveNumber && oCustomerAgeRange != null ? (int)oCustomerAgeRange.SubRegId : MainRegId;
                        var CustomerOfferForCheck = db.CustomersOffers.Where(x => x.RegId == ReqIDForCheck).ToList();
                        var PromoForLaterForCheck = db.PromoForLater.Where(x => x.RegID == ReqIDForCheck).ToList();
                        List<OfferListOb> OffersList = new List<OfferListOb>();
                        if (EnablePreProdOffers)
                        {
                            List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                            List<OffersDetail_preprod> DBOffer_preprod = db.OffersDetail_preprod.ToList();

                            foreach (var Offer in DBOffer)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }

                            foreach (var Offer in DBOffer_preprod)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }

                        }
                        else
                        {
                            List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                            foreach (var Offer in DBOffer)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }
                        }
                        if (oCustomerAgeRange != null && !HaveActiveNumber)
                        {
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
                        }
                        foreach (string promo in PromosList)
                        {
                            string[] strPromo = promo.Split('_');

                            List<string> PromoDetailsList = new List<string>();
                            for (int i = 0; i < strPromo.Length; i++)
                            {
                                PromoDetailsList.Add(strPromo[i].Trim());
                            }
                            int nPromoID = Convert.ToInt16(PromoDetailsList[0]);
                            OfferListOb offer = OffersList.FirstOrDefault(x => x.PromotionId == nPromoID);
                            PromoCode oPromoCode = db.PromoCode.FirstOrDefault(x => x.PromoID == nPromoID);
                            if (oCustomerAgeRange != null && !HaveActiveNumber)
                                oPromoForLater = db.PromoForLater.FirstOrDefault(x => x.RegID == oCustomerAgeRange.SubRegId);
                            if (SelectedOffers.PromotionId != null && offer != null)
                            {

                                if (SelectedOffers.GroupName == offer.GroupName)
                                {
                                    SelectedOffers.PromotionId = nPromoID;
                                    SelectedOffers.PluginCode = offer.PluginCode;
                                    if (oPromoForLater != null && oPromoCode != null)
                                        oPromoForLater.PromoCodeID = oPromoCode.ID;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    if (!CustomerOfferForCheck.Exists(x => x.PromotionId == nPromoID && x.PluginCode == (offer.PluginCode ?? "") && x.BookedNumberId == null))
                                    {
                                        CustomersOffers AddCustomerOffer = new CustomersOffers();
                                        AddCustomerOffer.BookedNumberId = null;
                                        AddCustomerOffer.RegId = !HaveActiveNumber && oCustomerAgeRange != null ? (int)oCustomerAgeRange.SubRegId : MainRegId;
                                        AddCustomerOffer.PromotionId = nPromoID;
                                        AddCustomerOffer.GroupName = offer.GroupName;
                                        AddCustomerOffer.PluginCode = offer.PluginCode ?? "";
                                        if (!HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.BookedNumberId != null)
                                            AddCustomerOffer.BookedNumberId = oCustomerAgeRange.BookedNumberId;
                                        db.CustomersOffers.Add(AddCustomerOffer);
                                    }
                                    if (AddPromoForLater && oPromoCode != null)
                                    {
                                        if (!PromoForLaterForCheck.Exists(x => x.PromoCodeID == oPromoCode.ID && x.BookedNumberID == (!HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.Booked_Numbers != null ? oCustomerAgeRange.BookedNumberId : 0)))
                                        {
                                            PromoForLater UserPromoDetails = new PromoForLater()
                                            {
                                                BookedNumberID = !HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.Booked_Numbers != null ? oCustomerAgeRange.BookedNumberId : 0,
                                                PromoCodeID = oPromoCode.ID,
                                                IsReserved = true,
                                                RegID = !HaveActiveNumber && oCustomerAgeRange != null ? (int)oCustomerAgeRange.SubRegId : MainRegId

                                            };

                                            db.PromoForLater.Add(UserPromoDetails);
                                        }
                                    }
                                    db.SaveChanges();
                                }
                            }

                            else if (offer != null)
                            {
                                if (!CustomerOfferForCheck.Exists(x => x.PromotionId == nPromoID && x.PluginCode == (offer.PluginCode ?? "") && x.BookedNumberId == null))
                                {
                                    CustomersOffers AddCustomerOffer = new CustomersOffers();
                                    AddCustomerOffer.BookedNumberId = null;
                                    AddCustomerOffer.RegId = !HaveActiveNumber && oCustomerAgeRange != null ? (int)oCustomerAgeRange.SubRegId : MainRegId;
                                    AddCustomerOffer.PromotionId = nPromoID;
                                    AddCustomerOffer.GroupName = offer.GroupName;
                                    AddCustomerOffer.PluginCode = offer.PluginCode ?? "";
                                    if (!HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.BookedNumberId != null)
                                        AddCustomerOffer.BookedNumberId = oCustomerAgeRange.BookedNumberId;
                                    db.CustomersOffers.Add(AddCustomerOffer);
                                }
                                if (AddPromoForLater && oPromoCode != null)
                                {
                                    if (!PromoForLaterForCheck.Exists(x => x.PromoCodeID == oPromoCode.ID && x.BookedNumberID == (!HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.Booked_Numbers != null ? oCustomerAgeRange.BookedNumberId : 0)))
                                    {
                                        PromoForLater UserPromoDetails = new PromoForLater()
                                        {
                                            BookedNumberID = !HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.Booked_Numbers != null ? oCustomerAgeRange.BookedNumberId : 0,
                                            PromoCodeID = oPromoCode.ID,
                                            IsReserved = true,
                                            RegID = !HaveActiveNumber && oCustomerAgeRange != null ? (int)oCustomerAgeRange.SubRegId : MainRegId

                                        };
                                        db.PromoForLater.Add(UserPromoDetails);
                                    }
                                }
                                db.SaveChanges();
                            }
                            else if (offer == null)
                            {
                                if (!CustomerOfferForCheck.Exists(x => x.PromotionId == nPromoID && x.PluginCode == "" && x.BookedNumberId == null))
                                {
                                    CustomersOffers AddCustomerOffer = new CustomersOffers();
                                    AddCustomerOffer.BookedNumberId = null;
                                    AddCustomerOffer.RegId = oCustomerAgeRange.SubRegId ?? 0;
                                    AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    AddCustomerOffer.PluginCode = Convert.ToString(PromoDetailsList[1]);
                                    AddCustomerOffer.GroupName = null;
                                    AddCustomerOffer.PluginCode = "";
                                    if (!HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.BookedNumberId != null)
                                        AddCustomerOffer.BookedNumberId = oCustomerAgeRange.BookedNumberId;
                                    db.CustomersOffers.Add(AddCustomerOffer);
                                }
                                if (AddPromoForLater && oPromoCode != null)
                                {
                                    int bookingId = !HaveActiveNumber && oCustomerAgeRange != null && oCustomerAgeRange.BookedNumberId != null ? (int)oCustomerAgeRange.BookedNumberId : 0;
                                    if (!PromoForLaterForCheck.Exists(x => x.PromoCodeID == oPromoCode.ID && x.BookedNumberID == bookingId))
                                    {
                                        PromoForLater UserPromoDetails = new PromoForLater()
                                        {
                                            BookedNumberID = bookingId,
                                            PromoCodeID = oPromoCode.ID,
                                            IsReserved = true,
                                            RegID = !HaveActiveNumber && oCustomerAgeRange != null ? (int)oCustomerAgeRange.SubRegId : MainRegId

                                        };

                                        db.PromoForLater.Add(UserPromoDetails);
                                    }
                                }
                                db.SaveChanges();
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.InvalidPromoCode].Result;
                                return Response;
                            }
                            if (offer != null && offer.PreRequisite != null && offer.PreRequisite == "Esim")
                            {
                                if (oCustomerAgeRange != null && oCustomerAgeRange.Booked_Numbers != null && oCustomerAgeRange.Booked_Numbers.BookingStatus != 1)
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
                                    else if (oCustomerAgeRange != null)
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
                                else if (oCustomerAgeRange != null)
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
                                    else if (oCustomerAgeRange != null)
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
                        //}
                        //else
                        //{
                        //    Response.Response = (new ValidationMsg())[ResponseCode.youDonthavependingRequest].Result;
                        //}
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