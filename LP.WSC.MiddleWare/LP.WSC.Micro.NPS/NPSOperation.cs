using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NPS;
using VMSA.Common.ErrorHandling;

namespace LP.WSC.Micro.NPS
{
    public class NPSOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        public SubmitNPSResult SubmitNPS(int rating, string comment)
        {
            SubmitNPSResult response = new SubmitNPSResult();
            ResponseCode responseCode;
            NPS npsObj = new NPS();
            string email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                email = ClientContext.Instance["Email"].Trim();
                int regId =Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
                npsObj.SubmitNPS(rating, comment, regId, email, out responseCode);
                response.Response = (new ValidationMsg())[responseCode].Result;
                return response;
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }
        }
    }
}