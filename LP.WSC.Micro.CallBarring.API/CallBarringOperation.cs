using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.CallBarring;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.POPlanServices;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using System.Diagnostics;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.CallBarring.API
{
    public class CallBarringOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private int DefaultProduct = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DefaultProduct") ?? "1");


        public GetServicesResponse GetServices(string MSISDN)
        {
            GetServicesResponse Result = new GetServicesResponse();
            try
            {


                int regId = 0;
                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    }
                    catch
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                        return Result;
                    }

                    if (!string.IsNullOrEmpty(MSISDN))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }

                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                    && x.BookedNumber == MSISDN
                                                                                    && x.ReservationStatus == (int)ReservationType.commit);
                    if (number == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                        return Result;
                    }
                }

                List<Service> AvailableService = null;
                using (POPlanServices client = new POPlanServices())
                {
                    ResultCode resultCode;

                    AvailableService = client.GetServices(new ServiceRequest
                    {
                        ChannelID = 0,
                        IncludeDisabledServices = false,
                        IncludeOptionalServices = false,
                        MSISDN = MSISDN,
                        PackageTypeID = 0,
                        PackageTypeIDs = null,
                        ProductCode = client.GetProductCodeByMSISDN(regId, MSISDN),
                        Promotion = null,
                        ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle, eServiceChargingType.StandaloneRenewable },
                        ServiceIds = null,
                        ServiceTypes = new List<int>() { (int)eServiceType.CallBarring }
                    }, out resultCode);
                }

                using (WSCEntities db = new WSCEntities())
                {
                    List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                    Result.Services = new List<PurchasablePlan>();

                    foreach (var item in AvailableService)
                    {
                        double orignalSize = 0;
                        string orignalUnit = string.Empty;
                        if ((int)item.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                        {
                            orignalSize = GetSizeType(item.InitialValue).Size;
                            orignalUnit = GetSizeType(item.InitialValue).Type;
                        }

                        Result.Services.Add(new PurchasablePlan()
                        {
                            Price = (float)item.Cost,
                            Validity = item.DurationInDays.ToString(),
                            ID = item.Id,
                            SubscriptionID = 0,
                            PriceVATExc = item.CostVATExc,
                            VATPercentage = item.VATPercentage,
                            ChargingType = Enum.GetName(typeof(eServiceChargingType), item.ChargingType),
                            ResetDate = null,
                            ZoneID = item.ZoneId ?? 0,
                            ZoneIDs = item.ZoneIds,
                            CountryCode = item.CountryCode,
                            PausedRenewal = false,
                            canBoost = false,
                            Commitment = 1,
                            ServiceStatus = null,
                            PromotionDuration = 0.0,
                            promotionDuration = 0.0,
                            PromotionExpiryDate = null,
                            PromotionCode = null,
                            Name = item.Name,
                            Type = ((int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()),
                            Value = string.IsNullOrEmpty(orignalUnit) ? item.InitialValue : orignalSize,
                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(item.Unit) : orignalUnit,
                            IsChangeBase = false
                        });
                    }
                }

                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;


                var param = new Dictionary<string, object>();
                param.Add("MSISDN", MSISDN);
                Audit audit = new Audit(param, () => Result);
                audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                return Result;
            }
        }

        public CurrentResponse Current(string MSISDN)
        {
            CurrentResponse Result = new CurrentResponse();
            Booked_Numbers number = new Booked_Numbers();
            try
            {
                int regId = 0;
                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    }
                    catch
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                        return Result;
                    }

                    if (!string.IsNullOrEmpty(MSISDN))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }

                    number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                    && x.BookedNumber == MSISDN
                                                                                    && x.ReservationStatus == (int)ReservationType.commit);
                    if (number == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                        return Result;
                    }
                }

                ResultCode result;
                using (POPlanServices client = new POPlanServices())
                {
                    CustomerSubscriptionInfo customerSubscriptionInfo = client.GetCustomerSubscriptionInfo(MSISDN, out result);
                    var services = customerSubscriptionInfo.CustomerServices.Where(x => x.ServiceType == eServiceType.CallBarring);

                    BarringGroupsDTO barringGroupsDTO;
                    NobillCustomerDetails.CallBarringList(MSISDN, getCsName(MSISDN, regId), out barringGroupsDTO);

                    List<string> blockedCountriesList = new List<string>();
                    List<string> blockedNumbersList = new List<string>();


                    if (barringGroupsDTO.Countries != null)
                    {
                        List<Core.ExternalProductAPIs.Country> CountriesWithOperators = null;

                        ResultCode resultCode;
                        CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM,int.Parse(number.ProductCode), out resultCode);

                        foreach (var item in CountriesWithOperators)
                        {
                            Debug.WriteLine(item.DialCode + "   " + item.CountryCodeISO3);
                        }

                        string CountryISO3 = string.Empty;
                        foreach (var item in barringGroupsDTO.Countries)
                        {
                            CountryISO3 = CountriesWithOperators.FirstOrDefault(x => x.DialCode == item.Code).CountryCodeISO3;
                            blockedCountriesList.Add(CountryISO3);
                        }

                        //using (ContentManagementEntities db = new ContentManagementEntities())
                        //{
                        //    List<CountryList> CountryLists = db.CountryLists.ToList();
                        //    string CountryISO3 = string.Empty;

                        //    foreach (var item2 in blockedCountries)
                        //    {
                        //        CountryISO3 = CountryLists.SingleOrDefault(x => x.CountryCode == item2.Code).CountryISO3;
                        //        blockedCountriesList.Add(CountryISO3);
                        //    }
                        //}
                    }

                    if (barringGroupsDTO.Numbers != null)
                    {
                        foreach (var item in barringGroupsDTO.Numbers)
                        {
                            blockedNumbersList.Add(item);
                        }
                    }

                    Result.Services = new List<PurchasablePlan>();
                    Result.Countries = new List<string>();
                    Result.Numbers = new List<string>();

                    foreach (var item in services)
                    {
                        double orignalSize = 0;
                        string orignalUnit = string.Empty;
                        if ((int)item.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                        {
                            orignalSize = GetSizeType(item.InitialBalance).Size;
                            orignalUnit = GetSizeType(item.InitialBalance).Type;
                        }

                        Result.Services.Add(new PurchasablePlan()
                        {
                            Price = (float)item.ServiceCost,
                            Validity = item.DurationInDays.ToString(),
                            ID = item.CurrentServiceID,
                            SubscriptionID = item.SubscriptionId,
                            PriceVATExc = item.ServiceCostVATExc,
                            VATPercentage = item.VATPercentage,
                            ChargingType = Enum.GetName(typeof(eServiceChargingType), item.ServiceChargingType),
                            ResetDate = null,
                            ZoneID = item.ZoneID ?? 0,
                            ZoneIDs = item.ZoneIds,
                            CountryCode = item.CountryCode,
                            PausedRenewal = item.PausedRenewal,
                            canBoost = false,
                            Commitment = 1,
                            ServiceStatus = item.ServiceStatus.ToString(),
                            PromotionDuration = 0.0,
                            promotionDuration = 0.0,
                            PromotionExpiryDate = null,
                            PromotionCode = null,
                            Name = item.ServiceNameEn,
                            Type = item.ServiceType.ToString(),
                            Value = string.IsNullOrEmpty(orignalUnit) ? item.InitialBalance : orignalSize,
                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(item.MeasurementUnit) : orignalUnit,
                            IsChangeBase = false,
                            ExpiryDate = item.ExpiresOn.ToWSCFormat()
                        });
                    }

                    Result.Countries = blockedCountriesList;
                    Result.Numbers = blockedNumbersList;
                }

                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;


                var param = new Dictionary<string, object>();
                param.Add("MSISDN", MSISDN);
                Audit audit = new Audit(param, () => Result);
                audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                return Result;
            }

        }

        public SubscriptionResponse SubscriptionPost(string MSISDN, int serviceId, string Numbers, string Countries)
        {

            SubscriptionResponse Result = new SubscriptionResponse();
            Booked_Numbers number = new Booked_Numbers();
            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }

                number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }
            }

            //// test block
            //BarringGroupsDTO barringGroupsDTO = new BarringGroupsDTO();
            //NobillCustomerDetails.CallBarringList(MSISDN, getCsName(MSISDN, regId), out barringGroupsDTO);
            //////////////////////////////////////////////


            ResultCode result = new ResultCode();
            using (POPlanServices client = new POPlanServices())
            {
                client.Subscribe(new SubscribeRequest
                {
                    ProcessAction = eProcessAction.DirectSubscribe,
                    CustomerInfo = new SRECustomerInfo { CardId = 0, MSISDN = MSISDN, ProductCode = client.GetProductCodeByMSISDN(regId, MSISDN) },
                    ServiceIds = new List<int> { serviceId }
                },
                    out result);
            }

            if (result.ErrorCode != "000")
            {
                Result.Response.Code = Convert.ToInt16(result.ErrorCode);
                Result.Response.IsSuccess = false;
                Result.Response.ErrorMessage = result.Message;
                Result.Response.SuccessMessage = null;
                return Result;
            }


            if (!string.IsNullOrEmpty(Countries))
            {
                //using (ContentManagementEntities db = new ContentManagementEntities())
                //{
                //    List<CountryList> CountryLists = db.CountryLists.ToList();
                //    string CountryCode = string.Empty;

                //    string[] countriesList = Countries.Split(',');
                //    foreach (var item in countriesList)
                //    {
                //        CountryCode = CountryLists.SingleOrDefault(x => x.CountryISO3 == item).CountryCode;
                //        NobillCustomerDetails.BlockCountry(MSISDN, CountryCode);
                //    }
                //}

                List<Core.ExternalProductAPIs.Country> CountriesWithOperators = null;
                using (POPlanServices client = new POPlanServices())
                {
                    ResultCode resultCode;
                    CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM,int.Parse(number.ProductCode), out resultCode);
                }
                string[] countriesList = Countries.Split(',');
                string CountryCode = string.Empty;
                foreach (var item in countriesList)
                {
                    CountryCode = CountriesWithOperators.FirstOrDefault(x => x.CountryCodeISO3 == item).DialCode;
                    NobillCustomerDetails.CallBarring(MSISDN, getCsName(MSISDN, regId), BarringType.Country, CountryCode);
                }
            }

            if (!string.IsNullOrEmpty(Numbers))
            {
                string[] numbersList = Numbers.Split(',');
                foreach (var item in numbersList)
                {
                    NobillCustomerDetails.CallBarring(MSISDN, getCsName(MSISDN, regId), BarringType.Number, item);
                }
            }


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public SubscriptionResponse SubscriptionPut(string MSISDN, int serviceId, string Numbers, string Countries)
        {
            SubscriptionResponse Result = new SubscriptionResponse();

            using (WSCEntities db = new WSCEntities())
            {
                int regId = 0;
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }
            }


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public SubscriptionResponse SubscriptionPatch(string MSISDN, int serviceId, string action, string Numbers, string Countries)
        {
            SubscriptionResponse Result = new SubscriptionResponse();
            Booked_Numbers number = new Booked_Numbers();
            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }

                number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }
            }

            if (!string.IsNullOrEmpty(Countries))
            {
                List<Core.ExternalProductAPIs.Country> CountriesWithOperators = null;
                using (POPlanServices client = new POPlanServices())
                {
                    ResultCode resultCode;
                    CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM,int.Parse(number.ProductCode), out resultCode);
                }
                string[] countriesList = Countries.Split(',');
                string CountryCode = string.Empty;
                foreach (var item in countriesList)
                {
                    CountryCode = CountriesWithOperators.FirstOrDefault(x => x.CountryCodeISO3 == item).DialCode;
                    if (action.ToUpper() == "ADD")
                    {
                        NobillCustomerDetails.CallBarring(MSISDN, getCsName(MSISDN, regId), BarringType.Country, CountryCode);
                    }
                    else if (action.ToUpper() == "REMOVE")
                    {
                        NobillCustomerDetails.CallUnBarring(MSISDN, getCsName(MSISDN, regId), BarringType.Country, CountryCode);
                    }
                }

            }
            //using (ContentManagementEntities db = new ContentManagementEntities())
            //{
            //    List<CountryList> CountryLists = db.CountryLists.ToList();
            //    string CountryCode = string.Empty;

            //    string[] countriesList = Countries.Split(',');
            //    foreach (var item in countriesList)
            //    {
            //        CountryCode = CountryLists.SingleOrDefault(x => x.CountryISO3 == item).CountryCode;

            //        if (action == "Add")
            //        {
            //            NobillCustomerDetails.BlockCountry(MSISDN, CountryCode);
            //        }
            //        else if (action == "Remove")
            //        {
            //            NobillCustomerDetails.UnblockCountry(MSISDN, CountryCode);
            //        }
            //    }
            //}



            if (!string.IsNullOrEmpty(Numbers))
            {
                string[] numbersList = Numbers.Split(',');
                foreach (var item in numbersList)
                {
                    if (action.ToUpper() == "ADD")
                    {
                        NobillCustomerDetails.CallBarring(MSISDN, getCsName(MSISDN, regId), BarringType.Number, item);
                    }
                    else if (action.ToUpper() == "REMOVE")
                    {
                        NobillCustomerDetails.CallUnBarring(MSISDN, getCsName(MSISDN, regId), BarringType.Number, item);
                    }
                }
            }


            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public SubscriptionResponse SubscriptionDelete(string MSISDN, int serviceId)
        {
            SubscriptionResponse Result = new SubscriptionResponse();
            using (WSCEntities db = new WSCEntities())
            {
                int regId = 0;
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }

                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId
                                                                                && x.BookedNumber == MSISDN
                                                                                && x.ReservationStatus == (int)ReservationType.commit);
                if (number == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    return Result;
                }
            }



            ResultCode result = new ResultCode();
            using (POPlanServices client = new POPlanServices())
            {
                //CustomerSubscriptionInfo customerSubscriptionInfo = client.GetCustomerSubscriptionInfo(MSISDN, out result);
                //var services = customerSubscriptionInfo.CustomerServices.FirstOrDefault(x => x.ServiceType == eServiceType.CallBarring && x.CurrentServiceID == serviceId);

                //if (services == null)
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.ServiceNotActive].Result;
                //    return Result;
                //}

                client.ManageSubscription(new ManageSubscriptionRequest()
                {
                    MSISDN = MSISDN,
                    SubscriptionAction = eSubscriptionAction.Pause,
                    SubscriptionID = serviceId
                }, out result);
            }

            if (result.ErrorCode != "000")
            {
                Result.Response.Code = Convert.ToInt16(result.ErrorCode);
                Result.Response.IsSuccess = false;
                Result.Response.ErrorMessage = result.Message;
                Result.Response.SuccessMessage = null;
                return Result;
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }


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

        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }

        private string getCsName(string MSISDN, int regId)
        {

            using (POPlanServices client = new POPlanServices())
            {
                ResultCode resultCode;

                List<Service> AvailableService = client.GetServices(new ServiceRequest
                {
                    ChannelID = 0,
                    IncludeDisabledServices = false,
                    IncludeOptionalServices = false,
                    MSISDN = MSISDN,
                    PackageTypeID = 0,
                    PackageTypeIDs = null,
                    ProductCode = client.GetProductCodeByMSISDN(regId, MSISDN),
                    Promotion = null,
                    ServiceChargingType = /*null,//*/ new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable },
                    ServiceIds = null,
                    ServiceTypes = new List<int>() { (int)eServiceType.CallBarring }
                }, out resultCode);

                return AvailableService.FirstOrDefault()?.CustomerServiceName??"";
            }


        }
    }
}