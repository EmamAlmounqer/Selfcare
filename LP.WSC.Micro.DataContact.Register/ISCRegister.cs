using System.ServiceModel;

namespace LP.WSC.Micro.DataContact.Register
{
    [ServiceContract]
    public interface ISCRegister
    {
        [OperationContract]
        booleanResult ConfirmRegistrationEmail(string Email, string Key);
        [OperationContract]
        booleanResult Register(string Email, string password, string lang, string ChannelID, string DeviceID, bool isSocial);
        [OperationContract]
        booleanResult SendVerifyCodeToEmail(string Email, int? RegistarionId);
    }
}
