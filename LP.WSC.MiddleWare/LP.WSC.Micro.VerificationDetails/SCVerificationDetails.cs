using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.VerificationDetails;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.VerificationDetails
{
    public class SCVerificationDetails : ISCVerificationDetails, IVerificationDetails
    {
        public booleanResult SaveSignature(string MSISDN, int operation, SignatureId SignatureId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "MSISDN", MSISDN },
            { "Signature", SignatureId },
            };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (VerificationDetailsOperation opration = new VerificationDetailsOperation())
                    {
                        returnParam = opration.SaveSignature(MSISDN,operation, SignatureId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SaveSignature");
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

        public booleanResult SaveVerificationDetails(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, List<Documents> Documents)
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
            { "Documents", Documents }};
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (VerificationDetailsOperation opration = new VerificationDetailsOperation())
                    {
                        returnParam = opration.SaveVerificationDetails(firstName,surName,dateOfBirth,EIDNumber,issueDate,expriyDate,nationality,idType, Documents);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SaveVerificationDetails");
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

        public booleanResult UpdateNumberTagName(string MSISDN,string TagName)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (VerificationDetailsOperation opration = new VerificationDetailsOperation())
                    {
                        returnParam = opration.UpdateNumberTagName(MSISDN,TagName);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateNumberTagName");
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