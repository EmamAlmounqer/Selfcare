/**********************************************************************************/
/*Class Name    :  PayFort.cs                                                     */
/*Created By    :  Osama alkhalaf [abu zaid]                                      */
/*Creation Date  :  28/01/2015                                                    */
/*Comment       : EskadeniaApi                                                    */
/**********************************************************************************/

#region ============ Definition ===============
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using LP.Core.Utilities.Logging;
using LP.Utilities;
using LP.WSC.BusinessLogic.EskaPaymentService;
using LP.WSC.BusinessLogic.GetBillingPaymentDetails;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
#endregion

namespace LP.WSC.BusinessLogic.Modules
{
    public class EskadeniaApi : IDisposable
    {
        private static readonly string EskaUserName = GetKeyValue("WebSelfCareWebServicesUserName");
        private static readonly string EskaPassword = GetKeyValue("WebSelfCareWebServicesPassword");

        private bool _disposed = false;

        #region 00000000000000 Public And internal Mehtod 0000000000

        #region Method :: GetBillingPaymentDetail
        public BillingPaymentDetailResult GetBillingPaymentDetail(string msisdn, out Tuple<string, int> errorMessageAndcrmlogId)
        {
            string request = string.Format("request Parameters GetBillingPaymentDetail msisdn={0},UserName={1}, Password={2}", msisdn, EskaUserName, EskaPassword);
            int ID = AddEskaPaymentHistory(msisdn, "Payments", "GetBillingPaymentDetail", request);
            WebServiceResultsOfBillingPaymentDetails response;
            using (var creditManagment = new CreditManagement.CreditManagement())
            using (var esk = new BillingPaymentDetailsWS())
            {
                creditManagment.IsMsisdnValidToAddCountryCode(msisdn, out msisdn, "GetBillingPaymentDetail");
                response = esk.GetBillingPaymentDetails(msisdn, EskaUserName, EskaPassword);
            }
            int crmId = -99;
            using (WSCEntities db = new WSCEntities())
            {
                var paymentlog = db.CRM_LogTransaction.FirstOrDefault(x => x.ID == ID);
                if (paymentlog != null)
                {
                    paymentlog.Response = response.Serialize();//.ToString();
                    paymentlog.SarviceName = response.WebServiceName;
                    paymentlog.MethodName = response.WebServiceMethodName;
                    db.SaveChanges();
                    crmId = paymentlog.ID;
                }

            }
            string errorMessage;
            BillingPaymentDetailResult billingPaymentDetailResult = CastBillingPaymentDetailResult(response, out errorMessage);
            errorMessageAndcrmlogId = Tuple.Create(errorMessage, crmId);
            return billingPaymentDetailResult;

        }
        #endregion

        #region    Method :: EskaPayment1

        public EskaCrmResponse EskaPayment(string Msisdn, decimal amount, out  int paymentLogRecordId)
        {
            System.Xml.XmlNode result;
            using (var creditManagment = new CreditManagement.CreditManagement())
            using (var eskaVmNobillApIs = new PaymentsWS())
            {
                creditManagment.IsMsisdnValidToAddCountryCode(Msisdn, out Msisdn, "EskaPayment");
                result = eskaVmNobillApIs.Payments(Msisdn, amount, "", "", EskaUserName, EskaPassword);
            }
            string request = string.Format("request Parameters EskaPayment phoneNo={0},Amount={1}, UserName={2}, Password={3}", Msisdn, amount, EskaUserName, EskaPassword);
            int ID = AddEskaPaymentHistory(Msisdn, "Payments", "Payments", request);
            result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + result.InnerXml + "</CRMResponse>";
            var crmResponseObj = XmlUtils.Deserialize<EskaCrmResponse>(result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as EskaCrmResponse;
            using (WSCEntities db = new WSCEntities())
            {
                var paymentlog = db.CRM_LogTransaction.FirstOrDefault(x => x.ID == ID);
                paymentlog.Response = result.InnerXml;
                db.SaveChanges();
            }
            paymentLogRecordId = ID;
            return crmResponseObj;
        }

        #endregion

        #region Method :: PostpaidBillHisory
        internal PostpaidBillHisoryResponse PostpaidBillHisory(string MSISDN, string Lang, string NumberOfRecords, out int responseCode)
        {

            int ID;
            PostpaidBillHisoryResponse PostpaidBillHisoryListObj = new PostpaidBillHisoryResponse();
            List<Bill> billList = new List<Bill>();
            Bill InvoiceObj = null;

            string request = string.Format("request Parameters PostpaidBillHisory MSISDN={0},Lang={1}, NumberOfRecords={2}, UserName={3} ,Password{4}",
                                        MSISDN, Lang, NumberOfRecords, EskaUserName, EskaPassword);

            responseCode = 0;
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "PAYMENT HISTORY WEB SERVICE";
                CRM_LogTransactionObj.MethodName = "PostpaidBillHisory";
                CRM_LogTransactionObj.MSISDN = MSISDN;
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }


            using (PaymentHistory.PaymentHistoryWS client = new PaymentHistory.PaymentHistoryWS())
            {
                short numberOfRecords = Convert.ToInt16(NumberOfRecords);
                var content = (PaymentHistory.Language)Enum.Parse(typeof(PaymentHistory.Language), Lang.ToUpper());
                PaymentHistory.WebServiceResultsOfBillingPaymentHistory Response =
                    client.GetBillingPaymentHistory
                    (MSISDN, content, numberOfRecords, EskaUserName, EskaPassword);

                if (Response.ErrorCode == "0")
                {
                    if (Response.Results != null && Response.Results.InvoicesList.Count() > 0)
                    {
                        foreach (var item in Response.Results.InvoicesList)
                        {

                            InvoiceObj = new Bill()
                            {
                                Month = item.Month,
                                BillDate = item.BillDate,
                                BillAmount = item.BillAmount.ToString(),
                                BillDueDate = item.BillDueDate,
                                Status = item.Status,
                                InvoiceNumber = item.InvoiceNo
                            };

                            billList.Add(InvoiceObj);

                        }

                        PostpaidBillHisoryListObj.InvoicesList = billList;
                    }
                    else
                    {
                        responseCode = 1;

                    }
                }
                else
                {
                    responseCode = 2;
                    PostpaidBillHisoryListObj.Response.ErrorMessage = Response.ErrorCode;
                }
                using (WSCEntities context = new WSCEntities())
                {
                    DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                    CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                    CRM_LogTransactionObj.Response = Response.Serialize();//.ToXml().ToString();
                    context.SaveChanges();
                }
                return PostpaidBillHisoryListObj;
            }
        }
        #endregion

        #region Method :: DownloadBillInvoice

        internal Stream DownloadBillInvoice(string InvoiceNumber, out LP.WSC.BusinessLogic.DownloadBillInvoice.WebServiceResultsOffileClass responseCode)
        {
            int ID;
            System.IO.Stream returnData = null;
            string request = string.Format("request Parameters DownloadBillInvoice InvoiceNumber={0}, UserName={1} ,Password{2}", InvoiceNumber, EskaUserName, EskaPassword);
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "1DOWNLOAD BILL INVOICE WEB SERVICE";
                CRM_LogTransactionObj.MethodName = "DownloadBillInvoice";
                CRM_LogTransactionObj.Request = request;
                context.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                context.SaveChanges();
                ID = CRM_LogTransactionObj.ID;
            }


            using (LP.WSC.BusinessLogic.DownloadBillInvoice.DownloadBillInvoiceWS client = new LP.WSC.BusinessLogic.DownloadBillInvoice.DownloadBillInvoiceWS())
            {


                LP.WSC.BusinessLogic.DownloadBillInvoice.WebServiceResultsOffileClass Response =

                    client.GetInvoiveFileBytes(InvoiceNumber, EskaUserName, EskaPassword);

                responseCode = Response;

                if (Response.ErrorCode == "0")
                {
                    if (Response.Results != null && Response.Results.File != null)
                    {
                        returnData = new MemoryStream(Response.Results.File);
                    }
                    else
                    {
                        // responseCode = 1;

                    }
                }
                else
                {
                    //responseCode = 2;

                }
                using (WSCEntities context = new WSCEntities())
                {
                    DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                    CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                    CRM_LogTransactionObj.Response = Response.Serialize();//.ToString();
                    context.SaveChanges();
                }
                return returnData;
            }
        }


        #endregion

        #region Method :: MSISDNSwapValidationsWSSoap.PricePlanValidations

        internal CRMResponse PricePlanValidations(string PhoneNumber, string PPLCode)
        {

            CRMResponse CRMResponseObj = new CRMResponse();
            string request = string.Format("request Parameters MSISDNSwapValidationsWSSoap.PricePlanValidations PhoneNumber={0},PPLCode={1}, UserName={2} ,Password{3}", PhoneNumber, PPLCode, EskaUserName, EskaPassword);
            using (WSCEntities db = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                CRM_LogTransactionObj.CreationDate = DateTime.Now;
                CRM_LogTransactionObj.SarviceName = "MSISDNSwapValidationsWSSoap.PricePlanValidations";
                CRM_LogTransactionObj.MethodName = "PricePlanValidations";
                CRM_LogTransactionObj.Request = request;
                CRM_LogTransactionObj.MSISDN = PhoneNumber;
                db.CRM_LogTransaction.Add(CRM_LogTransactionObj);
                db.SaveChanges();
              



                using (LP.WSC.BusinessLogic.PricePlanValidations.MSISDNSwapValidationsWS client = new LP.WSC.BusinessLogic.PricePlanValidations.MSISDNSwapValidationsWS())
                {
                   System.Xml.XmlNode Result = client.PricePlanValidations(PhoneNumber,PPLCode,EskaUserName , EskaPassword);
                        //using (WSCEntities context = new WSCEntities())
                        //{
                        // DataAccess.CRM_LogTransaction CRM_LogTransactionObj = new CRM_LogTransaction();
                        //CRM_LogTransactionObj = context.CRM_LogTransaction.FirstOrDefault(p => p.ID == ID);
                        CRM_LogTransactionObj.Response = Result.InnerXml;
                        db.SaveChanges();
                        //}
                        Result.InnerXml = "<CRMResponse xmlns='http://Eska/Billing/ServicesManager/VMKSA/'>" + Result.InnerXml + "</CRMResponse>";
                        CRMResponseObj = XmlUtils.Deserialize<CRMResponse>(Result.InnerXml, new XmlSerializingOptions() { Namespace = "http://Eska/Billing/ServicesManager/VMKSA/" }) as CRMResponse;
                        return CRMResponseObj;
                    
                }
            }
        }
           
        


        #endregion

        #endregion

        #region 00000000000000000 Private Method 0000000000000000000

        #region------------- AddEskaPaymentHistory --------------||
        private int AddEskaPaymentHistory(string Msisdn, string servicename, string MethodName, string request,
            string response = "")
        {
            int ID;
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.CRM_LogTransaction crmLogTransactionObj = new CRM_LogTransaction();
                crmLogTransactionObj.CreationDate = DateTime.Now;
                crmLogTransactionObj.SarviceName = servicename;
                crmLogTransactionObj.MethodName = MethodName;
                crmLogTransactionObj.MSISDN = Msisdn;
                crmLogTransactionObj.Request = request;
                crmLogTransactionObj.Response = response;
                context.CRM_LogTransaction.Add(crmLogTransactionObj);
                context.SaveChanges();
                ID = crmLogTransactionObj.ID;
            }
            return ID;
        }
        #endregion

        #region -------------- Method :: Get Value ---------------||
        private static string GetKeyValue(string key)
        {
            var msg = ConfigurationManager.AppSettings.Get(key);
            if (msg == null)
            {
                LPLogger.Error(string.Format("{0} key not found in web.config", key));
                throw new ArgumentNullException("General error");
            }
            return msg;
        }
        #endregion

        #region ----- Method::CastBillingPaymentDetailResult------||
        private BillingPaymentDetailResult CastBillingPaymentDetailResult(WebServiceResultsOfBillingPaymentDetails response, out string errorMessage)
        {
              ValidationMsg validationMsg = new ValidationMsg();
            var paymentDetails = new BillingPaymentDetailResult();
            if (response != null && response.Results != null)
            {
                paymentDetails.Results.OOBUA = response.Results.OOBUA;
                paymentDetails.Results.SavedAmount = response.Results.SavedAmount;
                paymentDetails.Results.SelectedTier = response.Results.SelectedTier;

                paymentDetails.Results.TotalDueAmount = response.Results.TotalDueAmount;
                paymentDetails.Results.InvoiceNo = response.Results.InvoiceNo;
                paymentDetails.Results.Package = response.Results.Package;
                paymentDetails.Results.DueAmount = response.Results.DueAmount;
                paymentDetails.Results.DueDate = response.Results.DueDate;
                paymentDetails.Results.Date = response.Results.Date;

            }
            if (response != null)
            {
                paymentDetails.Status = response.Status;
                errorMessage = response.ErrorMessage;
                var tierDetail = new TierDetail();
                paymentDetails.Results.YourTier = new TierDetail[] { tierDetail };

                if (response.Results != null)
                {
                    for (int i = 0; i < response.Results.YourTier.Length; i++)
                    {
                        tierDetail.Data = response.Results.YourTier[i].Data;
                        tierDetail.OffnetMinutes = response.Results.YourTier[i].OffnetMinutes;
                        tierDetail.OffnetSMS = response.Results.YourTier[i].OffnetSMS;
                        tierDetail.OnnetMinutes = response.Results.YourTier[i].OnnetMinutes;
                        tierDetail.OnnetSMS = response.Results.YourTier[i].OnnetSMS;

                        paymentDetails.Results.YourTier[i] = tierDetail;
                        tierDetail = new TierDetail();

                    }
                }
                if (response.ErrorCode.ToUpper() == "API026")
                    paymentDetails.Response = validationMsg[ResponseCode.IncorrectPhoneNumberC].Result;
                else if (response.ErrorCode.ToUpper() == "API966")
                    paymentDetails.Response = validationMsg[ResponseCode.NoInvoicesfoundforInsertedPhoneNumber].Result;
                else
                    paymentDetails.Response = validationMsg[ResponseCode.CRMGeneralError].Result;

            }
            else
            {
                paymentDetails.Response =  validationMsg[ResponseCode.CRMGeneralError].Result;
                errorMessage = "";
            }
            return paymentDetails;
        }
        #endregion

        #endregion


        #region -----------------DeConstructor -------------------||

        ~EskadeniaApi()
        {
            Dispose(false);
        }

        #endregion

        #region ================= Memory management ==============||

        #region Method :: Dispose

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Method :: Dispose

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {

                if (disposing)
                {


                }
                _disposed = true;
            }
        }

        #endregion

        #endregion


    }





}
















