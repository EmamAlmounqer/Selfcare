using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.PlanSuspenssion;
using VMSA.Common.ErrorHandling;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.PlanSuspenssion.API
{
    public class PlanSuspenssionOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public booleanResult Suspend(string MSISDN)
        {
            booleanResult Response = new booleanResult();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    client.SuspendCustomerPlan(MSISDN, 0, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "165")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerReachedMaxLimitAllowedToPausePlan].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "167")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerDoesNotHaveSuspendedSubscription].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "169")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerDoesNotHaveSuspendedSubscription].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "032")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "015")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "170")
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.Customeralreadyhassuspendedplan].Result;
                        return Response;
                    }

                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return Response;
                    }


                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
            }
        }

        public GetPlanSuspenssion GetSuspend(string MSISDN)
        {
            GetPlanSuspenssion Response = new GetPlanSuspenssion();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    var PlanSuspensionDetails = client.GetPlanSuspensionDetails(MSISDN, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString() && PlanSuspensionDetails != null)
                    {
                        Response.Cost = Convert.ToDecimal(PlanSuspensionDetails.Cost);
                        Response.Duration = PlanSuspensionDetails.Duration;
                        Response.ExpiryDate = PlanSuspensionDetails.EndDate.ToWSCFormat() ?? null;
                        Response.RemaningSuspenssionsCount = PlanSuspensionDetails.RemainingSuspensions;
                        Response.Status = PlanSuspensionDetails.Status;
                        Response.StartDate = PlanSuspensionDetails.StartDate.ToWSCFormat() ?? null;
                        if (PlanSuspensionDetails.Extension != null)
                        {
                            Response.Extension = new Extension()
                            {
                                ExtensionStartDate = PlanSuspensionDetails.Extension.StartDate.ToWSCFormat() ?? null,
                                ExtensionExpiryDate = PlanSuspensionDetails.Extension.EndDate.ToWSCFormat() ?? null,
                            };
                        }
                        else
                        {
                            Response.Extension = null;
                        }

                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {

                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSuspendedPlan].Result;
                        return Response;
                    }

                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
            }
        }

        public booleanResult DelteSuspend(string MSISDN)
        {
            booleanResult Response = new booleanResult();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    client.ResumeSuspendedSubscription(MSISDN, 0, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "167")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ResumeSuspendedSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoSuspendedPlan].Result;
                        return Response;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ResumeSuspendedSubscription", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return Response;
                    }

                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
            }
        }

        public booleanResult Extention(string MSISDN)
        {
            booleanResult Response = new booleanResult();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    client.ExtendCurrentSuspension(MSISDN, 0, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "166")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ExtendCurrentSuspension", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerDoeasNotAllowedToDoExtendSuspension].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "165")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ExtendCurrentSuspension", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerReachedMaxLimitAllowedToPausePlan].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "015")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        return Response;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-ExtendCurrentSuspension", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return Response;
                    }

                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
            }
        }

        public booleanResult DeleteExtention(string MSISDN)
        {
            booleanResult Response = new booleanResult();
            Core.POPlanServices.ResultCode resultCode;
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }

            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    client.CancelScheduledPlanSuspension(MSISDN, 0, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "168")
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.CustomerHasNoScheduledExtendSuspensionAction].Result;
                        return Response;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SuspendCustomerPlan", "MSISDN=" + MSISDN + ",serviceTypes=" + 0 + ",ErrorCode=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return Response;
                    }

                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Response;
                }
            }
        }
    }
}