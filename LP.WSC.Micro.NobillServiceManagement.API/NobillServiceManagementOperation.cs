using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.NobillServiceManagement;
using LP.WSC.Core.SessionsManagement;
using System;
using LP.WSC.DataAccess;
using System.Linq;
using LP.WSC.NobillCommunicator;
using System.Configuration;
using System.Collections.Generic;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

namespace LP.WSC.Micro.NobillServiceManagement.API
{
    public class NobillServiceManagementOperation : OperationBase
    {
        private static string INServices = ConfigurationManager.AppSettings["INServices"];

        public CustomerServiceResult CustomerServices()
        {
            int regId = 0;
            int returnValue;
            CustomerServiceResult Result = new CustomerServiceResult();
            SubscribtionData subscribtionDataDetails;
            List<CustomerServiceInfo> _customerServiceInfo = new List<CustomerServiceInfo>();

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
                List<string> _INServices = INServices.ToStringList();
                List<ServiceInfo> _ServiceInfo = new List<ServiceInfo>();

                foreach (string Service in _INServices)
                {
                    ServiceInfo _ServiceDetails = new ServiceInfo();
                    _ServiceDetails.Key = Service.Split(':')[0].ToString();
                    _ServiceDetails.Value = Service.Split(':')[1].ToString();
                    _ServiceInfo.Add(_ServiceDetails);
                }
                using (WSCEntities db = new WSCEntities())
                {
                    string BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true)?.BookedNumber??null;
                    if (BookedNumber != null)
                    {
                        foreach (var service in _ServiceInfo)
                        {

                            if (service.Key == "post_calls")
                            {
                                int serviceStatus = NobillCustomerDetails.GetSubscribtionData(BookedNumber, out subscribtionDataDetails);
                                string postStatus = subscribtionDataDetails.send_post_call_balance;
                                if(serviceStatus==0)
                                {
                                    CustomerServiceInfo ServiceInfo = new CustomerServiceInfo();
                                    ServiceInfo.ServiceType = service.Key;
                                    ServiceInfo.IsActivate = Convert.ToBoolean(postStatus);
                                    _customerServiceInfo.Add(ServiceInfo);
                                }
                            }
                            else
                            {
                                bool serviceStatus = NobillCustomerDetails.GetListCustomerServicesData(BookedNumber, service.Value, out returnValue);
                                if (returnValue == 0)
                                {
                                    CustomerServiceInfo ServiceInfo = new CustomerServiceInfo();
                                    ServiceInfo.ServiceType = service.Key;
                                    ServiceInfo.IsActivate = serviceStatus;
                                    _customerServiceInfo.Add(ServiceInfo);

                                }
                            }

                        }
                        Result.CustomerServiceInfo = _customerServiceInfo;
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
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

        public CustomerServiceDataResult Service(string ServiceType, bool IsActivate)
        {
            CustomerServiceDataResult boolResult = new CustomerServiceDataResult();
            SubscribtionData subscribtionDataDetails;
            int returnValue;

            List<string> _INServices = INServices.ToStringList();
            List<ServiceInfo> _ServiceInfo = new List<ServiceInfo>();

            foreach (string Service in _INServices)
            {
                ServiceInfo _ServiceDetails = new ServiceInfo();
                _ServiceDetails.Key = Service.Split(':')[0].ToString();
                _ServiceDetails.Value = Service.Split(':')[1].ToString();
                _ServiceInfo.Add(_ServiceDetails);
            }

            // Check if the valedit of the service 
            ServiceInfo NobilService = _ServiceInfo.FirstOrDefault(x => x.Key.ToLower() == ServiceType.ToLower());
            if (NobilService == null)
            {
                boolResult.Response = (new ValidationMsg())[ResponseCode.InvalidINService].Result;
            }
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
                            if (ServiceType == "post_calls")
                            {
                                int serviceStatus = NobillCustomerDetails.GetSubscribtionData(BookedNumber, out subscribtionDataDetails);
                                string postStatus = subscribtionDataDetails.send_post_call_balance;
                                if (IsActivate)
                                {
                                    if (postStatus != "true" || postStatus == null)
                                    {
                                        int AddServiceResults = NobillCustomerDetails.ModifySubscription(BookedNumber, SubscribtionPropertyName.sendpostcallbalance, SubscibtionPropertyValue.yes);
                                        if (AddServiceResults == 0)
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            HttpClientContext.Add("ResponseCode", "Enabled");
                                        }
                                        else
                                        {

                                            boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                            HttpClientContext.Add("ResponseCode", "FAILED");
                                            LP.WSC.Core.Logs.Logs.IntegrationError(NobilService.Key, "ErrorMessage=" + AddServiceResults + "" + "ResponseCode=" + AddServiceResults, null);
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
                                    if (postStatus != "false")
                                    {
                                        int AddServiceResults = NobillCustomerDetails.ModifySubscription(BookedNumber, SubscribtionPropertyName.sendpostcallbalance, SubscibtionPropertyValue.no);
                                        if (AddServiceResults == 0)
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            HttpClientContext.Add("ResponseCode", "Enabled");
                                        }
                                        else
                                        {

                                            boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                            HttpClientContext.Add("ResponseCode", "FAILED");
                                            LP.WSC.Core.Logs.Logs.IntegrationError(NobilService.Key, "ErrorMessage=" + AddServiceResults + "" + "ResponseCode=" + AddServiceResults, null);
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
                                bool serviceStatus = NobillCustomerDetails.GetListCustomerServicesData(BookedNumber, NobilService.Value, out returnValue);
                                if (returnValue == 0)
                                {
                                    if (IsActivate)
                                    {
                                        if (!serviceStatus)
                                        {
                                            int AddServiceResults = NobillCustomerDetails.AddCustomerService(BookedNumber, NobilService.Value);
                                            if (AddServiceResults == 0)
                                            {
                                                boolResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                HttpClientContext.Add("ResponseCode", "Enabled");
                                            }
                                            else
                                            {

                                                boolResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                                HttpClientContext.Add("ResponseCode", "FAILED");
                                                LP.WSC.Core.Logs.Logs.IntegrationError(NobilService.Key, "ErrorMessage=" + AddServiceResults + "" + "ResponseCode=" + AddServiceResults, null);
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
                                        if (serviceStatus)
                                        {



                                            int DeleteServiceResults = NobillCustomerDetails.RemoveCustomerService(BookedNumber, NobilService.Value);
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
                                        else
                                        {
                                            boolResult.Response = (new ValidationMsg())[ResponseCode.ServiceNotActive].Result;
                                            HttpClientContext.Add("ResponseCode", "FAILED");
                                        }
                                    }
                                }
                                else
                                {
                                    boolResult.Response = (new ValidationMsg())[ResponseCode.InvalidINService].Result;
                                    HttpClientContext.Add("ResponseCode", "FAILED");
                                    return boolResult;
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("NobilService.Key", "ErrorMessage=" + e.Message + "" + "ResponseCode=" + e, null);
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
    }
}