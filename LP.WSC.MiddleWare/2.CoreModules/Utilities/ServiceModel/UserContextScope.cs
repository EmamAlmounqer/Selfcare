using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace LP.Core.Utilities.ServiceModel
{
    public class UserContextScope : IDisposable
    {
        private const string UserHeaderName = "LP.Core.Utilities.ServiceModel.UserNameHeader";
        private const string UserHeaderNS = "http://www.Leading-Point.com/Utilities/ServiceModel";

        private OperationContextScope _operationContextScope = null;

        public UserContextScope(IClientChannel innerChannel, string userId)
        {
            _operationContextScope = new OperationContextScope(innerChannel);

            MessageHeader header = MessageHeader.CreateHeader(UserHeaderName, UserHeaderNS, userId);

            OperationContext.Current.OutgoingMessageHeaders.Add(header);
        }

        #region IDisposable Members

        public void Dispose()
        {
            _operationContextScope.Dispose();
        }

        #endregion

        public static string GetUserId()
        {
            TrialPeriod.TrialPeriodUtil.VerifyEx();

            if (OperationContext.Current == null)
            {
                return null;
            }

            return OperationContext.Current.IncomingMessageHeaders.GetHeader<string>(UserHeaderName, UserHeaderNS);
        }
    }
}