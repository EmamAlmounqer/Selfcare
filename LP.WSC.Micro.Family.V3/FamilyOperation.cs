using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.Family.DataContract;
using VMSA.Common.AuditLog;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.NotificationIntegration;
using System.Text.RegularExpressions;


namespace LP.WSC.Micro.Family.V3
{
    public class FamilyOperation : OperationBase
    {
        public booleanResult SaveSelectedPlan(string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode,bool Is5G)
        {
            try
            {
                booleanResult Results = new booleanResult();
                int MainRegId = 0;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                if (MainRegId != 0)
                {
                    if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.InvalidselectedSubscriptionTypeIDsFormat].Result;
                        return Results;
                    }
                    using (WSCEntities db = new WSCEntities())
                    {
                        CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);
                        if (oCustomerAgeRange != null)
                        {
                            if (oCustomerAgeRange.SubRegId == MainRegId)
                            {
                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == MainRegId);
                                if (oUserSelectedPlan != null)
                                {
                                    if (oUserSelectedPlan.BookedNumberId != null && oUserSelectedPlan.BookedNumberId != 0)
                                    {
                                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == oUserSelectedPlan.BookedNumberId);
                                        if (oCustomerAgeRange.BookedNumberId != null)
                                        {
                                            if ((oBooked_Numbers == null) || (oBooked_Numbers.BookingStatus == 1 && oBooked_Numbers.ReservationStatus == (int)ReservationType.commit))
                                            {
                                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                                {
                                                    CreationDate = DateTime.Now,
                                                    IsDiscounted = false,
                                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                                    PromotionIDs = PromotionCodes,
                                                    RegId = MainRegId,
                                                    ProductCode = productCode,
                                                    BookedNumberId = Convert.ToInt32(oCustomerAgeRange.BookedNumberId),
                                                };
                                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                                //oBooked_Numbers.ProductCode = productCode;
                                                if (oCustomerAgeRange.Booked_Numbers != null)
                                                    oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                                db.SaveChanges();
                                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            }
                                            else if (oCustomerAgeRange.Booked_Numbers != null && oCustomerAgeRange.Booked_Numbers.BookingStatus == 0 && oCustomerAgeRange.Booked_Numbers.ReservationStatus == (int)ReservationType.commit)
                                            {
                                                Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                            }
                                            else
                                            {
                                                vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                                //oBooked_Numbers.ProductCode = productCode;
                                                oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                                db.SaveChanges();
                                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            }
                                        }
                                        else
                                        {
                                            UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                            {
                                                CreationDate = DateTime.Now,
                                                IsDiscounted = false,
                                                SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                                PromotionIDs = PromotionCodes,
                                                RegId = MainRegId,
                                                ProductCode = productCode,
                                            };
                                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                            if (oBooked_Numbers != null && !(oBooked_Numbers != null && oBooked_Numbers.ReservationStatus == 3 && oBooked_Numbers.BookingStatus == 1))
                                                oBooked_Numbers.ProductCode = productCode;
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            //vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                            //db.SaveChanges();
                                            //Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    var ChildNumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.ReservationStatus == 1 && x.RegId == MainRegId);


                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = false,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        PromotionIDs = PromotionCodes,
                                        RegId = MainRegId,
                                        IsProductB = false,
                                        ProductCode = productCode,
                                        BookedNumberId = ChildNumber?.ID
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                            }
                            else
                            {
                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId);
                                if (oUserSelectedPlan != null)
                                {
                                    if (oUserSelectedPlan.BookedNumberId != null && oUserSelectedPlan.BookedNumberId != 0)
                                    {
                                        if (oUserSelectedPlan.ServicePaymentId == null || oUserSelectedPlan.ServicePayment.IsConfirmed == true)
                                        {
                                            vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                            var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                            if (registration != null)
                                                registration.ProductCode = productCode;
                                            Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == oUserSelectedPlan.BookedNumberId);
                                            //oBooked_Numbers.ProductCode = productCode;
                                            oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                        else
                                            Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);

                                        var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                        if (registration != null)
                                            registration.ProductCode = productCode;

                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = false,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        PromotionIDs = PromotionCodes,
                                        RegId = (int)oCustomerAgeRange.SubRegId,
                                        BookedNumberId = Convert.ToInt32(oCustomerAgeRange.BookedNumberId),
                                        IsProductB = false,
                                        ProductCode = productCode,
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    if (oCustomerAgeRange.Booked_Numbers != null)
                                        oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                    var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                    if (registration != null)
                                        registration.ProductCode = productCode;

                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }

                            }
                        }
                        else
                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                }
                return Results;


            }
            catch (Exception ex)
            {
                booleanResult Results = new booleanResult();
                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Results;
            }
        }
        private void vUpdateUserSelectedPlan(UserSelectedPlan oUserSelectedPlan, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode)
        {
            oUserSelectedPlan.CreationDate = DateTime.Now;
            oUserSelectedPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
            oUserSelectedPlan.PromotionIDs = PromotionCodes;
            oUserSelectedPlan.ProductCode = productCode;
        }
    }
}