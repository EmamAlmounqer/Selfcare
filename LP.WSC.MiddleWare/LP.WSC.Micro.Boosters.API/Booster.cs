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
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.Boosters.API
{
    public class Booster
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private List<int> UpSellingBoosterIds = ConfigurationManager.AppSettings.Get("UpSellingBoosterIds").ToIntegerList();
        /// <summary>
        /// Get Boosters
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public List<PurchasablePlan> GetBoosters(string MSISDN, string serviceType, int regId, out int code)
        {
            List<PurchasablePlan> listpurchasableplan = new List<PurchasablePlan>();
            PurchasablePlan purchasablePlanObj = new PurchasablePlan();
            List<Service> Service = new List<Service>();
            Core.POPlanServices.ResultCode resultCode;
            List<eServiceChargingType> eServiceChargingType = new List<Core.POPlanServices.eServiceChargingType> { Core.POPlanServices.eServiceChargingType.Booster };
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
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (POPlanServices Client = new POPlanServices())
                {
                    Service = Client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceTypes = serviceType.ToIntegerList(), ServiceChargingType = eServiceChargingType, ProductCode = Client.GetProductCodeByMSISDN(regId,MSISDN) }, out resultCode);
                }
                if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    foreach (var item in Service)
                    {
                        SizeType sizetype = ConverterByUnit(item.Unit, item.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = item.Id,
                            Name = item.Name,
                            Price = (float)item.Cost,
                            Type = ((int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()),
                            Unit = sizetype.Type,
                            Validity = item.DurationInDays.ToString(),
                            Value = sizetype.Size,
                            VATPercentage = item.VATPercentage,
                            PriceVATExc = item.CostVATExc,
                            PriceDetails = new List<PriceDetailsObj>()
                            {
                                new PriceDetailsObj()
                                {
                                    Type = "Plan|Carbon",
                                    Value = 150.00
                                },
                                new PriceDetailsObj()
                                {
                                    Type = "Carbon",
                                    Value = 2.00
                                }
                            }

                        };
                        listpurchasableplan.Add(purchasablePlanObj);

                    }
                }
                code = 0;
                return listpurchasableplan;
            }
        }
        /// <summary>
        /// GetBoosterByID
        /// </summary>
        /// <param name="planIds">list of plan IDs separated by commas</param>
        /// <returns></returns>
        public List<PurchasablePlan> GetBoosterByIDs(string planIds, int regId, out ResponseCode response)
        {
            List<PurchasablePlan> listpurchasableplan = new List<PurchasablePlan>();
            PurchasablePlan purchasablePlanObj = new PurchasablePlan();
            List<Service> Service = null;
            Core.POPlanServices.ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                List<int> listPlanIDs = planIds.ToIntegerList();
                using (POPlanServices Client = new POPlanServices())
                {
                    Service = Client.GetServices(new ServiceRequest { ServiceIds = planIds.ToIntegerList(), ProductCode = Client.GetProductCode(regId) }, out resultCode);
                }
                if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    foreach (var item in Service)
                    {
                        SizeType sizetype = ConverterByUnit(item.Unit, item.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = item.Id,
                            Name = item.Name,
                            Price = (float)item.Cost,
                            Type = ((int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()),
                            Unit = sizetype.Type,
                            Validity = item.DurationInDays.ToString(),
                            Value = sizetype.Size,
                            VATPercentage = item.VATPercentage,
                            PriceVATExc = item.CostVATExc,
                            PriceDetails = new List<PriceDetailsObj>()
                            {
                                new PriceDetailsObj()
                                {
                                    Type = "Plan|Carbon",
                                    Value = 150.00
                                },
                                new PriceDetailsObj()
                                {
                                    Type = "Carbon",
                                    Value = 2.00
                                }
                            }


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
        public PurchasablePlan GetRecommendedBooster(string MSISDN, int regId, string serviceTypes, out int code)
        {
            PurchasablePlan purchasablePlanObj = null;
            Service Service = new Service();
            Core.POPlanServices.ResultCode resultCode;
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

                eServiceType Type = (eServiceType)Convert.ToInt32(serviceTypes);
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (POPlanServices Client = new POPlanServices())
                {
                    Service = Client.GetRecommendedBooster(MSISDN, Type, out resultCode);
                }

                if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                {
                    if (Service != null)
                    {
                        SizeType sizetype = ConverterByUnit(Service.Unit, Service.InitialValue);
                        purchasablePlanObj = new PurchasablePlan()
                        {
                            ID = Service.Id,
                            Name = Service.Name,
                            Price = (float)Service.Cost,
                            Type = (int)Service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)Service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)Service.ServiceType).Name.ToString() : Service.ServiceType.ToString(),
                            Unit = sizetype.Type,
                            Validity = Service.DurationInDays.ToString(),
                            Value = sizetype.Size,
                            VATPercentage = Service.VATPercentage,
                            PriceVATExc = Service.CostVATExc,
                            PriceDetails = new List<PriceDetailsObj>()
                            {
                                new PriceDetailsObj()
                                {
                                    Type = "Plan|Carbon",
                                    Value = 150.00
                                },
                                new PriceDetailsObj()
                                {
                                    Type = "Carbon",
                                    Value = 2.00
                                }
                            }


                        };
                        if ((int)Service.ServiceType == (int)Core.Utilites.PlanType.DATA_SOCIAL)
                        {
                            purchasablePlanObj.Type = plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA).Name;
                        }

                    }
                    code = 0;
                    return purchasablePlanObj;
                }
                code = 0;
                return purchasablePlanObj;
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
        public List<PaymentMethod> SubscribeBooster(string MSISDN, string planID, int regId, string email, out Core.POPlanServices.ResultCode result, out int code)
        {
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj = new List<PaymentMethod>();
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

                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive /*&& x.PaymentType == 1*/);
                //if (usercrdit != null)
                //{
                using (POPlanServices Client = new POPlanServices())
                {
                    List<PaymentHistory> paymentHistory = Client.Subscribe(new SubscribeRequest { CustomerInfo = new SRECustomerInfo { Email = email, CardId = usercrdit?.CreditID ?? 0, MSISDN = MSISDN, ProductCode = Client.GetProductCodeByMSISDN(regId, MSISDN) }, ServiceIds = planID.ToIntegerList(), ProcessAction = eProcessAction.DirectSubscribe }, out resultCode);
                    foreach (var item in paymentHistory)
                    {
                        if (item.PaymentMethod == Core.POPlanServices.ePaymentMethod.CreditCard)
                        {
                            PaymentMethodobj.Add(new PaymentMethod() { Amount = Convert.ToDouble(item.PaidAmount), Name = "CrditCard" });
                        }
                        else if (item.PaymentMethod == Core.POPlanServices.ePaymentMethod.Wallet)
                        {
                            PaymentMethodobj.Add(new PaymentMethod() { Amount = Convert.ToDouble(item.PaidAmount), Name = "Balance" });
                        }
                    }
                    if (resultCode.ErrorCode == "000")
                    {
                        db.BoostersHistory.Add(new BoostersHistory { BoostersID = planID, DateTime = DateTime.Now, RegId = regId });
                        db.SaveChanges();
                        code = 0;
                        result = resultCode;
                        return PaymentMethodobj;
                    }
                    else
                    {
                        code = 0;
                        if (usercrdit == null && resultCode.ErrorCode == "015")
                            resultCode.ErrorCode = "086";
                        result = resultCode;
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
                //}
                //else
                //{
                //    result = resultCode;
                //    code = 5;//Saved credit card not found.
                //    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                //}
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
            List<LowBalanceService> lowBalanceService = new List<LowBalanceService>();
            Core.POPlanServices.ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    code = -3;
                    return listServiceTypesLowBalanceLevels;
                }
                using (POPlanServices Client = new POPlanServices())
                {
                    lowBalanceService = Client.GetLowBalanceFlags(MSISDN, out resultCode);

                    List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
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
        public PurchasablePlan GetUpSellingBooster(string MSISDN, int regId, out int code)
        {
            PurchasablePlan plan = null;
            List<Service> service = new List<Service>();
            Core.POPlanServices.ResultCode resultCode;
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (POPlanServices Client = new POPlanServices())
                {
                    service = Client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.Booster }, ProductCode = Client.GetProductCodeByMSISDN(regId,MSISDN) }, out resultCode);
                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {

                    foreach (var item in service.Where(p => p.Id == UpSellingBoosterIds[0]))
                    {
                        SizeType sizetype = ConverterByUnit(item.Unit, item.InitialValue);
                        plan = new PurchasablePlan()
                        {
                            ID = item.Id,
                            Name = item.Name,
                            Price = (int)item.Cost,
                            Type = ((int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()),
                            Unit = sizetype.Type,
                            Validity = item.DurationInDays.ToString(),
                            Value = sizetype.Size,
                            VATPercentage = item.VATPercentage,
                            PriceVATExc = item.CostVATExc,
                            PriceDetails = new List<PriceDetailsObj>()
                            {
                                new PriceDetailsObj()
                                {
                                    Type = "Plan|Carbon",
                                    Value = 150.00
                                },
                                new PriceDetailsObj()
                                {
                                    Type = "Carbon",
                                    Value = 2.00
                                }
                            }

                        };
                        break;
                    }

                }
                code = 0;
                return plan;
            }
        }
        /// <summary>
        /// Converter By Unit return (Type,Size)
        /// </summary>         
        /// <param name="unit"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        private SizeType ConverterByUnit(eMeasurementUnit unit, double size)
        {
            SizeType data = new SizeType() { Type = "MB", Size = 0 };

            if (unit == eMeasurementUnit.MilliSeconds)
            {
                data.Size = size; //Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(size).TotalSeconds));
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

                data.Size = size;// Convert.ToDouble(String.Format("{0:000.00}", size / 1048576.0));
                data.Type = "bytes";
                return data;
            }
            else if (unit == eMeasurementUnit.Minutes)
            {
                data.Size = size;
                data.Type = "minutes";
                return data;
            }
            else if (unit == eMeasurementUnit.Seconds)
            {
                data.Size = size;
                data.Type = "seconds";
                return data;
            }
            return new SizeType();
        }
    }
}