using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.PACI;
using System;
using LP.WSC.DataAccess;
using LP.WSC.Core.SessionsManagement;
using System.Linq;
using System.Configuration;
using RestSharp;
using Newtonsoft.Json;
using System.Collections.Generic;
using LP.WSC.Core.ITgmaDMSIntegration;
using LP.WSC.Core.CRMIntegration;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.PACI.API
{
    public class PACIOperation : OperationBase
    {
        public CheckAndSubmitPACIResponse CheckAndSubmitPACI()
        {
            CheckAndSubmitPACIResponse Result = new CheckAndSubmitPACIResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }
            }

            Result.HasPACI = true;

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public StatusPACIResponse StatusPACI()
        {
            StatusPACIResponse Result = new StatusPACIResponse();

            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                catch
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }
            }

            Result.Status = (int)PACIStatus.Activated;

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }
    }
}