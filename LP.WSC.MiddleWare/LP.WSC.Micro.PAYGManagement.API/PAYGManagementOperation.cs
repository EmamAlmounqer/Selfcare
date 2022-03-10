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

namespace LP.WSC.Micro.PAYGManagement.API
{
    public class PAYGManagementOperation : OperationBase
    {
        private static string INServiceName = ConfigurationManager.AppSettings["INServiceName"];

        public PAYGDataResult PAYGData()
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
                        bool serviceStatus = NobillCustomerDetails.GetListCustomerServicesData(BookedNumber, INServiceName, out returnValue);
                        if (returnValue == 0)
                        {
                            Result.IsPAYGDataActive = serviceStatus;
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

        public PAYGManagementDataResult PAYGData(bool IsActivate)
        {
            PAYGManagementDataResult boolResult = new PAYGManagementDataResult();

            int returnValue;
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
                            bool serviceStatus = NobillCustomerDetails.GetListCustomerServicesData(BookedNumber, INServiceName, out returnValue);

                            if (returnValue == 0)
                            {
                                if (IsActivate)
                                {
                                    if (!serviceStatus)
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
                                            LP.WSC.Core.Logs.Logs.IntegrationError("PAYGData", "ErrorMessage=" + AddServiceResults + "" + "ResponseCode=" + AddServiceResults, null);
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

    }
}