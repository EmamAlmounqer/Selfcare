using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.IdentityModel.Claims;
using System.Linq;
using System.ServiceModel;
using System.Web;

namespace LP.Storefront.Core
{
    public class SFAuthorization : System.ServiceModel.ServiceAuthorizationManager
    {
        private string Systems = System.Configuration.ConfigurationManager.AppSettings["Sysyems"];

        protected override bool CheckAccessCore(OperationContext operationContext)
        {
            string System = string.Empty;

            // Extract the action URI from the OperationContext. Match this against the claims
            // in the AuthorizationContext.
           // string action = operationContext.RequestContext.RequestMessage.Headers.;

            if (OperationContext.Current.IncomingMessageHeaders.FindHeader("System", "http://tempuri.org") != -1)
            {
                System = OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("System", "http://tempuri.org");

                List<string> systemList = Systems.ToStringList();
                bool permission = systemList.Any(x => x.Contains(System));
                if (!permission)
                return false;
            }


            // If this point is reached, return false to deny access.
            return true;
        }
    }
}