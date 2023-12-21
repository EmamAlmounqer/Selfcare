using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;

using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Offers;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.POPlanServices;
using System.Data.SqlClient;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.WSC.Micro.Offers.Api
{
    public class OffersOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DefaultPromo = System.Configuration.ConfigurationManager.AppSettings["DefaultPromo"];
        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);

        public OffersListResponse OffersList(string MSISDN, bool Is5G)
        {
            bool isApplied = false;
            int ProductCode = 1;
            OffersListResponse Response = new OffersListResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = null;
            //CustomersOffers ApplayedOffer = null;
            List<CustomersOffers> lstApplayedOffer = new List<CustomersOffers>();
            ESimDetails SimType = new ESimDetails();
            UserSelectedPlan UserPlan = null;
            int[] serviceIds = { };
            string ListOffPAYGPlan = "2,1";
            bool PromoUsed = false;
            bool ActiveNumber = false;
            System.Collections.Generic.Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
            LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit promotionBenefit = new LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit();
            Response.Offers = new List<Offer>();
            if (ClientContext.Instance != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);

                using (WSCEntities db = new WSCEntities())
                {
                    if (MSISDN != null)
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }

                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.RegId == RegID);
                        if (NumbersDetails == null)
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                            return Response;
                        }
                        lstApplayedOffer = db.CustomersOffers.Where(x => x.RegId == RegID && x.BookedNumberId == NumbersDetails.ID).ToList();

                    }
                    else
                    {
                        lstApplayedOffer = db.CustomersOffers.Where(x => x.RegId == RegID).ToList();
                    }

                    List<OfferListOb> OffersList = new List<OfferListOb>();
                    if (EnablePreProdOffers)
                    {
                        if (Is5G == false)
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
                        if (Is5G == false)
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

                    Registration AccountDetails = db.Registration.FirstOrDefault(x => x.ID == RegID);


                    //Esim ESIM_DOUBLE_DATA Data  check
                    if (OffersList.Any(x => x.PreRequisite == "Esim"))
                    {


                        if (NumbersDetails != null)
                        {
                            SimType = db.ESimDetails.FirstOrDefault(x => x.RegID == RegID && x.BookedNumberID == NumbersDetails.ID && x.IsValid == true);
                            if (NumbersDetails.BookingStatus != 1)
                                UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == RegID && x.BookedNumberId == NumbersDetails.ID);
                            else if (NumbersDetails.IsPrimary == false)
                            {
                                serviceIds = Array.ConvertAll<string, int>(ListOffPAYGPlan.Split(',').ToArray(), int.Parse);
                            }
                            else
                            {
                                ActiveNumber = true;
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

                            SimType = db.ESimDetails.FirstOrDefault(x => x.RegID == RegID && x.IsValid == true);

                            UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == RegID);
                        }



                        if (UserPlan != null)
                        {
                            serviceIds = Array.ConvertAll<string, int>(UserPlan.SubscriptionTypeIDs.Split(',').ToArray(), int.Parse);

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

                        if (NumbersDetails != null)
                            ProductCode = GetProductCodeByMSISDN(RegID, MSISDN);
                        else
                            ProductCode = GetProductCodeByRegid(RegID);


                        if (!PromoUsed)
                        {
                            bool _IsApplied = false;
                            if (lstApplayedOffer != null && lstApplayedOffer.Count() > 0)
                            {
                                int? Promo = OffersList.FirstOrDefault(x => x.PreRequisite == "Esim").PromotionId;

                                if (lstApplayedOffer.Where(x => x.PromotionId == Promo) != null && lstApplayedOffer.Where(x => x.PromotionId == Promo).Count() > 0)
                                {
                                    _IsApplied = true;
                                }
                            }
                            else
                            {
                                _IsApplied = false;
                            }
                            if (AccountDetails != null && AccountDetails.Email != null && !string.IsNullOrEmpty(AccountDetails.Email))
                            {
                                if (NumbersDetails != null && NumbersDetails.BookingStatus == 0)
                                    MSISDN = null;
                                promotionDetails = new Dictionary<string, string> { { "SimType", "eSim" } };
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode, MSISDN, serviceIds, promotionDetails);
                                }

                                if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                                {

                                    Response.Offers = new List<Offer>()
                                {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").NavigationKey,
                                    OfferType=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").OfferType,
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=_IsApplied,//promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable=true,
                                    GroupName=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").GroupName,
                                    PromoCode=null,
                                    IsAdvertising=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration=promotionBenefit?.FreePlan?.PromotionDuration??90,



                                }

                                };
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                }
                                else
                                {
                                    Response.Offers = new List<Offer>();

                                }
                            }

                            else if (!(SimType != null && SimType.IMSI != null))
                            {

                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PromotionId, OffersList.FirstOrDefault(y => y.PreRequisite == "Esim").PluginCode, MSISDN, serviceIds, promotionDetails);
                                }
                                if (promotionBenefit != null && (promotionBenefit.IsAllowed == true))
                                {

                                    Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").NavigationKey,
                                    OfferType=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").OfferType,
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=_IsApplied,//promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable=true,
                                    GroupName=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").GroupName,
                                    PromoCode=null,
                                    IsAdvertising=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration=promotionBenefit?.FreePlan?.PromotionDuration??30,

                                }
                            };
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                else if (((SimType != null && SimType.IMSI != null && SimType.IsValid)) && promotionBenefit.IsAllowed == false)
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                else
                                {
                                    Response.Offers = new List<Offer>()
                                {
                                    new Offer()
                                    {
                                        PromotionId = OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PromotionId.ToString() + '_' + OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PluginCode,
                                        NavigationKey =OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").NavigationKey,
                                        OfferType =OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").OfferType,
                                        Name = null,
                                        Unit = "",
                                        Value = 0,
                                        IsApplied = _IsApplied,//SimType?.IsESIM ?? false,
                                        IsEligible = true,
                                        IsOfferRemovable =true,
                                        GroupName=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").GroupName,
                                        PromoCode=null,
                                        IsAdvertising=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").IsAdvertising??false,
                                        PromotionDuration=promotionBenefit?.FreePlan?.PromotionDuration??90,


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
                                    if (promotionBenefit != null && (promotionBenefit.IsApplicable == true || promotionBenefit.IsAllowed == true))
                                    {

                                        Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").NavigationKey,
                                    OfferType=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").OfferType,
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                     IsOfferRemovable=true,
                                     GroupName=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").GroupName,
                                    PromoCode=null,
                                    IsAdvertising=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration=promotionBenefit?.FreePlan?.PromotionDuration??90,

                                }
                            };
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                    else
                                    {
                                        Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").PluginCode,
                                    NavigationKey=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").NavigationKey,
                                    OfferType=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").OfferType,
                                    Name=promotionBenefit.Name,
                                    Unit=null,
                                    Value=0,
                                    IsApplied=SimType?.IsESIM??false,
                                    IsEligible=false,
                                     IsOfferRemovable=true,
                                       GroupName=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").GroupName,
                                    PromoCode=null,
                                    IsAdvertising=OffersList.FirstOrDefault(y =>  y.PreRequisite == "Esim").IsAdvertising??false,
                                    PromotionDuration=promotionBenefit?.FreePlan?.PromotionDuration??90,

                                }
                            };
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {

                                    Response.Offers = new List<Offer>();
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }

                            }
                        }
                        else
                        {
                            Response.Offers = new List<Offer>();
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }

                    }

                    if (OffersList.Any(x => x.OfferType != "ESIM_DOUBLE_DATA"))
                    {
                        bool _IsApplied = false;
                        OffersList.Remove(OffersList.FirstOrDefault(x => x.PreRequisite == "Esim"));
                        LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit oPromotionDetails = new LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit();
                        foreach (var Offer in OffersList)
                        {

                            if (lstApplayedOffer != null && lstApplayedOffer.Count() > 0)
                            {
                                if (lstApplayedOffer.Where(x => x.PromotionId == Offer.PromotionId && (x.PluginCode == Offer.PluginCode || string.IsNullOrWhiteSpace(x.PluginCode))) != null && lstApplayedOffer.Where(x => x.PromotionId == Offer.PromotionId && (x.PluginCode == Offer.PluginCode || string.IsNullOrWhiteSpace(x.PluginCode))).Count() > 0)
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

                            if (MSISDN != null && NumbersDetails != null && NumbersDetails.BookingStatus == 1)
                            {
                                PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, new int[0], promotionDetails);
                                }
                            }
                            else
                            {
                                PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    if (string.IsNullOrWhiteSpace(MSISDN))
                                    {
                                        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                                        if (bookednumber != null)
                                            MSISDN = bookednumber.BookedNumber;
                                    }
                                    else
                                        MSISDN = null;

                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, new int[0], promotionDetails);
                                }
                            }



                            //oPromotionDetails.PromotionBenefit.FreePlan.Unit

                            if (oPromotionDetails != null && (oPromotionDetails.IsApplicable == true || (MSISDN == null && Offer.OfferType != "Amount_Discount")))
                            {
                                if (Response.Offers == null)
                                {
                                    Response.Offers = new List<Offer>();
                                }
                                Offer oNewOffer = new Offer();
                                oNewOffer.PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode;
                                if (Offer.OfferType == "UNLIMITED_MINUTES")
                                {
                                    oNewOffer.Name = "UnlimitedLocalMin";
                                }
                                else
                                {
                                    oNewOffer.Name = oPromotionDetails.Name;
                                }

                                oNewOffer.Unit = "";
                                oNewOffer.Value = 0;
                                oNewOffer.NavigationKey = "";
                                oNewOffer.IsApplied = Offer.OfferType == "Amount_Discount" ? oPromotionDetails.IsAllowed : _IsApplied;
                                if (Offer.PreRequisite != null && Offer.PreRequisite.ToLower() == "esim" && SimType != null && SimType.IsValid == true && SimType.IMSI != null)
                                    oNewOffer.IsEligible = Offer.OfferType == "Amount_Discount" ? oPromotionDetails.IsAllowed : false;
                                else
                                    oNewOffer.IsEligible = Offer.OfferType == "Amount_Discount" ? oPromotionDetails.IsAllowed : true;

                                oNewOffer.OfferType = Offer.OfferType;
                                oNewOffer.IsOfferRemovable = Offer.IsAdvertising ?? true;
                                oNewOffer.GroupName = Offer.GroupName;
                                oNewOffer.PromoCode = null;
                                oNewOffer.IsAdvertising = Offer.IsAdvertising ?? false;
                                if (Offer.OfferType == "DOUBLE_DATA" || Offer.OfferType == "Multi3M50Discount215" || Offer.OfferType == "Multi3M50Discount150" || Offer.OfferType == "ESIMDoubleBenefits")
                                    oNewOffer.PromotionDuration = oPromotionDetails?.FreePlan?.PromotionDuration ?? 90;
                                else

                                    oNewOffer.PromotionDuration = oPromotionDetails?.FreePlan?.PromotionDuration ?? 30;

                                if ((lstApplayedOffer == null || lstApplayedOffer.Count() == 0) && Offer.OfferType == DefaultPromo)
                                    oNewOffer.IsApplied = true;

                                Response.Offers.Add(oNewOffer);
                            }

                        }
                    }

                    //---- Add BTL Promo To the List 
                    List<PromoCode> BTLPromotions = db.PromoCode.ToList();
                    List<PromoForLater> SelectedBTLPromo = null;
                    if (lstApplayedOffer == null || lstApplayedOffer.Count() == 0)
                    {
                        lstApplayedOffer = db.CustomersOffers.Where(x => x.RegId == RegID).ToList();
                    }
                    if (NumbersDetails != null && NumbersDetails.BookingStatus == 1)
                    {
                        SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == RegID && x.IsReserved == true && x.BookedNumberID == NumbersDetails.ID).ToList();
                    }
                    else
                    {
                        SelectedBTLPromo = db.PromoForLater.Where(x => x.RegID == RegID && x.IsReserved == true /*&& x.BookedNumberID == 0*/).ToList();
                    }
                    if (SelectedBTLPromo != null && SelectedBTLPromo.Count > 0)
                    {

                        foreach (var promo in SelectedBTLPromo)
                        {
                            var promoDetails = BTLPromotions.FirstOrDefault(x => x.ID == promo.PromoCodeID);
                            bool _IsApplied = false;
                            if (lstApplayedOffer != null && lstApplayedOffer.Count() > 0)
                            {
                                if (lstApplayedOffer.Where(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode) != null && lstApplayedOffer.Where(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode).Count() > 0)
                                {
                                    _IsApplied = true;
                                }
                                else
                                {
                                    if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                                    {
                                        foreach (var applayedOffer in lstApplayedOffer)
                                        {
                                            isApplied = promoDetails.ExtraPromoCode.Any(x => x.PromoID == applayedOffer.PromotionId && x.PluginCode == applayedOffer.PluginCode);
                                            if (isApplied) break;

                                        }

                                    }
                                    _IsApplied = false;
                                }
                            }

                            PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                            LP.WSC.Micro.Offers.Api.PromotionService.PromotionDetails oPromotionDetails = new LP.WSC.Micro.Offers.Api.PromotionService.PromotionDetails();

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
                            if (Offer != null /*&& (oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityPercentDiscount" && oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityAmountDiscount")*/)
                            {
                                Offer oNewOffer = new Offer();
                                oNewOffer.PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode;

                                oNewOffer.Name = oPromotionDetails.PromotionBenefit.Name;


                                oNewOffer.Unit = "";
                                oNewOffer.Value = 0;
                                oNewOffer.NavigationKey = "";
                                oNewOffer.IsApplied = _IsApplied;
                                oNewOffer.IsEligible = true;
                                oNewOffer.OfferType = Offer.OfferType;
                                oNewOffer.IsOfferRemovable = Offer.IsAdvertising ?? true; ;
                                oNewOffer.GroupName = Offer.GroupName;
                                oNewOffer.PromoCode = promoDetails.Code;
                                oNewOffer.IsAdvertising = Offer.IsAdvertising ?? false;
                                if (Offer!=null&&( Offer.OfferType == "DOUBLE_DATA" || Offer.OfferType == "Multi3M50Discount215" || Offer.OfferType == "Multi3M50Discount150"))
                                    oNewOffer.PromotionDuration = oPromotionDetails.PromotionBenefit?.FreePlan?.PromotionDuration ?? 90;
                                else
                                    oNewOffer.PromotionDuration = oPromotionDetails.PromotionBenefit?.FreePlan?.PromotionDuration ?? 30;

                                if ((lstApplayedOffer == null || lstApplayedOffer.Count() == 0) && Offer.OfferType == DefaultPromo)
                                    oNewOffer.IsApplied = true;

                                if (Response.Offers == null)
                                    Response.Offers = new List<Offer>();

                                if (oPromotionDetails != null && (oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityPercentDiscount" || oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityAmountDiscount"))
                                {
                                    Booked_Numbers numberdetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)));
                                    if (numberdetails != null)
                                        oNewOffer.VanityId = numberdetails.VanityLevelId ?? 0;
                                }

                                Response.Offers.Add(oNewOffer);
                            }
                            else /*if ((oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityPercentDiscount" && oPromotionDetails.PromotionBenefit.PromotionDTO.Type != "VanityAmountDiscount"))*/
                            {
                                Offer oNewOffer = new Offer();
                                oNewOffer.PromotionId = promoDetails.PromoID.ToString() + '_' + promoDetails.PluginCode;


                                oNewOffer.Name = promoDetails.PluginCode;//oPromotionDetails.PromotionBenefit.Name;


                                oNewOffer.Unit = "";
                                oNewOffer.Value = 0;
                                oNewOffer.NavigationKey = "";
                                oNewOffer.IsApplied = _IsApplied;

                                oNewOffer.IsEligible = true;
                                if (oPromotionDetails?.PromotionBenefit != null)
                                    oNewOffer.OfferType = oPromotionDetails.PromotionBenefit.PromotionDTO.Type;//promoDetails.PromoType.TypeDescription;
                              //  oNewOffer.IsOfferRemovable = promoDetails.IsRemovable ?? false;
                                oNewOffer.GroupName = null;
                                if (promoDetails.PromoID == 29)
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
                                else if (Offer!=null &&( Offer.OfferType == "DOUBLE_DATA" || Offer.OfferType == "Multi3M50Discount215" || Offer.OfferType == "Multi3M50Discount150")) oNewOffer.PromotionDuration = 90;
                                else oNewOffer.PromotionDuration = 30;
                                if ((lstApplayedOffer == null || lstApplayedOffer.Count() == 0) && Offer != null && Offer.OfferType == DefaultPromo)
                                    oNewOffer.IsApplied = true;



                                //-------------Add BTL on CustomersOffers if there is offers in the list and it is the only prom --------------
                                //if (SelectedBTLPromo.Count == 1 && OffersList.Count() == 0 && (lstApplayedOffer == null || lstApplayedOffer.Count() == 0))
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
                                //    if (promoDetails.PromoID == 29)
                                //    {
                                //        AddCustomerOffer.GroupName = "Group_A";
                                //    }
                                //    else
                                //    {
                                //        AddCustomerOffer.GroupName = null;
                                //    }

                                //    db.CustomersOffers.Add(AddCustomerOffer);
                                //    db.SaveChanges();


                                //}

                                //-------------------------------------------------------------------------------------------------------------
                                if (oPromotionDetails?.PromotionBenefit != null && (oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityPercentDiscount" || oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityAmountDiscount"))
                                {
                                    Booked_Numbers numberdetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)));
                                    if (numberdetails != null)
                                        oNewOffer.VanityId = numberdetails.VanityLevelId ?? 0;
                                }
                                Response.Offers.Add(oNewOffer);
                            }
                            if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                            {
                                foreach (var extraprom in promoDetails.ExtraPromoCode)
                                {


                                    if (lstApplayedOffer.Where(x => x.PromotionId == extraprom.PromoID && x.PluginCode == extraprom.PluginCode) != null && lstApplayedOffer.Where(x => x.PromotionId == extraprom.PromoID && x.PluginCode == extraprom.PluginCode).Count() > 0)
                                    {
                                        _IsApplied = true;
                                    }
                                    else
                                    {
                                        if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0)
                                        {
                                            foreach (var applayedOffer in lstApplayedOffer)
                                            {
                                                isApplied = promoDetails.ExtraPromoCode.Any(x => x.PromoID == applayedOffer.PromotionId && x.PluginCode == applayedOffer.PluginCode);
                                                if (isApplied) break;

                                            }

                                        }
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
                                    Offer oNewOffer = new Offer();
                                    oNewOffer.PromotionId = extraprom.PromoID.ToString() + '_' + extraprom.PluginCode;


                                    oNewOffer.Name = extraprom.PluginCode;//oPromotionDetails.PromotionBenefit.Name;


                                    oNewOffer.Unit = "";
                                    oNewOffer.Value = 0;
                                    oNewOffer.NavigationKey = "";
                                    oNewOffer.IsApplied = _IsApplied;

                                    oNewOffer.IsEligible = true;
                                    if (oPromotionDetails != null)
                                        oNewOffer.OfferType = oPromotionDetails.PromotionBenefit.PromotionDTO.Type;//promoDetails.PromoType.TypeDescription;
                                 //   oNewOffer.IsOfferRemovable = promoDetails.IsRemovable ?? false;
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

                                    if ((lstApplayedOffer == null || lstApplayedOffer.Count() == 0) && Offer != null && Offer.OfferType == DefaultPromo)
                                        oNewOffer.IsApplied = true;

                                    if (oPromotionDetails != null && (oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityPercentDiscount" || oPromotionDetails.PromotionBenefit.PromotionDTO.Type == "VanityAmountDiscount"))
                                    {
                                        Booked_Numbers numberdetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)));
                                        if (numberdetails != null)
                                            oNewOffer.VanityId = numberdetails.VanityLevelId ?? 0;
                                    }
                                    Response.Offers.Add(oNewOffer);
                                    //}
                                }
                            }


                        }
                    }
                    //----------------------------------------------------------------------------------------------------------------------
                }


                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }

            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public ApplyOfferResponse Apply(string MSISDN, string PromotionId)
        {
            ApplyOfferResponse Response = new ApplyOfferResponse();
            ResponseCode responseCode;
            ESimDetails oESimDetails;
            if (ClientContext.Instance != null)
            {
                int nRegID = Convert.ToInt32(ClientContext.Instance["RegId"]);

                using (WSCEntities db = new WSCEntities())
                {

                    string[] strList = PromotionId.Split(',');
                    List<string> PromosList = new List<string>();
                    for (int i = 0; i < strList.Length; i++)
                    {
                        PromosList.Add(strList[i].Trim());
                    }
                    UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.Where(x => x.RegId == nRegID).FirstOrDefault();
                    if (MSISDN != null)
                    {

                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == nRegID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));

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

                            foreach (string promo in PromosList)
                            {
                                string[] strPromo = promo.Split('_');

                                List<string> PromoDetailsList = new List<string>();
                                for (int i = 0; i < strPromo.Length; i++)
                                {
                                    PromoDetailsList.Add(strPromo[i].Trim());
                                }
                                int nPromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                CustomersOffers SelectedOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == nRegID && x.BookedNumberId == oBooked_Numbers.ID && x.PromotionId == nPromotionId);
                                OfferListOb offer = OffersList.FirstOrDefault(x => x.PromotionId == nPromotionId);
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
                                        vAddCustomerOffer(oBooked_Numbers, Convert.ToInt16(PromoDetailsList[0]), null, PromoDetailsList[1], nRegID, db);
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, nRegID, PromotionId, db);
                                    }
                                }

                                else if (offer != null && SelectedOffers == null)
                                {
                                    vAddCustomerOffer(oBooked_Numbers, Convert.ToInt16(PromoDetailsList[0]), null, PromoDetailsList[1], nRegID, db);
                                    vUpdateUserSelectedPlan(oUserSelectedPlan, nRegID, PromotionId, db);
                                }
                                else if (offer == null && SelectedOffers == null)
                                {
                                    vAddCustomerOffer(oBooked_Numbers, Convert.ToInt16(PromoDetailsList[0]), null, PromoDetailsList[1], nRegID, db);
                                    vUpdateUserSelectedPlan(oUserSelectedPlan, nRegID, PromotionId, db);
                                }
                                else if (SelectedOffers != null)
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidPromoCode].Result;
                                    return Response;
                                }



                                if (offer != null && offer.PreRequisite != null && offer.PreRequisite.ToLower() == "esim")
                                {
                                    oESimDetails = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == oBooked_Numbers.ID && x.RegID == nRegID && x.IsValid == true);
                                    if (oESimDetails != null)
                                    {
                                        if (oESimDetails.IsESIM == false)
                                        {
                                            oESimDetails.IsValid = false;
                                            ESimDetails oNewESimDetails = new ESimDetails();
                                            oNewESimDetails.RegID = nRegID;
                                            oNewESimDetails.BookedNumberID = oBooked_Numbers.ID;
                                            oNewESimDetails.IsValid = true;
                                            oNewESimDetails.IsESIM = true;
                                            oNewESimDetails.IsQSA = false;
                                            db.ESimDetails.Add(oNewESimDetails);
                                            db.SaveChanges();
                                        }
                                        //else if (oESimDetails.IsESIM == true)
                                        //{
                                        //   
                                        //    
                                        //}
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                    else
                                    {
                                        oESimDetails = new ESimDetails();
                                        oESimDetails.RegID = nRegID;
                                        oESimDetails.BookedNumberID = oBooked_Numbers.ID;
                                        oESimDetails.IsValid = true;
                                        oESimDetails.IsESIM = true;
                                        oESimDetails.IsQSA = false;
                                        db.ESimDetails.Add(oESimDetails);
                                        db.SaveChanges();
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                }
                            }
                            return Response;
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Response;
                        }
                    }
                    else
                    {
                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == nRegID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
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
                        List<CustomersOffers> SelectedOffers = db.CustomersOffers.Where(x => x.RegId == nRegID).ToList();
                        foreach (string promo in PromosList)
                        {
                            string[] strPromo = promo.Split('_');

                            List<string> PromoDetailsList = new List<string>();
                            for (int i = 0; i < strPromo.Length; i++)
                            {
                                PromoDetailsList.Add(strPromo[i].Trim());
                            }



                            OfferListOb offer = OffersList.FirstOrDefault(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]));
                            if (SelectedOffers != null && offer != null)
                            {

                                if (SelectedOffers.Any(x => x.GroupName == offer.GroupName))
                                {

                                    var SelectedOffer = SelectedOffers.FirstOrDefault(x => x.GroupName == offer.GroupName && x.PromotionId != Convert.ToInt16(PromoDetailsList[0]));
                                    if (SelectedOffer != null)
                                    {
                                        SelectedOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                        SelectedOffer.PluginCode = PromoDetailsList[1];

                                        db.SaveChanges();
                                    }

                                }
                                else
                                {
                                    vAddCustomerOffer(oBooked_Numbers, Convert.ToInt16(PromoDetailsList[0]), offer.GroupName, PromoDetailsList[1], nRegID, db);
                                    vUpdateUserSelectedPlan(oUserSelectedPlan, nRegID, PromotionId, db);
                                }
                            }

                            else if (offer != null)
                            {
                                vAddCustomerOffer(oBooked_Numbers, Convert.ToInt16(PromoDetailsList[0]), offer.GroupName, PromoDetailsList[1], nRegID, db);
                                vUpdateUserSelectedPlan(oUserSelectedPlan, nRegID, PromotionId, db);
                            }
                            else if (offer == null)
                            {
                                if (oBooked_Numbers != null && SelectedOffers.Any(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1] && x.BookedNumberId == oBooked_Numbers.ID))
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                                else if (SelectedOffers == null || (SelectedOffers != null && SelectedOffers.Count() == 0) || (oBooked_Numbers != null && oBooked_Numbers.ReservationStatus == 3) || (oBooked_Numbers != null && oBooked_Numbers.ReservationStatus == 1 && !SelectedOffers.Any(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1] && x.BookedNumberId == oBooked_Numbers.ID)))
                                {
                                    vAddCustomerOffer(oBooked_Numbers, Convert.ToInt16(PromoDetailsList[0]), null, PromoDetailsList[1], nRegID, db);
                                    vUpdateUserSelectedPlan(oUserSelectedPlan, nRegID, PromotionId, db);
                                }
                                else if (oBooked_Numbers == null)
                                {
                                    var lstSelectedOffers = SelectedOffers.Where(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1]).ToList();
                                    bool AllowAdd = lstSelectedOffers.Count() == 0;
                                    foreach (CustomersOffers item in lstSelectedOffers)
                                    {
                                        if (item.BookedNumberId != null)
                                        {
                                            var Booked_Numbers = new Booked_Numbers();
                                            Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == item.Id);
                                            if (Booked_Numbers.ReservationStatus == 1)
                                                break;
                                            else if (Booked_Numbers.ReservationStatus == 3)
                                                AllowAdd = true;
                                            else if (Booked_Numbers.ReservationStatus == (int)ReservationType.cancel || Booked_Numbers.ReservationStatus == (int)ReservationType.autoCancel)
                                                item.BookedNumberId = null;
                                            db.SaveChanges();
                                        }
                                    }
                                    if (AllowAdd)
                                    {
                                        vAddCustomerOffer(oBooked_Numbers, Convert.ToInt16(PromoDetailsList[0]), null, PromoDetailsList[1], nRegID, db);
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, nRegID, PromotionId, db);
                                    }
                                }
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.InvalidPromoCode].Result;
                                return Response;
                            }

                            if (offer != null && offer.PreRequisite != null && offer.PreRequisite.ToLower() == "esim")
                            {
                                oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == nRegID && x.IsValid == true);
                                if (oESimDetails == null)
                                {
                                    //get the initial booked Number 
                                    Booked_Numbers OBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.initial && x.RegId == nRegID);
                                    //----------------------------
                                    oESimDetails = new ESimDetails();
                                    oESimDetails.RegID = nRegID;
                                    if (OBookedNumber != null)
                                        oESimDetails.BookedNumberID = OBookedNumber.ID;
                                    oESimDetails.IsValid = true;
                                    oESimDetails.IsESIM = true;
                                    oESimDetails.IsQSA = false;
                                    db.ESimDetails.Add(oESimDetails);
                                    db.SaveChanges();
                                }
                                else
                                {
                                    if (oESimDetails.IsESIM == false)
                                    {
                                        //get the initial booked Number 
                                        Booked_Numbers OBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.initial && x.RegId == nRegID);
                                        //----------------------------
                                        if (OBookedNumber != null)
                                            oESimDetails.BookedNumberID = OBookedNumber.ID;
                                        oESimDetails.IMSI = null;
                                        oESimDetails.IsESIM = true;
                                        db.SaveChanges();
                                    }

                                }
                            }
                        }
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                }
                return Response;
            }

            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public RemoveOfferResponse Remove(string MSISDN, string PromotionId)
        {

            RemoveOfferResponse Response = new RemoveOfferResponse();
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
                    if (MSISDN != null)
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

                            int? nPromotionId = Convert.ToInt16(PromoDetailsList[0]);
                            string nPluginCode = PromoDetailsList[1];
                            Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == nRegID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                            if (oBooked_Numbers != null)
                            {
                                CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == nRegID && x.BookedNumberId == oBooked_Numbers.ID && x.PromotionId == nPromotionId && x.PluginCode == nPluginCode);
                                ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == oBooked_Numbers.ID && x.RegID == nRegID && x.IsValid == true);
                                if (OffersDetails != null)
                                    SelectedOffer = OffersList.FirstOrDefault(x => x.PromotionId == nPromotionId && x.PluginCode == nPluginCode);
                                if (oESimDetails != null && OffersDetails != null && SelectedOffer?.PreRequisite?.ToLower() == "esim")
                                {
                                    if (oESimDetails.IsESIM == true)
                                    {
                                        oESimDetails.IsValid = false;
                                        if (OffersDetails != null)
                                        {
                                            db.CustomersOffers.Remove(OffersDetails);
                                        }
                                        db.SaveChanges();
                                    }
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                else
                                {
                                    PromoForLater BTLPromo = null;
                                    if (OffersDetails != null)
                                        db.CustomersOffers.Remove(OffersDetails);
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
                                    db.SaveChanges();

                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                //else
                                //{
                                //    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                //}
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
                        foreach (string Promo in PromosList)
                        {
                            string[] strPromo = Promo.Split('_');

                            List<string> PromoDetailsList = new List<string>();
                            for (int i = 0; i < strPromo.Length; i++)
                            {
                                PromoDetailsList.Add(strPromo[i].Trim());
                            }


                            CustomersOffers OffersDetails = new CustomersOffers();
                            ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == nRegID && x.IsValid == true);
                            string nPluginCode = PromoDetailsList[1];
                            int? nPromotionId = Convert.ToInt16(PromoDetailsList[0]);
                            List<CustomersOffers> lstOffersDetails = db.CustomersOffers.Where(x => x.RegId == nRegID && x.PromotionId == nPromotionId && x.PluginCode == nPluginCode).ToList();

                            if (oESimDetails != null)
                                OffersDetails = lstOffersDetails.FirstOrDefault(x => x.BookedNumberId == null || x.BookedNumberId == oESimDetails.BookedNumberID);
                            else
                            {

                                OffersDetails = lstOffersDetails.FirstOrDefault(x => x.BookedNumberId != null);
                                if (OffersDetails != null)
                                {
                                    Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.ID == OffersDetails.BookedNumberId && x.BookingStatus == 1);
                                    if (NumberDetails != null)
                                    {
                                        OffersDetails = new CustomersOffers();
                                    }
                                }
                                else
                                    OffersDetails = lstOffersDetails.FirstOrDefault(x => x.BookedNumberId == null);
                            }




                            if (OffersDetails != null && OffersDetails.PromotionId != null && OffersDetails.PromotionId != 0)
                                SelectedOffer = OffersList.FirstOrDefault(x => x.PromotionId == OffersDetails.PromotionId);

                            if (oESimDetails != null && OffersDetails != null && SelectedOffer != null && SelectedOffer?.PreRequisite?.ToLower() == "esim")
                            {
                                if (oESimDetails.IsESIM == true)
                                {
                                    oESimDetails.IsValid = false;
                                    if (OffersDetails != null)
                                    {
                                        db.CustomersOffers.Remove(OffersDetails);
                                    }
                                    db.SaveChanges();
                                }

                            }
                            else
                            {
                                PromoForLater BTLPromo = null;
                                if (OffersDetails != null)
                                    db.CustomersOffers.Remove(OffersDetails);
                                //var SelectedBtlPromo = BTLPromotiones.Where(x => x.PromoID == Convert.ToInt16(PromoDetailsList[0]) && x.PluginCode == PromoDetailsList[1]).ToList();
                                //if (SelectedBtlPromo != null && SelectedBtlPromo.Count > 0)
                                //{
                                //    foreach (PromoCode SelectedPromo in SelectedBtlPromo)
                                //    {
                                //        BTLPromo = db.PromoForLater.FirstOrDefault(x => x.RegID == nRegID && x.PromoCodeID == SelectedPromo.ID);
                                //        //if (BTLPromo != null)
                                //            //db.PromoForLater.Remove(BTLPromo);
                                //    }
                                //}
                                db.CustomersOffers.Remove(OffersDetails);
                                db.SaveChanges();
                            }

                            //------------------Add new Check to remove the BTL Promo 



                        }
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }

                }
                return Response;
            }

            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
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

        public void vAddCustomerOffer(Booked_Numbers oBooked_Numbers, int PromotionId, string GroupName, string PluginCode, int RegId, WSCEntities db)
        {
            CustomersOffers AddCustomerOffer = new CustomersOffers();
            if (oBooked_Numbers != null)
                AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
            AddCustomerOffer.RegId = RegId;
            AddCustomerOffer.PromotionId = PromotionId;
            AddCustomerOffer.GroupName = GroupName;
            AddCustomerOffer.PluginCode = PluginCode;
            db.CustomersOffers.Add(AddCustomerOffer);
            db.SaveChanges();
        }

        public void vUpdateUserSelectedPlan(UserSelectedPlan oUserSelectedPlan, int RegId, string PromotionId, WSCEntities db)
        {
            if (oUserSelectedPlan != null)
            {
                if (oUserSelectedPlan.PromotionIDs != null)
                {
                    List<string> offers = oUserSelectedPlan.PromotionIDs.ToStringList();
                    if (!offers.Contains(PromotionId))
                        oUserSelectedPlan.PromotionIDs = oUserSelectedPlan.PromotionIDs + ',' + PromotionId;
                }

                else
                    oUserSelectedPlan.PromotionIDs = PromotionId;
                db.SaveChanges();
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