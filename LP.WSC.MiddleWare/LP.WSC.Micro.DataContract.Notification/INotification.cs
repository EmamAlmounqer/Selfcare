using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.Notification
{
    [ServiceContract]
    public interface INotification
    {

        [OperationContract]
        bool SendResetPassword(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string code, string cancelEventId, bool neededCancel);
        [OperationContract]
        bool SendReminder(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string cancelEventId, bool neededCancel);

        [OperationContract]
        bool SendWelcomeEmail(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string code, string cancelEventId, bool neededCancel);
        [OperationContract]
        bool SendVerifyEmail(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string code, string cancelEventId, bool neededCancel);
        }
}
