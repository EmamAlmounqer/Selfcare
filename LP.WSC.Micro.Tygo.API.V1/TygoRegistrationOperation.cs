using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.Tygo.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoRegistrationOperation : IDisposable
    {
        public booleanResult Register()
        {
            booleanResult response = new booleanResult();
            int result;
            TygoRegistration tygoRegistration = new TygoRegistration();
            string deviceId = HttpClientContext.Get("device-Id");
            bool registerResult = tygoRegistration.Register(deviceId, out result);
            if (result == 0 )
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
           
            return response;
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}