using LP.WSC.Core.CRMIntegration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.Integration
{
    public class ActivationService
    {
        public static ActivationCoreService.Activation GetActivationDetails(string msisdn)
        {
            ActivationCoreService.Activation activationDetails = new ActivationCoreService.Activation();
            try
            {

                using (ActivationCoreService.GetClient client = new ActivationCoreService.GetClient())
                {
                    activationDetails = client.ActivationDetailsByMSISDN(msisdn);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("GetActivationDetails", "ex: " + ex);
            }

            return activationDetails;
        }
    }
}
