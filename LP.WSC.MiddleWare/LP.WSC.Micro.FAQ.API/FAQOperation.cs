using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.FAQ;
using LP.WSC.DataAccess;
using System.Data;
using System.ServiceModel;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

namespace LP.WSC.Micro.FAQ.API
{
    public class FAQOperation : OperationBase
    {

        public CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code, string appversion, string devicemodel, string deviceosversion)
        {

            CreateTroubleTicketResult result = new CreateTroubleTicketResult();
            FAQ FAQobj = new FAQ();
            string deviceid = HttpClientContext.Get("Virgin-Device-Id");/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];*/
            string UserEmail = string.Empty;

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                UserEmail = ClientContext.Instance["Email"];
            }
            else if (!string.IsNullOrEmpty(email))
            {
                UserEmail = email;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            int resultcode = -1;
            result.Response.IsSuccess = FAQobj.CreateTroubleTicket(UserEmail, deviceid, description, code, appversion, devicemodel, deviceosversion, out resultcode);
            if (result.Response.IsSuccess == true && resultcode == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else if (resultcode == -1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return result;
            }
            else if (resultcode == -2)
            {
                result.Response = (new ValidationMsg())[ResponseCode.FailedtoCreateTroubleTicket].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return result;
            }
        }

        public ReportCoverageIssueResult ReportCoverageIssue(string locationType, string problemDescription, string notes, double longitude, double latitude)
        {
            ReportCoverageIssueResult result = new ReportCoverageIssueResult();
            FAQ FAQobj = new FAQ();
            string UserEmail = null;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                UserEmail = ClientContext.Instance["Email"];
                bool response = FAQobj.ReportCoverageIssue(UserEmail, locationType, problemDescription, notes, longitude, latitude);
                if (response)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return result;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }
    }
}