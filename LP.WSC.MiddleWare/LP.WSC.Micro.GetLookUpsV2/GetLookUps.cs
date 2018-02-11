using LP.WSC.Core.POPlanServices;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetLookUps;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.GetLookUpsV2
{
    public class GetLookUps
    {
        private static int eventiddeliverycancelfee = Convert.ToInt32(ConfigurationManager.AppSettings["NobillEventNumber_DeliveryCancelFee"]);
        private static int eventidnumberchangefee = Convert.ToInt32(ConfigurationManager.AppSettings["NobillEventId_NumberChangeFee"]);
        private static int NumberOfCancelDeliveryWithoutFee = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberOfCancelDeliveryWithoutFee"] ?? "5");
        private static int NumberOfChangeNumberWithoutFee = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberOfChangeNumberWithoutFee"] ?? "10");
        public List<GetCountry> GetCountry(string lang, out bool Result)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var Country = db.Countries.ToList();
                GetCountry result = new GetCountry();
                List<GetCountry> Countrydata = new List<GetCountry>();
                if (lang == "ar")
                {
                    foreach (var item in Country)
                    {
                        result = new GetCountry()
                        {
                            CountryCode = "+" + item.CountryCode,
                            CountryName = item.ArabicDescription,
                            ISO_2Code = item.ISO_2,
                            ISO_3Code = item.ISO_3
                        };
                        Countrydata.Add(result);
                    }
                }
                else
                {
                    foreach (var item in Country)
                    {
                        result = new GetCountry()
                        {
                            CountryCode = "+" + item.CountryCode,
                            CountryName = item.EnglishDescription,
                            ISO_2Code = item.ISO_2,
                            ISO_3Code = item.ISO_3

                        };
                        Countrydata.Add(result);
                    }

                }
                Result = true;
                return Countrydata;
            }
        }

        public string GetChangeNumberFees(int regID, out bool Result)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int ChangeNumberLog = db.ChangeNumberLog.Where(x => x.RegId == regID).Count();
                if (ChangeNumberLog > NumberOfChangeNumberWithoutFee)
                {
                    Result = true;
                    return GetEventPaymentDetails(eventidnumberchangefee);
                }
                else
                {
                    Result = true;
                    return "0";
                }
            }
        }

        public string GetDeliveryCancellationFees(int regID, out bool Result)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int deliveryrequest = db.DeliveryRequest.Where(x => x.CustomerCancelationTime != null && x.RegID == regID && x.RequestStatus == 4 && (x.CustomerCancelationReason != "SimActivated" || x.CustomerCancelationReason != "exception occurred" || x.CustomerCancelationReason != "NotOperatingInThisArea" || x.CustomerCancelationReason != "CanNotGetETA" || x.CustomerCancelationReason != "CouriersWillTakesAlongTime" || x.CustomerCancelationReason != "CouriersIsDisabled" || x.CustomerCancelationReason != "NoAvaiableCars")).Count();
                if (deliveryrequest >= NumberOfCancelDeliveryWithoutFee)
                {
                    Result = true;
                    return GetEventPaymentDetails(eventiddeliverycancelfee);
                }
                else
                {
                    Result = true;
                    return "0";
                }
            }
        }

        public GetCurrentDateTimeResponse GetCurrentDateTime()
        {
            return new GetCurrentDateTimeResponse() { LocalDateTime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now), UTCDateTime = String.Format("{0:dd-MM-yyyy HH:mm:ss}", DateTime.Now.ToUniversalTime()) };
        }

        private string GetEventPaymentDetails(int eventId)
        {
            ResultCode resultCode;
            using (POPlanServices client = new POPlanServices())
            {
                EventCharging eventCharging = client.GetEventChargingDetails(eventId, out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    if (eventCharging != null && eventCharging.Price > 0)
                    {
                        return eventCharging.Price.ToString();
                    }
                    else
                    {
                        return "0";
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetLookUps-GetEventPaymentDetails", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message);
                    return "0";
                }
            }
        }
    }
}

                

  
