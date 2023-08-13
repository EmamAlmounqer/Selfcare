using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.ServiceModel;
using System.Web;
using System.IdentityModel;
using System.ServiceModel.Security;
using System.Web.Http.Controllers;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using LP.WSC.Core.Utilites;

namespace LP.Storefront.Core
{
    //public class SFAuthorization : System.ServiceModel.ServiceAuthorizationManager
    public class CustomValidator : UserNamePasswordValidator
    {
        private string Systems = System.Configuration.ConfigurationManager.AppSettings["Sysyems"];

        public override void Validate(string username,string password)
        {
            List<string> systemList = Systems.ToStringList();
            bool permission = systemList.Any(x => x.Contains(username));
            if (!permission)
                throw new SecurityTokenException("Account Is Invalid.");

        }
    }
}