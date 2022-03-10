using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.AccountStatement;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;


namespace LP.WSC.Micro.AccountStatement
{
    public class AccountStatement
    {
        private static string _filename = ConfigurationManager.AppSettings["Filename"];

        public booleanResult SendAccountStatement(string date, int regId, out ResponseCode responseCode)
        {
            booleanResult response = new booleanResult();
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(date));
            var startDate = new DateTime(dateTime.Year, dateTime.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            if (startDate.Month == DateTime.Now.Month)
            {
                responseCode = ResponseCode.YouCanNotSelectCurrentMonth;
                return response;
            }
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                if (number == null)
                {
                    responseCode = ResponseCode.FAILED;
                    return response;
                }
                AccountStatementHistory accountStatementLog = db.AccountStatementHistory.FirstOrDefault(p => p.AccountStatementDate == startDate && p.RegId == regId);
                if (accountStatementLog != null)
                {
                    HttpClientContext.Add("uniqueDeviceId", number.Email);
                    HttpClientContext.Add("DMSId", accountStatementLog.DocumentId);
                    HttpClientContext.Add("Attachment_Filename", _filename + "-" + Convert.ToDateTime(startDate).ToString("MMMM", CultureInfo.InvariantCulture).ToUpper() + " " + Convert.ToDateTime(startDate).ToString("yyyy", CultureInfo.InvariantCulture));
                    responseCode = ResponseCode.Success;
                    return response;
                }
                CRMWrapper CRMIntegration = new CRMWrapper();
                ReadCustomerResponse customerData = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = number.Registration.CustomerID });
                using (DocumentsGeneratorService.DocumentsGeneratorServiceClient client = new DocumentsGeneratorService.DocumentsGeneratorServiceClient())
                {
                    List<DocumentsGeneratorService.PlanTypes> documentsPlanTypes = new List<DocumentsGeneratorService.PlanTypes>();
                    plantypes.ForEach(p =>
                    {
                        documentsPlanTypes.Add(new DocumentsGeneratorService.PlanTypes() { ID = p.ID, Name = p.Name });
                    });
                    DocumentsGeneratorService.AccountStatementResponse accountStatementResponse = client.AccountStatementPDF(new DocumentsGeneratorService.AccountStatementRequest() { Email = number.Email, EndDate = endDate, StartDate = startDate, FirstName = customerData.Data.firstname, LastName = customerData.Data.lastname, PhoneNumber = number.BookedNumber, PlanTypes = documentsPlanTypes.ToArray() });

                    if (accountStatementResponse.Response.IsSuccess)
                    {
                        db.AccountStatementHistory.Add(new AccountStatementHistory()
                        {
                            AccountStatementDate = startDate,
                            DocumentId = accountStatementResponse.DocumentId,
                            CreationDate = DateTime.Now,
                            RegId = regId
                        });
                        db.SaveChanges();
                        HttpClientContext.Add("uniqueDeviceId", number.Email);
                        HttpClientContext.Add("DMSId", accountStatementResponse.DocumentId);
                        HttpClientContext.Add("Attachment_Filename", _filename + "-" + Convert.ToDateTime(startDate).ToString("MMMM", CultureInfo.InvariantCulture).ToUpper() + " " + Convert.ToDateTime(startDate).ToString("yyyy", CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        responseCode = ResponseCode.FAILED;
                    }
                }
            }
            responseCode = ResponseCode.Success;
            return response;
        }
    }
}