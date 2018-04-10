using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Core.Integration
{
    public class CheckBlackList
    {
        private bool IsEnabledCheckingBlackList = bool.Parse(ConfigurationManager.AppSettings["IsEnabledCheckingBlackList"] ?? "false");
        public bool BlackListChecking(string CustomerID, out string message)
        {
            if (IsEnabledCheckingBlackList)
            {
                ReadCustomerResponse ReadCustomer = CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = CustomerID });
                if (ReadCustomer != null && ReadCustomer.Data != null)
                {
                    if (ReadCustomer.Data?.verificationstatus?.ToLower() == Utilites.CommonUtilites.VerificationStatus.Blacklisted.ToString().ToLower())
                    {
                        message = string.Empty;
                        return true;
                    }
                }
                else
                {
                    message = "failed to read customer data";
                    return false;
                }
                message = string.Empty;
                return false;
            }
            else
            {
                message = string.Empty;
                return false;
            }
        }
    }
}
