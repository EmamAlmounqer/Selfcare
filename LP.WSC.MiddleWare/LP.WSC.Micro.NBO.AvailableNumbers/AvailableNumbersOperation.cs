using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.AvailableNumbers;
using System.Linq;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.NBO.AvailableNumbers
{
    public class AvailableNumbersOperation : OperationBase
    {
        internal AvailableNumbersResponse GetAvailableNumbers(int pageSize)
        {
            AvailableNumbersResponse response = new AvailableNumbersResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }
            NumberManager NumberManagerObj = new NumberManager();
            response.ListResult = NumberManagerObj.GetAvailableNumbers(pageSize).Select(z => z.phoneNumber).ToList();
            if (response.ListResult == null || response.ListResult.Count == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;

                response.ListResult = null;
            }
            else
            {
                string deviceID = string.Empty;
                if (!string.IsNullOrWhiteSpace(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                {
                    deviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                }
                HttpClientContext.Add("uniqueDeviceId", deviceID);
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return response;
        }
    }
}