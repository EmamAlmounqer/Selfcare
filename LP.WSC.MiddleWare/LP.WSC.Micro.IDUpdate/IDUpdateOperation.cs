using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.IDUpdate;
using VMSA.Common.ErrorHandling;

namespace LP.WSC.Micro.IDUpdate
{
    public class IDUpdateOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private IDUpdate idupdateObj = new IDUpdate();


        public UpdateCustomerIdResult UpdateCustomerId(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType,int gender, List<Documents> Documents)
        {
            UpdateCustomerIdResult Response = new UpdateCustomerIdResult();
            string Email = string.Empty;
            int reviewType = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

  
            int responseCode = -1;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            Response = idupdateObj.UpdateCustomerId(firstName, surName, dateOfBirth, EIDNumber, issueDate, expriyDate, nationality, idType, gender, Documents, regId,out reviewType, out responseCode);
            Response.ReviewType = reviewType;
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
                Response.Response = (new ValidationMsg())[ResponseCode.IdMismatch].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public UpdateIDForMNPResubmissionResult UpdateIDForMNPResubmission(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> documents)
        {
            UpdateIDForMNPResubmissionResult Response = new UpdateIDForMNPResubmissionResult();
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


            int responseCode = 0;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            Response = idupdateObj.UpdateIDForMNPResubmission(firstName, surName, dateOfBirth, EIDNumber, issueDate, expriyDate, nationality, idType, gender, documents, regId, out responseCode);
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
                Response.Response = (new ValidationMsg())[ResponseCode.IdMismatch].Result;
            }
            else if (responseCode == -9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else if (responseCode == -10)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.youDontHaveAnyNumberReservedToMNP].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

    }
}