using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;
using LP.WSC.Micro.DataContract.RechargeByVoucher;



namespace LP.WSC.ServiceAPIHost.RestWrapper.RechargeByVoucher
{
        [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/RechargeByVoucher/V1")]
    public interface IRechargeByVoucher
       {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RechargeByVoucher?voucherCode={voucherCode}&MSISDN={MSISDN}")]
            RechargeByVoucherResponse RechargeByVoucher(string voucherCode, string MSISDN);
    }
}
