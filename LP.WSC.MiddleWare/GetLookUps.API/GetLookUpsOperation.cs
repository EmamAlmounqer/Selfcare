using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetLookUps;

namespace LP.WSC.Micro.GetLookUps.API 
{
    public class GetLookUpsOperation : OperationBase
    {
        public GetCountryResponse GetCountry()
        {
            GetCountryResponse GetCountryResponseobj = new GetCountryResponse();
            bool Result;
            GetLookUps GetLookUpsobj = new GetLookUps();
            GetCountryResponseobj.Country = GetLookUpsobj.GetCountry(out Result);
            if (Result)
            {
                GetCountryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return GetCountryResponseobj;
            }
            else
            {
                GetCountryResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return GetCountryResponseobj;
            }
        }

        public GetChangeNumberFeesResponse GetChangeNumberFees()
        {
            GetChangeNumberFeesResponse GetChangeNumberFeesResponseobj = new GetChangeNumberFeesResponse();
            bool Result;
            GetLookUps GetLookUpsobj = new GetLookUps();
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {

                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                GetChangeNumberFeesResponseobj.ChangeNumberFees = GetLookUpsobj.GetChangeNumberFees(regId, out Result);

                if (Result)
                {
                    GetChangeNumberFeesResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return GetChangeNumberFeesResponseobj;
                }
                else
                {
                    GetChangeNumberFeesResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return GetChangeNumberFeesResponseobj;
                }
            }
            else
            {
                GetChangeNumberFeesResponseobj.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return GetChangeNumberFeesResponseobj;
            }
        }

        public GetdeliveryCancellationFeesResponse GetDeliveryCancellationFees()
        {
            GetdeliveryCancellationFeesResponse GetdeliveryCancellationFeesResponseobj = new GetdeliveryCancellationFeesResponse();
            bool Result;
            GetLookUps GetLookUpsobj = new GetLookUps();
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {

                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                GetdeliveryCancellationFeesResponseobj.deliveryCancellationFee = GetLookUpsobj.GetDeliveryCancellationFees(regId, out Result);

                if (Result)
                {
                    GetdeliveryCancellationFeesResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return GetdeliveryCancellationFeesResponseobj;
                }
                else
                {
                    GetdeliveryCancellationFeesResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return GetdeliveryCancellationFeesResponseobj;
                }

            }
            else
            {
                GetdeliveryCancellationFeesResponseobj.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return GetdeliveryCancellationFeesResponseobj;
            }
        }

        public GetCurrentDateTimeResponse GetCurrentDateTime()
        {
            GetCurrentDateTimeResponse GetdeliveryCancellationFeesResponseobj = null;
            GetLookUps GetLookUpsobj = new GetLookUps();
            GetdeliveryCancellationFeesResponseobj = GetLookUpsobj.GetCurrentDateTime();
            GetdeliveryCancellationFeesResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return GetdeliveryCancellationFeesResponseobj;
        }

        public GetzonesResponse GetZones( string zoneIds)
        {
            bool Result;
            GetzonesResponse GetZonesResponseobj = new GetzonesResponse();
            GetLookUps GetLookUpsobj = new GetLookUps();
            GetZonesResponseobj.Zones = GetLookUpsobj.GetZones(zoneIds, out Result);

            if (Result)
            {
                GetZonesResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return GetZonesResponseobj;
            }
            else
            {
                GetZonesResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return GetZonesResponseobj;
            }

        }
    }
}