using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using VMSA.Common.ErrorHandling;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.Product
{
    public class Product
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        
    }
}