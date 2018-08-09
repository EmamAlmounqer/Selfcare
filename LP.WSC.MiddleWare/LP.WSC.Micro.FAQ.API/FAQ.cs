using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.FAQ;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;


namespace LP.WSC.Micro.FAQ.API
{
    public class FAQ
    {

        private string key_Province = System.Configuration.ConfigurationManager.AppSettings["key_Province"];
        private string URL_Province = System.Configuration.ConfigurationManager.AppSettings["URL_Province"];
        private string _CC_emailAddress = System.Configuration.ConfigurationManager.AppSettings["CC_EmailAddress"];
        private string _dubaiEmail = System.Configuration.ConfigurationManager.AppSettings["DXBEmail"];
        private string _abuDhabiEmail = System.Configuration.ConfigurationManager.AppSettings["AUHandAANEmail"];
        private string _northernEmiratesEmail = System.Configuration.ConfigurationManager.AppSettings["NorthernEmiratesEmail"];


        /// <summary>
        /// Create Trouble Ticket in CRM (v2 add neww param: appversion,devicemodel,deviceosversion)
        /// </summary>
        /// <param name="email"></param>
        /// <param name="deviceid"></param>
        /// <param name="description"></param>
        /// <param name="code"></param>
        /// <param name="appversion"></param>
        /// <param name="devicemodel"></param>
        /// <param name="deviceosversion"></param>
        /// <param name="resultcode"></param>
        /// <returns></returns>
        public bool CreateTroubleTicket(string email, string deviceid, string description, string code, string appversion, string devicemodel, string deviceosversion, out int resultcode)
        {
            bool result = false;
            if (!string.IsNullOrEmpty(deviceid))
            {
                LP.WSC.Core.CRMIntegration.CreateTroubleTicketResponse CreateTroubleTicke = new Core.CRMIntegration.CreateTroubleTicketResponse();
                CreateTroubleTicke = LP.WSC.Core.CRMIntegration.CRMWrapper.CreateTroubleTicket(new LP.WSC.Core.CRMIntegration.CreateTroubleTicketRequest() { code = code, description = description, deviceid = deviceid, emailid = email, appversion = appversion, devicemodel = devicemodel, deviceosversion = deviceosversion });
                if (CreateTroubleTicke.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    resultcode = 0;
                    result = true;
                    return result;
                }
                else
                {
                    resultcode = -2;
                    result = false;
                    return result;
                }
            }
            else
            {

                resultcode = -1;
                result = false;
                return result;
            }

        }

        /// <summary>
        /// ReportCoverageIssue
        /// </summary>
        /// <param name="email"></param>
        /// <param name="locationType"></param>
        /// <param name="problemDescription"></param>
        /// <param name="notes"></param>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <returns></returns>
        public bool ReportCoverageIssue(string email, string locationType, string problemDescription, string notes, double longitude, double latitude)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int? regId = null;
                Registration user = db.Registration.Where(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();
                if (user != null)
                {
                    regId = user.ID;
                }
                db.ReportCoverage.Add(new ReportCoverage() { Latitude = latitude.ToString(), LocationType = locationType, Longitude = longitude.ToString(), Notes = notes, ProblemDescription = problemDescription, RegId = regId });
                db.SaveChanges();

                int provinceId = GetProvinceID(latitude.ToString(), longitude.ToString());
                HttpClientContext.Add("BookedNumber", user.Booked_Numbers.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit).BookedNumber);
                HttpClientContext.Add("ReporterUserEmail", user.Email);
                HttpClientContext.Add("Location_Type", locationType);
                HttpClientContext.Add("ProblemDescription", problemDescription);
                HttpClientContext.Add("Longitude", longitude.ToString());
                HttpClientContext.Add("Latitude", latitude.ToString());
                HttpClientContext.Add("CC_EmailAddress", _CC_emailAddress); //CC

                if (provinceId == 1)//Dubai
                    HttpClientContext.Add("uniqueDeviceId", _dubaiEmail);
                else if (provinceId == 2)//Abu Dhabi
                    HttpClientContext.Add("uniqueDeviceId", _abuDhabiEmail);
                else if (provinceId != -1)//northern Emirates (Sharjah,Ras al Khaimah,Fujairah,Umm al Quwain,Ajman)
                    HttpClientContext.Add("uniqueDeviceId", _northernEmiratesEmail);
                return true;
            }
        }


        public int GetProvinceID(string lat, string lng)
        {
            ProvinceObject oProvinceObject = new ProvinceObject();
            var url = URL_Province + "latlng=" + lat + "," + lng + "&" + "key=" + key_Province;
            Task<string> response = Task.Run(async () =>
            {
                string msg = await GetRequest(url);
                return msg;
            });
            oProvinceObject = JsonConvert.DeserializeObject<ProvinceObject>(response.Result);
            if (oProvinceObject.status.ToUpper() == "OK")
            {
                string shortname = string.Empty;
                foreach (var item in oProvinceObject.results)
                {
                    var address_components = item.address_components.FirstOrDefault(z => z.types.Contains("administrative_area_level_1"));
                    if (address_components != null)
                        shortname = address_components.short_name;
                    break;
                }
                using (WSCEntities db = new WSCEntities())
                {
                    var Province_id = db.Province.FirstOrDefault(p => p.EnglishDescription.ToLower() == shortname.ToLower());
                    if (Province_id != null)
                    {
                        return Province_id.Id;
                    }
                }
            }
            return -1;
        }

        private async Task<string> GetRequest(string URL)
        {
            Uri geturi = new Uri(URL);
            HttpClient client = new HttpClient();
            HttpResponseMessage responseGet = await client.GetAsync(geturi);
            string response = await responseGet.Content.ReadAsStringAsync();
            return response;
        }
    }
}