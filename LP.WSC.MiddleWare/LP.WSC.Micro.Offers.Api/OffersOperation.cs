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
        public OffersListResponse OffersList(string MSISDN)
        {
            bool isApplied = false;
            int ProductCode = 1;
            OffersListResponse Response = new OffersListResponse();
            ResponseCode responseCode;
            Core.POPlanServices.ResultCode resultCode;
            Booked_Numbers NumbersDetails = null;
            CustomersOffers ApplayedOffer = null;
            ESimDetails SimType;
            UserSelectedPlan UserPlan = null;
            int[] serviceIds = { };
            string ListOffPAYGPlan = "2,1";
            bool PromoUsed = false;
            bool ActiveNumber = false;
            System.Collections.Generic.Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
            LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit promotionBenefit = new LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit();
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

                        NumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.RegId == RegID);
                        ApplayedOffer = db.CustomersOffers.FirstOrDefault(x => x.RegId == RegID && x.BookedNumberId == NumbersDetails.ID);
                    }


                    List<OffersDetail> OffersList = db.OffersDetail.ToList();
                    Registration AccountDetails = db.Registration.FirstOrDefault(x => x.ID == RegID);


                    //Esim ESIM_DOUBLE_DATA Data  check
                    if (OffersList.Any(x => x.OfferType == "ESIM_DOUBLE_DATA"))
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
                                        PromoUsed = currents.CustomerServices.Any(x => x.FreePlanSubscription?.PluginCode == OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PluginCode);
                                }

                            }
                        }
                        else
                        {
                            ApplayedOffer = db.CustomersOffers.FirstOrDefault(x => x.RegId == RegID);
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
                            if (ApplayedOffer != null)
                            {
                                if (ApplayedOffer.PromotionId == OffersList.Select(x => x.PromotionId).FirstOrDefault())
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
                                promotionDetails = new Dictionary<string, string> { { "SimType", "eSim" } };
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PromotionId, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PluginCode, MSISDN, serviceIds, promotionDetails);
                                }



                                if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                                {

                                    Response.Offers = new List<Offer>()
                                {
                                new Offer()
                                {
                                    PromotionId=OffersList.Select(x => x.PromotionId).FirstOrDefault().ToString() +'_' +OffersList.Select(x => x.PluginCode).FirstOrDefault(),
                                    NavigationKey=OffersList.Select(x=>x.NavigationKey).FirstOrDefault(),
                                    OfferType=OffersList.Select(x=>x.OfferType).FirstOrDefault(),
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=_IsApplied,//SimType?.IsESIM ?? false,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable=true,
                                    GroupName=OffersList.Select(x=>x.GroupName).FirstOrDefault(),
                                    PromoCode="GHGHHG",
                                    IsAdvertising=true,
                                    PromotionDuration=90,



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
                                    promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PromotionId, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PluginCode, MSISDN, serviceIds, promotionDetails);
                                }
                                if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                                {

                                    Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PluginCode,
                                    NavigationKey=OffersList.Select(x=>x.NavigationKey).FirstOrDefault(),
                                    OfferType=OffersList.Select(x=>x.OfferType).FirstOrDefault(),
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=_IsApplied,//promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable=true,
                                    GroupName=OffersList.Select(x=>x.GroupName).FirstOrDefault(),
                                    PromoCode="GHGHHG",
                                    IsAdvertising=true,
                                    PromotionDuration=90,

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
                                        PromotionId = OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PromotionId.ToString() + '_' + OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PluginCode,
                                        NavigationKey = OffersList.Select(x => x.NavigationKey).FirstOrDefault(),
                                        OfferType = OffersList.Select(x => x.OfferType).FirstOrDefault(),
                                        Name = "eSim Double Plan",
                                        Unit = "BYTES",
                                        Value = 0,
                                        IsApplied = _IsApplied,//SimType?.IsESIM ?? false,
                                        IsEligible = false,
                                        IsOfferRemovable=true,
                                        GroupName=OffersList.Select(x=>x.GroupName).FirstOrDefault(),
                                        PromoCode="GHGHHG",
                                        IsAdvertising=true,
                                        PromotionDuration=90,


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
                                        promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PromotionId, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PluginCode, MSISDN, serviceIds, promotionDetails);
                                    }
                                    if (promotionBenefit != null && promotionBenefit.IsApplicable == true)
                                    {

                                        Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PluginCode,
                                    NavigationKey=OffersList.Select(x=>x.NavigationKey).FirstOrDefault(),
                                    OfferType=OffersList.Select(x=>x.OfferType).FirstOrDefault(),
                                    Name=promotionBenefit.Name,
                                    Unit="",//promotionBenefit.FreePlan.Unit,
                                    Value=0,//promotionBenefit.FreePlan.Value,
                                    IsApplied=promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                     IsOfferRemovable=true,
                                     GroupName=OffersList.Select(x=>x.GroupName).FirstOrDefault(),
                                    PromoCode="GHGHHG",
                                    IsAdvertising=true,
                                    PromotionDuration=90,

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
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PluginCode,
                                    NavigationKey=OffersList.Select(x=>x.NavigationKey).FirstOrDefault(),
                                    OfferType=OffersList.Select(x=>x.OfferType).FirstOrDefault(),
                                    Name=promotionBenefit.Name,
                                    Unit=null,
                                    Value=0,
                                    IsApplied=SimType?.IsESIM??false,
                                    IsEligible=false,
                                     IsOfferRemovable=true,
                                       GroupName=OffersList.Select(x=>x.GroupName).FirstOrDefault(),
                                    PromoCode="GHGHHG",
                                    IsAdvertising=true,
                                    PromotionDuration=90,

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
                        OffersList.Remove(OffersList.FirstOrDefault(x => x.OfferType == "ESIM_DOUBLE_DATA"));
                        LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit oPromotionDetails = new LP.WSC.Micro.Offers.Api.PromotionService.PromotionBenefit();
                        foreach (var Offer in OffersList)
                        {

                            if (ApplayedOffer != null)
                            {
                                if (ApplayedOffer.PromotionId == Offer.PromotionId)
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
                                PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {

                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, MSISDN, null, null);
                                }
                            }
                            else
                            {
                                PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                                using (new OperationContextScope(client.InnerChannel))
                                {

                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    oPromotionDetails = client.EvaluatePromotion(ProductCode, Offer.PromotionId, Offer.PluginCode, null, null, promotionDetails);
                                }
                            }



                            //oPromotionDetails.PromotionBenefit.FreePlan.Unit

                            if (oPromotionDetails != null && (oPromotionDetails.IsApplicable == true || MSISDN == null || (NumbersDetails!=null && NumbersDetails.BookingStatus!=1)))
                            {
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
                                oNewOffer.IsApplied = _IsApplied;

                                oNewOffer.IsEligible = true;
                                oNewOffer.OfferType = Offer.OfferType;
                                oNewOffer.IsOfferRemovable = false;
                                oNewOffer.GroupName = Offer.GroupName;
                                oNewOffer.PromoCode = "GHGHHG";
                                oNewOffer.IsAdvertising = true;
                                oNewOffer.PromotionDuration = 90;

                                if (ApplayedOffer == null && Offer.OfferType == "UNLIMITED_MINUTES")
                                    oNewOffer.IsApplied = true;

                                Response.Offers.Add(oNewOffer);
                            }

                        }
                    }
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
                    if (MSISDN != null)
                    {

                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == nRegID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));





                        if (oBooked_Numbers != null)
                        {
                            List<OffersDetail> offersList = db.OffersDetail.ToList();
                            CustomersOffers SelectedOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == nRegID && x.BookedNumberId == oBooked_Numbers.ID);

                            string[] strList = PromotionId.Split('_');

                            List<string> PromoDetailsList = new List<string>();
                            for (int i = 0; i < strList.Length; i++)
                            {
                                PromoDetailsList.Add(strList[i].Trim());
                            }
                            OffersDetail offer = offersList.FirstOrDefault(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]));
                            if (SelectedOffers != null && offer != null)
                            {

                                if (SelectedOffers.GroupName == offer.GroupName)
                                {
                                    SelectedOffers.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    db.SaveChanges();
                                }
                                else
                                {
                                    CustomersOffers AddCustomerOffer = new CustomersOffers();
                                    AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                    AddCustomerOffer.RegId = nRegID;
                                    AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                    AddCustomerOffer.GroupName = offer.GroupName;
                                    db.CustomersOffers.Add(AddCustomerOffer);
                                    db.SaveChanges();
                                }
                            }

                            else if (offer != null)
                            {

                                CustomersOffers AddCustomerOffer = new CustomersOffers();
                                AddCustomerOffer.BookedNumberId = oBooked_Numbers.ID;
                                AddCustomerOffer.RegId = nRegID;
                                AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                AddCustomerOffer.GroupName = offer.GroupName;
                                db.CustomersOffers.Add(AddCustomerOffer);
                                db.SaveChanges();
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.InvalidPromoCode].Result;
                                return Response;
                            }



                            if (offer.PreRequisite != null && offer.PreRequisite == "Esim")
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
                                return Response;
                            }
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Response;
                        }
                    }
                    else
                    {

                        List<OffersDetail> offersList = db.OffersDetail.ToList();
                        CustomersOffers SelectedOffers = db.CustomersOffers.FirstOrDefault(x => x.RegId == nRegID);

                        string[] strList = PromotionId.Split('_');

                        List<string> PromoDetailsList = new List<string>();
                        for (int i = 0; i < strList.Length; i++)
                        {
                            PromoDetailsList.Add(strList[i].Trim());
                        }
                        OffersDetail offer = offersList.FirstOrDefault(x => x.PromotionId == Convert.ToInt16(PromoDetailsList[0]));
                        if (SelectedOffers != null && offer != null)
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
                                AddCustomerOffer.RegId = nRegID;
                                AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                AddCustomerOffer.GroupName = offer.GroupName;
                                db.CustomersOffers.Add(AddCustomerOffer);
                                db.SaveChanges();
                            }
                        }

                        else if (offer != null)
                        {

                            CustomersOffers AddCustomerOffer = new CustomersOffers();
                            AddCustomerOffer.BookedNumberId = null;
                            AddCustomerOffer.RegId = nRegID;
                            AddCustomerOffer.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                            AddCustomerOffer.GroupName = offer.GroupName;
                            db.CustomersOffers.Add(AddCustomerOffer);
                            db.SaveChanges();
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidPromoCode].Result;
                            return Response;
                        }

                        if (offer.PreRequisite != null && offer.PreRequisite == "Esim")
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

                using (WSCEntities db = new WSCEntities())
                {
                    if (MSISDN != null)
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == nRegID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                        if (oBooked_Numbers != null)
                        {
                            CustomersOffers OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == nRegID && x.BookedNumberId == oBooked_Numbers.ID);
                            ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == oBooked_Numbers.ID && x.RegID == nRegID && x.IsValid == true);
                            if (oESimDetails != null)
                            {
                                if (oESimDetails.IsESIM == true)
                                {
                                    oESimDetails.IsValid = false;
                                    if (OffersDetails != null && OffersDetails.PromotionId == 24)
                                    {
                                        db.CustomersOffers.Remove(OffersDetails);
                                    }
                                    db.SaveChanges();
                                }
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                return Response;
                            }
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Response;
                        }
                    }
                    else
                    {
                        CustomersOffers OffersDetails = new CustomersOffers();
                        ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == nRegID && x.IsValid == true);
                        if (oESimDetails != null)
                            OffersDetails = db.CustomersOffers.FirstOrDefault(x => x.RegId == nRegID && (x.BookedNumberId == null || x.BookedNumberId == oESimDetails.BookedNumberID));

                        if (oESimDetails != null)
                        {
                            if (oESimDetails.IsESIM == true)
                            {
                                oESimDetails.IsValid = false;
                                if (OffersDetails != null && OffersDetails.PromotionId == 24)
                                {
                                    db.CustomersOffers.Remove(OffersDetails);
                                }

                                db.SaveChanges();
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