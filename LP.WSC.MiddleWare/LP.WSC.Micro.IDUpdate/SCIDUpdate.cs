using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.IDUpdate;

namespace LP.WSC.Micro.IDUpdate
{
    public class SCIDUpdate : ISCIDUpdate,IIDUpdate
    {
        public UpdateCustomerIdResult UpdateCustomerId(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType,int gender, List<Documents> Documents)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "firstName", firstName },
            { "surName", surName },
            { "dateOfBirth", dateOfBirth },
            { "EIDNumber", EIDNumber },
            { "issueDate", issueDate },
            { "expriyDate", expriyDate },
            { "nationality", nationality },
            { "idType", idType },
            { "gender", gender },
            { "Documents", Documents }};
            UpdateCustomerIdResult returnParam = new UpdateCustomerIdResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (IDUpdateOperation opration = new IDUpdateOperation())
                    {
                        returnParam = opration.UpdateCustomerId(firstName, surName, dateOfBirth, EIDNumber, issueDate, expriyDate, nationality, idType,gender, Documents);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateCustomerId");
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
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

        public UpdateIDForMNPResubmissionResult UpdateIDForMNPResubmission(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> documents)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "firstName", firstName },
            { "surName", surName },
            { "dateOfBirth", dateOfBirth },
            { "EIDNumber", EIDNumber },
            { "issueDate", issueDate },
            { "expriyDate", expriyDate },
            { "nationality", nationality },
            { "idType", idType },
            { "gender", gender },
            { "Documents", documents }};
            UpdateIDForMNPResubmissionResult returnParam = new UpdateIDForMNPResubmissionResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (IDUpdateOperation opration = new IDUpdateOperation())
                    {
                        returnParam = opration.UpdateIDForMNPResubmission(firstName, surName, dateOfBirth, EIDNumber, issueDate, expriyDate, nationality, idType, gender, documents);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateIDForMNPResubmission");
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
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