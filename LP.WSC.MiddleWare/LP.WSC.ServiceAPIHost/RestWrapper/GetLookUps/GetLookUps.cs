using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.GetLookUps;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetLookUps
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _GetLookUps : IGetLookUps
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetLookUps";

        private Service<LP.WSC.Micro.DataContract.GetLookUps.IGetLookUps> service;
        public _GetLookUps()
        {
            service = new Service<LP.WSC.Micro.DataContract.GetLookUps.IGetLookUps>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetChangeNumberFeesResponse GetChangeNumberFees()
        {
            GetChangeNumberFeesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetChangeNumberFees();
            });
            return returnData;
        }

        public GetCountryResponse GetCountry(string lang)
        {
            GetCountryResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCountry(lang);
            });
            return returnData; 
        }

        public GetdeliveryCancellationFeesResponse GetdeliveryCancellationFees()
        {
            GetdeliveryCancellationFeesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetDeliveryCancellationFees();
            });
            return returnData;
        }

        public GetCurrentDateTimeResponse GetCurrentDateTime()
        {
            GetCurrentDateTimeResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentDateTime();
            });
            return returnData;
        }

    }
}