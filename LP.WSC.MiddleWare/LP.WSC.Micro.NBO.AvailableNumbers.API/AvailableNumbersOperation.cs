using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.AvailableNumbers;
using System.Linq;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using System.Runtime.Remoting.Messaging;
using System.Collections.Generic;

namespace LP.WSC.Micro.NBO.AvailableNumbers
{
  
    public class AvailableNumbersOperation : OperationBase
    {
        private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];
        internal AvailableNumbersWithVanityLevelResponse GetAvailableNumbers( int pageNumber, int pageSize, string vanityLevelIDs)
        {
            AvailableNumbersWithVanityLevelResponse response = new AvailableNumbersWithVanityLevelResponse();
            if (string.IsNullOrEmpty(vanityLevelIDs) || vanityLevelIDs.StartsWith(",") || !(Regex.Match(vanityLevelIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(vanityLevelIDs.Trim(), @"([0-9]){1}$").Success))
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }

            using (DataAccess.WSCEntities context = new DataAccess.WSCEntities())
            {
                //List<string> vanityLevelIDsList = vanityLevelIDs.Split(',').ToList();
                //vanityLevelIDs = string.Join(", ", context.VanityLevels.Where(v => vanityLevelIDsList.Contains(v.VanityID.ToString()) && ( v.Version == VanityVersion || v.Version == null)).Select(v => v.VanityID.ToString()));
                //context.VanityLevels.Where(v => vanityLevelIDsList.Contains(v.Id.ToString())).Select(v => v.VanityID.ToString()).ToList();
                List<int> vanityLevelIDsList = vanityLevelIDs.Split(',').Select(int.Parse).ToList();

                vanityLevelIDs = string.Join(", ", context.VanityLevels.Where(v => vanityLevelIDsList.Contains(v.VanityID) && (v.Version == VanityVersion || v.Version == null)).Select(v => v.VanityID));

                if (vanityLevelIDs== null || vanityLevelIDs =="")
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidvanityLevelIDsFormat].Result;
                    return response;
                }
            }
            NumberManager NumberManagerObj = new NumberManager();
            foreach (var numbers in NumberManagerObj.GetAvailableNumbers(pageSize,vanityLevelIDs, pageNumber).OrderByDescending(x => x.VanityLevel).ToList())
            {
                response.AvailableNumbers.Add(new AvailableNumbersWithVanityLevel { MSISDN = numbers.phoneNumber, VanityLevel = numbers.VanityLevel });
            }
            if (response.AvailableNumbers == null || response.AvailableNumbers.Count == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                response.AvailableNumbers = new System.Collections.Generic.List<AvailableNumbersWithVanityLevel>();
            }
            else
            {
                string deviceID = string.Empty;
                if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("Virgin-Device-Id")))
                {

                    deviceID = (string)HttpClientContext.Get("Virgin-Device-Id");
                }
                HttpClientContext.Add("uniqueDeviceId", deviceID);
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return response;
        }
    }
}