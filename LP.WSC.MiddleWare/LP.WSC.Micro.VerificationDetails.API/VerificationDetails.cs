using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.VerificationDetails;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using System.Configuration;
using LP.WSC.Core.DMSIntegration;
using LP.WSC.Core.Integration;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.CASService;

namespace LP.WSC.Micro.VerificationDetails.API
{
    public class VerificationDetails
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        /// <summary>
        /// Save Verification Details(EID,Pasport)
        /// </summary>
        /// <param name="firstName"></param>
        /// <param name="surName"></param>
        /// <param name="dateOfBirth"></param>
        /// <param name="EIDNumber"></param>
        /// <param name="issueDate"></param>
        /// <param name="expriyDate"></param>
        /// <param name="nationality"></param>
        /// <param name="idType"></param>
        /// <param name="Documents"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public booleanResult SaveVerificationDetails(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, List<Documents> Documents, int regId, out int responseCode)
        {
            List<Document> Document = new List<Core.CASService.Document>();
            Document Documentobj = new Core.CASService.Document();
            IdVerificationRequest IDVerificationRequestobj = new IdVerificationRequest();
            DateTime ExpriyDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(expriyDate));
            if (DateTime.Compare(ExpriyDate.Date, DateTime.Now.Date) < 0)
            {
                responseCode = -6;
                return new booleanResult();

            }
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(surName) || string.IsNullOrWhiteSpace(EIDNumber) || string.IsNullOrWhiteSpace(nationality) || Documents.Count < 0)
            {
                responseCode = -1;
                return new booleanResult();
            }
            EIDNumber = EIDNumber.Replace('<', ' ').Trim();
            if (string.IsNullOrEmpty(EIDNumber))
            {
                responseCode = -7;
                return new booleanResult();
            }
            if ((int)IdType.EID != idType && (int)IdType.Passport != idType)
            {
                responseCode = -2;
                return new booleanResult();
            }

            foreach (var item in Documents)
            {
                if ((int)ScannedDocumentPageID.EIDFrontSide != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.EIDBackSide != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.PassportFirstPage != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.PassportStampPage != item.ScannedDocumentPageID)
                {
                    responseCode = -3;
                    return new booleanResult();
                }
            }
            foreach (var item in Documents)
            {
                DMSContract DMSContractobj = new DMSContract() { Base64 = item.ContentBase64, Description = "", FileName = "" };
                var documentdetails = DMSWrapper.PostDocument(DMSContractobj);
                if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
                {
                    responseCode = -4;
                    return new booleanResult();
                }
                if (item.ScannedDocumentPageID == (int)ScannedDocumentPageID.EIDFrontSide)
                {
                    Documentobj = new Core.CASService.Document() { DocumentID = documentdetails.DocumentId, DocumentPage = CASEnumsDocumentPage.FrontSideOfEmirateID };
                    Document.Add(Documentobj);
                }
                else if (item.ScannedDocumentPageID == (int)ScannedDocumentPageID.EIDBackSide)
                {
                    Documentobj = new Core.CASService.Document() { DocumentID = documentdetails.DocumentId, DocumentPage = CASEnumsDocumentPage.BackSideOfEmirateID };
                    Document.Add(Documentobj);
                }
                else if (item.ScannedDocumentPageID == (int)ScannedDocumentPageID.PassportFirstPage)
                {
                    Documentobj = new Core.CASService.Document() { DocumentID = documentdetails.DocumentId, DocumentPage = CASEnumsDocumentPage.FirstPageOfThePassport };
                    Document.Add(Documentobj);
                }
                else if (item.ScannedDocumentPageID == (int)ScannedDocumentPageID.PassportStampPage)
                {
                    Documentobj = new Core.CASService.Document() { DocumentID = documentdetails.DocumentId, DocumentPage = CASEnumsDocumentPage.entrystamppageOfThePassport };
                    Document.Add(Documentobj);
                }
            }

            DateTime DateOfBirth = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(dateOfBirth));
            DateTime IssueDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(issueDate));


            using (WSCEntities db = new WSCEntities())
            {
                CAS_ServicesIntegration CASservice = new CAS_ServicesIntegration();
                Registration reg = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                if (reg.CustomerID == null)
                {
                    reg.CustomerID = "0";
                }
                if (idType == 1)
                {

                    IDVerificationRequestobj = CASservice.VerificationRequest(reg.CustomerID, Document, reg.Email, firstName, ExpriyDate, IssueDate, EIDNumber, Core.CASService.CASEnumsIDType.I, surName, nationality, false, DateOfBirth);
                }
                else
                {
                    IDVerificationRequestobj = CASservice.VerificationRequest(reg.CustomerID, Document, reg.Email, firstName, ExpriyDate, IssueDate, EIDNumber, Core.CASService.CASEnumsIDType.P, surName, nationality, false, DateOfBirth);
                }
                if (IDVerificationRequestobj.Code == "0")
                {
                    responseCode = 0;
                    return new booleanResult();
                }
                else if (IDVerificationRequestobj.Code == "86")
                {
                    responseCode = -8;
                    return new booleanResult();
                }
                else if (IDVerificationRequestobj.Code == "36")
                {
                    responseCode = -9;
                    return new booleanResult();
                }
                else if (IDVerificationRequestobj.Code == "46")
                {
                    responseCode = -10;
                    return new booleanResult();
                }
                else
                {
                    responseCode = -5;
                    return new booleanResult();
                }
            }
        }
        /// <summary>
        /// Update Number Tag Name
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="tagName">khamies</param>
        /// <param name="regId"></param>
        /// <param name="Code"></param>
        /// <returns></returns>
        public bool UpdateNumberTagName(string MSISDN, string tagName, int regId, out int Code)
        {
            using (WSCEntities db = new WSCEntities())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                Booked_Numbers booked_numbers = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == MSISDN && (p.ReservationStatus==3 || p.ReservationStatus==1));
                if (booked_numbers != null)
                {
                    booked_numbers.TagName = tagName;
                    db.SaveChanges();
                    Code = 0;
                    return true;
                }
                else
                {
                    Code = -1;
                    return false;
                }

            }
        }
        /// <summary>
        /// SaveSignature
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="operation">MNPChangeNumber=2,ChangeNumber=1,ActivationSIM=5</param>
        /// <param name="SignatureId"></param>
        /// <param name="RegId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool SaveSignature(string MSISDN, int operation, SignatureId signatureId, int regId, out int responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                if (operation != (int)Core.Utilites.OperationType.MNPChangeNumber && operation != (int)Core.Utilites.OperationType.ChangeNumber && operation != (int)Core.Utilites.OperationType.ActivationSIM)
                {
                    responseCode = -2;
                    return false;
                }
                if (!string.IsNullOrWhiteSpace(signatureId.ContentBase64) || !string.IsNullOrWhiteSpace(MSISDN))
                {
                    DMSContract DMSContractobj = new DMSContract() { Base64 = signatureId.ContentBase64, Description = "", FileName = "" };
                    var documentdetails = DMSWrapper.PostDocument(DMSContractobj);
                    if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
                    {
                        responseCode = -4;
                        return false;
                    }
                    DataAccess.UserSignature userSignature = db.UserSignature.FirstOrDefault(p => p.RegId == regId && p.MSISDN == MSISDN);
                    if (userSignature == null)
                    {

                        db.UserSignature.Add(new DataAccess.UserSignature() { CreationDate = DateTime.Now, MSISDN = MSISDN, RegId = regId, SignatureId = documentdetails.DocumentId.ToString(), OperationType = operation });
                    }
                    else
                    {

                        userSignature.SignatureId = documentdetails.DocumentId.ToString();
                        userSignature.CreationDate = DateTime.Now;
                        userSignature.OperationType = operation;
                    }
                    db.SaveChanges();
                    responseCode = 0;
                    return true;
                }

                else
                {
                    responseCode = -1;
                    return false;
                }
            }
        }
    }
}