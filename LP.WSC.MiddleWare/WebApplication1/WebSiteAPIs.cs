using DataContract.WebSiteAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.GetPackagesPricing;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Configuration;
using LP.WSC.Core.NotificationContract;
using LP.WSC.Core.Utilites;

namespace WSC.Micro.SCWebSiteAPIs
{
    public class WebSiteAPI
    {
        private int eventIDForWebsiteURL = Convert.ToInt32(ConfigurationManager.AppSettings["eventIDForWebsiteURL"].ToString());
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public GetPlansAndPricingTableResponse GetPlansAndPricingTable(out bool result)
        {
            result = false;
            GetPlansAndPricingTableResponse getPlansAndPricingTableResponse = new GetPlansAndPricingTableResponse();
            getPlansAndPricingTableResponse.AvailablePlans = new List<PurchasablePlan>();
            getPlansAndPricingTableResponse.PackagesPricingTable = new List<PackagesPricingTable>();
            string SecTokn = ConfigurationManager.AppSettings["SecTokn"];
            string UserName = ConfigurationManager.AppSettings["WCS-UserName"];
            string Password = ConfigurationManager.AppSettings["WSC-Password"];
            string LoginId = string.Empty;


            using (WebSiteAPIs.connect.SCConnectClient client = new WebSiteAPIs.connect.SCConnectClient())
            {
                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                {
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                    WebSiteAPIs.connect.ServicesLoginData LoginData = client.Connect(UserName, Password);
                    LoginId = LoginData.LoginID;
                }
            }

            using (WebSiteAPIs.GetPlansService.SCGetPlansV4Client client = new WebSiteAPIs.GetPlansService.SCGetPlansV4Client())
            {
                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                {
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "10.10.10.10");
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("ChannelID", "website");
                    WebSiteAPIs.GetPlansService.AvailablePlansResponse availablePlansResponse = client.GetAvailablePlans(string.Empty, "1,2,3,4,5,6,7,8,9,10");
                    foreach (WebSiteAPIs.GetPlansService.PurchasablePlan item in availablePlansResponse.AvailablePlans)
                    {
                        getPlansAndPricingTableResponse.AvailablePlans.Add(new PurchasablePlan()
                        {
                            ID = item.ID,
                            IsChangeBase = item.IsChangeBase,
                            Name = item.Name,
                            Price = item.Price,
                            SubscriptionID = item.SubscriptionID,
                            Type = item.Type,
                            Unit = item.Unit,
                            Validity = item.Validity,
                            Value = item.Value
                        });
                    }
                }
            }

            using (WebSiteAPIs.BusinessConfiguration.SCBusinessSettingsClient client = new WebSiteAPIs.BusinessConfiguration.SCBusinessSettingsClient())
            {
                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                {
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", System.Web.HttpContext.Current.Items["UserIP"].ToString());
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("ChannelID", "website");
                    getPlansAndPricingTableResponse.IsOfferActive = client.GetBusinessConfiguration().result.FirstOrDefault(p => p.key == "IsOfferActive").value;
                }
            }
            using (WebSiteAPIs.GetPackagesPricing.SCGetPackagesPricingClient client = new WebSiteAPIs.GetPackagesPricing.SCGetPackagesPricingClient())
            {
                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                {
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", System.Web.HttpContext.Current.Items["UserIP"].ToString());
                    WebOperationContext.Current.OutgoingRequest.Headers.Add("ChannelID", "website");
                    foreach (WebSiteAPIs.GetPackagesPricing.PackagesPricingTable item in client.GetPackagesPricing(string.Empty).PackagesPricingTable.ToList())
                        getPlansAndPricingTableResponse.PackagesPricingTable.Add(new PackagesPricingTable() { Plans = item.Plans.ToList(), Price = item.Price });
                }

            }
            result = true;
            return getPlansAndPricingTableResponse;
        }

        public bool SendDirectLink(string phoneNumber, string email, out int code)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                code = 1;
                return false;
            }
            if (!phoneNumber.StartsWith(COUNTRY_CODE))
                phoneNumber = COUNTRY_CODE + phoneNumber;
            if (phoneNumber.Length != 12)
            {
                code = 2;
                return false;
            }
            LP.WSC.Core.Utilites.PostEventData postEventData = new LP.WSC.Core.Utilites.PostEventData();
            postEventData.EventParam.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "MSISDN", Value = phoneNumber });
            postEventData.EventParam.Add(new LP.WSC.Core.Utilites.EventParam() { Name = "Email", Value = email });
            CommonUtilites CommonUtilitesobj = new CommonUtilites();
            bool SendNotification = CommonUtilitesobj.SendDirectNotification(eventIDForWebsiteURL, phoneNumber, postEventData, "SMS");
            code = 0;
            return true;
        }

    }
}