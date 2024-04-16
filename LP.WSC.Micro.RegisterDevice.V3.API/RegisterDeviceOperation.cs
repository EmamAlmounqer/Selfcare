using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.RegisterDevice;

namespace LP.WSC.Micro.RegisterDevice.V3.API
{
    public class RegisterDeviceOperation : OperationBase
    {
        public booleanResult DeviceRegistration(string Token, string DeviceID, DeviceDetailsV2 DeviceDetails)
        {
            booleanResult Result = new booleanResult();
            RegisterDevice registerDevice = new LP.WSC.Micro.RegisterDevice.V3.API.RegisterDevice();
            if (string.IsNullOrEmpty(DeviceID))
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Result;
            }
            if (registerDevice.DeviceRegistration(Token, DeviceID, DeviceDetails))
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Result;
        }
    }
}