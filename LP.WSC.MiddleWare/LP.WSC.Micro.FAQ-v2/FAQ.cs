using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.FAQ
{
    public class FAQ
    {
        /// <summary>
        /// Create Trouble Ticket in CRM (v2 add neww param: appversion,devicemodel,deviceosversion)
        /// </summary>
        /// <param name="email"></param>
        /// <param name="deviceid"></param>
        /// <param name="description"></param>
        /// <param name="code"></param>
        /// <param name="appversion"></param>
        /// <param name="devicemodel"></param>
        /// <param name="deviceosversion"></param>
        /// <param name="resultcode"></param>
        /// <returns></returns>
        public bool CreateTroubleTicket(string email, string deviceid, string description, string code, string appversion, string devicemodel, string deviceosversion, out int resultcode)
        {
            bool result = false;
            if (!string.IsNullOrEmpty(deviceid))
            {
                LP.WSC.Core.CRMIntegration.CreateTroubleTicketResponse CreateTroubleTicke = new Core.CRMIntegration.CreateTroubleTicketResponse();
                CreateTroubleTicke = LP.WSC.Core.CRMIntegration.CRMWrapper.CreateTroubleTicket(new LP.WSC.Core.CRMIntegration.CreateTroubleTicketRequest() { code = code, description = description, deviceid = deviceid, emailid = email, appversion = appversion, devicemodel = devicemodel, deviceosversion = deviceosversion });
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

        /// <summary>
        /// ReportCoverageIssue
        /// </summary>
        /// <param name="email"></param>
        /// <param name="locationType"></param>
        /// <param name="problemDescription"></param>
        /// <param name="notes"></param>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <returns></returns>
        public bool ReportCoverageIssue(string email, string locationType, string problemDescription, string notes, double longitude, double latitude)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int? regId = null;
                Registration user = db.Registration.Where(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();
                if (user != null)
                {
                    regId = user.ID;
                }
                db.ReportCoverage.Add(new ReportCoverage() { Latitude = latitude.ToString(), LocationType = locationType, Longitude = longitude.ToString(), Notes = notes, ProblemDescription = problemDescription, RegId = regId });
                db.SaveChanges();
                return true;
            }
        }
    }
}