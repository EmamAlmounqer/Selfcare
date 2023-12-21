using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.MarketingAds;

namespace LP.WSC.Micro.MarketingAds.API.V1
{
    public class MarketingAdsOperation : OperationBase
    {
        public GetStatusResponse getStatus(string MSISDN)
        {
            GetStatusResponse Result = new GetStatusResponse();
          
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = int.Parse(ClientContext.Instance["RegId"]);
                int responseCode = -1;
              
                if (responseCode == 0)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                if (responseCode == 1)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoNotificationForThisAccount].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public PostStatusResponse SetStatus(List<StatusRequest> StatusRequest)
        {

            PostStatusResponse Result = new PostStatusResponse();
            //if there is no recoud it will be false 
            //create new table in the database to set the value
            //call apit for the external 
            //set the value in the data base for internal 

            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = int.Parse(ClientContext.Instance["RegId"]);
                int responseCode = -1;

                if (responseCode == 0)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                if (responseCode == 1)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoNotificationForThisAccount].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }
    }
}