using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.VerificationDetails;

namespace LP.WSC.Micro.VerificationDetails.API
{
    public class VerificationDetailsOperation : OperationBase
    {
        public booleanResult SaveVerificationDetails(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, List<Documents> Documents)
        {
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            VerificationDetails VerificationDetailsObj = new VerificationDetails();
            int responseCode = -1;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            Response = VerificationDetailsObj.SaveVerificationDetails(firstName, surName, dateOfBirth, EIDN\umber, issueDate, expriyDate, nationality, idType, Documents, regId, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.AllFieldsAreRequired].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidIdType].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidScannedDocumentPageID].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidInputValueContentBase64].Result;
            }
            else if (responseCode == -5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FailedtoaddaccountCASservice].Result;
            }
            else if (responseCode == -6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.IDExpiry].Result;
            }
            else if (responseCode == -7)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheIdNumberIsEmpty].Result;
            }
            else if (responseCode == -8)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.MaximumSimsForThisIdWasReached].Result;
            }
            else if (responseCode == -9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.MaximumSimsForThisCustomerIdWasReached].Result;
            }
            else if (responseCode == -10)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult UpdateNumberTagName(string MSISDN, string TagName)
        {
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            int code;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            VerificationDetails VerificationDetailsObj = new VerificationDetails();

            Response.Response.IsSuccess = VerificationDetailsObj.UpdateNumberTagName(MSISDN, TagName, Convert.ToInt32(ClientContext.Instance["RegId"]), out code);
            if (code == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (code == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult SaveSignature(string MSISDN, int operation, SignatureId SignatureId)
        {
            int regId;
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            VerificationDetails VerificationDetailsObj = new VerificationDetails();
            int responseCode = -1;

            Response.Response.IsSuccess = VerificationDetailsObj.SaveSignature(MSISDN, operation, SignatureId, regId, out responseCode);
            if (Response.Response.IsSuccess == true && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.AllFieldsAreRequired].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidOperationType].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidInputValueContentBase64].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidInputValueContentBase64].Result;
            }
            else if (responseCode == -5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;

        }

    }
}