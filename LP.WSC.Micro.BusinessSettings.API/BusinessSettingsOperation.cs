using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.BusinessSettings;

namespace LP.WSC.Micro.BusinessSettings.API
{
    public class BusinessSettingsOperation : OperationBase
    {
        public SettingsResponse GetBusinessConfiguration()
        {

            SettingsResponse result = new SettingsResponse();

            BusinessSettings businesssettings = new BusinessSettings();
            bool response;
            result.result = businesssettings.GetBusinessConfiguration(out response);

            if (response == true)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }

        }

    }
}