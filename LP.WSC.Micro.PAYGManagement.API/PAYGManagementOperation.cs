using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.PAYGManagement;
using LP.WSC.Core.SessionsManagement;
using System;
using LP.WSC.DataAccess;
using System.Linq;
using LP.WSC.NobillCommunicator;
using System.Configuration;
using LP.WSC.Core.eNETIntegration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using System.Reflection.Emit;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.PAYGManagement.API
{
    public class PAYGManagementOperation : OperationBase
    {
        private static bool IsKSA = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKSA"] ?? "false");
        private static string INServiceName = ConfigurationManager.AppSettings["INServiceName"];
        private static string FM_INServiceName = ConfigurationManager.AppSettings["FM_INServiceName"];
        private static string RoamingINServiceName = ConfigurationManager.AppSettings["RoamingINServiceName"];
        private static string _RoamingbaseAddress = ConfigurationManager.AppSettings["_RoamingbaseAddress"];

        public PAYGDataResult PAYGData(bool IsRoaming = false)
        {
            int regId = 0;
            int returnValue;
            PAYGDataResult Result = new PAYGDataResult();
            try
            {

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                return Result;
            }
            if (regId != 0)
            {

                using (WSCEntities db = new WSCEntities())
                {
                    string BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true).BookedNumber;
                    if (BookedNumber != null)
                    {
                        string brand = HttpClientContext.Get("Virgin-Brand");
                        bool IsFM = brand.ToLower() == "friendi";
                        string ServiceName = !IsRoaming ? INServiceName : RoamingINServiceName;
                        if (ServiceName == INServiceName && IsFM)
                            ServiceName = FM_INServiceName;
                        bool serviceStatus = NobillCustomerDetails.GetListCustomerServicesData(BookedNumber, ServiceName, out returnValue);
                        if (returnValue == 0)
                        {
                            Result.IsPAYGDataActive = IsFM ? !serviceStatus : serviceStatus;
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.NoPAYGServes].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        return Result;
                    }

                }

            }
            else
            {

                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;


            }

            return Result;
        }

        public PAYGManagementDataResult LocalPAYGData(bool IsActivate)
        {
            PAYGManagementDataResult boolResult = new PAYGManagementDataResult();

            int returnValue;
            PAYGDataResult Result = new PAYGDataResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {

                using (WSCEntities db = new WSCEntities())
                {
                    string brand = HttpClientContext.Get("Virgin-Brand");

                    string BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true).BookedNumber;
                    if (BookedNumber != null)
                    {
                        HttpClientContext.Add("AlternativeEmail", BookedNumber);
                        try
                        {
                            bool IsFM = brand.ToLower() == "friendi";
                            if (IsFM)
                                INServiceName = FM_INServiceName;
                            bool serviceStatus = NobillCustomerDetails.GetListCustomerServicesData(BookedNumber, INServiceName, out returnValue);
                            LP.WSC.Core.Logs.Logs.IntegrationError("GetListCustomerServicesData", "BookedNumber=" + BookedNumber + "" + "serviceStatus=" + serviceStatus, null);

                            if (returnValue == 0)
                            {
                                if (IsActivate)
                                {
                                    if (!serviceStatus && !IsFM)
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("AddCustomerService", "BookedNumber=" + BookedNumber + "" + "INServiceName=" + INServiceName, null);

                                        int AddServiceResults = NobillCustomerDetails.AddCustomerService(BookedNumber, INServiceName);
                                        if (AddServiceResults == 0)
                                        {
                                            LP.WSC.Core.Logs.Logs.IntegrationError("AddCustomerService", "BookedNumber=" + BookedNumber + "" + "AddServiceResults=" + AddServiceResults, null);

                                            boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            HttpClientContext.Add("ResponseCode", "Enabled");
                                        }
                                        else
                                        {
                                            LP.WSC.Core.Logs.Logs.IntegrationError("AddCustomerService", "BookedNumber=" + BookedNumber + "" + "AddServiceResults=" + AddServiceResults, null);
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                            HttpClientContext.Add("ResponseCode", "FAILED");
                                            LP.WSC.Core.Logs.Logs.IntegrationError("PAYGData", "ErrorMessage=" + AddServiceResults + "" + "ResponseCode=" + AddServiceResults, null);
                                        }
                                    }
                                    else if (IsFM && serviceStatus && IsKSA)
                                    {
                                        int DeleteServiceResults = NobillCustomerDetails.RemoveCustomerService(BookedNumber, INServiceName);
                                        if (DeleteServiceResults == 0)
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            HttpClientContext.Add("ResponseCode", "Enabled");
                                        }
                                        else
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                            LP.WSC.Core.Logs.Logs.IntegrationError("FM_PAYGData", "ErrorMessage=" + DeleteServiceResults + "" + "ResponseCode=" + DeleteServiceResults, null);
                                            HttpClientContext.Add("ResponseCode", "FAILED");
                                        }
                                    }
                                    else
                                    {
                                        boolResult.Response = (new ValidationMsg())[ResponseCode.ServiceActive].Result;
                                        HttpClientContext.Add("ResponseCode", "FAILED");
                                    }
                                }
                                else
                                {
                                    if (serviceStatus && !IsFM)
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("RemoveCustomerService", "BookedNumber=" + BookedNumber + "" + "INServiceName=" + INServiceName, null);

                                        int DeleteServiceResults = NobillCustomerDetails.RemoveCustomerService(BookedNumber, INServiceName);
                                        if (DeleteServiceResults == 0)
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            HttpClientContext.Add("ResponseCode", "Disabled");
                                        }
                                        else
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                            HttpClientContext.Add("ResponseCode", "FAILED");
                                        }
                                    }
                                    else if (IsFM && !serviceStatus && IsKSA)
                                    {
                                        int AddServiceResults = NobillCustomerDetails.AddCustomerService(BookedNumber, INServiceName);
                                        if (AddServiceResults == 0)
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            HttpClientContext.Add("ResponseCode", "Enabled");
                                        }
                                        else
                                        {

                                            boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                            HttpClientContext.Add("ResponseCode", "FAILED");
                                            LP.WSC.Core.Logs.Logs.IntegrationError("FM_PAYGData", "ErrorMessage=" + AddServiceResults + "" + "ResponseCode=" + AddServiceResults, null);
                                        }
                                    }
                                    else
                                    {
                                        boolResult.Response = (new ValidationMsg())[ResponseCode.ServiceNotActive].Result;
                                        HttpClientContext.Add("ResponseCode", "FAILED");
                                    }
                                }
                            }
                            else
                            {
                                boolResult.Response = (new ValidationMsg())[ResponseCode.NoPAYGServes].Result;
                                HttpClientContext.Add("ResponseCode", "FAILED");
                                return boolResult;
                            }
                        }
                        catch (Exception e)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("PAYGData", "ErrorMessage=" + e.Message + "" + "ResponseCode=" + e, null);
                        }
                    }
                    else
                    {
                        boolResult.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        HttpClientContext.Add("ResponseCode", "FAILED");
                        return boolResult;
                    }
                }
            }
            else
            {

                boolResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                HttpClientContext.Add("ResponseCode", "FAILED");
                return boolResult;


            }

            return boolResult;
        }


        public PAYGManagementDataResult RoamingPAYGData(bool Activate)
        {
            PAYGManagementDataResult boolResult = new PAYGManagementDataResult();

            int returnValue = -1;
            PAYGDataResult Result = new PAYGDataResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {

                using (WSCEntities db = new WSCEntities())
                {
                    string BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true).BookedNumber;
                    if (BookedNumber != null)
                    {
                        HttpClientContext.Add("AlternativeEmail", BookedNumber);
                        try
                        {

                            string message = Activate ? "dron" : "droff";
                            string sResponseCode = message == "dron" ? "Enabled" : "Disabled";
                            HttpClient client = new HttpClient();
                            try
                            {
                                string url = _RoamingbaseAddress + string.Format("/Default.aspx?from={0}&to=&message={1}", BookedNumber, message);
                                client.DefaultRequestHeaders.Accept.Clear();
                                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                                HttpResponseMessage response = Task.Run(() => client.PostAsync(url, null)).Result;
                                if (response.IsSuccessStatusCode)
                                {
                                    var result = response.Content.ReadAsStringAsync().Result;
                                    returnValue = JsonConvert.DeserializeObject<int>(result);
                                }
                                else
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("RoamingPAYGData", "StatusCode: " + response.StatusCode);
                                    HttpClientContext.Add("ResponseCode", "FAILED");
                                }
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("RoamingPAYGData", "ex: " + ex);
                                HttpClientContext.Add("ResponseCode", "FAILED");
                            }

                            if (returnValue == 0)
                            {
                                boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                HttpClientContext.Add("ResponseCode", sResponseCode);
                            }
                            else
                            {

                                boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                HttpClientContext.Add("ResponseCode", "FAILED");
                                LP.WSC.Core.Logs.Logs.IntegrationError("RoamingPAYGData", "ResponseCode=" + returnValue, null);
                            }
                        }
                        catch (Exception e)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("RoamingPAYGData", "ErrorMessage=" + e.Message + "" + "ResponseCode=" + e, null);
                            HttpClientContext.Add("ResponseCode", "FAILED");
                        }
                    }
                    else
                    {
                        boolResult.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                        HttpClientContext.Add("ResponseCode", "FAILED");
                        return boolResult;
                    }
                }
            }
            else
            {

                boolResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                HttpClientContext.Add("ResponseCode", "FAILED");
                return boolResult;


            }

            return boolResult;
        }


        public PAYGRatesResult PAYGRatesData(string MSISDN)
        {
            int regId = 0;
            Core.POPlanServices.ResultCode resultCode;
            PAYGRatesResult Result = new PAYGRatesResult();
            try
            {

                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                return Result;
            }
            if (regId != 0)
            {
                try
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                        if (BookedNumber != null)
                        {
                            POPlanServices client = new POPlanServices();
                            client.GetServices(new ServiceRequest() { MSISDN = MSISDN }, out resultCode);
                            Result.Data = new PAYGRates()
                            {
                                Rates = Convert.ToDecimal(0.7),
                            };
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                            return Result;
                        }
                    }

                }
                catch (Exception ex)
                {

                    throw;
                }
            }
            else
            {

                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;


            }
        }
    }
}