///// el class kamel with using and namse space and responses

using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using LP.WSC.Core;

namespace LP.WSC.Micro.GetCurrentBalance.API
{
    public class SOSEligibility
    {
        private string SOSUserAgent = System.Configuration.ConfigurationManager.AppSettings["SOSUserAgent"];
        private string SOSAdditionaldata = System.Configuration.ConfigurationManager.AppSettings["SOSAdditionaldata"];
        private string SOSApplicationId = System.Configuration.ConfigurationManager.AppSettings["SOSApplicationId"];
        private string SOSProxyHeaders = System.Configuration.ConfigurationManager.AppSettings["SOSProxyHeaders"];
        private string SOSProxyUrl = System.Configuration.ConfigurationManager.AppSettings["SOSProxyUrl"];
        private string SOSNetworkCredetialUserName = System.Configuration.ConfigurationManager.AppSettings["SOSNetworkCredetialUserName"];
        private string SOSNetworkCredetialPassword = System.Configuration.ConfigurationManager.AppSettings["SOSNetworkCredetialPassword"];

        public bool SOSEligibilityCheck(string MSISDN, out int errorCode, out string eligibleAmount)
        {
            errorCode = 1;
            eligibleAmount = "";
            return true;
            //        EligibilityCheckResponse resposne = new EligibilityCheckResponse();
            //        try
            //        {
            //            EligibilityCheckRequestParams param = (new EligibilityCheckRequestParams
            //            {
            //                TransactionId = Guid.NewGuid().ToString(),
            //                TransactionTime = DateTime.Now.ToShortDateString(),
            //                ApplicationId = Convert.ToInt32(SOSApplicationId),
            //                Msisdn = MSISDN,
            //                AdditionalData = SOSAdditionaldata
            //            });

            //            ISOSIntegrationXMLRPC proxy = XmlRpcProxyGen.Create<ISOSIntegrationXMLRPC>();
            //            proxy.UserAgent = SOSUserAgent;
            //            proxy.KeepAlive = true;
            //            proxy.Headers.Add(SOSProxyHeaders);

            //            proxy.Url = SOSProxyUrl;
            //            NetworkCredential myCred = new NetworkCredential(SOSNetworkCredetialUserName, SOSNetworkCredetialPassword);
            //            proxy.Credentials = myCred;

            //            resposne = proxy.EligibilityCheck(param);

            //            errorCode = resposne.EligibilityCode;
            //            eligibleAmount = (double.Parse(resposne.EligibleAmount) / 1000).ToString();

            //            return true;
            //        }
            //        catch (Exception e)
            //        {
            //            errorCode = -1;
            //            eligibleAmount = "0";
            //            LP.WSC.Core.Logs.Logs.Error(e, null);
            //            return false;
            //        }

            //    }

            //    public StatusCheckResponse StatusCheck(string MSISDN, out int errorCode)
            //    {
            //        StatusCheckResponse resposne = new StatusCheckResponse();
            //        try
            //        {
            //            StatusCheckRequestParams param = (new StatusCheckRequestParams
            //            {
            //                TransactionId = Guid.NewGuid().ToString(),
            //                TransactionTime = DateTime.Now.ToShortDateString(),
            //                ApplicationId = Convert.ToInt32(SOSApplicationId),
            //                Msisdn = MSISDN,
            //                AdditionalData = SOSAdditionaldata
            //            });

            //            ISOSIntegrationXMLRPC proxy = XmlRpcProxyGen.Create<ISOSIntegrationXMLRPC>();
            //            proxy.UserAgent = SOSUserAgent;
            //            proxy.KeepAlive = true;
            //            proxy.Headers.Add(SOSProxyHeaders);

            //            proxy.Url = SOSProxyUrl;
            //            NetworkCredential myCred = new NetworkCredential(SOSNetworkCredetialUserName, SOSNetworkCredetialPassword);
            //            proxy.Credentials = myCred;

            //            resposne = proxy.StatusCheck(param);

            //            errorCode = resposne.ResponseCode;


            //            return resposne;
            //        }
            //        catch (Exception e)
            //        {
            //            errorCode = -1;

            //            LP.WSC.Core.Logs.Logs.Error(e, null);
            //            return resposne;
            //        }

            //    }


            //}

            //[XmlRpcMissingMapping(MappingAction.Ignore)]
            //public class EligibilityCheckResponse
            //{
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string TransactionId { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public DateTime TransactionTime { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public int ApplicationId { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string Msisdn { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public int EligibilityCode { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string EligibleAmount { set; get; }
            //}


            //public class EligibilityCheckRequestParams
            //{
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string TransactionId { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string TransactionTime { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public int ApplicationId { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string Msisdn { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string AdditionalData { set; get; }

            //}

            //public class StatusCheckRequestParams
            //{
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string TransactionId { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string TransactionTime { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public int ApplicationId { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string Msisdn { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string AdditionalData { set; get; }

            //}


            //[XmlRpcMissingMapping(MappingAction.Ignore)]
            //public class StatusCheckResponse
            //{
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string TransactionId { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public DateTime TransactionTime { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public int ResponseCode { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string ResponseText { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string Msisdn { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public int StatusCode { set; get; }
            //    [XmlRpcMissingMapping(MappingAction.Ignore)]
            //    public string OutstandingAmount { set; get; }

            //}


            //public interface ISOSIntegrationXMLRPC : IXmlRpcProxy
            //{

            //    [XmlRpcMethod]
            //    EligibilityCheckResponse EligibilityCheck(EligibilityCheckRequestParams Params);

            //    [XmlRpcMethod]
            //    StatusCheckResponse StatusCheck (StatusCheckRequestParams Params);
            //}

        }
    }
}