using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.DoBumpUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.NBO.DoBumpUp
{
    public class DoBumpUpOperation : OperationBase
    {
        public booleanResult DoBumpUp(int regId, BumpUpType bumpUpType)
        {
            booleanResult result = new booleanResult();
            DoBumpUpActivities doBumpUpActivities = new DoBumpUpActivities();
            int responseCode = -1;

            if (doBumpUpActivities.DoBumpUp(regId, bumpUpType, out responseCode))
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == 1)
            {
                result.Response = (new ValidationMsg())[ResponseCode.ThisUserIsNotInQueueOrDoesnotReservedAnyNumber].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return result;
        }
    }
}