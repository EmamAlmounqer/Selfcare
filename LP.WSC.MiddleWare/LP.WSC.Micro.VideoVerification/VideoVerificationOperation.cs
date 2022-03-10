using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using System.Data;
using System.ServiceModel;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.VideoVerification;

namespace LP.WSC.Micro.VideoVerification
{
    public class VideoVerificationOperation : OperationBase
    {
        public GetVideoVerificationQueueIDResponse GetVideoVerificationQueueID()
        {
            GetVideoVerificationQueueIDResponse result = new GetVideoVerificationQueueIDResponse();

            VideoVerification VideoVerificationobj = new VideoVerification();
            int code;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                result = VideoVerificationobj.GetVideoVerificationQueueID(Convert.ToInt32(ClientContext.Instance["RegId"]), out code);

                if (code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return result;
                }
                else if (code ==-1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.AllFieldsAreRequired].Result;
                    return result;
                }
                else if (code == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.ErrorwhilegettingqueueandactionfromWebID].Result;
                    return result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return result;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }


       

    }
}