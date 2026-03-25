using LP.WSC.Core.General;
using LP.WSC.Core.PelatroIntergration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using LP.WSC.Micro.DataContract.Offers;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serialization.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text.RegularExpressions;
using Offer = LP.WSC.Micro.DataContract.Offers.Offer;
using OfferListOb = LP.WSC.Micro.DataContract.Offers.OfferListOb;

namespace LP.WSC.Micro.Offers.Api
{
    public class OffersOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DefaultPromo = System.Configuration.ConfigurationManager.AppSettings["DefaultPromo"];
        private string _channel_name = System.Configuration.ConfigurationManager.AppSettings["channel_name"];
        private string _detail = System.Configuration.ConfigurationManager.AppSettings["detail"];
        private string _offer_status = System.Configuration.ConfigurationManager.AppSettings["offer_status"];
        private string _offerCategory = System.Configuration.ConfigurationManager.AppSettings["offerCategory"];
        private string _offerSubCategory = System.Configuration.ConfigurationManager.AppSettings["offerSubCategory"];
        private string _retailerMsisdn = System.Configuration.ConfigurationManager.AppSettings["retailerMsisdn"];
        private string _reward_type = System.Configuration.ConfigurationManager.AppSettings["reward_type"];
        private string _campaign_type = System.Configuration.ConfigurationManager.AppSettings["campaign_type"];
        private string _MvivabaseUrl = System.Configuration.ConfigurationManager.AppSettings["MvivabaseUrl"];
        private string TestNumber = System.Configuration.ConfigurationManager.AppSettings["TestNumber"];
        private string VM_MiviaPlanCategory = System.Configuration.ConfigurationManager.AppSettings["VMMiviaPlanCategory"];
        private bool EnableTestNumber = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableTestNumber"] ?? "false");
        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();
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
            Response.Offers = new List<DataContract.Offers.Offer>();
            if (ClientContext.Instance != null)
            {
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);

                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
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



                        if (UserPlan != null && !string.IsNullOrEmpty(MSISDN))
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
                            if (AccountDetails != null && AccountDetails.Email != null && !string.IsNullOrEmpty(AccountDetails.Email) && !string.IsNullOrEmpty(MSISDN))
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
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, null, promotionDetails);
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
                                    bool PassIDs = false;
                                    if (serviceIds.Length > 0)
                                        PassIDs = true;
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, PassIDs ? serviceIds : null, promotionDetails);
                                }
                            }



                            //oPromotionDetails.PromotionBenefit.FreePlan.Unit

                            if (oPromotionDetails != null && ((oPromotionDetails.IsApplicable == true && oPromotionDetails.IsAllowed == true) || ((NumbersDetails == null || NumbersDetails.BookingStatus != 1) && serviceIds.Length == 0 && Offer.OfferType != "Amount_Discount")))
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
                                if (Offer.OfferType == "DOUBLE_DATA")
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
                                DataContract.Offers.Offer oNewOffer = new Offer();
                                oNewOffer.PromotionId = promoDetails.PromoID.ToString() + '_' + promoDetails.PluginCode;


                                oNewOffer.Name = promoDetails.PluginCode;//oPromotionDetails.PromotionBenefit.Name;


                                oNewOffer.Unit = "";
                                oNewOffer.Value = 0;
                                oNewOffer.NavigationKey = "";
                                oNewOffer.IsApplied = _IsApplied;

                                oNewOffer.IsEligible = true;
                                if (oPromotionDetails?.PromotionBenefit != null)
                                    oNewOffer.OfferType = oPromotionDetails.PromotionBenefit.PromotionDTO.Type;//promoDetails.PromoType.TypeDescription;
                                oNewOffer.IsOfferRemovable = (bool)promoDetails.IsRemovable ? false : true;
                                //****************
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
                                    DataContract.Offers.Offer oNewOffer = new DataContract.Offers.Offer();
                                    oNewOffer.PromotionId = extraprom.PromoID.ToString() + '_' + extraprom.PluginCode;


                                    oNewOffer.Name = extraprom.PluginCode;//oPromotionDetails.PromotionBenefit.Name;


                                    oNewOffer.Unit = "";
                                    oNewOffer.Value = 0;
                                    oNewOffer.NavigationKey = "";
                                    oNewOffer.IsApplied = _IsApplied;

                                    oNewOffer.IsEligible = true;
                                    if (oPromotionDetails != null)
                                        oNewOffer.OfferType = oPromotionDetails.PromotionBenefit.PromotionDTO.Type;//promoDetails.PromoType.TypeDescription;
                                    oNewOffer.IsOfferRemovable = (bool)promoDetails.IsRemovable ? false : true;
                                    //oNewOffer.IsOfferRemovable = promoDetails.IsRemovable ?? false;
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
                            List<DataContract.Offers.OfferListOb> OffersList = new List<OfferListOb>();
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
                                //db.CustomersOffers.Remove(OffersDetails);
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


        public ApplyOfferResponse ProvisionMvivaInAppOffers(string MSISDN, string offerId)
        {
            var OffersResponse = new ApplyOfferResponse();

            try
            {
                // 1. Validate and format MSISDN
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
                if (EnableTestNumber)
                    MSISDN = TestNumber;

                // 2. Prepare API request
                var client = new RestClient(_MvivabaseUrl);
                var request = new RestRequest("Pelatro/MvivaOffersProvision", Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(new
                {
                    owner = MSISDN,
                    id = offerId,
                    channel_name = _channel_name
                });

                // 3. Execute request
                var response = client.Execute(request);

                if (!response.IsSuccessful)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("MvivaOffersProvision", "ErrorCode: " + response.StatusCode + " message: " + response.ErrorMessage);
                    OffersResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return OffersResponse;
                }
                OffersResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("SC ProvisionMvivaInAppOffers", "Exception: " + ex.InnerException + " message: " + ex.Message);
                OffersResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }

            return OffersResponse;
        }


        public MvivaOffersResponse GetMvivaInAppOffers(string MSISDN, string _offerCategory)
        {
            var OffersResponse = new MvivaOffersResponse();

            try
            {
                // 1. Validate and format MSISDN
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
                if (EnableTestNumber)
                    MSISDN = TestNumber;
                int nResponseCode;
                string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";

                string VirginBrand = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Brand")) ? (string)HttpClientContext.Get("Virgin-Brand") : "";

                var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, _offerCategory, APPlanguage, out nResponseCode);
                if (mVivaOffersReponse == null)
                {
                    OffersResponse.Response = (new ValidationMsg())[ResponseCode.NoOffersAvailableForThisCustomer].Result;
                    return OffersResponse;
                }

                // 4. Process successful response
                var deserializer = new JsonDeserializer();
                var thirdPartyResponse = deserializer.Deserialize<DataContract.Offers.ThirdPartyResponse>(mVivaOffersReponse);

                // 5. Group offers by category
                if (thirdPartyResponse != null && thirdPartyResponse.mVivaOffers != null && thirdPartyResponse.mVivaOffers.offers != null && thirdPartyResponse.mVivaOffers.offers.Count > 0)
                {
                    var groupedOffers = new List<MappedOfferGroup>();
                    foreach (var offerGroup in thirdPartyResponse.mVivaOffers.offers.GroupBy(o => o.offerCategory))
                    {
                        int showMax;
                        bool showViewAll;
                        GetCategoryConfig(offerGroup.Key, out showMax, out showViewAll);
                        var categoryPriorityObj = offerGroup.OrderByDescending(x => x.priority)
                                       .FirstOrDefault()?.channels?.primaryMessage?.FirstOrDefault()?.message.categoryPriority;

                        var mappedGroup = new MappedOfferGroup
                        {
                            group_id = 1000 + groupedOffers.Count,
                            offerCategory = (VirginBrand.ToLower() == "virgin" && offerGroup.Key.ToLower() == "plan")
                                ? VM_MiviaPlanCategory
                                : offerGroup.Key ?? "special_offer",
                            show_max_offer = showMax,
                            show_view_all = showViewAll,
                            offers = offerGroup
                                .Select(x => MapSingleOffer(x, MSISDN))
                                .OrderByDescending(o => o.priority)
                                .Where(x => x.Id != null)
                                .ToList(),
                            categoryName = offerGroup
                                .OrderByDescending(x => x.priority)
                                .FirstOrDefault()?.channels?.primaryMessage?.FirstOrDefault()?.message.categoryName,
                            categoryPriority = GetCategoryPriority(categoryPriorityObj),
                        };

                        groupedOffers.Add(mappedGroup);
                    }
                    OffersResponse.OfferGroups = groupedOffers.Where(x => x.offers.Count > 0).ToList();

                    if (OffersResponse.OfferGroups == null || OffersResponse.OfferGroups.Count == 0)
                    {
                        OffersResponse.Response = (new ValidationMsg())[ResponseCode.NoOffersAvailableForThisCustomer].Result;
                        return OffersResponse;
                    }
                    OffersResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                {
                    OffersResponse.Response = (new ValidationMsg())[ResponseCode.NoOffersAvailableForThisCustomer].Result;
                    return OffersResponse;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("SC GetMvivaInAppOffers", "Exception: " + ex.InnerException + " message: " + ex.Message);
                OffersResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }

            return OffersResponse;
        }
        int GetCategoryPriority(string categoryPriorityObj)
        {
            if (!string.IsNullOrEmpty(categoryPriorityObj))
                return Regex.IsMatch(categoryPriorityObj, @"^\d+$") ? Convert.ToInt16(categoryPriorityObj) : 1;
            else return 1;
        }

        private void GetCategoryConfig(string categoryName, out int showMaxOffer, out bool showViewAll)
        {
            // Set default values
            showMaxOffer = 2;
            showViewAll = true;

            if (string.IsNullOrEmpty(categoryName))
                return;

            // Try to get category-specific values
            showMaxOffer = Convert.ToInt16(ConfigurationManager.AppSettings[$"{categoryName}.ShowMaxOffer"]);
            showViewAll = Convert.ToBoolean(ConfigurationManager.AppSettings[$"{categoryName}.ShowViewAll"]);


        }

        private MappedOffer MapSingleOffer(DataContract.Offers.ThirdPartyOffer sourceOffer, string MSISDN)
        {
            var primaryMessage = sourceOffer.channels?.primaryMessage?.FirstOrDefault();
            string VirginBrand = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Brand")) ? (string)HttpClientContext.Get("Virgin-Brand") : "";
            if (primaryMessage == null)
            {
                return new MappedOffer();
            }
            int productCode;
            string ContentType;
            var originalPrice = ParseDecimalValue(primaryMessage?.message?.planPriceOriginal);
            var discountedPrice = ParseDecimalValue(primaryMessage?.message?.planPriceDiscounted);
            return new MappedOffer
            {
                Id = sourceOffer.Id,
                campaignId = sourceOffer.campaignId,
                offerCategory = (VirginBrand.ToLower() == "virgin" && sourceOffer.offerCategory.ToLower() == "plan") ? VM_MiviaPlanCategory : sourceOffer.offerCategory ?? "special_offer",
                offerSubCategory = sourceOffer.offerSubCategory,
                offerName = sourceOffer.offerName,
                offerStartDate = sourceOffer.offerStartDate,
                offerEndDate = sourceOffer.offerEndDate,
                priority = sourceOffer.priority,
                cardStyle = primaryMessage?.message?.cardStyle ?? string.Empty,
                onlyBanner = string.Equals(primaryMessage?.message?.cardStyle, "bannerOnly", StringComparison.OrdinalIgnoreCase),
                imageIdUrl = primaryMessage?.message?.imageIdUrl ?? string.Empty,
                header = primaryMessage?.message?.header ?? string.Empty,
                text = primaryMessage?.message?.text ?? string.Empty,
                buttonText = primaryMessage?.message?.buttonText ?? string.Empty,
                buttonFunction = primaryMessage?.message?.buttonFunction ?? string.Empty,
                validity = primaryMessage?.message?.validityPlan ?? string.Empty,
                validityPlan = primaryMessage?.message?.validityPlan ?? string.Empty,
                blueStrip = primaryMessage?.message?.blueStrip1 ?? string.Empty,
                blueStrip2 = primaryMessage?.message?.blueStrip2 ?? string.Empty,
                blueStrip3 = primaryMessage?.message?.blueStrip3 ?? string.Empty,
                categoryName = primaryMessage?.message?.categoryName ?? string.Empty,
                bonusAllowanceDataSocialData = primaryMessage?.message?.bonusAllowanceDataSocialData ?? string.Empty,
                bonusAllowanceMin = primaryMessage?.message?.bonusAllowanceMin ?? string.Empty,
                bonusContentDescription = primaryMessage?.message?.bonusContentDescription ?? string.Empty,
                bonusAllowanceDiscount = primaryMessage?.message?.bonusAllowanceDiscount ?? string.Empty,
                bonusValidity = primaryMessage?.message?.bonusValidity ?? string.Empty,
                planPriceDiscounted = primaryMessage?.message?.planPriceDiscounted ?? string.Empty,
                planPriceOriginal = primaryMessage?.message?.planPriceOriginal ?? string.Empty,
                planPriceOriginalVATIncl = originalPrice > 0 ? originalPrice + (originalPrice * _vATPercent) : 0,
                planPriceDiscountedVATIncl = discountedPrice > 0 ? discountedPrice + (discountedPrice * _vATPercent) : 0,
                planIdEventId = primaryMessage?.message?.planIdEventId ?? string.Empty,
                blueStripIconsUrl1 = primaryMessage?.message?.blueStripIconsUrl1 ?? string.Empty,
                blueStripIconsUrl2 = primaryMessage?.message?.blueStripIconsUrl2 ?? string.Empty,
                blueStripIconsUrl3 = primaryMessage?.message?.blueStripIconsUrl3 ?? string.Empty,
                navigationId1 = primaryMessage?.message?.navigationId1 ?? string.Empty,
                deepLink = primaryMessage?.message?.navigationId1 ?? string.Empty,
                navigationId5 = primaryMessage?.message?.navigationId5 ?? string.Empty,
                bannerFlag = primaryMessage?.message?.bannerFlag ?? string.Empty,
                PreDefinedBundle = GetPlans(primaryMessage?.message?.planIdEventId ?? string.Empty, primaryMessage?.message ?? null, MSISDN, out productCode, out ContentType),
                contentType = ContentType,
                ProductCode = productCode,
                remainingEffort = sourceOffer.offerSubCategory == "Accumulation" ? primaryMessage?.message?.remainingEfforts ?? string.Empty : primaryMessage?.message?.remainingEffort ?? string.Empty,
            };
        }

        public IsEligibleForMvivaResponse IsEligibleForMviva(string MSISDN)
        {
            var OffersResponse = new IsEligibleForMvivaResponse();

            try
            {
                // 1. Validate and format MSISDN
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
                if (EnableTestNumber)
                    MSISDN = TestNumber;
                int nResponseCode = 0;
                string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
                var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, "", APPlanguage, out nResponseCode);
                if (mVivaOffersReponse == null && nResponseCode != 0)
                {
                    OffersResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return OffersResponse;
                }

                // 4. Process successful response
                var deserializer = new JsonDeserializer();
                var thirdPartyResponse = deserializer.Deserialize<DataContract.Offers.ThirdPartyResponse>(mVivaOffersReponse);

                // 5. Group offers by category
                if (thirdPartyResponse != null && thirdPartyResponse.mVivaOffers != null && thirdPartyResponse.mVivaOffers.offers != null && thirdPartyResponse.mVivaOffers.offers.Count > 0)
                {
                    OffersResponse.IsEligible = true;
                    OffersResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return OffersResponse;
                }
                else
                {
                    OffersResponse.IsEligible = false;
                    OffersResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return OffersResponse;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("SC GetMvivaInAppOffers", "Exception: " + ex.InnerException + " message: " + ex.Message);
                OffersResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }

            return OffersResponse;
        }

        public List<PreDefinedBundleV3> GetPlans(string PlansIDs, DataContract.Offers.Message MvivaMessage, string MSISDN, out int _ProductCode, out string ContentType)
        {
            string Brand = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Brand")) ? (string)HttpClientContext.Get("Virgin-Brand") : "friendi";

            List<PreDefinedBundleV3> lstPreDefinedBundle = new List<PreDefinedBundleV3>();
            int productCode = 0;
            string contentType = "";
            if (!string.IsNullOrEmpty(PlansIDs) && Brand.ToLower() == "virgin")
            {
                var Promotion = new List<PackagePromotion>();
                var plans = new List<PreDefinedPlan>();
                int RegId = -1;
                string responseCode = "-1";
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                List<LP.WSC.DataAccess.PlanType> plantypes;
                using (WSCEntities db = new WSCEntities())
                {
                    plantypes = db.PlanType.ToList();

                    using (POPlanServices client = new POPlanServices())
                    {
                        List<Core.ExternalProductAPIs.Country> CountriesWithOperators = new List<Core.ExternalProductAPIs.Country>();
                        productCode = client.GetProductCode(RegId);
                        ResultCode resultCode;
                        ResultCode eResultCode;
                        if (PlansIDs.Contains(','))
                        {
                            List<int> lstIDs = PlansIDs.ToIntegerList();
                            var PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { MSISDN = MSISDN, ServiceIds = lstIDs, ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.Booster, eServiceChargingType.SharedData, eServiceChargingType.PausePlan, eServiceChargingType.DoublePlanPromotion, eServiceChargingType.Promotion, eServiceChargingType.DoublePlanCVMPromotion, eServiceChargingType.StandaloneRenewable, eServiceChargingType.ConsumptionBasedOnetime, eServiceChargingType.ConsumptionBasedRenewable, eServiceChargingType.DoublePlanPromotion, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Other, eServiceChargingType.Rollover, eServiceChargingType.RenewableBundle } }, out resultCode);
                            //var PredefinedPlanService = client.GetServices(new ServiceRequest { ServiceIds = lstIDs,ServiceChargingType= new List<eServiceChargingType>() {eServiceChargingType.Booster,eServiceChargingType.SharedData,eServiceChargingType.PausePlan,eServiceChargingType.DoublePlanPromotion,eServiceChargingType.Promotion,eServiceChargingType.DoublePlanCVMPromotion,eServiceChargingType.StandaloneRenewable,eServiceChargingType.ConsumptionBasedOnetime,eServiceChargingType.ConsumptionBasedRenewable,eServiceChargingType.DoublePlanPromotion,eServiceChargingType.NonRenewableBundle,eServiceChargingType.Other,eServiceChargingType.Rollover,eServiceChargingType.RenewableBundle } }, out resultCode);
                            CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, productCode, out eResultCode);
                            foreach (PredefinedPlan service in PredefinedPlanService)
                            {
                                plans = new List<PreDefinedPlan>();

                                foreach (Service plan in service.ServiceList)
                                {
                                    double orignalSize = 0;
                                    string orignalUnit = string.Empty;
                                    if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                                    {
                                        orignalSize = GetSizeType(plan.InitialValue).Size;
                                        orignalUnit = GetSizeType(plan.InitialValue).Type;
                                    }
                                    if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                    {
                                        orignalSize = ConvertMillisecondsToMinutes(plan.InitialValue);

                                    }
                                    List<string> _countries = new List<string>();
                                    if (plan.ZoneIds.Count > 0)
                                    {


                                        foreach (int Zones in plan.ZoneIds)
                                        {

                                            string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                            _countries.Add(_CountryCodeISO3);
                                        }
                                    }


                                    plans.Add(new PreDefinedPlan()
                                    {
                                        Name = plan.Name,
                                        Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                        Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                        Value = ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.SMS_INT || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_IN_ROM || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_FLEXI) ? plan.InitialValue : string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                                        PlanID = (int)plan.Id,
                                        ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType),
                                        Validity = plan.DurationInDays,
                                        Countries = _countries
                                    });

                                    if (plan.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() || plan.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() || plan.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.BluTV.ToString() || plan.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.Discovery.ToString() || plan.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.UFC.ToString() || plan.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.OSN.ToString() || plan.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.STC.ToString())
                                        contentType = plan.ServiceType.ToString();
                                }

                                Promotion = new List<PackagePromotion>();

                                if (service.PlanPrice.Promotions != null && service.PlanPrice.Promotions.Count > 0)
                                {

                                    service.PlanPrice.Promotions.ForEach(p =>
                                    {
                                        if (p.IsAllowed && p.PromotionDTO != null)
                                        {
                                            Promotion.Add(new PackagePromotion()
                                            {
                                                Type = p.PromotionDTO?.Type,
                                                Value = p.PromotionDTO?.Value == null ? null : p.PromotionDTO.Value.Replace("_", "-"),
                                                PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                                IsMetrics = p.FreePlan?.IsMetrics ?? false,
                                                Validity = Convert.ToInt16(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "PromotionValidity" || x.Type == "PromotionValidity ")?.Value),
                                                ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0
                                            });
                                        }
                                        else if (p.IsAllowed && p.PluginCode != null && p.PluginCode.ToLower().Contains("merchant"))
                                        {
                                            Promotion.Add(new PackagePromotion()
                                            {

                                                Type = null,
                                                Value = null,
                                                PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                                IsMetrics = false,

                                            });
                                        }
                                    });

                                    if (Promotion.FirstOrDefault(x => x.PromotionCode == "36_") != null)
                                    {
                                        OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 36);
                                        if (_offersDetail != null)
                                            Promotion.FirstOrDefault(x => x.PromotionCode == "36_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;


                                    }

                                    if (Promotion.FirstOrDefault(x => x.PromotionCode == "25_") != null)
                                    {
                                        OffersDetail _offersDetail = db.OffersDetail.FirstOrDefault(x => x.PromotionId == 25);
                                        if (_offersDetail != null)
                                            Promotion.FirstOrDefault(x => x.PromotionCode == "25_").PromotionCode = _offersDetail.PromotionId + "_" + _offersDetail.PluginCode;
                                    }


                                }
                                MVIVAblueStrips mVIVAblueStrips = new MVIVAblueStrips();
                                AddCVMBonuses(MvivaMessage, Promotion, mVIVAblueStrips);
                                lstPreDefinedBundle.Add(
                                new PreDefinedBundleV3()
                                {
                                    IsPopular = service.IsPopular,
                                    DiscountPercentage = service.PlanPrice.DiscountPercent,
                                    ID = service.Id,
                                    Name = service.PredefinedPlanNameEn,
                                    OriginalPrice = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount),
                                    DiscountedPrice = service.PlanPrice.NetCost, //((service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) - service.PlanPrice.PromotionDiscountAmount),
                                    DiscountValue = service.PlanPrice.PromotionDiscountAmount,
                                    DiscountedPriceVATExc = service.PlanPrice.NetCostVATExc,
                                    OriginalPriceVATExc = service.PlanPrice.TotalCostVATExc,
                                    VATPercentage = service.PlanPrice.VATPercentage,
                                    Plan = plans,
                                    Promotions = Promotion,
                                    PaymentFrequency = "Monthly",//service.ServiceList.Select(x=>x.p)
                                    PlanCode = service.PredefinedPlanNameEn,
                                    MonthlyNetCost = service.PlanPrice.MonthlyNetCost,
                                    MonthlyDiscountedPrice = service.PlanPrice.NetCost / service.PlanPrice.CommitmentPeriod,
                                    MonthlyDiscountedPriceVATIncl = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                                    DiscountedPriceVATIncl = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                                    PlanCardDiscountedPrice = service.PlanPrice.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * service.PlanPrice.NetCost)),
                                    PlanCardPrice = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount))),
                                    OriginalPriceVATIncl = (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : (_vATPercent * (service.PlanPrice.TotalCost - service.PlanPrice.DiscountAmount))),
                                    MVIVAblueStrip = mVIVAblueStrips.MVIVAblueStrip,
                                    MVIVAblueStrip2 = mVIVAblueStrips.MVIVAblueStrip2,
                                    MVIVAblueStrip3 = mVIVAblueStrips.MVIVAblueStrip3,
                                    MVIVAblueStripIconsUrl1 = mVIVAblueStrips.MVIVAblueStripIconsUrl1,
                                    MVIVAblueStripIconsUrl2 = mVIVAblueStrips.MVIVAblueStripIconsUrl2,
                                    MVIVAblueStripIconsUrl3 = mVIVAblueStrips.MVIVAblueStripIconsUrl3,
                                    MVIVAnavigationId5 = mVIVAblueStrips.MVIVAnavigationId5,
                                });
                            }
                        }
                        else
                        {
                            List<Service> AvailableService = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { int.Parse(PlansIDs) }, ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.Booster, eServiceChargingType.SharedData, eServiceChargingType.PausePlan, eServiceChargingType.DoublePlanPromotion, eServiceChargingType.Promotion, eServiceChargingType.DoublePlanCVMPromotion, eServiceChargingType.StandaloneRenewable, eServiceChargingType.ConsumptionBasedOnetime, eServiceChargingType.ConsumptionBasedRenewable, eServiceChargingType.DoublePlanPromotion, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Other, eServiceChargingType.Rollover, eServiceChargingType.RenewableBundle } }, out resultCode);
                            Service availableService = AvailableService.FirstOrDefault();
                            plans = new List<PreDefinedPlan>();

                            plans.Add(new PreDefinedPlan()
                            {
                                Name = availableService.Name,
                                Type = (int)availableService.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)availableService.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)availableService.ServiceType).Name.ToString() : availableService.ServiceType.ToString(),
                                PlanID = (int)availableService.Id,
                                ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), availableService.ChargingType),
                                Validity = availableService.DurationInDays,
                            });
                            lstPreDefinedBundle.Add(
                             new PreDefinedBundleV3()
                             {
                                 ID = availableService.Id,
                                 Name = availableService.Name,
                                 Plan = plans,
                                 Promotions = Promotion,
                                 PaymentFrequency = availableService.PaymentFrequency.ToString(),//service.ServiceList.Select(x=>x.p)
                             });
                            if (availableService.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() || availableService.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() || availableService.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.BluTV.ToString() || availableService.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.Discovery.ToString() || availableService.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.UFC.ToString() || availableService.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.OSN.ToString() || availableService.ServiceType.ToString() == LP.WSC.Core.Utilites.PlanType.STC.ToString())
                                contentType = availableService.ServiceType.ToString();
                        }
                    }
                }
            }
            ContentType = contentType;
            _ProductCode = productCode;
            return lstPreDefinedBundle;
        }

        /// <summary>
        /// Convert Milli seconds To Minutes
        /// </summary>
        /// <param name="milliseconds"></param>
        /// <returns></returns>
        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);
        }
        /// <summary>
        /// GetSizeType
        /// </summary>
        /// <param name="byteCount"></param>
        /// <returns></returns>
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
        /// <summary>
        /// Unit Maping
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }
        public static PackagePromotion FromBonusItem(BonusItem json)
        {
            PelatroWrapper oPelatroWrapper = new PelatroWrapper();
            var packagePromotion = new PackagePromotion
            {
                Type = "CVMFreePlan",
                Value = oPelatroWrapper.MappPromotions(json).Replace("_", "-"),
                PromotionCode = "CVMPromotion",
                IsMetrics = false,
            };
            return packagePromotion;
        }


        private static void ProcessBonusJson(string json, List<PackagePromotion> servicesList)
        {
            if (string.IsNullOrWhiteSpace(json)) return;
            json = json.Replace('“', '"').Replace('”', '"');
            try
            {
                if (json.Trim().StartsWith("["))
                {
                    var bonuses = JsonConvert.DeserializeObject<List<BonusItem>>(json);
                    foreach (var bonus in bonuses)
                    {
                        servicesList.Add(FromBonusItem(bonus));
                    }
                }
                else
                {
                    var bonus = JsonConvert.DeserializeObject<BonusItem>(json);
                    servicesList.Add(FromBonusItem(bonus));
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void AddCVMBonuses(DataContract.Offers.Message message, List<PackagePromotion> lstPackagePromotion, MVIVAblueStrips mVIVAblueStrips)
        {
            try
            {
                if (message == null) return;
                var allServices = new List<PackagePromotion>();
                mVIVAblueStrips.MVIVAblueStrip = message.blueStrip1 ?? "";
                mVIVAblueStrips.MVIVAblueStrip2 = message.blueStrip2 ?? "";
                mVIVAblueStrips.MVIVAblueStrip3 = message.blueStrip3 ?? "";
                mVIVAblueStrips.MVIVAblueStripIconsUrl1 = message.blueStripIconsUrl1 ?? "";
                mVIVAblueStrips.MVIVAblueStripIconsUrl2 = message.blueStripIconsUrl2 ?? "";
                mVIVAblueStrips.MVIVAblueStripIconsUrl3 = message.blueStripIconsUrl3 ?? "";
                mVIVAblueStrips.MVIVAnavigationId5 = message.navigationId5 ?? "";
                // Process bonusContentDescription
                ProcessBonusJson(message.bonusContentDescription, allServices);
                // Process bonusAllowanceDataSocialData
                ProcessBonusJson(message.bonusAllowanceDataSocialData, allServices);
                // Process bonusAllowanceMin
                ProcessBonusJson(message.bonusAllowanceMin, allServices);

                ProcessBonusJson(message.bonusAllowanceDiscount, allServices);

                if (allServices.Count > 0)
                    lstPackagePromotion.AddRange(allServices);
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("AddCVMBonuses", "Error: " + ex.Message);
            }
        }
        private decimal ParseDecimalValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0m;

            var match = Regex.Match(value, @"\d+(\.\d+)?");

            if (!match.Success)
                return 0m;

            decimal result; 

            decimal.TryParse(
                match.Value,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out result
            );

            return result;
        }
    }
}