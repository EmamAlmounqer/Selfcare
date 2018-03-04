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

namespace LP.WSC.Micro.GetRoamingPlansV3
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
        public RomaingRatingResponse GetRoamingDataPlans(int regId,out string responseCode)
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

            LP.WSC.Core.CRMIntegration.RoamingDataPlansResponse RoamingDataPlans = new Core.CRMIntegration.RoamingDataPlansResponse();
            RoamingDataPlans = LP.WSC.Core.CRMIntegration.CRMWrapper.RoamingDataPlans();

            if (RoamingDataPlans.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
            {
                if (RoamingDataPlans != null && RoamingDataPlans.Data?.Countries != null)
                {
                    foreach (var items in RoamingDataPlans.Data.Countries)
                    {
                        regionsandCountriesObj.Countries = items.iso3;
                        foreach (var item in items.operators)
                        {
                            regionsandCountriesObj.RegionID = item.zoneid;
                            regionsandCountriesObj.RegionName = item.zonename;
                            break;
                        } 
                        regionsandCountriesList.Add(regionsandCountriesObj);
                        regionsandCountriesObj = new RegionsandCountries();


                    }
                    var region = regionsandCountriesList.DistinctBy(x => x.RegionID).ToList();

                    if(region != null)
                    {
                        foreach(var zone in region)
                        {
                            regionsObj.Countries = regionsandCountriesList.Where(x => x.RegionID == zone.RegionID).Select(y=>y.Countries).ToList();
                            regionsObj.Region =new Region { RegionID = zone.RegionID, RegionName = zone.RegionName };
                            regionsList.Add(regionsObj);
                            regionsObj = new Regions();

                        }
                        response.Regions = regionsList;

                    }

                }
               

                using (WSCEntities db = new WSCEntities())
                {
                    using (POPlanServices client = new POPlanServices())
                    {
                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes= PlanType.ToIntegerList(),ProductCode =client.GetProductCode(regId) ,ServiceChargingType =new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle} }, out resultCode);
                    }
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        if (AvailableService != null)
                        {
                            var plantype = db.PlanType.ToList();
                            if (RoamingDataPlans?.Data?.Pricing != null)
                            {

                                foreach (var item in RoamingDataPlans.Data.Pricing.Where(x=>x.status.ToLower()== "active"))
                                {
                                    var plan = AvailableService.FirstOrDefault(x => x.CounterId.ToString() == item.counterid);
                                    if (plan != null)
                                    {
                                        
                                        var sizetype = ConverterByUnit(plan.Unit, plan.InitialValue);

                                        RomaingPlanobj = new RomaingPlan
                                        {
                                            ID = plan.Id,
                                            Name = item.name,
                                            Price = item.price,
                                            Region = new Region
                                            {
                                                RegionID = item.zoneid,
                                                RegionName = item.zonename
                                            },
                                            Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name,
                                            Unit = sizetype.Type,
                                            Validity = item.validity,
                                            Value = sizetype.Size,
                                        };
                                        ListRomaingPlanobj.Add(RomaingPlanobj);

                                    }
                                }
                            }
                        }
                    }

                }
                responseCode = "000";
                response.RomaingPlans = ListRomaingPlanobj;
                return response;

            }
            else
            {
                responseCode = "001";
                return response;
            }

     

        }
        /// <summary>
        /// Get Current Roaming Data Plans
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public CurrentPlansResponse GetCurrentRoamingDataPlans(string MSISDN,int regId, out string responseCode)
        {

            CurrentPlansResponse result = new CurrentPlansResponse();
            CurrentPlan currentplan = new CurrentPlan();
            List<CurrentPlan> CurrentPlans = new List<CurrentPlan>();
            LP.WSC.Core.CRMIntegration.RoamingDataPlansPricing resultroaming = new Core.CRMIntegration.RoamingDataPlansPricing();
            LP.WSC.Core.CRMIntegration.RoamingDataPlansResponse RoamingDataPlans = new Core.CRMIntegration.RoamingDataPlansResponse();
            ResultCode resultCode = new ResultCode();
            SizeType remainingsize = new SizeType();
            SizeType valuesize = new SizeType();
            CustomerSubscriptionInfo customerservice=new CustomerSubscriptionInfo();
            string code = string.Empty;
            var task1 = System.Threading.Tasks.Task.Factory.StartNew(() => { RoamingDataPlans = LP.WSC.Core.CRMIntegration.CRMWrapper.RoamingDataPlans(); });
            var task2 = System.Threading.Tasks.Task.Factory.StartNew(() =>
            {
                using (POPlanServices client = new POPlanServices())
                {
                    if (!string.IsNullOrWhiteSpace(MSISDN))
                    {

                        customerservice = client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                        code = resultCode.ErrorCode;
                    }
                    else
                    {
                        code = "-1";
                      
                    }
                }
            });
            System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] { task1, task2 });
            if ( code=="-1" )
            {
                responseCode = code;
                return new CurrentPlansResponse();
            }


            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            if (RoamingDataPlans.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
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
                                    resultroaming = RoamingDataPlans.Data.Pricing.FirstOrDefault(x => x.counterid == item.CounterID.ToString());
                                    remainingsize = ConverterByUnit(item.MeasurementUnit, item.RemainingBalance);
                                    valuesize = ConverterByUnit(item.MeasurementUnit, item.InitialBalance);
                                    if (resultroaming != null)
                                    {
                                        currentplan = new CurrentPlan()
                                        {
                                            ID = item.CurrentServiceID,
                                            Name = item.ServiceNameEn,
                                            Price = (float)item.ServiceCost,
                                            IsActive = DateTime.Compare(item.ExpiresOn.Date, DateTime.MaxValue.Date) != 0 ? true : false,
                                            ExpiryDate = DateTime.Compare(item.ExpiresOn.Date, DateTime.MaxValue.Date) == 0 ? string.Empty : String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(item.ExpiresOn.ToUniversalTime().ToString())),
                                            Remaining = remainingsize.Size,
                                            SubscriptionID = item.Id,
                                            Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM).Name,
                                            Value = valuesize.Size,
                                            Region = new Region { RegionID = resultroaming.zoneid, RegionName = resultroaming.zonename },
                                            Validity = resultroaming.validity,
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
    }
}