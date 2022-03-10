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
using LP.WSC.Core.General;

namespace LP.WSC.Micro.Boosters
{
    public class Booster
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        /// <summary>
        /// Get Boosters
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<PurchasablePlan> GetBoosters(string MSISDN, string serviceType, out ResponseCode code)
        {
            List<PurchasablePlan> listpurchasableplan = new List<PurchasablePlan>();
            PurchasablePlan purchasablePlanObj = new PurchasablePlan();
            List<PlanServices.Service> Service = new List<PlanServices.Service>();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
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

                PlanServices.eServiceType Type = (PlanServices.eServiceType)Convert.ToInt32(serviceType);
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.GetBoosters(MSISDN, Type, out Service);
                }

                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    foreach (var item in Service)
                    {
                        SizeType sizetype = ConverterByUnit(item.MeasurementUnit, item.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = item.Id,
                            Name = item.ServiceNameEn,
                            Price = (float)item.Cost ,
                            Type = (int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString(),
                            Unit = sizetype.Type,
                            Validity = item.DurationInDays.ToString(),
                            Value = sizetype.Size

                        };
                        listpurchasableplan.Add(purchasablePlanObj);

                    }
                    code = ResponseCode.Success;
                    return listpurchasableplan;

                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetBoosters", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    code = ResponseCode.FAILED;
                    return listpurchasableplan;
                }

            }

        }
        /// <summary>
        /// Get Recommended Booster
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public PurchasablePlan GetRecommendedBooster(string MSISDN, string serviceTypes, out int code)
        {
            PurchasablePlan purchasablePlanObj = null;
            PlanServices.Service Service = new PlanServices.Service();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                PlanServices.eServiceType Type = (PlanServices.eServiceType)Convert.ToInt32(serviceTypes);
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                {
                    resultCode = Client.GetRecommendedBooster(MSISDN, Type, out Service);
                }

                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    if (Service != null)
                    {
                        SizeType sizetype = ConverterByUnit(Service.MeasurementUnit, Service.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = Service.Id,
                            Name = Service.ServiceNameEn,
                            Price = (int)Service.Cost,
                            Type = (int)Service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)Service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)Service.ServiceType).Name.ToString() : Service.ServiceType.ToString(),
                            Unit = sizetype.Type,
                            Validity = Service.DurationInDays.ToString(),
                            Value = sizetype.Size

                        };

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
        public List<PaymentMethod> SubscribeBooster(string MSISDN, string planID, int regId, string email, out ResultCode result, out int code)
        {
            ResultCode resultCode = new ResultCode();
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj;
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
        public List<ServiceTypesLowBalanceLevels> ServiceTypesLowBalanceLevels(string MSISDN, int regId, out int code)
        {
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            List<ServiceTypesLowBalanceLevels> listServiceTypesLowBalanceLevels = new List<DataContract.Boosters.ServiceTypesLowBalanceLevels>();
            ServiceTypesLowBalanceLevels ServiceTypesLowBalanceLevelsobj = new DataContract.Boosters.ServiceTypesLowBalanceLevels();
            List<PlanServices.LowBalanceService> lowBalanceService = new List<PlanServices.LowBalanceService>();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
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
                }
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    foreach (var item in lowBalanceService)
                    {
                        ServiceTypesLowBalanceLevelsobj = new DataContract.Boosters.ServiceTypesLowBalanceLevels()
                        {
                            LowBalanceReached = item.LowBalanceReached,
                            ServiceType = (int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()
                        };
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
                data.Size = Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(size).TotalSeconds));
                data.Type = "sec";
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

                data.Size = Convert.ToDouble(String.Format("{0:000.00}", size / 1048576.0));
                data.Type = "MB";
                return data;
            }
            return new SizeType();
        }
    }
}