using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using System.Configuration;


namespace LP.WSC.Micro.GetPreDefinedBundleV3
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
        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN, out string responseCode)
        {
            responseCode = "000";
            List<PlanServices.PredefinedPlan> PredefinedPlanService = null;
            GetPreDefinedBundlesResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesResponse();
            getPreDefinedBundlesResponse.GetPreDefinedBundle = new List<PreDefinedBundle>();
            List<PreDefinedPlan> plans = null;
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                PlanServices.ResultCode resultCode;

                using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                {
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        resultCode = client.GetAvailablePredefinedPlans(null, int.Parse(DiscountIdfreebalance), out PredefinedPlanService);
                        responseCode = resultCode.ErrorCode;
                    }
                    else
                    {
                        resultCode = client.GetAvailablePredefinedPlans(null, null, out PredefinedPlanService);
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
                if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                {
                    foreach (PlanServices.PredefinedPlan service in PredefinedPlanService)
                    {
                        plans = new List<PreDefinedPlan>();
                        foreach (PlanServices.Service plan in service.ServiceList)
                        {
                            double orignalSize = 0;
                            string orignalUnit = string.Empty;
                            if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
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
                                Name = plan.ServiceNameEn,
                                Type = plan.IsSocial? plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name: (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.MeasurementUnit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize,
                                PlanID= (int)plan.Id
                            });

                        }
                        getPreDefinedBundlesResponse.GetPreDefinedBundle.Add(
                        new PreDefinedBundle()
                        {
                            IsPopular = service.IsPopular,
                            DiscountedPrice = service.OriginalPrice - service.DiscountedPrice,
                            DiscountPercentage = service.DiscountPercentage,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            Validity = service.Validity.Year == 9999 ? "N/A" : service.Validity.ToString(),
                            OriginalPrice = service.OriginalPrice,
                            DiscountValue = service.DiscountedPrice,
                            Plan = plans
                        });
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPreDefinedBundles", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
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
            return Convert.ToInt64(milliseconds);//Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(milliseconds).TotalSeconds));
        }
        /// <summary>
        /// GetSizeType
        /// </summary>
        /// <param name="byteCount"></param>
        /// <returns></returns>
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            //string size = "0 Bytes";
            //size = String.Format("{0:000.00}", byteCount / 1048576.0) + " MB";
            //data.Size = Convert.ToDouble(String.Format("{0:000.00}", byteCount / 1048576.0));
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
        /// <summary>
        /// Unit Maping
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        private string UnitMaping(PlanServices.eMeasurementUnit unit)
        {
            if (unit == PlanServices.eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == PlanServices.eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit ==PlanServices.eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }

    }
}