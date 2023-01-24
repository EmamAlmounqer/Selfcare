using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;

using System.Configuration;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using Service = LP.WSC.Core.POPlanServices.Service;
using ResultCode = LP.WSC.Core.POPlanServices.ResultCode;
using LP.WSC.Micro.FamilyExtras.DataContract;

namespace LP.WSC.Micro.FamilyExtras
{
    public class FamilyExtrasOperation : OperationBase
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static List<AddOn> _addOns = null;
        private static void RefreshAddOns()
        {
            if (_addOns == null || _addOns.Count == 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    _addOns = db.AddOn.Include("AddOnDetails").Include("AddOnType").ToList();
                }
            }
        }
        private static List<FamilyExtra> GetExtras(List<AddOn> addOns)
        {
            List<FamilyExtra> extras = new List<FamilyExtra>();
            if (addOns == null)
            {
                return null;
            }

            //Add the root types
            addOns.Where(p => p.IsRootItem).ToList().ForEach(p => extras.Add(new FamilyExtra() { Price = p.Price, Type = p.AddOnType.Name }));
            //Add the detailed types
            addOns.Where(p => !p.IsRootItem).ToList().ForEach(p => p.AddOnDetails.ToList().ForEach(d => extras.Add(new FamilyExtra() { Price = d.Price, Type = p.AddOnType.Name, Value = d.Value })));

            return extras;
        }
        internal static ListResult List()
        {
            List<Service> AvailableService = null;
            ListResult List = new ListResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }

            RefreshAddOns();

            List.Extras = new List<FamilyExtra>();


            List<int> _serviceIds = new List<int>() { };
            using (WSCEntities db = new WSCEntities())
            {
                var ExtraPlans = db.AddOn.Where(p => p.Value != null && p.TypeID == 3);
                foreach (var plan in ExtraPlans)
                {
                    _serviceIds.Add(Convert.ToInt16(plan.Value));
                }



                ResultCode resultCode;
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                using (POPlanServices client = new POPlanServices())
                {
                    AvailableService = client.GetServices(new ServiceRequest { ServiceIds = _serviceIds }, out resultCode);

                    decimal Cost = 0;
                    foreach (Service item in AvailableService)
                    {
                        Cost = item.Cost;
                    }
                    //Add the root types
                    _addOns.Where(p => p.IsRootItem).ToList().ForEach(p => List.Extras.Add(new FamilyExtra() { Price = (p.Value != null ? (p.Price != 0 ? Cost : p.Price) : p.Price), Type = p.AddOnType.Name, Value = p.Value }));
                    //Add the detailed types
                    _addOns.Where(p => !p.IsRootItem).ToList().ForEach(p => p.AddOnDetails.ToList().ForEach(d => List.Extras.Add(new FamilyExtra() { Price = (p.Value != null ? (p.Price != 0 ? Cost : p.Price) : p.Price), Type = p.Name, Value = d.Value })));
                    ////    paied Service 
                    AddOn AddOnDetails = db.AddOn.FirstOrDefault(x => x.ServiceTypeName == "UFCPaid");
                    if (List.Extras.FirstOrDefault(x => x.Value == "423") != null)
                        List.Extras.FirstOrDefault(x => x.Value == "423").Price = AddOnDetails.Price;
                }
            }
            List.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return List;
        }

        internal static FamilySelectionResult SetSelection(string MSISDN, FamilySelectionRequest request)
        {

            Core.POPlanServices.ResultCode resultCode;
            LP.WSC.Core.POPlanServices.eServiceType eserviceType = new Core.POPlanServices.eServiceType();
            LP.WSC.Core.POPlanServices.ContentSubscriptionStatus contentSubscriptionStatus = new LP.WSC.Core.POPlanServices.ContentSubscriptionStatus();
            List<Service> AvailableService = null;
            double durationInDays = 0;
            int regId = 0;


            FamilySelectionResult Selection = new FamilySelectionResult();
            if (ClientContext.Instance == null && ClientContext.Instance["Email"] == null)
            {
                Selection.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

                return Selection;
            }

            if (string.IsNullOrEmpty(MSISDN))
            {
                Selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                return Selection;
            }


            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            RefreshAddOns();


            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 3 || x.ReservationStatus == 1));
                if (bookedNumber == null)
                {
                    Selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                    return Selection;

                }

                //------------------check the family Number --------------------------------//
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                if (bookedNumber.RegId != regId)
                {
                    if (!(bookedNumber.Access.FirstOrDefault(x => x.RegID == regId) != null))
                    {
                        Selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                        return Selection;
                    }
                }

                //-------------------------------------------------------------------------------//

                if (!request.Extras.Select(x => x.Type == "ContentServiceType" || request.Extras == null).FirstOrDefault())
                {
                    // List the selected types
                    var lstSelectedTypes = request.Extras.Select(e => e.Type).ToList();
                    //validate the passed types
                    if (lstSelectedTypes.Any(p => !_addOns.Any(a => p == a.AddOnType.Name)))
                    {
                        // Error, invalid add on type 
                        HttpClientContext.Add("ResponseCode", "900");
                    }
                    //Get the selected add ons 
                    var selectedAddOns = _addOns.Join(request.Extras, a => a.AddOnType.Name, e => e.Type, (a, e) => new { AddOn = a, Value = e.Value, price = e.Price }).ToList();

                    //Get the customer already selected add ons
                    var customerAddOns = db.UserSelectedAddOns.Where(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();


                    //Remove the un selected Add ons in case it is not paid

                    if (customerAddOns != null)
                    {
                        if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                        {
                            db.UserSelectedAddOnsDetails.RemoveRange(customerAddOns.UserSelectedAddOnsDetails);
                            db.UserSelectedAddOns.Remove(customerAddOns);
                            db.SaveChanges();
                        }
                        else
                        {
                            Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                            return Selection;
                        }
                    }


                    //Check for the service Price 

                    // Add signup add on selection

                    // TODO: get the details ID when we have ones.
                    if (request.Extras.Any(x => x.Value != "" || !string.IsNullOrEmpty(x.Value)))
                    {
                        var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 1, StatusId = 1, BookedNumberId = bookedNumber.ID };
                        userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                        selectedAddOns.ForEach(p => userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                        {
                            AddOnID = p.AddOn.ID,
                            Value = p.AddOn.ID == 4 || p.AddOn.ID == 3 ? p.price.ToString() : p.Value
                        }));
                        db.UserSelectedAddOns.Add(userAddOn);
                        db.SaveChanges();
                    }
                }
                else
                {
                    List<AddOn> AddonDetails = db.AddOn.ToList();
                    if (request.Extras.Select(x => x.Value == "ANGHAMI" || x.Value == "Anghami").FirstOrDefault())
                    {
                        eserviceType = LP.WSC.Core.POPlanServices.eServiceType.ANGHAMI;

                        POPlanServices client = new POPlanServices();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(bookedNumber.BookedNumber, eserviceType, out resultCode);
                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod) durationInDays = 30;
                            else durationInDays = -1;

                        }

                        if (contentSubscriptionStatus.IsEligibleForTrialPeriod)
                        {
                            var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                            userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                            userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                            {
                                AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "AnghamiTrial").ID,
                                Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "AnghamiTrial").Value
                            });
                            db.UserSelectedAddOns.Add(userAddOn);
                            db.SaveChanges();
                        }
                        else
                        {
                            var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                            userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                            userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                            {
                                AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "AnghamiPluse").ID,
                                Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "AnghamiPluse").Value
                            });
                            db.UserSelectedAddOns.Add(userAddOn);
                            db.SaveChanges();
                        }
                    }
                    else if (request.Extras.Select(x => x.Value == "STARZPLAY" || x.Value == "StarzPlay").FirstOrDefault())
                    {
                        eserviceType = LP.WSC.Core.POPlanServices.eServiceType.STARZPLAY;

                        POPlanServices client = new POPlanServices();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(bookedNumber.BookedNumber, eserviceType, out resultCode);
                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod) durationInDays = 30;
                            else durationInDays = -1;

                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod)
                            {
                                var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                                userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                                userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                                {
                                    AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "StarzPlayTrial").ID,
                                    Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "StarzPlayTrial").Value
                                });
                                db.UserSelectedAddOns.Add(userAddOn);
                                db.SaveChanges();
                            }

                            else
                            {
                                var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                                userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                                userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                                {
                                    AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "StarzPlayPaid").ID,
                                    Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "StarzPlayPaid").Value
                                });
                                db.UserSelectedAddOns.Add(userAddOn);
                                db.SaveChanges();
                            }

                        }
                    }
                    else if (request.Extras.Select(x => x.Value == "OSN" || x.Value == "osn").FirstOrDefault())
                    {
                        eserviceType = LP.WSC.Core.POPlanServices.eServiceType.OSN;

                        POPlanServices client = new POPlanServices();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(bookedNumber.BookedNumber, eserviceType, out resultCode);
                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod) durationInDays = 30;
                            else durationInDays = -1;

                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod)
                            {
                                var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                                userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                                userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                                {
                                    AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "OSNTrial").ID,
                                    Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "OSNTrial").Value
                                });
                                db.UserSelectedAddOns.Add(userAddOn);
                                db.SaveChanges();
                            }

                            else
                            {
                                var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                                userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                                userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                                {
                                    AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "OSNPaid").ID,
                                    Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "OSNPaid").Value
                                });
                                db.UserSelectedAddOns.Add(userAddOn);
                                db.SaveChanges();
                            }

                        }
                    }
                    else if (request.Extras.Select(x => x.Value.ToLower() == "blutv").FirstOrDefault())
                    {
                        eserviceType = LP.WSC.Core.POPlanServices.eServiceType.BluTV;

                        POPlanServices client = new POPlanServices();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(bookedNumber.BookedNumber, eserviceType, out resultCode);
                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod) durationInDays = 30;
                            else durationInDays = -1;

                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod)
                            {
                                var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                                userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                                userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                                {
                                    AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "BluTVTrial").ID,
                                    Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "BluTVTrial").Value
                                });
                                db.UserSelectedAddOns.Add(userAddOn);
                                db.SaveChanges();
                            }



                        }
                    }
                    else if (request.Extras.Select(x => x.Value.ToLower() == "discovery").FirstOrDefault())
                    {
                        eserviceType = LP.WSC.Core.POPlanServices.eServiceType.Discovery;

                        POPlanServices client = new POPlanServices();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(bookedNumber.BookedNumber, eserviceType, out resultCode);
                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod) durationInDays = 30;
                            else durationInDays = -1;

                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod)
                            {
                                var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                                userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                                userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                                {
                                    AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "DiscoveryTrial").ID,
                                    Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "DiscoveryTrial").Value
                                });
                                db.UserSelectedAddOns.Add(userAddOn);
                                db.SaveChanges();
                            }



                        }
                    }
                    else if (request.Extras.Select(x => x.Value.ToLower() == "ufc").FirstOrDefault())
                    {
                        eserviceType = LP.WSC.Core.POPlanServices.eServiceType.UFC;

                        POPlanServices client = new POPlanServices();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(bookedNumber.BookedNumber, eserviceType, out resultCode);

                        var userAddOn = new UserSelectedAddOns() { RegID = bookedNumber.RegId ?? 0, CreationDate = DateTime.Now, ProcessID = 3, StatusId = 1, BookedNumberId = bookedNumber.ID };
                        userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
                        userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
                        {
                            AddOnID = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "UFCPaid").ID,
                            Value = AddonDetails.FirstOrDefault(x => x.ServiceTypeName == "UFCPaid").Value
                        });
                        db.UserSelectedAddOns.Add(userAddOn);
                        db.SaveChanges();

                    }
                    else if (request.Extras.Select(x => x.Type == "ContentServiceType" && string.IsNullOrEmpty(x.Value)).FirstOrDefault())
                    {
                        var customerAddOns = db.UserSelectedAddOns.Where(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && p.ProcessID == 3 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.RemoveRange(customerAddOns.UserSelectedAddOnsDetails);
                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }
                }
            }

            Selection.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Selection;
        }

        internal static FamilySelectionResult GetSelection(string MSISDN)
        {
            Core.POPlanServices.ResultCode resultCode;
            LP.WSC.Core.POPlanServices.eServiceType eserviceType = new Core.POPlanServices.eServiceType();
            LP.WSC.Core.POPlanServices.ContentSubscriptionStatus contentSubscriptionStatus = new LP.WSC.Core.POPlanServices.ContentSubscriptionStatus();
            double durationInDays = 0;
            int regId = 0;
            FamilySelectionResult selection = new FamilySelectionResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }
            RefreshAddOns();


            //int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (string.IsNullOrEmpty(MSISDN))
            {
                selection.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                return selection;
            }


            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            selection.Extras = new List<FamilyExtra>();
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumberDetails = new Booked_Numbers();
                BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                if (BookedNumberDetails == null)
                {
                    selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return selection;
                }

                //-------------------check the family Number--------------------------------//
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

                if (BookedNumberDetails.RegId != regId)
                {
                    if (!(BookedNumberDetails.Access.FirstOrDefault(x => x.RegID == regId) != null))
                    {
                        selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                        return selection;
                    }
                }

                //-------------------------------------------------------------------------------//
                var lstCustomerAddOns = db.UserSelectedAddOns.Where(p => p.RegID == BookedNumberDetails.RegId && p.BookedNumberId == BookedNumberDetails.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1).ToList();

                if (lstCustomerAddOns.Count > 0)
                {
                    if (lstCustomerAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3)))
                    {
                        if (lstCustomerAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && (y.AddOn.ServiceTypeName == "AnghamiPluse" || y.AddOn.ServiceTypeName == "AnghamiTrial"))))
                        {
                            eserviceType = LP.WSC.Core.POPlanServices.eServiceType.ANGHAMI;
                        }
                        else if (lstCustomerAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && (y.AddOn.ServiceTypeName == "StarzPlayPaid" || y.AddOn.ServiceTypeName == "StarzPlayTrial"))))
                        {
                            eserviceType = LP.WSC.Core.POPlanServices.eServiceType.STARZPLAY;
                        }
                        else if (lstCustomerAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && (y.AddOn.ServiceTypeName == "OSNPaid" || y.AddOn.ServiceTypeName == "OSNTrial"))))
                        {
                            eserviceType = LP.WSC.Core.POPlanServices.eServiceType.OSN;
                        }
                        else if (lstCustomerAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && y.AddOn.ServiceTypeName == "DiscoveryTrial")))
                        {
                            eserviceType = LP.WSC.Core.POPlanServices.eServiceType.Discovery;
                        }
                        else if (lstCustomerAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && y.AddOn.ServiceTypeName == "BluTVTrial")))
                        {
                            eserviceType = LP.WSC.Core.POPlanServices.eServiceType.BluTV;
                        }
                        else if (lstCustomerAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && y.AddOn.ServiceTypeName == "UFCPaid")))
                        {
                            eserviceType = LP.WSC.Core.POPlanServices.eServiceType.UFC;
                        }
                        POPlanServices client = new POPlanServices();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(BookedNumberDetails.BookedNumber, eserviceType, out resultCode);
                        if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                        {
                            if (contentSubscriptionStatus.IsEligibleForTrialPeriod) durationInDays = 30;
                            else durationInDays = -1;

                        }
                    }

                    decimal rechargeValue = 0m;
                    lstCustomerAddOns.ForEach(p => p.UserSelectedAddOnsDetails.ToList().ForEach(d => selection.Extras.Add(new FamilyExtra() { Type = d.AddOn.AddOnType.Name, Value = (d.AddOn.TypeID == 3) ? (d.AddOn.ServiceTypeName == "StarzPlayTrial" || d.AddOn.ServiceTypeName == "StarzPlayPaid") ? "STARZPLAY" : (d.AddOn.ServiceTypeName == "OSNPaid" || d.AddOn.ServiceTypeName == "OSNTrial") ? "OSN" : d.AddOn.ServiceTypeName == "DiscoveryTrial" ? "Discovery" : d.AddOn.ServiceTypeName == "BluTVTrial" ? "BluTV" : d.AddOn.ServiceTypeName == "UFCPaid" ? "UFC" : "ANGHAMI" : d.Value, Price = (d.AddOn.Price == 0 && d.AddOn.Value == null && decimal.TryParse(d.Value, out rechargeValue) ? rechargeValue : d.AddOn.Price), DaysOfTrailLeft = durationInDays, Ispaid = (d.ServesPaymentId == 0 && d.AddOn.Price != 0) ? false : (d.AddOn.Price == 0) ? true : checkPaymentStatus(d.ServesPaymentId ?? 0) })));





                }
            }

            selection.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return selection;
        }

        internal static FamilySummaryResult Summary(string MSISDN)
        {
            List<UserSelectedAddOns> objSingupAddOns = new List<UserSelectedAddOns>();
            Core.POPlanServices.ResultCode resultCode;
            LP.WSC.Core.POPlanServices.eServiceType eserviceType = new Core.POPlanServices.eServiceType();
            LP.WSC.Core.POPlanServices.ContentSubscriptionStatus contentSubscriptionStatus = new LP.WSC.Core.POPlanServices.ContentSubscriptionStatus();
            int regId = 0;
            var priceBaseAddOnsPrice = 0;
            Booked_Numbers bookedNumberDetails = new Booked_Numbers();
            FamilySummaryResult summary = new FamilySummaryResult();
            double durationInDays = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                summary.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return summary;
            }


            if (string.IsNullOrEmpty(MSISDN))
            {
                summary.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                return summary;
            }


            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }


            summary.Extras = new List<FamilyExtra>();
            using (WSCEntities db = new WSCEntities())
            {
                decimal valueBaseAddOnsPrice = 0;
                bookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.BookingStatus == 0);
                //-------------------Valed it the family Number --------------------------------//
                if (bookedNumberDetails != null)
                {
                    if (bookedNumberDetails.RegId != regId)
                    {
                        if (!(bookedNumberDetails.Access.FirstOrDefault(x => x.RegID == regId) != null))
                        {
                            summary.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                            return summary;
                        }
                    }

                    //-------------------------------------------------------------------------------//

                    if (bookedNumberDetails != null)
                        objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == bookedNumberDetails.RegId && p.BookedNumberId == bookedNumberDetails.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1).OrderByDescending(p => p.CreationDate).ToList();

                    if (objSingupAddOns != null && objSingupAddOns.Count > 0)
                    {
                        foreach (UserSelectedAddOns _objSingupAddOns in objSingupAddOns)
                        {
                            if (objSingupAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3)))
                            {
                                if (objSingupAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && (y.AddOn.ServiceTypeName == "AnghamiPluse" || y.AddOn.ServiceTypeName == "AnghamiTrial"))))
                                {
                                    eserviceType = LP.WSC.Core.POPlanServices.eServiceType.ANGHAMI;
                                }
                                else if (objSingupAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && (y.AddOn.ServiceTypeName == "StarzPlayPaid" || y.AddOn.ServiceTypeName == "StarzPlayTrial"))))
                                {
                                    eserviceType = LP.WSC.Core.POPlanServices.eServiceType.STARZPLAY;
                                }
                                else if (objSingupAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && (y.AddOn.ServiceTypeName == "OSNPaid" || y.AddOn.ServiceTypeName == "OSNTrial"))))
                                {
                                    eserviceType = LP.WSC.Core.POPlanServices.eServiceType.OSN;
                                }
                                else if (objSingupAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && y.AddOn.ServiceTypeName == "DiscoveryTrial")))
                                {
                                    eserviceType = LP.WSC.Core.POPlanServices.eServiceType.Discovery;
                                }
                                else if (objSingupAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && y.AddOn.ServiceTypeName == "BluTVTrial")))
                                {
                                    eserviceType = LP.WSC.Core.POPlanServices.eServiceType.BluTV;
                                }
                                else if (objSingupAddOns.Any(x => x.UserSelectedAddOnsDetails.Any(y => y.AddOn.TypeID == 3 && y.AddOn.ServiceTypeName == "UFCPaid")))
                                {
                                    eserviceType = LP.WSC.Core.POPlanServices.eServiceType.BluTV;
                                }

                                POPlanServices client = new POPlanServices();
                                contentSubscriptionStatus = client.GetContentSubscriptionStatus(bookedNumberDetails.BookedNumber, eserviceType, out resultCode);
                                if (contentSubscriptionStatus.SubscriptionDate == null || contentSubscriptionStatus.ExpiryDate == null)
                                {
                                    if (contentSubscriptionStatus.IsEligibleForTrialPeriod) durationInDays = 30;
                                    else durationInDays = -1;

                                }
                            }


                            decimal rechargeValue = 0m;
                            _objSingupAddOns.UserSelectedAddOnsDetails.ToList().ForEach(p => summary.Extras.Add(new FamilyExtra() { Type = p.AddOn.AddOnType.Name, Value = (p.AddOn.TypeID == 3) ? (p.AddOn.ServiceTypeName == "StarzPlayTrial" || p.AddOn.ServiceTypeName == "StarzPlayPaid") ? "STARZPLAY" : (p.AddOn.ServiceTypeName == "OSNTrial" || p.AddOn.ServiceTypeName == "OSNPaid") ? "OSN" : p.AddOn.ServiceTypeName == "DiscoveryTrial" ? "Discovery" : p.AddOn.ServiceTypeName == "BluTVTrial" ? "BluTV" : p.AddOn.ServiceTypeName == "UFCPaid" ? "UFC" : "ANGHAMI" : p.Value, Price = (p.AddOn.Price == 0 && p.Value != null && decimal.TryParse(p.Value, out rechargeValue) && p.AddOn.ServiceTypeName == null ? rechargeValue : p.AddOn.Price), Ispaid = (p.ServesPaymentId == 0 && p.AddOn.Price != 0) ? false : (p.AddOn.Price == 0 && p.AddOn.TypeID == 3) ? true : checkPaymentStatus(p.ServesPaymentId ?? 0), DaysOfTrailLeft = durationInDays }));



                            if (_objSingupAddOns.UserSelectedAddOnsDetails.FirstOrDefault(p => p.UserSelectedAddOnID == _objSingupAddOns.ID) != null)
                            {



                                if (_objSingupAddOns.UserSelectedAddOnsDetails.Any(x => x.AddOn.TypeID == 3))
                                {
                                    valueBaseAddOnsPrice = +_objSingupAddOns.UserSelectedAddOnsDetails.Where(p => p.AddOn.IsRootItem).Sum(p => p.AddOn.Price);
                                }
                                else
                                {
                                    valueBaseAddOnsPrice += +_objSingupAddOns.UserSelectedAddOnsDetails.Where(p => p.AddOn.IsRootItem).Sum(p => decimal.Parse(p.Value));
                                }


                                summary.CostVATex += priceBaseAddOnsPrice + valueBaseAddOnsPrice;

                                summary.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            }
                            else
                            {
                                summary.Response = (new ValidationMsg())[ResponseCode.NoSelectedExtras].Result;
                            }
                        }
                        summary.VATAmount += summary.CostVATex * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"]);
                    }

                    else
                    {
                        summary.Response = (new ValidationMsg())[ResponseCode.NoSelectedExtras].Result;
                    }
                }
                else
                {
                    summary.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                }

            }
            return summary;
        }

        internal static bool checkPaymentStatus(int ServesPaymentId)
        {

            using (WSCEntities db = new WSCEntities())
            {
                if (ServesPaymentId != 0)
                {
                    var _serverpayment = db.ServicePayment.FirstOrDefault(x => x.ID == ServesPaymentId && (x.PaymentStatus == 4 || x.IsConfirmed == true));
                    if (_serverpayment != null)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }

            }

        }

        internal static FamilySelectionResult Delete(string MSISDN, FamilySelectionRequest request)
        {

            Core.POPlanServices.ResultCode resultCode;
            LP.WSC.Core.POPlanServices.eServiceType eserviceType = new Core.POPlanServices.eServiceType();
            LP.WSC.Core.POPlanServices.ContentSubscriptionStatus contentSubscriptionStatus = new LP.WSC.Core.POPlanServices.ContentSubscriptionStatus();
            List<Service> AvailableService = null;
            double durationInDays = 0;

            FamilySelectionResult Selection = new FamilySelectionResult();
            if (ClientContext.Instance == null && ClientContext.Instance["Email"] == null)
            {
                Selection.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

                return Selection;
            }

            if (string.IsNullOrEmpty(MSISDN))
            {
                Selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                return Selection;
            }


            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            RefreshAddOns();
            //int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 3 || x.ReservationStatus == 1));
                if (bookedNumber != null)
                {


                    //-------------------Valed it the family Number --------------------------------//
                    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    if (bookedNumber.RegId != regId)
                    {
                        if (!(bookedNumber.Access.FirstOrDefault(x => x.RegID == regId) != null))
                        {
                            Selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                            return Selection;
                        }
                    }

                    //-------------------------------------------------------------------------------//


                    if (request.Extras.Select(x => x.Value == "ANGHAMI" || x.Value == "Anghami").FirstOrDefault())
                    {
                        List<string> addonValue = db.AddOn.Where(x => x.ServiceTypeName == "AnghamiTrial" || x.ServiceTypeName == "AnghamiPluse").Select(x => x.Value).ToList();

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }
                    if (request.Extras.Select(x => x.Value == "STARZPLAY" || x.Value == "StarzPlay").FirstOrDefault())
                    {
                        List<string> addonValue = db.AddOn.Where(x => x.ServiceTypeName == "StarzPlayTrial" || x.ServiceTypeName == "StarzPlayPaid").Select(x => x.Value).ToList();

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }
                    if (request.Extras.Select(x => x.Value == "OSN" || x.Value == "osn").FirstOrDefault())
                    {
                        List<string> addonValue = db.AddOn.Where(x => x.ServiceTypeName == "OSNPaid" || x.ServiceTypeName == "OSNTrial").Select(x => x.Value).ToList();

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }

                    if (request.Extras.Select(x => x.Value.ToLower() == "discovery").FirstOrDefault())
                    {
                        List<string> addonValue = db.AddOn.Where(x => x.ServiceTypeName == "DiscoveryTrial").Select(x => x.Value).ToList();

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }
                    if (request.Extras.Select(x => x.Value.ToLower() == "blutv").FirstOrDefault())
                    {
                        List<string> addonValue = db.AddOn.Where(x => x.ServiceTypeName == "BluTVTrial").Select(x => x.Value).ToList();

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }
                    if (request.Extras.Select(x => x.Value.ToLower() == "ufc").FirstOrDefault())
                    {
                        List<string> addonValue = db.AddOn.Where(x => x.ServiceTypeName == "UFCPaid").Select(x => x.Value).ToList();

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => addonValue.Contains(x.Value)));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }
                    if (request.Extras.Select(x => x.Type == "Refill" && !string.IsNullOrEmpty(x.Value)).FirstOrDefault())
                    {
                        List<string> addonValue = db.AddOn.Where(x => x.Name == "Refill").Select(x => x.Value).ToList();
                        string value = request.Extras.FirstOrDefault(v => v.Type == "Refill").Value;

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => x.Value == value) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => x.Value == value));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }

                    if (request.Extras.Select(x => x.Type.ToLower() == "refill").FirstOrDefault())
                    {
                        AddOn addonValue = db.AddOn.FirstOrDefault(x => x.Name == "Refill");

                        UserSelectedAddOns customerAddOns = db.UserSelectedAddOns.FirstOrDefault(p => p.RegID == bookedNumber.RegId && p.BookedNumberId == bookedNumber.ID && p.ProcessID == 1 && p.StatusId == 1 && p.UserSelectedAddOnsDetails.FirstOrDefault(x => x.AddOnID == addonValue.ID) != null);
                        if (customerAddOns != null)
                        {
                            if (customerAddOns.ServicePaymentId == null || !checkPaymentStatus(customerAddOns.ServicePaymentId ?? 0))
                            {
                                db.UserSelectedAddOnsDetails.Remove(customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault(x => x.Value == customerAddOns.UserSelectedAddOnsDetails.FirstOrDefault().Value));

                                db.UserSelectedAddOns.Remove(customerAddOns);
                                db.SaveChanges();
                            }
                            else
                            {
                                Selection.Response = (new ValidationMsg())[ResponseCode.ThisTypeOfExtrasAlreadyPaid].Result;

                                return Selection;
                            }
                        }
                    }
                }
                else
                {
                    Selection.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                    return Selection;
                }

            }

            Selection.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Selection;
        }

        internal static FamilyPaymentResult Payment(string MSISDN, string cvv, int PaymentMethodId)
        {

            FamilyPaymentResult result = new FamilyPaymentResult();
            int responseCode;

            decimal amount = 0.0m;

            var summaryResponse = Summary(MSISDN);

            if (!summaryResponse.Response.IsSuccess)
            {
                result.Response = summaryResponse.Response;
                return result;
            }
            if (summaryResponse != null)
            {
                amount = summaryResponse.TotalCost;
            }



            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                result = FamilyExtras.PayForExtras(MSISDN, cvv, amount, Convert.ToInt32(ClientContext.Instance["RegId"]), false, PaymentMethodId, out responseCode);

                if (responseCode == 0)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (responseCode == 1)
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (responseCode == 5)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == 6)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == -7)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == -8)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (responseCode == 16)
                    result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (responseCode == 17)
                    result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                else if (responseCode == 25)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }
                else if (responseCode == 26)
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else if (responseCode == 27)
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                else if (responseCode == 28)
                    result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                else if (responseCode == 29)
                    result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                else if (responseCode == 30)
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (responseCode == 31)
                    result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
                else if (responseCode == 32)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
                else if (responseCode == 33)
                    result.Response = (new ValidationMsg())[ResponseCode.NoSelectedExtras].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            return result;

        }

        internal static booleanResult PayForExtraApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation, string MSISDN)
        {
            booleanResult result = new booleanResult();
            int responseCode;
            decimal amount = 0.0m;

            var summaryResponse = Summary(MSISDN);
            if (!summaryResponse.Response.IsSuccess)
            {
                result.Response = summaryResponse.Response;
                return result;
            }
            if (summaryResponse != null)
            {
                amount = summaryResponse.TotalCost;
            }
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                FamilyExtras.PayForExtraApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, paymentOperation, Convert.ToInt32(ClientContext.Instance["RegId"]), amount, false, MSISDN, out responseCode);

                if (responseCode == 0)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (responseCode == 1)
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (responseCode == 5)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == 6)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == -7)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == -8)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (responseCode == 16)
                    result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (responseCode == 17)
                    result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                else if (responseCode == 25)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }
                else if (responseCode == 26)
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else if (responseCode == 27)
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                else if (responseCode == 28)
                    result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                else if (responseCode == 29)
                    result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                else if (responseCode == 33)
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (responseCode == 31)
                    result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
                else if (responseCode == 32)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
                else if (responseCode == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                    //return Response;
                }
                else if (responseCode == -4)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (responseCode == -5)
                    result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (responseCode == -6)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else if (responseCode == -8)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                    //return Response;
                }
                else if (responseCode == -30)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == -40)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (responseCode == -50)
                    result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (responseCode == -60)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;

                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            return result;


        }
    }
}