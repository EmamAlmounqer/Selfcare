using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.FAQ;

namespace LP.WSC.Micro.FAQ
{
    public class SCFAQ : ISCFAQ_V2, IFAQ_V2
    {

        public CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code, string appversion, string devicemodel, string deviceosversion)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "email", email }, { "description", description }, { "code", code }, { "appversion", appversion }, { "devicemodel", devicemodel }, { "deviceosversion", deviceosversion } };

            CreateTroubleTicketResult returnParam = new CreateTroubleTicketResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FAQOperation opration = new FAQOperation())
                    {

                        returnParam = opration.CreateTroubleTicket(email, description, code, appversion, devicemodel, deviceosversion);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CreateTroubleTicket");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }

        public ReportCoverageIssueResult ReportCoverageIssue(string locationType, string problemDescription, string notes, double longitude, double latitude)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "locationType", locationType }, { "problemDescription", problemDescription }, { "notes", notes }, { "longitude", longitude }, { "latitude", latitude } };

            ReportCoverageIssueResult returnParam = new ReportCoverageIssueResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (FAQOperation opration = new FAQOperation())
                    {
                        returnParam = opration.ReportCoverageIssue(locationType, problemDescription, notes, longitude, latitude);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ReportCoverageIssue");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return returnParam;
                }
            }
        }
    }
}