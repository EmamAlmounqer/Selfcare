using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.POPlanServices;

using System.Data.SqlClient;
using LP.WSC.NobillCommunicator;
using System.Text.RegularExpressions;
using System.Globalization;

namespace LP.WSC.Micro.Promotion.API.v3
{
    public class PromotionOperation : OperationBase
    {
        private int DefaultProduct = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private static string FetchDataFromNobillInMin = System.Configuration.ConfigurationManager.AppSettings["FetchDataFromNobillInMin"] ?? "60";
        private string adjustmenttypeForAutoTopUp = System.Configuration.ConfigurationManager.AppSettings["adjustmenttypeForAutoTopUp"];
        private string adjustmenttypeForTopUp = System.Configuration.ConfigurationManager.AppSettings["adjustmenttypeForTopUp"];
        private string Currency = System.Configuration.ConfigurationManager.AppSettings["Currency"];
        private int MGMExpiryPeriodInMin = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MGMExpiryPeriodInMin"]);




        private Promotion PromotionObj = new Promotion();

        public List<ValidatePromoCodeV5> ValidatePromoCode(out ResponseResult ListResult, bool Is5G, string MSISDN = null, string promoCode = null )
        {
            List<ValidatePromoCodeV5> Response = new List<ValidatePromoCodeV5>();
            Promotion promotion = new Promotion();
            ResponseCode responseCode;
            if (ClientContext.Instance != null )
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    MSISDN = Core.Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
                int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response = promotion.ValidatePromoCode(Is5G, MSISDN, promoCode, RegID, out responseCode);
                ListResult = (new ValidationMsg())[responseCode].Result;
                return Response;
            }
            else
            {
                ListResult = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }



    }
}