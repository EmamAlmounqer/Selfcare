using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.PostPaidBillManagment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.PostPaidBillManagment.API
{
    public class PostPaidBillManagmentOperation : OperationBase
    {
        public PendingInvoiceDetailsResponse PendingInvoiceDetails(string InvoiceNo)
        {
            GetPendingInvoiceDetailsResponse PendingInvoiceDetailsResponse = new GetPendingInvoiceDetailsResponse();
            PendingInvoiceDetailsResponse Result = new PendingInvoiceDetailsResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(InvoiceNo))
                {

                    PendingInvoiceDetailsResponse = CRMWrapper.GetPendingInvoiceDetails(new GetPendingInvoiceDetailsRequest() { InvoiceNo = InvoiceNo });

                    if (PendingInvoiceDetailsResponse != null)
                    {
                        Result.InvoiceNo = PendingInvoiceDetailsResponse.InvoiceNo;
                        Result.DueDate = PendingInvoiceDetailsResponse.DueDate;
                        Result.PricePlanName = PendingInvoiceDetailsResponse.PricePlanName;
                        Result.PricePlanCode = PendingInvoiceDetailsResponse.PricePlanCode;
                        Result.OutOfBundleUsage = PendingInvoiceDetailsResponse.OutOfBundleUsage;
                        Result.MonthlySubFees = PendingInvoiceDetailsResponse.MonthlySubFees;
                        Result.UsageBasedSubFees = PendingInvoiceDetailsResponse.UsageBasedSubFees;
                        Result.TaxAmount = PendingInvoiceDetailsResponse.TaxAmount;
                        Result.TotalInvoiceAmount = PendingInvoiceDetailsResponse.TotalInvoiceAmount;

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;

                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidInvoiceNo].Result;
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidInvoiceNo].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public SCDownloadBillInvoiceResponse DownloadBillInvoice(string InvoiceNo)
        {
            DownloadBillInvoiceResponse DownloadBillInvoiceResponse = new DownloadBillInvoiceResponse();
            SCDownloadBillInvoiceResponse Result = new SCDownloadBillInvoiceResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(InvoiceNo))
                {

                    DownloadBillInvoiceResponse = CRMWrapper.DownloadBillInvoice(new DownloadBillInvoiceRequest() { InvoiceNo = InvoiceNo });

                    if (DownloadBillInvoiceResponse != null)
                    {
                        Result.FileByteArray = DownloadBillInvoiceResponse.FileByteArray;

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;

                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidInvoiceNo].Result;
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidInvoiceNo].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


        public InvoicesListResponse InvoicesList(string MSISDN, int NumberOfRecords)
        {

            GetInvoicesListResponse InvoicesListResponse = new GetInvoicesListResponse();
            InvoicesListResponse Result = new InvoicesListResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            String lang = (string)HttpClientContext.Get("Lang");
            if (lang != null)
            {
                lang = "EN";
            }
            else
            {
                if (lang.ToUpper() == "AR")
                    lang = "AR";
                else
                    lang = "EN";

            }

            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    DataContract.PostPaidBillManagment.InvoiceDetails SCinvoice = new DataContract.PostPaidBillManagment.InvoiceDetails();
                    Result.InvoicesList = new List<DataContract.PostPaidBillManagment.InvoiceDetails>();
                    InvoicesListResponse.InvoicesList = new List<Core.CRMIntegration.InvoiceDetails>();
                    InvoicesListResponse = CRMWrapper.GetInvoicesList(new GetInvoicesListRequest() { MSISDN = MSISDN, Language = lang == "AR" ? Language.AR : Language.EN, NumberOfRecords = (short)NumberOfRecords });

                    if (InvoicesListResponse != null && InvoicesListResponse.InvoicesList.Count > 0)
                    {
                        Result.InvoicesList = new List<DataContract.PostPaidBillManagment.InvoiceDetails>();
                        foreach (Core.CRMIntegration.InvoiceDetails invoice in InvoicesListResponse.InvoicesList)
                        {
                            SCinvoice.InvoiceNo = invoice.InvoiceNo;
                            SCinvoice.Month = invoice.Month;
                            SCinvoice.BillDate = invoice.BillDate;
                            SCinvoice.BillDueDate = invoice.BillDueDate;
                            SCinvoice.BillAmount = invoice.BillAmount;
                            SCinvoice.Status = invoice.Status;
                            Result.InvoicesList.Add(SCinvoice);

                        }


                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;

                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


        public LastInvoiceUsageResponse LastInvoiceUsage(string MSISDN)
        {

            GetLastInvoiceUsageResponse LastInvoiceUsage = new GetLastInvoiceUsageResponse();
            LastInvoiceUsageResponse Result = new LastInvoiceUsageResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);


            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    LastInvoiceUsage = CRMWrapper.GetLastInvoiceUsage(new GetLastInvoiceUsageRequest() { PhoneNo = MSISDN });

                    if (LastInvoiceUsage != null)
                    {
                        Result.SavedAmount = LastInvoiceUsage.SavedAmount;
                        Result.OutOfBundleUsage = LastInvoiceUsage.OutOfBundleUsage;
                        Result.TotalDueAmount = LastInvoiceUsage.TotalDueAmount;
                        Result.DueAmount = LastInvoiceUsage.DueAmount;
                        Result.Package = LastInvoiceUsage.Package;
                        Result.Date = LastInvoiceUsage.Date;
                        Result.DueDate = LastInvoiceUsage.DueDate;
                        Result.TaxAmount = LastInvoiceUsage.TaxAmount;
                        Result.SelectedTier = LastInvoiceUsage.SelectedTier;
                        Result.InvoiceNo = LastInvoiceUsage.InvoiceNo;
                        Result.TierDetails = new DataContract.PostPaidBillManagment.TierDetails()
                        {
                            Data = LastInvoiceUsage.TierDetails.Data,
                            OnnetMinutes = LastInvoiceUsage.TierDetails.OnnetMinutes,
                            OffnetMinutes = LastInvoiceUsage.TierDetails.OffnetMinutes,
                            OffnetSMS = LastInvoiceUsage.TierDetails.OffnetSMS,
                            OnnetSMS = LastInvoiceUsage.TierDetails.OnnetSMS,

                        };




                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;

                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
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