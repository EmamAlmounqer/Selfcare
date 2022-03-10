using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using LP.WSC.DataContracts.ResponseDataContract;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts
{
    [ServiceContract]
    public interface ISubscriptionManagement : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult SIMReplacement(string OldMSISDN, string NewMSISDN, string OldSimPUK);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        ChangeNumberResponse ChangeNumber(string BookingCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        ViewPUKcodeResponse ViewPUKCode();

        //[FaultContract(typeof(ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        //ResponseResult MigratePostToPre(string PPLCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult MigratePreToPost(string PPLcode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        ExchangePricePlanResults ExchangePricePlan(string PPLcode, string alias, string Amount, bool useSavedCard);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult ConfirmExchangePricePlan(string orderID, string status);

    [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        strandedToPremiumUpgradeFeeResponse GetstrandedToPremiumUpgradeFee();

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        MigratePreToPostPricePlansResponse GetPostPaidPricePlans(string lang);
        

    }
}
