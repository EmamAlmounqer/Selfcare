using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using LP.WSC.DataContracts.ResponseDataContract;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts.Restful
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface IRestSubscriptionManagement : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "SIMReplacement?OldMSISDN={OldMSISDN}&NewMSISDN={NewMSISDN}&OldSimPUK={OldSimPUK}")]
        booleanResult SIMReplacement(string OldMSISDN, string NewMSISDN, string OldSimPUK);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "ChangeNumber?BookingCode={BookingCode}")]
        ChangeNumberResponse ChangeNumber(string BookingCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "ViewPUKCode")]
        ViewPUKcodeResponse ViewPUKCode();

        //[FaultContract(typeof(ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        //     UriTemplate = "MigratePostToPre?PPLCode={PPLCode}")]
        //ResponseResult MigratePostToPre(string PPLCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "MigratePreToPost?PPLcode={PPLcode}")]
        booleanResult MigratePreToPost(string PPLcode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "ExchangePricePlan?PPLcode={PPLcode}&alias={alias}&Amount={Amount}&useSavedCard={useSavedCard}")]
        ExchangePricePlanResults ExchangePricePlan(string PPLcode, string alias, string Amount, bool useSavedCard);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "ConfirmExchangePricePlan?orderID={orderID}&status={status}")]
        booleanResult ConfirmExchangePricePlan(string orderID, string status);

 [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "GetstrandedToPremiumUpgradeFee")]
        strandedToPremiumUpgradeFeeResponse GetstrandedToPremiumUpgradeFee();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "GetPostPaidPricePlans?lang={lang}")]
        MigratePreToPostPricePlansResponse GetPostPaidPricePlans(string lang);

       

    }
}
