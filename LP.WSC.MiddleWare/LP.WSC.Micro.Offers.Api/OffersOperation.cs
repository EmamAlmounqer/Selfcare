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
                            if (AccountDetails != null && AccountDetails.Email != null && !string.IsNullOrEmpty(AccountDetails.Email))
                            {
                                promotionDetails = new Dictionary<string, string> { { "SimType", "eSim" } };
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    promotionBenefit = client.EvaluatePromotion(ProductCode, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PromotionId, OffersList.FirstOrDefault(y => y.OfferType == "ESIM_DOUBLE_DATA").PluginCode, MSISDN, serviceIds, promotionDetails);
                                }



                                if (promotionBenefit.FreePlan != null)
                                {

                                    Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.Select(x => x.PromotionId).FirstOrDefault().ToString() +'_' +OffersList.Select(x => x.PluginCode).FirstOrDefault(),
                                    NavigationKey=OffersList.Select(x=>x.NavigationKey).FirstOrDefault(),
                                    OfferType=OffersList.Select(x=>x.OfferType).FirstOrDefault(),
                                    Name=promotionBenefit.Name,
                                    Unit=promotionBenefit.FreePlan.Unit,
                                    Value=promotionBenefit.FreePlan.Value,
                                    IsApplied=SimType?.IsESIM ?? false,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable=true,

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
                                if (promotionBenefit.FreePlan != null)
                                {

                                    Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PluginCode,
                                    NavigationKey=OffersList.Select(x=>x.NavigationKey).FirstOrDefault(),
                                    OfferType=OffersList.Select(x=>x.OfferType).FirstOrDefault(),
                                    Name=promotionBenefit.Name,
                                    Unit=promotionBenefit.FreePlan.Unit,
                                    Value=promotionBenefit.FreePlan.Value,
                                    IsApplied=promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                    IsOfferRemovable=true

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
                                        IsApplied = SimType?.IsESIM ?? false,
                                        IsEligible = false,
                                        IsOfferRemovable=true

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
                                    if (promotionBenefit.FreePlan != null)
                                    {

                                        Response.Offers = new List<Offer>()
                            {
                                new Offer()
                                {
                                    PromotionId=OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PromotionId.ToString() +'_' +OffersList.FirstOrDefault(y =>  y.OfferType == "ESIM_DOUBLE_DATA").PluginCode,
                                    NavigationKey=OffersList.Select(x=>x.NavigationKey).FirstOrDefault(),
                                    OfferType=OffersList.Select(x=>x.OfferType).FirstOrDefault(),
                                    Name=promotionBenefit.Name,
                                    Unit=promotionBenefit.FreePlan.Unit,
                                    Value=promotionBenefit.FreePlan.Value,
                                    IsApplied=promotionBenefit.IsApplicable,
                                    IsEligible=promotionBenefit.IsAllowed,
                                     IsOfferRemovable=true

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
                                     IsOfferRemovable=true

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
                        OffersList.Remove(OffersList.FirstOrDefault(x => x.OfferType == "ESIM_DOUBLE_DATA"));
                        LP.WSC.Micro.Offers.Api.PromotionService.PromotionDetails oPromotionDetails = new LP.WSC.Micro.Offers.Api.PromotionService.PromotionDetails();
                        foreach (var Offer in OffersList)
                        {
                            PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient();
                            using (new OperationContextScope(client.InnerChannel))
                            {
                                OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                oPromotionDetails = client.GetPromotionDetails(ProductCode, Offer.PromotionId, Offer.PluginCode);
                            }


                            //oPromotionDetails.PromotionBenefit.FreePlan.Unit

                            Offer oNewOffer = new Offer();
                            oNewOffer.PromotionId = Offer.PromotionId.ToString() + '_' + Offer.PluginCode;
                            oNewOffer.Name = "UnlimitedLocalMin";
                            oNewOffer.Unit = oPromotionDetails.PromotionBenefit.FreePlan.Unit;
                            oNewOffer.Value = oPromotionDetails.PromotionBenefit.FreePlan.Value;
                            oNewOffer.NavigationKey = "";

                            if (isApplied == true)
                            {
                                UserSelectedPlan Userplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == RegID);
                                if (Userplan != null && Userplan.PromotionIDs != null && ActiveNumber == false)
                                {
                                    Userplan.PromotionIDs.Trim();
                                    List<string> promolist = Userplan.PromotionIDs.ToStringList();
                                    foreach(string promo in promolist)
                                    {
                                        if(string.Equals("2_UnlimitedLocalMin", promo))
                                        {
                                            Response.Offers.FirstOrDefault(x => x.OfferType == "ESIM_DOUBLE_DATA").IsApplied = false;
                                            oNewOffer.IsApplied = true;
                                        }
                                        else
                                        {
                                            oNewOffer.IsApplied = false;
                                        }
                                        
                                    }
                                    
                                }
                                else
                                {
                                    oNewOffer.IsApplied = false;
                                }

                            }
                            else
                            {
                                UserSelectedPlan Userplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == RegID);
                                if (Userplan != null && Userplan.PromotionIDs != null && ActiveNumber==false )
                                {
                                    Userplan.PromotionIDs.Trim();
                                    List<string> promolist = Userplan.PromotionIDs.ToStringList();
                                    foreach (string promo in promolist)
                                    {
                                        if (string.Equals("2_UnlimitedLocalMin", promo))
                                        {
                                            Response.Offers.FirstOrDefault(x => x.OfferType == "ESIM_DOUBLE_DATA").IsApplied = false;
                                            oNewOffer.IsApplied = true;
                                        }
                                        else
                                        {
                                            oNewOffer.IsApplied = false;
                                        }

                                    }

                                }
                                else
                                {
                                    oNewOffer.IsApplied = true;
                                }
                            }

                            oNewOffer.IsEligible = true;
                            oNewOffer.OfferType = Offer.OfferType;
                            oNewOffer.IsOfferRemovable = false;
                            Response.Offers.Add(oNewOffer);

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
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Response;
                        }
                    }
                    else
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
                            ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == oBooked_Numbers.ID && x.RegID == nRegID && x.IsValid == true);
                            if (oESimDetails != null)
                            {
                                if (oESimDetails.IsESIM == true)
                                {
                                    oESimDetails.IsValid = false;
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
                        ESimDetails oESimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == nRegID && x.IsValid == true);
                        if (oESimDetails != null)
                        {
                            if (oESimDetails.IsESIM == true)
                            {
                                oESimDetails.IsValid = false;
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