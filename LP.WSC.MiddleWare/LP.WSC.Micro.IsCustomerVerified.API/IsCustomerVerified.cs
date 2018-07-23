using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Integration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.IsCustomerVerified;

namespace LP.WSC.Micro.IsCustomerVerified.API
{
    public class IsCustomerVerified
    {
        /// <summary>
        /// Check Customer Verified
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool CheckCustomerVerified(int regId, out string responseCode)
        {
            try
            {
                responseCode = string.Empty;
                CAS_ServicesIntegration CallCAS = new CAS_ServicesIntegration();
                using (WSCEntities db = new WSCEntities())
                {
                    Registration reg = db.Registration.FirstOrDefault(p => p.ID == regId);

                    //if (reg != null)
                    //{
                    //    IdVerificationResponse Response = CallCAS.IsIdVerification(reg.CustomerID);
                    //    responseCode = Response.CustomerStatus.ToString();
                    //    return Response.Isverified;
                    //}
                    //return false;

                    //shahrour : based on Alaa request, we will check the booked numbers table until CAS API is ready

                    if (reg.Booked_Numbers.Any(p => p.ReservationStatus == 3 && p.BookingStatus == 1))
                    {
                        responseCode = 0.ToString();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("CheckCustomerVerified", "regId=" + regId + ",ex=" + ex);
                responseCode = "-1";
                return false;
            }
        }
    }
}