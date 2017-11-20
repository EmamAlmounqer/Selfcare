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
            SubmitNPSResult Response = new SubmitNPSResult();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;

            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }
    }
}