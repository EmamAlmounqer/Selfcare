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
                    using (BlackListingCheck.BlackListingCheckClient client = new BlackListingCheck.BlackListingCheckClient())
                    {
                        BlackListingCheck.eIDType IdType;
                        if (ReadCustomer.Data.idtype == BlackListingCheck.eIDType.Passport.ToString().ToLower())
                            IdType = BlackListingCheck.eIDType.Passport;
                        else if (ReadCustomer.Data.idtype == BlackListingCheck.eIDType.EmiratesID.ToString().ToLower())
                            IdType = BlackListingCheck.eIDType.EmiratesID;
                        else
                            IdType = BlackListingCheck.eIDType.GCCID;
                        if (!string.IsNullOrEmpty(ReadCustomer.Data.idnumber))
                        {
                            bool result = client.CheckBlacklistedCustomer(ReadCustomer.Data.firstname, ReadCustomer.Data.lastname, DateTime.Now, IdType, ReadCustomer.Data.idnumber, ReadCustomer.Data.nationality, out message);
                            return result;
                        }
                        else
                        {
                            message = string.Empty;
                            return true;
                        }
                    }
                }
                message = "failed to read customer data";
                return false;
            }
            else
            {
                message = string.Empty;
                return true;
            }
        }
    }
}
