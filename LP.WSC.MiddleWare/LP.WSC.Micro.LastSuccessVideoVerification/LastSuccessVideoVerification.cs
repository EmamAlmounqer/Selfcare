using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.LastSuccessVideoVerification;
using LP.WSC.DataAccess;
using System.Configuration;

namespace LP.WSC.Micro.LastSuccessVideoVerification
{
    public class LastSuccessVideoVerification
    {
        private string AddHours = ConfigurationManager.AppSettings.Get("AddHours");
        /// <summary>
        /// Get Last Success Video Verification
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public LastSuccessVideoVerificationResponse GetLastSuccessVideoVerification(int regId, out int responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive && x.CustomerID != null);
                if (userreg != null)
                {
                    LP.WSC.Core.CRMIntegration.ReadCustomerResponse CustomerData = new Core.CRMIntegration.ReadCustomerResponse();
                    CustomerData = LP.WSC.Core.CRMIntegration.CRMWrapper.ReadCustomer(new LP.WSC.Core.CRMIntegration.ReadCustomerRequest() { contactid = userreg.CustomerID ?? string.Empty });
                    if (CustomerData.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                    {
                        if (CustomerData.Data.verificationdate != null)
                        {

                            TimeSpan Time = DateTime.ParseExact(CustomerData.Data.verificationdate, "dd/MM/yyyy HH:mm:ss", null).AddHours(Convert.ToInt32(AddHours)).Subtract(DateTime.Now);
                            string TimeElapsed = Time.TotalHours <= 0 ? "0" : (Time.TotalHours).ToString();
                            responseCode = 0;
                            //return new LastSuccessVideoVerificationResponse() { DateTime = CustomerData.Data.verificationdate, TimeElapsed = String.Format("{0:0.00}", Convert.ToDouble(TimeElapsed)) };
                            return new LastSuccessVideoVerificationResponse() { DateTime = CustomerData.Data.verificationdate, TimeElapsed = $"{Time.Hours}:{Time.Minutes}" };
                        }
                    }
                }
            }
            responseCode = 0;
            return new LastSuccessVideoVerificationResponse() { DateTime = string.Empty, TimeElapsed = string.Empty };
        }
    }
}