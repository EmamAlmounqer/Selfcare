
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.PasswordManagement;
using System.Runtime.Serialization;
using System.ServiceModel.Activation;
using LP.WSC.Core.General;

namespace LP.WSC.ServiceAPIHost.RestWrapper.PasswordManagment
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _PasswordMGMT : IPasswordMGMT
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IPasswordMGMT";

        private Service<ISCPasswordManagement> service;
        public _PasswordMGMT()
        {
            service = new Service<ISCPasswordManagement>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public booleanResult ChangePassword(string newPassword, string oldPassword)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ChangePassword(newPassword, oldPassword);
            });
            return returnData;
        }

        public booleanResult SendResetPasswordEmail(string email)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SendResetPasswordEmail(email);
            });

            return returnData;
        }

        public booleanResult SetPassword(string email, string code, string newPassword, string lang)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SetPassword( email,code, newPassword,lang);
            });

            return returnData;
        }

        public booleanResult VerifyPassword(string Password)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.VerifyPassword(Password);
            });

            return returnData;
        }

        public booleanResult ValidateVerificationCode(string code, string email)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ValidateVerificationCode(code,email);
            });

            return returnData;
        }
    }
}