using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.AvailableNumbers;
using System.Linq;
using LP.WSC.Core.SessionsManagement;
using System;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.NBO.AvailableNumbers
{
    public class AvailableNumbersOperation : OperationBase
    {
        internal AvailableNumbersWithVanityLevelResponse GetAvailableNumbers(int pageSize,string vanityLevelIDs)
        {
            AvailableNumbersWithVanityLevelResponse response = new AvailableNumbersWithVanityLevelResponse();
            if (string.IsNullOrEmpty(vanityLevelIDs) || vanityLevelIDs.StartsWith(",") || !(Regex.Match(vanityLevelIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(vanityLevelIDs.Trim(), @"([0-9]){1}$").Success))
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                HttpClientContext.Add("ResponseCode", "9");
            }
            NumberManager NumberManagerObj = new NumberManager();
            foreach(var numbers in NumberManagerObj.GetAvailableNumbers(pageSize, vanityLevelIDs).OrderByDescending(x=>x.VanityLevel).ToList())
            {
                response.AvailableNumbers.Add(new AvailableNumbersWithVanityLevel {MSISDN= numbers.phoneNumber,VanityLevel=numbers.VanityLevel});
            }
            if (response.AvailableNumbers == null || response.AvailableNumbers.Count == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                response.AvailableNumbers = new System.Collections.Generic.List<AvailableNumbersWithVanityLevel>();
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