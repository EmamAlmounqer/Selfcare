using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContact.DataTransfer;

using static LP.WSC.Core.CRMIntegration.CRMEnums;


namespace LP.WSC.Micro.DataTransfer.API
{
    public class DataTransferOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public DenominationsResponse Denominations(string MSISDN)
        {
            DenominationsResponse Response = new DenominationsResponse();
            ResultCode resultCode;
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
                    List<LP.WSC.Core.POPlanServices.TransferDenominiation> ListOfDenominiation = client.GetPlanTransferDenominiations(MSISDN, eServiceType.DATA, true, out resultCode);
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        Response.Denominations = new List<DataContact.DataTransfer.Denomination>();
                        foreach (var Denominiation in ListOfDenominiation)
                        {
                            DataContact.DataTransfer.Denomination denomination = new DataContact.DataTransfer.Denomination();
                            denomination.Fee = Denominiation.TransferFees;
                            denomination.Id = Denominiation.Id;
                            denomination.IsCurrentDataEnough = Denominiation.IsCustomerHasEnoughBalanceToTransfer ?? false;
                            denomination.ValidatyInDays = Denominiation.DestinationService.DurationInDays;
                            denomination.Value = Denominiation.TransferAmount;
                            denomination.Unit = Denominiation.DestinationService.Unit.ToString();
                            Response.Denominations.Add(denomination);

                        }
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else if (resultCode.ErrorCode == "132")
                    {

                        Response.Response = (new ValidationMsg())[ResponseCode.MSISDNAlreadyReceivedData].Result;
                        return Response;
                    }
                    else
                    {
                        Response.Denominations = new List<DataContact.DataTransfer.Denomination>();
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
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

        public HistoryResponse History(string MSISDN)
        {
            HistoryResponse Response = new HistoryResponse();
            ResultCode resultCode;
            //DateTime historyFrom = DateTime.Now.AddMonths(-3);
            //DateTime historyTo = DateTime.Now;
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
                List<string> test = new List<string>();
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    POPlanServices client = new POPlanServices();
                    List<LP.WSC.Core.POPlanServices.TransferDenominiationHistory> ListOfDenominiationHistorys = client.GetPlanTransferDenominiationHistorys(MSISDN, eServiceType.DATA, null, null,"out", out resultCode);
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {

                        Response.TransferHistory = new List<string>();
                        foreach (var DenominiationHistorys in ListOfDenominiationHistorys)
                        {
                            string transferTomsisdn = DenominiationHistorys.TransferToMSISDN;
                            Response.TransferHistory.Add(transferTomsisdn);

                        }
                        Response.TransferHistory = Response.TransferHistory.Distinct().Reverse().Take(5).ToList();
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {
                        Response.TransferHistory = new List<string>();
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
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

        public ValidateDataTransferDestinationResponse ValidateDataTransferDestination(string MSISDN)
        {
            ValidateDataTransferDestinationResponse Response = new ValidateDataTransferDestinationResponse();
            ResultCode resultCode;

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
            using (WSCEntities db = new WSCEntities())
            {
                //var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);

                NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails;

                MSISDN = MSISDN.Replace(" ", string.Empty);
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }

                int customerDetails = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDataDetails);
                if (customerDetails != 0)
                {

                    Response.IsValidForDataTransfer = false;

                }
                else
                {
                    Response.IsValidForDataTransfer = true;
                }

                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
        }

        public SubmitDataTransferDestinationResponse SubmitDataTransferDestination(string MSISDN, string DestinationMSISDN, int transferDenominationId)
        {
            SubmitDataTransferDestinationResponse Response = new SubmitDataTransferDestinationResponse();
            ResultCode resultCode;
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
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            else
            {
                if (ClientContext.Instance != null && ClientContext.Instance["BookedNumber"] != null)
                {
                    MSISDN = ClientContext.Instance["BookedNumber"].Trim();
                }
            }
            if (!string.IsNullOrEmpty(DestinationMSISDN))
                DestinationMSISDN = CommonUtilites.AddCountryCodeToMSISDN(DestinationMSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                if (bookedNumber != null)
                {
                    if (MSISDN == DestinationMSISDN)
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.SourceAndDestinationSame].Result;
                        return Response;
                    }
                    POPlanServices client = new POPlanServices();
                    bool transferPlanBalance = client.TransferPlanBalance(MSISDN, DestinationMSISDN, transferDenominationId, out resultCode);
                    if (transferPlanBalance)
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {
                        if (resultCode.ErrorCode == "117")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.Destinationnumbernotactivated].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "149")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.PlantransfernotAllowed].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "015")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "118")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.TransferAmountExceedsMaxValue].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "119")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.DeductionsForTransferFailed].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "120")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.TransferDeductionsFailed].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "121")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidPlanTransferSenderStatus].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "122")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidPlanTransferDenomiation].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "123")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.PlanTransferInsufficientBalance].Result;
                            return Response;
                        }
                        else if (resultCode.ErrorCode == "132")
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.CustomerDoesNotHaveTransferableServices].Result;
                            return Response;
                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return Response;
                        }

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


