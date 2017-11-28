using LP.WSC.Core.CASService;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.DMSIntegration;
using LP.WSC.Core.Integration;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.IDUpdate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LP.WSC.Micro.IDUpdate
{
    public class IDUpdate
    {
        /// <summary>
        /// Update Customer Id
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
        public UpdateCustomerIdResult UpdateCustomerId(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType,int gender, List<Documents> Documents, int regId,out int reviewType, out int responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                List<Core.CASService.Document> Document = new List<Core.CASService.Document>();
                Core.CASService.Document Documentobj = new Core.CASService.Document();
                UpdateIDResponse BusinessBaseResponseobj = new UpdateIDResponse();
                DocumentDetails documentdetails = new DocumentDetails();
                CheckBlackList checkblacklist = new CheckBlackList();
                CASEnumsGender Gender = CASEnumsGender.Unknown;
                string documentReferencesID = string.Empty;
                string message;
                reviewType = 0;
                DateTime ExpriyDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(expriyDate));
                if (DateTime.Compare(ExpriyDate.Date, DateTime.Now.Date) < 0)
                {
                    responseCode = -6;
                    return new UpdateCustomerIdResult();
                }
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(surName) || string.IsNullOrWhiteSpace(EIDNumber) || string.IsNullOrWhiteSpace(nationality) || Documents.Count < 0)
                {
                    responseCode = -1;
                    return new UpdateCustomerIdResult();
                }
                EIDNumber = EIDNumber.Replace('<', ' ').Trim();
                if (string.IsNullOrEmpty(EIDNumber))
                {
                    responseCode = -7;
                    return new UpdateCustomerIdResult();
                }
                if ((int)IdType.EID != idType && (int)IdType.Passport != idType)
                {
                    responseCode = -2;
                    return new UpdateCustomerIdResult();
                }

                foreach (var item in Documents)
                {
                    if ((int)ScannedDocumentPageID.EIDFrontSide != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.EIDBackSide != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.PassportFirstPage != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.PassportStampPage != item.ScannedDocumentPageID)
                    {
                        responseCode = -3;
                        return new UpdateCustomerIdResult();
                    }
                }
                if(gender != 0)
                {
                    Gender = gender == 1 ? CASEnumsGender.Male : CASEnumsGender.Female;
                }
                foreach (var item in Documents)
                {
                    DMSContract DMSContractobj = new DMSContract() { Base64 = item.ContentBase64, Description = "", FileName = "" };
                    documentdetails = DMSWrapper.PostDocument(DMSContractobj);
                    if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
                    {
                        responseCode = -4;
                        return new UpdateCustomerIdResult();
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

                CAS_ServicesIntegration CASservice = new CAS_ServicesIntegration();
                Registration reg = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                if (!checkblacklist.BlackListChecking(reg.CustomerID, out message))
                {
                    responseCode = -8;
                    return new UpdateCustomerIdResult();
                }
                documentReferencesID = documentdetails.DocumentId.ToString();
                SaveCustomerIdUpdate(documentReferencesID, 0, DateTime.Now, regId, 0);
                if ((int)IdType.EID == idType)
                {
                    var customerData = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = reg.CustomerID });

                    if (customerData?.Data?.idtype.ToLower() == Convert.ToString(DataContract.IDUpdate.IDType.emiratesid))
                    {
                        BusinessBaseResponseobj = CASservice.UpdateCustomerIdentity(reg.CustomerID, Document, reg.Email, firstName, ExpriyDate, IssueDate, EIDNumber, Core.CASService.CASEnumsIDType.I, surName, nationality, false, DateOfBirth, Gender, documentReferencesID);
                        reviewType = (int)BusinessBaseResponseobj.ReviewType;
                    }
                    else
                    {
                        BusinessBaseResponseobj = CASservice.ChangeCustomerIdentity(reg.CustomerID, Document, reg.Email, firstName, ExpriyDate, IssueDate, EIDNumber, Core.CASService.CASEnumsIDType.I, surName, nationality, false, DateOfBirth, Gender, documentReferencesID);
                        reviewType = (int)BusinessBaseResponseobj.ReviewType;
                    }

                }
                else
                {
                    BusinessBaseResponseobj = CASservice.ChangeCustomerIdentity(reg.CustomerID, Document, reg.Email, firstName, ExpriyDate, IssueDate, EIDNumber, Core.CASService.CASEnumsIDType.P, surName, nationality, false, DateOfBirth, Gender, documentReferencesID);
                    reviewType = (int)BusinessBaseResponseobj.ReviewType;
                }
                if (BusinessBaseResponseobj.Code == "0")
                {
                    responseCode = 0;
                    SaveCustomerIdUpdate(documentReferencesID, (int)BusinessBaseResponseobj.ApprovalStatus.Action, BusinessBaseResponseobj.ApprovalStatus.ActionDate, regId, (int)eReviewType.Approved);
                    return new UpdateCustomerIdResult();
                }
                else if (BusinessBaseResponseobj.Code == "101")
                {
                    responseCode = 0;
                    SaveCustomerIdUpdate(documentReferencesID, (int)eReviewType.PartialApproval, DateTime.Now, regId, (int)eReviewType.PartialApproval);
                    return new UpdateCustomerIdResult();
                }
                else if (BusinessBaseResponseobj.Code == "44")
                {
                    responseCode = -8;
                    SaveCustomerIdUpdate(documentReferencesID, (int)eReviewType.Rejected, DateTime.Now, regId, (int)eReviewType.Rejected);
                    return new UpdateCustomerIdResult();
                }
                else
                {
                    responseCode = -5;
                    return new UpdateCustomerIdResult();
                }
            }
        }
        /// <summary>
        /// Save Customer Id Update (history log)
        /// </summary>
        /// <param name="documentReferencesID"></param>
        /// <param name="reviewAction"></param>
        /// <param name="reviewActionDate"></param>
        /// <param name="regId"></param>
        /// <param name="reviewType"></param>
        private void SaveCustomerIdUpdate(string documentReferencesID, int reviewAction, DateTime reviewActionDate, int regId, int reviewType)
        {
            Random rd = new Random();
            using (WSCEntities db = new WSCEntities())
            {
                List<HomeScreenNotification> homescreennotification = db.HomeScreenNotification.ToList();
                CustomerIdUpdate customeridupdate = db.CustomerIdUpdate.OrderByDescending(x => x.ID).FirstOrDefault(x => x.DocumentReferencesID == documentReferencesID);
                
                if (customeridupdate == null)
                {
                    customeridupdate = new CustomerIdUpdate
                    {
                        DateTime = DateTime.Now,
                        DocumentReferencesID = documentReferencesID,
                        RegID = regId
                    };
                    db.CustomerIdUpdate.Add(customeridupdate);
                }
                else
                {
                    RegistrationHomeScreenNotification obj = new RegistrationHomeScreenNotification();
                    switch (reviewType)
                    {
                        case (int)eReviewType.Approved:
                            CommonUtilites.HomeNotificationStatusId(regId, homescreennotification.FirstOrDefault(x => x.ID == (int)eHomeNotification.IdApproved).DependNotificationIDs, (int)eHomeNotification.IdApproved);
                            customeridupdate.ReviewStartDate = DateTime.Now;
                            customeridupdate.ReviewEndDate = DateTime.Now.AddHours(homescreennotification.FirstOrDefault(x => x.ID == (int)eHomeNotification.IdApproved).ValidUntilInHours.Value);
                            customeridupdate.ReviewAction = reviewAction;
                            customeridupdate.ReviewActionDate = reviewActionDate;
                            customeridupdate.ShowActionStripeUntil = reviewActionDate;
                            customeridupdate.ReviewType = reviewType;
                            obj = new RegistrationHomeScreenNotification
                            {
                                ActiveOn = DateTime.Now,
                                IsDissmissed = false,
                                RegID = regId,
                                ValidUntil = reviewActionDate,
                                HSNID = (int)eHomeNotification.IdUnderReview,
                            };
                            db.RegistrationHomeScreenNotification.Add(obj);
                            obj = new RegistrationHomeScreenNotification
                            {
                                ActiveOn = reviewActionDate,
                                IsDissmissed = false,
                                RegID = regId,
                                ValidUntil = reviewActionDate.AddHours(homescreennotification.FirstOrDefault(x => x.ID == (int)eHomeNotification.IdApproved).ValidUntilInHours.Value),
                                HSNID = (int)eHomeNotification.IdApproved,
                            };
                            db.RegistrationHomeScreenNotification.Add(obj);
                            break;

                        case (int)eReviewType.PartialApproval:
                            CommonUtilites.HomeNotificationStatusId(regId, homescreennotification.FirstOrDefault(x => x.ID == (int)eHomeNotification.IdUnderReview).DependNotificationIDs, (int)eHomeNotification.IdUnderReview);
                            customeridupdate.ReviewStartDate = DateTime.Now;
                            customeridupdate.ShowActionStripeUntil = DateTime.Now.AddHours(homescreennotification.FirstOrDefault(x => x.ID == (int)eHomeNotification.IdUnderReview).ValidUntilInHours.Value);
                            customeridupdate.ReviewType = reviewType;
                            obj = new RegistrationHomeScreenNotification
                            {
                                ActiveOn = DateTime.Now,
                                IsDissmissed = false,
                                RegID = regId,
                                ValidUntil = DateTime.Now.AddHours(homescreennotification.FirstOrDefault(x => x.ID == (int)eHomeNotification.IdUnderReview).ValidUntilInHours.Value),
                                HSNID = (int)eHomeNotification.IdUnderReview,
                            };
                            db.RegistrationHomeScreenNotification.Add(obj);
                            break;

                        case (int)eReviewType.Rejected:
                            customeridupdate.ReviewStartDate = DateTime.Now;
                            customeridupdate.ShowActionStripeUntil = DateTime.Now.AddHours(homescreennotification.FirstOrDefault(x => x.ID == (int)eHomeNotification.IdRejected).ValidUntilInHours.Value);
                            customeridupdate.ReviewType = reviewType;
                            break;
                    }
                }

                db.SaveChanges();
            }
        }
        /// <summary>
        /// Update ID For MNP Resubmission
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
        public UpdateIDForMNPResubmissionResult UpdateIDForMNPResubmission(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> Documents, int regId, out int responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                List<Core.CASService.Document> Document = new List<Core.CASService.Document>();
                Core.CASService.Document Documentobj = new Core.CASService.Document();
                BusinessBaseResponse BusinessBaseResponseobj = new BusinessBaseResponse();
                DocumentDetails documentdetails = new DocumentDetails();
                CheckBlackList checkblacklist = new CheckBlackList();
                CASEnumsGender Gender = CASEnumsGender.Unknown;
                string documentReferencesID = string.Empty;
                DateTime ExpriyDate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(expriyDate));
                if (DateTime.Compare(ExpriyDate.Date, DateTime.Now.Date) < 0)
                {
                    responseCode = -6;
                    return new UpdateIDForMNPResubmissionResult();
                }
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(surName) || string.IsNullOrWhiteSpace(EIDNumber) || string.IsNullOrWhiteSpace(nationality) || Documents.Count < 0)
                {
                    responseCode = -1;
                    return new UpdateIDForMNPResubmissionResult();
                }
                EIDNumber = EIDNumber.Replace('<', ' ').Trim();
                if (string.IsNullOrEmpty(EIDNumber))
                {
                    responseCode = -7;
                    return new UpdateIDForMNPResubmissionResult();
                }
                if ((int)IdType.EID != idType && (int)IdType.Passport != idType)
                {
                    responseCode = -2;
                    return new UpdateIDForMNPResubmissionResult();
                }
                Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                Booked_Numbers mnpNumber;
                if (bookedNumber != null)
                {
                    mnpNumber = db.Booked_Numbers.FirstOrDefault(x => x.MNPReferenceId == bookedNumber.ID);
                    if(mnpNumber == null)
                    {
                        responseCode = -10;
                        return new UpdateIDForMNPResubmissionResult();
                    }
                }
                else
                {
                    responseCode = -9;
                    return new UpdateIDForMNPResubmissionResult();
                }
                foreach (var item in Documents)
                {
                    if ((int)ScannedDocumentPageID.EIDFrontSide != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.EIDBackSide != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.PassportFirstPage != item.ScannedDocumentPageID && (int)ScannedDocumentPageID.PassportStampPage != item.ScannedDocumentPageID)
                    {
                        responseCode = -3;
                        return new UpdateIDForMNPResubmissionResult();
                    }
                }
                if (gender != 0)
                {
                    Gender = gender == 1 ? CASEnumsGender.Male : CASEnumsGender.Female;
                }
                foreach (var item in Documents)
                {
                    DMSContract DMSContractobj = new DMSContract() { Base64 = item.ContentBase64, Description = "", FileName = "" };
                    documentdetails = DMSWrapper.PostDocument(DMSContractobj);
                    if (documentdetails.Message.ToLower() == "Invalid Base-64 char array or string.".ToLower())
                    {
                        responseCode = -4;
                        return new UpdateIDForMNPResubmissionResult();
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

                CAS_ServicesIntegration CASservice = new CAS_ServicesIntegration();
                Registration reg = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                if ((int)IdType.EID == idType)
                {
                    BusinessBaseResponseobj = CASservice.ResubmitPortINDocuments(reg.CustomerID, Document, reg.Email, firstName, ExpriyDate, IssueDate, EIDNumber,CASEnumsIDType.I , surName, nationality, false, DateOfBirth, Gender, bookedNumber.BookedNumber, mnpNumber.BookedNumber, (int)mnpNumber.OperatorId);
                }
                else
                {
                    BusinessBaseResponseobj = CASservice.ResubmitPortINDocuments(reg.CustomerID, Document, reg.Email, firstName, ExpriyDate, IssueDate, EIDNumber, CASEnumsIDType.P, surName, nationality, false, DateOfBirth, Gender, bookedNumber.BookedNumber, mnpNumber.BookedNumber, (int)mnpNumber.OperatorId);
                }
                if (BusinessBaseResponseobj.Code == "0")
                {
                    responseCode = 0;
                    return new UpdateIDForMNPResubmissionResult();
                }
                if (BusinessBaseResponseobj.Code == "44")
                {
                    responseCode = -8;
                    return new UpdateIDForMNPResubmissionResult();
                }
                else
                {
                    responseCode = -5;
                    return new UpdateIDForMNPResubmissionResult();
                }
            }
        }
    }
}