using CookComputing.XmlRpc;
using LP.Core.Utilities.Logging;
using System;
using System.Net;

namespace LP.WSC.Micro.AdvanceCredit.API
{
    public class AdvanceSOS
    {
        private string SOSUserAgent = System.Configuration.ConfigurationManager.AppSettings["SOSUserAgent"];
        private string SOSAdditionaldata = System.Configuration.ConfigurationManager.AppSettings["SOSAdditionaldata"];
        private string SOSApplicationId = System.Configuration.ConfigurationManager.AppSettings["SOSApplicationId"];
        private string SOSProxyHeaders = System.Configuration.ConfigurationManager.AppSettings["SOSProxyHeaders"];
        private string SOSProxyUrl = System.Configuration.ConfigurationManager.AppSettings["SOSProxyUrl"];
        private string SOSNetworkCredetialUserName = System.Configuration.ConfigurationManager.AppSettings["SOSNetworkCredetialUserName"];
        private string SOSNetworkCredetialPassword = System.Configuration.ConfigurationManager.AppSettings["SOSNetworkCredetialPassword"];
        private string CheckEligibilityBeforAdvance = System.Configuration.ConfigurationManager.AppSettings["CheckEligibilityBeforAdvance"];

        public int AdvanceSOSRecharge(string MSISDN)
        {
            bool bCheckEligibilityBeforAdvance = Convert.ToBoolean(CheckEligibilityBeforAdvance);
            string sosDate = DateTime.Now.ToString();
            //DateTime d2 = DateTime.Parse(t, null, System.Globalization.DateTimeStyles.RoundtripKind);
            EligibilityCheckRequestParams Param = new EligibilityCheckRequestParams();
            AdvanceResponse response = new AdvanceResponse();
            string errorCode;
            string eligibleAmount = "";
            bool check = true;
            if (bCheckEligibilityBeforAdvance)
            {
                check = SOSEligibilityCheck(MSISDN, out errorCode, out eligibleAmount);
                if (!check && errorCode != "100")
                {
                    //response.IsSuccess = false;
                    response.EligibilityCode = int.Parse(errorCode);
                    return -1;
                }
            }
            //response.EligibilityCode = int.Parse(errorCode);
            if (check)
            {
                AdvanceRequestParams param = (new AdvanceRequestParams
                {
                    TransactionId = Guid.NewGuid().ToString(),
                    TransactionTime = sosDate,
                    ApplicationId = Convert.ToInt32(SOSApplicationId),
                    AdvanceAmount = eligibleAmount,
                    Msisdn = MSISDN,
                    AdditionalData = SOSAdditionaldata
                });

                try
                {
                    ISOSIntegrationXMLRPC proxy = XmlRpcProxyGen.Create<ISOSIntegrationXMLRPC>();
                    proxy.UserAgent = SOSUserAgent;
                    proxy.KeepAlive = true;
                    proxy.Headers.Add(SOSProxyHeaders);

                    proxy.Url = SOSProxyUrl;
                    NetworkCredential myCred = new NetworkCredential(SOSNetworkCredetialUserName, SOSNetworkCredetialPassword);
                    proxy.Credentials = myCred;

                    response = proxy.Advance(param);
                    return response.EligibilityCode == 100 ? 0 : -1;
                }
                catch (Exception e)
                {
                    LPLogger.Error(e);
                    errorCode = "-1";
                    return -2;
                }
            }
            else
                return -1;
        }
        public bool SOSEligibilityCheck(string MSISDN, out string errorCode, out string eligibleAmount)
        {
            EligibilityCheckResponse resposne = new EligibilityCheckResponse();
            try
            {
                EligibilityCheckRequestParams param = (new EligibilityCheckRequestParams
                {
                    TransactionId = Guid.NewGuid().ToString(),
                    TransactionTime = DateTime.Now.ToString(),
                    ApplicationId = Convert.ToInt32(SOSApplicationId),
                    Msisdn = MSISDN,
                    AdditionalData = SOSAdditionaldata
                });

                ISOSIntegrationXMLRPC proxy = XmlRpcProxyGen.Create<ISOSIntegrationXMLRPC>();
                proxy.UserAgent = SOSUserAgent;
                proxy.KeepAlive = true;
                proxy.Headers.Add(SOSProxyHeaders);

                proxy.Url = SOSProxyUrl;
                NetworkCredential myCred = new NetworkCredential(SOSNetworkCredetialUserName, SOSNetworkCredetialPassword);
                proxy.Credentials = myCred;

                resposne = proxy.EligibilityCheck(param);

                errorCode = resposne.EligibilityCode.ToString();
                eligibleAmount = (double.Parse(resposne.EligibleAmount) / 1000).ToString();

                LP.Core.Utilities.Logging.LPLogger.Information("SOSEligibilityCheck " + "response Code= " + errorCode);

            }
            catch (Exception e)
            {
                errorCode = "-1";
                eligibleAmount = "";
                LP.Core.Utilities.Logging.LPLogger.Error(e);
                return false;
            }
            return resposne.EligibilityCode == 100;
        }
    }
    #region Response Class
    [XmlRpcMissingMapping(MappingAction.Ignore)]
    public class AdvanceResponse
    {
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string TransactionId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public DateTime TransactionTime { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public int ApplicationId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string Msisdn { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public int EligibilityCode { set; get; }


    }

    public class EligibilityCheckRequestParams
    {
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string TransactionId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string TransactionTime { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public int ApplicationId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string Msisdn { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string AdditionalData { set; get; }

    }

    [XmlRpcMissingMapping(MappingAction.Ignore)]
    public class EligibilityCheckResponse
    {
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string TransactionId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public DateTime TransactionTime { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public int ApplicationId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string Msisdn { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public int EligibilityCode { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string EligibleAmount { set; get; }
    }

    public class AdvanceRequestParams
    {
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string TransactionId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string TransactionTime { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public int ApplicationId { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string Msisdn { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string AdvanceAmount { set; get; }
        [XmlRpcMissingMapping(MappingAction.Ignore)]
        public string AdditionalData { set; get; }

    }

    public interface ISOSIntegrationXMLRPC : IXmlRpcProxy
    {
        [XmlRpcMethod]
        AdvanceResponse Advance(AdvanceRequestParams Params);
        [XmlRpcMethod]
        EligibilityCheckResponse EligibilityCheck(EligibilityCheckRequestParams Params);
    }
    #endregion
}