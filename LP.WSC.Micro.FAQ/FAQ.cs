using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.FAQ
{
    public class FAQ
    {
        /// <summary>
        /// Create Trouble Ticket in CRM
        /// </summary>
        /// <param name="email"></param>
        /// <param name="deviceid"></param>
        /// <param name="description"></param>
        /// <param name="code"></param>
        /// <param name="resultcode"></param>
        /// <returns></returns>
        public bool CreateTroubleTicket(string email, string deviceid, string description, string code, out int resultcode)
        {
            bool result = false;
            if (!string.IsNullOrEmpty(deviceid))
            {
                LP.WSC.Core.CRMIntegration.CreateTroubleTicketResponse CreateTroubleTicke = new Core.CRMIntegration.CreateTroubleTicketResponse();
                CreateTroubleTicke = LP.WSC.Core.CRMIntegration.CRMWrapper.CreateTroubleTicket(new LP.WSC.Core.CRMIntegration.CreateTroubleTicketRequest() {code=code, description=description,deviceid=deviceid, emailid=email,appversion=string.Empty,devicemodel=string.Empty,deviceosversion=string.Empty});
                if (CreateTroubleTicke.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    resultcode = 0;
                    result = true;
                    return result;
                }
                else
                {
                    resultcode = -2;
                    result = false;
                    return result;
                }
            }
            else
            {
                resultcode = -1;
                result = false;
                return result;
            }

        }
    }
}