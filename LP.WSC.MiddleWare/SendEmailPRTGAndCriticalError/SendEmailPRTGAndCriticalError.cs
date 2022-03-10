using LP.WSC.Micro.DataContract.SendEmailPRTGAndCriticalError;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Linq.Expressions;

namespace LP.WSC.Micro.SendEmailPRTGAndCriticalError
{
    public class SendEmailPRTGAndCriticalError : ISCSendEmailPRTGAndCriticalError
    {
        public bool RaiseAlarm(IntegrationChannel channel, IntegrationAPIName apiName, DataContract.SendEmailPRTGAndCriticalError.Type errorType, string ex, string code, string message, int? regId)
        {
           return Alarm.Initialize(channel, apiName,errorType).RiseAlarm(ex, code, message, regId);
        }
    }
}