using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.CheckDeliveryStatus;

namespace LP.WSC.Micro.NBO.CheckDeliveryStatus.API
{
    public class CheckDeliveryStatusOpreation
    {
        public CheckStatusResponse CheckStatus(string deliverybookingID, string regId)
        {
            CheckStatusResponse Response = new CheckStatusResponse();
            CheckDeliveryStatus checkDeliveryStatus = new CheckDeliveryStatus();
            if (checkDeliveryStatus.CheckStatus(deliverybookingID, regId))
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }
    }
}