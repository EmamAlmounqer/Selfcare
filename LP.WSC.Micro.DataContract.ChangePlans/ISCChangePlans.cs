using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.ChangePlans
{
    [ServiceContract]
    public interface ISCChangePlans
    {
        [OperationContract]
        ChangePlanResponse ChangePlan(string MSISDN, string newID);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ChangePlans/V1")]
    public interface IChangePlans
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ChangePlan?MSISDN={MSISDN}&newID={newID}")]
        ChangePlanResponse ChangePlan(string MSISDN, string newID);
    }
}
