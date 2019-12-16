using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization;
using LP.WSC.Micro.DataContract.GetRoamingPlansV2;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.GetRoamingPlans.API
{
    public class GetRoamingPlans
    {
        private string PlanType = ConfigurationManager.AppSettings.Get("PlanType");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        /// <summary>
        /// Get Roaming Data Plans
        /// </summary>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public RomaingRatingResponse GetRoamingDataPlans(int regId, out string responseCode)
        {
            RomaingPlan RomaingPlanobj = new RomaingPlan();
            List<RomaingPlan> ListRomaingPlanobj = new List<RomaingPlan>();
            List<Service> AvailableService = null;
            ResultCode resultCode;
            RomaingRatingResponse response = new RomaingRatingResponse();
            List<Regions> regionsList = new List<Regions>();
            Regions regionsObj = new Regions();

            RegionsandCountries regionsandCountriesObj = new RegionsandCountries();
            List<RegionsandCountries> regionsandCountriesList = new List<RegionsandCountries>();
            POPlanServices client = new POPlanServices();
            List<Core.ExternalProductAPIs.Country> Countries = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.DATA_ROM, out resultCode);
            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
            {
                foreach (var items in Countries.Where(p => p.Operators.Count > 0))
                {
                    regionsandCountriesObj.Countries = items.CountryCodeISO3;
                    foreach (var item in items.Operators)
                    {
                        regionsandCountriesObj.RegionID = item.ZoneId;
                        regionsandCountriesObj.RegionName = item.ZoneName;
                        break;
                    }
                    regionsandCountriesList.Add(regionsandCountriesObj);
                    regionsandCountriesObj = new RegionsandCountries();
                }
                var region = regionsandCountriesList.DistinctBy(x => x.RegionID).ToList();
                if (region != null)
                {
                    foreach (var zone in region)
                    {
                        regionsObj.Countries = regionsandCountriesList.Where(x => x.RegionID == zone.RegionID).Select(y => y.Countries).ToList();
                        regionsObj.Region = new Region { RegionID = zone.RegionID, RegionName = zone.RegionName };
                        regionsList.Add(regionsObj);
                        regionsObj = new Regions();

                    }
                    response.Regions = regionsList;
                }
            }


            using (WSCEntities db = new WSCEntities())
            {
                using (POPlanServices planServicesclient = new POPlanServices())
                {

                    AvailableService = planServicesclient.GetServices(new ServiceRequest { ServiceTypes = PlanType.ToIntegerList(), ProductCode = planServicesclient.GetProductCode(regId), ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle } }, out resultCode);
                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    if (AvailableService != null)
                    {
                        var plantype = db.PlanType.ToList();
                        foreach (var item in AvailableService.Where(x => x.IsActive))
                        {
                            var plan = AvailableService.FirstOrDefault(x => x.CounterId == item.CounterId);
                            if (plan != null)
                            {

                                var sizetype = ConverterByUnit(plan.Unit, plan.InitialValue);

                                RomaingPlanobj = new RomaingPlan
                                {
                                    ID = plan.Id,
                                    Name = item.Name,
                                    Price = (float)item.Cost,
                                    Region = new Region
                                    {
                                        RegionID = item.ZoneId,
                                        RegionName = item.ZoneName
                                    },
                                    Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name,
                                    Unit = sizetype.Type,
                                    Validity = item.DurationInDays.ToString(),
                                    Value = sizetype.Size,
                                };
                                ListRomaingPlanobj.Add(RomaingPlanobj);

                            }
                        }
                    }
                }
            }
            responseCode = "000";
            response.RomaingPlans = ListRomaingPlanobj;
            return response;
        }
        /// <summary>
        /// Get Current Roaming Data Plans
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN, int regId, out string responseCode)
        {
            CurrentPlansResponse result = new CurrentPlansResponse();
            CurrentPlan currentplan = new CurrentPlan();
            List<CurrentPlan> CurrentPlans = new List<CurrentPlan>();
            ResultCode resultCode = new ResultCode();
            SizeType remainingsize = new SizeType();
            SizeType valuesize = new SizeType();
            List<Service> AvailableService = null;
            CustomerSubscriptionInfo customerservice = new CustomerSubscriptionInfo();
            string code = string.Empty;
            var task1 = System.Threading.Tasks.Task.Factory.StartNew(() =>
            {
                using (POPlanServices planServicesclient = new POPlanServices())
                {
                    AvailableService = planServicesclient.GetServices(new ServiceRequest { ServiceTypes = PlanType.ToIntegerList(), ProductCode = planServicesclient.GetProductCode(regId), ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle } }, out resultCode);

                }
            });
            var task2 = System.Threading.Tasks.Task.Factory.StartNew(() =>
            {
                if (!string.IsNullOrWhiteSpace(MSISDN))
                {
                    using (POPlanServices planServicesclient = new POPlanServices())
                    {
                        customerservice = planServicesclient.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                        code = resultCode.ErrorCode;
                    }
                }
                else
                {
                    code = "-1";

                }
            });
            System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] { task1, task2 });
            if (code == "-1")
            {
                responseCode = code;
                return new CurrentPlansResponse();
            }

            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                    if (bookednumber == null)
                    {
                        responseCode = "-2";
                        return result;
                    }
                    var plantype = db.PlanType.ToList();
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        var currentroamingdataplans = customerservice.CustomerServices.Where(x => x.ServiceType == eServiceType.DATA_ROM).ToList();
                        if (currentroamingdataplans != null)
                        {
                            foreach (var item in currentroamingdataplans)
                            {
                                Service serviceInfo = AvailableService.FirstOrDefault(x => x.CounterId == item.CounterID);
                                remainingsize = ConverterByUnit(item.MeasurementUnit, item.RemainingBalance);
                                valuesize = ConverterByUnit(item.MeasurementUnit, item.InitialBalance);
                                if (AvailableService.FirstOrDefault(x => x.CounterId == item.CounterID) != null)
                                {
                                    currentplan = new CurrentPlan()
                                    {
                                        ID = item.CurrentServiceID,
                                        Name = item.ServiceNameEn,
                                        Price = (float)item.ServiceCost,
                                        IsActive = DateTime.Compare(item.ExpiresOn.Date, DateTime.MaxValue.Date) != 0 ? true : false,
                                        ExpiryDate = DateTime.Compare(item.ExpiresOn.Date, DateTime.MaxValue.Date) == 0 ? string.Empty : item.ExpiresOn.ToWSCFormat(),
                                        Remaining = remainingsize.Size,
                                        SubscriptionID = item.Id,
                                        Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name,
                                        Value = valuesize.Size,
                                        Region = new Region { RegionID = serviceInfo.ZoneId, RegionName = serviceInfo.ZoneName },
                                        Validity = serviceInfo.DurationInDays.ToString(),
                                        RemainingUnit = remainingsize.Type,
                                        Unit = valuesize.Type
                                    };
                                    CurrentPlans.Add(currentplan);
                                }
                            }
                        }
                    }

                    responseCode = "000";
                    result.CurrentPlans = CurrentPlans;
                    return result;
                }

            }
            else
            {
                responseCode = "001";
                return result;
            }
        }
        #region---------------Converter--------------------
        private SizeType ConverterByUnit(eMeasurementUnit unit, double size)
        {
            SizeType data = new SizeType() { Type = "MB", Size = 0 };

            if (unit == eMeasurementUnit.MilliSeconds)
            {
                data.Size = size;
                data.Type = "milliseconds";
                return data;
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                data.Size = size;
                data.Type = "sms";
                return data;
            }
            else if (unit == eMeasurementUnit.BYTES)
            {

                data.Size = size;//Convert.ToDouble(String.Format("{0:000.00}", size / 1048576.0));
                data.Type = "bytes";
                return data;
            }
            return new SizeType();
        }
        #endregion

        public AvailableRoamingPack GetPreDefinedPlans(string ProductCode, out string responseCode)
        {
            Core.ExternalProductAPIs.ExternalProductAPIsClient clientExternal = new Core.ExternalProductAPIs.ExternalProductAPIsClient();
            List<Core.ExternalProductAPIs.Zone> zones = new List<Core.ExternalProductAPIs.Zone>();
            RomaingPlan RomaingPlanobj = new RomaingPlan();
            List<RomaingPlan> ListRomaingPlanobj = new List<RomaingPlan>();
            List<Service> AvailableService = null;
            ResultCode resultCode;
            AvailableRoamingPack response = new AvailableRoamingPack();
            List<RoamingPack> RoamingPackList = new List<RoamingPack>();
            RoamingPack RoamingPack = new RoamingPack();
            List<PredefinedPlan> PredefinedPlanList = new List<PredefinedPlan>();
            Regions regionsObj = new Regions();
            List<RoamingPLan> RoamingPLans = new List<RoamingPLan>();
            RoamingPLan RoamingPLan = new RoamingPLan();
            List<int> ZoneIds = new List<int>();
            using (POPlanServices planServicesclient = new POPlanServices())
            {
                PredefinedPlanList = planServicesclient.GetPredefinedPlans(new ServiceRequest { PackageTypeID = 5, ProductCode = Convert.ToInt32(ProductCode) }, out resultCode);

                zones = clientExternal.GetZones(null);

                if (PredefinedPlanList != null)
                {

                    foreach (var PredefinedPlan in PredefinedPlanList)
                    {
                        foreach (var Service in PredefinedPlan.ServiceList)
                        {
                            RoamingPLan = new RoamingPLan
                            {
                                ID = Service.Id,
                                Name = Service.Name,
                                ChargingType = Service.ChargingType.ToString(),
                                Price = Service.Cost,
                                Type = Service.ServiceType.ToString(),
                                Unit = Service.Unit.ToString(),
                                Validity = Service.DurationInDays.ToString(),
                                ZoneIDs = Service.ZoneIds,
                                VATPercentage = Service.VATPercentage,
                                PriceVATExc = Service.CostVATExc,
                                Value = Service.InitialValue,

                            };
                            ZoneIds.AddRange(Service.ZoneIds);
                            RoamingPLans.Add(RoamingPLan);
                        }
                        RoamingPack = new RoamingPack
                        {
                            Code = PredefinedPlan.PredefinedPlanNameEn,
                            Validity = PredefinedPlan.Validity.ToString(),
                            Price = PredefinedPlan.PlanPrice.TotalCost,
                            ZonesIDs = ZoneIds,
                            Countries = zones.Where(x => ZoneIds.Contains(x.Id)).Select(x => x.Name).ToList(),
                            Services = RoamingPLans

                        };
                        RoamingPackList.Add(RoamingPack);
                        RoamingPLans = new List<RoamingPLan>();
                    }
                    response.RoamingPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                else
                {

                    response.RoamingPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                response.RoamingPackages = RoamingPackList;
                responseCode = "000";
                return response;
            }
        }

        public AvailableRoamingPack GetAvailablePlans(string ProductCode, string CountryCode, out string responseCode)
        {
            Core.ExternalProductAPIs.ExternalProductAPIsClient clientExternal = new Core.ExternalProductAPIs.ExternalProductAPIsClient();
            List<Core.ExternalProductAPIs.Zone> zones = new List<Core.ExternalProductAPIs.Zone>();
            RomaingPlan RomaingPlanobj = new RomaingPlan();
            List<RomaingPlan> ListRomaingPlanobj = new List<RomaingPlan>();
            List<Service> AvailableService = null;
            ResultCode resultCode;
            AvailableRoamingPack response = new AvailableRoamingPack();
            List<RoamingPack> RoamingPackList = new List<RoamingPack>();
            RoamingPack RoamingPack = new RoamingPack();
            List<PredefinedPlan> AvailablePlans = new List<PredefinedPlan>();
            Regions regionsObj = new Regions();
            List<RoamingPLan> RoamingPLans = new List<RoamingPLan>();
            RoamingPLan RoamingPLan = new RoamingPLan();
            List<int> ZoneIds = new List<int>();
            //var  ZoneSByCountyCode ;
            using (POPlanServices AvailablePlansclient = new POPlanServices())
            {
                AvailablePlans = AvailablePlansclient.GetPredefinedPlans(new ServiceRequest { PackageTypeID = 5, ProductCode = Convert.ToInt32(ProductCode) }, out resultCode);
                zones = clientExternal.GetZones(null);
                var ZoneSByCountyCodes = zones.Select(x => x).Where(z => z.Countries.Any(y => y.CountryCodeISO3 == CountryCode));
                var CountrysByCountyCode = ZoneSByCountyCodes.Select(x => x.Countries);
                var ZonesByCountyCode = CountrysByCountyCode.Select(x=>
                AvailablePlans = AvailablePlans.Select(x => x).Where(z => z.ServiceList.Any(m => ZoneSByCountyCode.Contains()));
                
                if (AvailablePlans != null)
                {

                    foreach (var AvailablePlan in AvailablePlans)
                    {
                        foreach (var Service in AvailablePlan.ServiceList)
                        {
                            RoamingPLan = new RoamingPLan
                            {
                                ID = Service.Id,
                                Name = Service.Name,
                                ChargingType = Service.ChargingType.ToString(),
                                Price = Service.Cost,
                                Type = Service.ServiceType.ToString(),
                                Unit = Service.Unit.ToString(),
                                Validity = Service.DurationInDays.ToString(),
                                ZoneIDs = Service.ZoneIds,
                                VATPercentage = Service.VATPercentage,
                                PriceVATExc = Service.CostVATExc,
                                Value = Service.InitialValue,

                            };
                            ZoneIds.AddRange(Service.ZoneIds);
                            RoamingPLans.Add(RoamingPLan);
                        }
                        RoamingPack = new RoamingPack
                        {
                            Code = AvailablePlan.PredefinedPlanNameEn,
                            Validity = AvailablePlan.Validity.ToString(),
                            Price = AvailablePlan.PlanPrice.TotalCost,
                            ZonesIDs = ZoneIds,
                            Countries = zones.Where(x => ZoneIds.Contains(x.Id)).Select(x => x.Name).ToList(),
                            Services = RoamingPLans

                        };
                        RoamingPackList.Add(RoamingPack);
                        RoamingPLans = new List<RoamingPLan>();
                    }
                    response.RoamingPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                else
                {

                    response.RoamingPackages = RoamingPackList;
                    responseCode = "000";
                    return response;
                }
                response.RoamingPackages = RoamingPackList;
                responseCode = "000";
                return response;
            }
        }

        public SubscripedRoamingPacks GetCurrentPlans(string MSISDN, out string responseCode)
        {
            List<DataAccess.PlanType> plantypes = null;
            List<string> Splantypes = new List<string>();
            SubscripedRoamingPacks Results = new SubscripedRoamingPacks();
            SubscripedRoamingPack RoamingPack = new SubscripedRoamingPack();
            ResultCode resultCode;
            CustomerSubscriptionInfo _customerSubscriptionInfo = new CustomerSubscriptionInfo();
            List<LP.WSC.Core.POPlanServices.CustomerService> ListOfCustomerServices = new List<LP.WSC.Core.POPlanServices.CustomerService>();
            //{
            //    plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_IN_ROM || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_OUT_ROM).ToList();

            //}
            //foreach (var plantype in plantypes)
            //{
            //    Splantypes.Add(plantype.ToString());
            //}

            using (POPlanServices CurrentServicesclient = new POPlanServices())
            {
                _customerSubscriptionInfo = CurrentServicesclient.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                //_customerSubscriptionInfo = _customerSubscriptionInfo.CustomerServices.Where(x => Splantypes.Any(z=>x.ServiceType.Contains(z)));
                ListOfCustomerServices = _customerSubscriptionInfo.CustomerServices.Where(x => x.ServiceType == eServiceType.DATA_ROM || x.ServiceType == eServiceType.VOICE_OUT_ROM || x.ServiceType == eServiceType.VOICE_IN_ROM).ToList<CustomerService>();
            }


            if (_customerSubscriptionInfo != null)
            {
                foreach(var ListOfCustomerService  in ListOfCustomerServices)
                {
                    RoamingPack = new SubscripedRoamingPack
                    {
                    //    Code = _customerSubscriptionInfo.GetWSCBankEnum,
                    //    Countries = ListOfCustomerService.CounterID,
                    //    ExpiryDate = ListOfCustomerService.ExpiresOn.ToString(),
                    //    Price = ListOfCustomerService.ServiceCost,
                    //    Validity = ListOfCustomerService.ExhaustDate.ToString(),
                    //    ZonesIDs = ListOfCustomerService.ZoneID,
                    //    Services=new SubscripedRoamingPLan
                    //    {
                    //        Price
                    //    }


                    //}
                }
            }
            else
            {
                Results.SubscripedRoamingPack = new List<SubscripedRoamingPack>();
                responseCode = "000";
                return Results;
            }
        }
        public SubscripeRoamingResponse GetsubscriptionPlans(string PlanIDs, string CountryCode, out string responseCode) { }

    }
}
