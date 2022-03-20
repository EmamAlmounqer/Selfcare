using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.SocialSharingBumpUp;


namespace LP.WSC.Micro.NBO.SocialSharingBumpUp
{
    public class SocialSharingBumpUpOperation : OperationBase
    {
        public booleanResult QueueBumpUpUsingSocialSharing(int SocialSharingType)
        {

            booleanResult BumpUpUsingSocialSharingResult = new booleanResult();
            SocialSharingBumpUp SocialSharingBumpUpObj = new SocialSharingBumpUp();

            int responseCode = 0;
            string errorMsg = string.Empty;
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                BumpUpUsingSocialSharingResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return BumpUpUsingSocialSharingResult;
            }
            bool result = SocialSharingBumpUpObj.QueueBumpUpUsingSocialSharing(Convert.ToInt32(ClientContext.Instance["RegId"]), SocialSharingType, out responseCode);
            if (responseCode == 1 && !result)
                BumpUpUsingSocialSharingResult.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
            else if (responseCode == 2 && !result)
                BumpUpUsingSocialSharingResult.Response = (new ValidationMsg())[ResponseCode.InvalidSocialSharingType].Result;
            else if (responseCode == 0&& result)
            {
                BumpUpUsingSocialSharingResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else
            {
                BumpUpUsingSocialSharingResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            }
            return BumpUpUsingSocialSharingResult;
        }

    }
}