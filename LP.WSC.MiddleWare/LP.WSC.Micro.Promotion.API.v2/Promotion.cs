using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;
using LP.WSC.Core.Integration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.Promotion.API.v2
{
    public class Promotion
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int LimitPromoCodeToEID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("LimitPromoCodeToEID"));
        private bool ValidatePromoWithDevicesIdFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithDevicesIdFlag"));
        private bool ValidatePromoWithIdNumberFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ValidatePromoWithIdNumberFlag"));
        private int UnderAge = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UnderAge"));
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
        private string MGMUnit = System.Configuration.ConfigurationManager.AppSettings["MGMUnit"];
        private string Validity = ConfigurationManager.AppSettings.Get("Validity") ?? "30";
        /// <summary>
        /// Validate And Reserve Promo Code
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="idNumber"></param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>

        /// <summary>
        /// Get Promotion Equation(PromotionType)
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>



        /// <summary>
        /// RedeemPromoCode
        /// </summary>
        /// <param name="promoCode"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public booleanResult RedeemPromoCode(string promoCode, int regId)
        {
            int AddPromoresult;
            PromoCode promocode = null;
            Booked_Numbers bookednumber = null;
           
            booleanResult Results = new booleanResult();
            PromotionV5 promotion = new PromotionV5();
            using (WSCEntities db = new WSCEntities())
            {
                bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                if (bookednumber != null)
                {
                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    if (promocode != null)
                    {
                        bool UserHadPromo = db.RedeemedPromotion.Any(x => x.RegID == bookednumber.RegId);
                        if (UserHadPromo)
                        {
                            using (POPlanServices client = new POPlanServices())
                            {
                                AddPromoresult= client.AddCustomerPromotion()
                            }

                            }
                        else
                        {
                           
                            Results.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedRewardsForTheCurrentCycle].Result;
                            return Results;
                        }
                    }
                }
            }
        }
            /// <summary>
            /// ValidatePromoCode
            /// </summary>
            /// <param name="promoCode"></param>
            /// <param name="responseCode"></param>
            /// <returns></returns>
            public LP.WSC.Micro.DataContract.Promotion.PromotionV5 ValidatePromoCode(string promoCode, int regId, out ResponseCode responseCode)
            {
                PromotionBenefit promotionBenefit = new PromotionBenefit();
                PromoCode promocode = null;
                Core.POPlanServices.ResultCode resultCode;
                Booked_Numbers bookednumber = null;
                LP.WSC.Micro.DataContract.Promotion.PromotionV5 promotion = new LP.WSC.Micro.DataContract.Promotion.PromotionV5();
                string devicesId = (string)HttpClientContext.Get("Virgin-Device-Id");
                ReadCustomerResponse readCustomer = null;
                int result = 0;
                bool ShowNationalID = false; ;
                using (WSCEntities db = new WSCEntities())
                {
                    promocode = db.PromoCode.FirstOrDefault(x => x.Code == promoCode && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    if (promocode != null && promocode.PluginCode != null)
                    {
                        bookednumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1));
                        if (bookednumber != null)
                        {
                            using (POPlanServices client = new POPlanServices())
                            {
                                promotionBenefit = client.EvalutePromotion(client.GetProductCode(regId), Convert.ToInt16(promocode.Code), promocode.PluginCode, null, null, out resultCode);
                                if (resultCode.ErrorCode == "000")
                                {
                                    promotion.Type = promotionBenefit.PromotionDTO.Type;
                                    string PromoID = promotionBenefit.PromotionDTO.Value;
                                    string IntPromo = PromoID.Split(':')[1].Split(',')[0];
                                    promotion.Value = Convert.ToInt16(IntPromo);

                                    responseCode = ResponseCode.Success;
                                    return promotion;
                                }
                                else
                                {
                                    responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                                    return promotion;
                                }
                            }

                        }
                        else
                        {
                            responseCode = ResponseCode.PhoneNumberNotFound;
                            return promotion;
                        }

                    }
                    else
                    {
                        responseCode = ResponseCode.PromoCodeNotExistOrExpired;
                        return promotion;
                    }

                }

            }


            private bool AddPromotion(int equationId, int ProudactCode, string MSISDN)
            {
                Core.POPlanServices.ResultCode resultCode;

                using (WSCEntities db = new WSCEntities())
                {
                    using (POPlanServices Client = new POPlanServices())
                    {
                        var result = Client.AddCustomerPromotion(MSISDN, null, null, 0, 0, equationId, null, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            db.SaveChanges();
                            return true;
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Promotion-Subscribe", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                            return false;
                        }
                    }
                }
            }



        }
    }

