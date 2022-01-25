using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.GetPreDefinedBundle.v2.API
{
    public class GetPreDefinedBundle
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string _excludedPredefinedPlansIds = ConfigurationManager.AppSettings.Get("ExcludedPredefinedPlansIds");
        /// <summary>
        /// Get PreDefined Bundles
        /// </summary>
        /// <param name="MSISDN">optional</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN, int regId, out string responseCode)
        {
            responseCode = "000";
            List<PredefinedPlan> PredefinedPlanService = null;
            GetPreDefinedBundlesResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesResponse();
            getPreDefinedBundlesResponse.GetPreDefinedBundle = new List<PreDefinedBundle>();
            List<PreDefinedPlan> plans = null;
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;

                using (POPlanServices client = new POPlanServices())
                {
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = client.GetProductCode(regId) }, out resultCode);
                        responseCode = resultCode.ErrorCode;
                    }
                    else
                    {
                        PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = client.GetProductCode(regId) }, out resultCode);
                        responseCode = resultCode.ErrorCode;
                    }
                }

                if (!string.IsNullOrEmpty(_excludedPredefinedPlansIds))
                {
                    List<int> excludedPredefinedPlansIds = _excludedPredefinedPlansIds.Split(',').Select(p => int.Parse(p)).ToList();
                    if (excludedPredefinedPlansIds.Count > 0)
                    {
                        PredefinedPlanService = PredefinedPlanService.Where(p => !excludedPredefinedPlansIds.Contains(p.Id)).ToList();
                    }
                }
              
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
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
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                                PlanID = (int)plan.Id
                            });

                        }
                        getPreDefinedBundlesResponse.GetPreDefinedBundle.Add(
                        new PreDefinedBundle()
                        {
                            IsPopular = service.IsPopular,
                            DiscountedPrice = service.PlanPrice.NetCost,
                            DiscountPercentage = service.PlanPrice.DiscountPercent,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            Validity = service.Validity.Year == 9999 ? "N/A" : service.Validity.ToString(),
                            OriginalPrice = service.PlanPrice.TotalCost,
                            DiscountValue = service.PlanPrice.DiscountAmount,
                            DiscountedPriceVATExc = service.PlanPrice.NetCostVATExc,
                            OriginalPriceVATExc = service.PlanPrice.TotalCostVATExc,
                            VATPercentage = service.PlanPrice.VATPercentage,
                            Plan = plans
                        });
                    }
                }


                return getPreDefinedBundlesResponse;
            }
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



        public List<GetPreDefinedBundlesByProductCode> GetPreDefinedBundlesByProductCodeAsync(string productCodes, int regId,string MSISDN, out string responseCode)
        {
            string responseCode1 = "000";
            List<GetPreDefinedBundlesByProductCode> PreDefinedBundlesByProductCode = new List<GetPreDefinedBundlesByProductCode>();

            foreach (var item in productCodes.Split(','))
            {
                PreDefinedBundlesByProductCode.Add(GetPreDefinedBundlesByProductCode(int.Parse(item),regId, MSISDN, out responseCode1));
            }
            responseCode = responseCode1;
            return PreDefinedBundlesByProductCode;
        }


        /// <summary>
        /// Get PreDefined Bundles
        /// </summary>
        /// <param name="MSISDN">optional</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public GetPreDefinedBundlesByProductCode GetPreDefinedBundlesByProductCode(int productCode, int regId, string MSISDN, out string responseCode1)
        {
            int Channel = 1;
            responseCode1 = "000";
            List<PredefinedPlan> PredefinedPlanService = null;
            GetPreDefinedBundlesByProductCode getPreDefinedBundlesResponse = new GetPreDefinedBundlesByProductCode();
            getPreDefinedBundlesResponse.PreDefinedBundle = new List<PreDefinedBundle>();
            List<PreDefinedPlan> plans = null;
            List<PredefinedPlan> PredefinedPlanService2 = new List<PredefinedPlan>();
            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------Check If the MSISDN Active Or Not ------------------------------
                if (MSISDN != null)
                {
                    Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (NumberDetails != null && NumberDetails.BookingStatus == 1)
                    {
                        Channel = 4;
                    }
                    else
                    {
                        Channel = 1;
                    }

                }
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                ResultCode resultCode;
                using (POPlanServices client = new POPlanServices())
                {
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        if(Channel==4)
                        {
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, ChannelID = Channel, MSISDN = MSISDN }, out resultCode);
                            responseCode1 = resultCode.ErrorCode;
                        }
                        else
                        {
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, ChannelID = Channel}, out resultCode);
                            responseCode1 = resultCode.ErrorCode;
                        }
                       
                    }
                    else
                    {
                        if (Channel == 4)
                        {
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, ChannelID = Channel, MSISDN = MSISDN }, out resultCode);
                            responseCode1 = resultCode.ErrorCode;
                        }
                        else
                        {
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCode, ChannelID = Channel }, out resultCode);
                            responseCode1 = resultCode.ErrorCode;
                        }
                           
                    }
                }

                if (!string.IsNullOrEmpty(_excludedPredefinedPlansIds))
                {
                    List<int> excludedPredefinedPlansIds = _excludedPredefinedPlansIds.Split(',').Select(p => int.Parse(p)).ToList();
                    if (excludedPredefinedPlansIds.Count > 0)
                    {
                        PredefinedPlanService = PredefinedPlanService.Where(p => !excludedPredefinedPlansIds.Contains(p.Id)).ToList();
                    }
                }
                //if (!string.IsNullOrEmpty(zonesIds))
                //{

                //    List<int> zonesIds_Int = zonesIds.Split(',').Select(p => int.Parse(p)).ToList();


                //    if (zonesIds_Int.Count > 0)
                //    {


                //        foreach (int zonesId_int in zonesIds_Int)
                //        {
                //             List<Service> CurrentServices = PredefinedPlanService.SelectMany(x => x.ServiceList).ToList();
                //             List<Service> ServicesZonesIds = CurrentServices.Where(p => p.ZoneIds.Contains(zonesId_int)).ToList();
                //             if(ServicesZonesIds != null && ServicesZonesIds.Count > 0)
                //             PredefinedPlanService2.AddRange (PredefinedPlanService.Where(x => x.ServiceList == ServicesZonesIds).ToList());

                //        }

                //        if (PredefinedPlanService2 != null && PredefinedPlanService2.Count > 0)

                //        { PredefinedPlanService = PredefinedPlanService2.GroupBy(x => x.Id).Select(y => y.First()).ToList(); }
                //        //else
                //        //{
                //        //    responseCode1 = "100";
                //        //}

                //    }
                //}
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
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
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.Name,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.Unit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                                PlanID = (int)plan.Id,
                                ChargingType= Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), plan.ChargingType)

                            });

                        }
                        getPreDefinedBundlesResponse.PreDefinedBundle.Add(
                        new PreDefinedBundle()
                        {
                            IsPopular = service.IsPopular,
                            DiscountedPrice = service.PlanPrice.NetCost,
                            DiscountPercentage = service.PlanPrice.DiscountPercent,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            Validity = service.Validity.Year == 9999 ? "N/A" : service.Validity.ToString(),
                            OriginalPrice = service.PlanPrice.TotalCost,
                            DiscountValue = service.PlanPrice.DiscountAmount,
                            DiscountedPriceVATExc = service.PlanPrice.NetCostVATExc,
                            OriginalPriceVATExc = service.PlanPrice.TotalCostVATExc,
                            VATPercentage = service.PlanPrice.VATPercentage,
                            Plan = plans
                            


                        });
                    }
                    getPreDefinedBundlesResponse.ProductCode = productCode;
                }


                return getPreDefinedBundlesResponse;
            }
        }


    }
}

