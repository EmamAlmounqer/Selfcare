using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.Boosters;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using VMSA.Common.ErrorHandling;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.BoostersV2
{
    public class Booster
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int[] UpSellingBoosterIds = Array.ConvertAll(ConfigurationManager.AppSettings.Get("UpSellingBoosterIds").Split(','), int.Parse).ToArray();
        /// <summary>
        /// Get Boosters
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<PurchasablePlan> GetBoosters(string MSISDN, string serviceType, out int code)
        {
            List<PurchasablePlan> listpurchasableplan = new List<PurchasablePlan>();
            PurchasablePlan purchasablePlanObj = new PurchasablePlan();
            List<PlanServices.Service> Service = new List<PlanServices.Service>();
            PlanServices.ResultCode resultCode;
            PlanServices.eServiceType Type;
            bool IsSocial = false;
            if (string.IsNullOrEmpty(MSISDN))
            {
                MSISDN = string.Empty;
            }
            else
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            }
            using (WSCEntities db = new WSCEntities())
            {
                if (Convert.ToInt32(serviceType) == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                {
                    Type = PlanServices.eServiceType.DATA;
                    IsSocial = true;
                }
                else
                {
                    Type = (PlanServices.eServiceType)Convert.ToInt32(serviceType);
                }
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.GetBoosters(MSISDN, Type, out Service);
                }
                if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                {
                    foreach (var item in Service.Where(p => p.IsSocial == IsSocial))
                    {
                        SizeType sizetype = ConverterByUnit(item.MeasurementUnit, item.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = item.Id,
                            Name = item.ServiceNameEn,
                            Price = (float)item.Cost,
                            Type = item.IsSocial ? plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name : ((int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()),
                            Unit = sizetype.Type,
                            Validity = item.DurationInDays.ToString(),
                            Value = sizetype.Size

                        };
                        listpurchasableplan.Add(purchasablePlanObj);

                    }
                    code = 0;
                    return listpurchasableplan;

                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetBoosters", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    code = -1;
                    return listpurchasableplan;
                }

            }
        }
        /// <summary>
        /// GetBoosterByID
        /// </summary>
        /// <param name="planIds">list of plan IDs separated by commas</param>
        /// <returns></returns>
        public List<PurchasablePlan> GetBoosterByIDs(string planIds, out ResponseCode response)
        {
            List<PurchasablePlan> listpurchasableplan = new List<PurchasablePlan>();
            PurchasablePlan purchasablePlanObj = new PurchasablePlan();
            List<PlanServices.Service> Service = null;
            PlanServices.ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                List<int> listPlanIDs = planIds.ToIntegerList();
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.GetBoostersById(string.Empty, listPlanIDs, out Service);
                }
                if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                {
                    foreach (var item in Service)
                    {
                        SizeType sizetype = ConverterByUnit(item.MeasurementUnit, item.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = item.Id,
                            Name = item.ServiceNameEn,
                            Price = (float)item.Cost,
                            Type = item.IsSocial ? plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name : ((int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()),
                            Unit = sizetype.Type,
                            Validity = item.DurationInDays.ToString(),
                            Value = sizetype.Size

                        };
                        listpurchasableplan.Add(purchasablePlanObj);

                    }
                    response = ResponseCode.Success;
                    return listpurchasableplan;
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetBoosterByIDs", "MSISDN=" + string.Empty + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    response = ResponseCode.FAILED;
                    return listpurchasableplan;
                }
            }
        }
        /// <summary>
        /// Get Recommended Booster
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public PurchasablePlan GetRecommendedBooster(string MSISDN,int regId, string serviceTypes, out int code)
        {
            PurchasablePlan purchasablePlanObj = null;
            PlanServices.Service Service = new PlanServices.Service();
            PlanServices.ResultCode resultCode;
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    code = -3;
                    return purchasablePlanObj;
                }

                PlanServices.eServiceType Type = (PlanServices.eServiceType)Convert.ToInt32(serviceTypes);
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.GetRecommendedBooster(MSISDN, Type, out Service);
                }

                if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                {
                    if (Service != null)
                    {
                        SizeType sizetype = ConverterByUnit(Service.MeasurementUnit, Service.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = Service.Id,
                            Name = Service.ServiceNameEn,
                            Price = (float)Service.Cost,
                            Type = Service.IsSocial ? plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name : (int)Service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)Service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)Service.ServiceType).Name.ToString() : Service.ServiceType.ToString(),
                            Unit = sizetype.Type,
                            Validity = Service.DurationInDays.ToString(),
                            Value = sizetype.Size

                        };
                        if ((int)Service.ServiceType == (int)Core.Utilites.PlanType.DATA && Service.IsSocial)
                        {
                            purchasablePlanObj.Type = plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name;
                        }

                    }
                    code = 0;
                    return purchasablePlanObj;
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetRecommendedBooster", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    code = -1;
                    return purchasablePlanObj;
                }
            }

        }
        /// <summary>
        /// Subscribe Booster
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="planID"></param>
        /// <param name="regId"></param>
        /// <param name="email"></param>
        /// <param name="result"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<PaymentMethod> SubscribeBooster(string MSISDN, string planID, int regId, string email, out PlanServices.ResultCode result, out int code)
        {
            PlanServices.ResultCode resultCode = new PlanServices.ResultCode();

            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj=new List<PaymentMethod>();
            SubscribtionData subscribtionDetails = null;
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    result = resultCode;
                    code = -6;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
                    {
                        code = -7;
                        result = resultCode;
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("SubscribeBooster-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                    code = -8;
                    result = resultCode;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);
                if (usercrdit != null)
                {
                    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                    {
                        resultCode = Client.DirectSubscribeToServices(MSISDN, planID.ToIntegerList(), usercrdit.CreditID, PlanServices.eLanguage.English, out CrditCard, out Balance);
                        if (resultCode.ErrorCode == "000")
                        {
                            db.BoostersHistory.Add(new BoostersHistory { BoostersID = planID, DateTime = DateTime.Now, RegId = regId });
                            db.SaveChanges();
                            code = 0;
                            result = resultCode;
                            return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                        }
                        else
                        {
                            code = 0;
                            result = resultCode;
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                            return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                        }
                    }
                }
                else
                {
                    result = resultCode;
                    code = 5;//Saved credit card not found.
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }
            }
        }
        /// <summary>
        /// Service Types Low Balance Levels
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<ServiceTypesLowBalanceLevels> ServiceTypesLowBalanceLevels(string MSISDN,int regId, out int code)
        {
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<ServiceTypesLowBalanceLevels> listServiceTypesLowBalanceLevels = new List<DataContract.Boosters.ServiceTypesLowBalanceLevels>();
            ServiceTypesLowBalanceLevels ServiceTypesLowBalanceLevelsobj = new DataContract.Boosters.ServiceTypesLowBalanceLevels();
            List<PlanServices.LowBalanceService> lowBalanceService = new List<PlanServices.LowBalanceService>();
            PlanServices.ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    code = -3;
                    return listServiceTypesLowBalanceLevels;
                }
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.GetLowBalanceFlags(MSISDN, out lowBalanceService);

                    List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                    if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        foreach (var item in lowBalanceService)
                        {
                            ServiceTypesLowBalanceLevelsobj = new DataContract.Boosters.ServiceTypesLowBalanceLevels()
                            {
                                LowBalanceReached = item.LowBalanceReached,
                                ServiceType = (int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()
                            };
                            //if ((int)item.ServiceType == (int)Core.Utilites.PlanType.DATA && item.IsSocial)
                            //{
                            //    ServiceTypesLowBalanceLevelsobj.ServiceType = plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name;
                            //}
                            listServiceTypesLowBalanceLevels.Add(ServiceTypesLowBalanceLevelsobj);
                        }
                        code = 0;
                        return listServiceTypesLowBalanceLevels;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ServiceTypesLowBalanceLevels", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        code = -1;
                        return listServiceTypesLowBalanceLevels;
                    }
                }
            }

        }
        /// <summary>
        /// Get up-selling booster
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public PurchasablePlan GetUpSellingBooster(string MSISDN, out int code)
        {
            PurchasablePlan plan = null;
            List<PlanServices.Service> Service = new List<PlanServices.Service>();
            PlanServices.ResultCode resultCode;
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.GetBoostersById(MSISDN, UpSellingBoosterIds.ToList(), out Service);
                }
                if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                {
                    PlanServices.Service service = Service.FirstOrDefault(p => UpSellingBoosterIds.Contains(p.Id));
                    if (service != null)
                    {
                        SizeType sizetype = ConverterByUnit(service.MeasurementUnit, service.InitialValue);
                        plan = new PurchasablePlan()
                        {
                            ID = service.Id,
                            Name = service.ServiceNameEn,
                            Price = (float)service.Cost,
                            Type = service.IsSocial ? plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name : ((int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString()),
                            Unit = sizetype.Type,
                            Validity = service.DurationInDays.ToString(),
                            Value = sizetype.Size
                        };
                    }
                    code = 0;
                    return plan;
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetBoosters", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    code = -1;
                    return plan;
                }
            }
        }
        /// <summary>
        /// Converter By Unit return (Type,Size)
        /// </summary>         
        /// <param name="unit"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        private SizeType ConverterByUnit(PlanServices.eMeasurementUnit unit, double size)
        {
            SizeType data = new SizeType() { Type = "MB", Size = 0 };

            if (unit == PlanServices.eMeasurementUnit.MilliSeconds)
            {
                data.Size = size; //Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(size).TotalSeconds));
                data.Type = "milliseconds";
                return data;
            }
            else if (unit == PlanServices.eMeasurementUnit.SMSs)
            {
                data.Size = size;
                data.Type = "sms";
                return data;
            }
            else if (unit == PlanServices.eMeasurementUnit.BYTES)
            {

                data.Size = size;// Convert.ToDouble(String.Format("{0:000.00}", size / 1048576.0));
                data.Type = "bytes";
                return data;
            }
            return new SizeType();
        }
    }
}
