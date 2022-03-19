using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using LP.WSC.Micro.DataContract.VerifyMNPNumbers;

namespace LP.WSC.Micro.VerifyMNPNumbers
{
    public class VerifyMNPNumbersOperation : OperationBase
    {
        public VerifyMNPNumberResponse VerifyMNPNumber(string ExternalNumber, int Operator)
        {
            VerifyMNPNumberResponse Result = new VerifyMNPNumberResponse();
            VerifyMNPNumbers verifyMNPNumbers = new VerifyMNPNumbers();
            int responseCode = 0;
            verifyMNPNumbers.checkVerifyMNP(ExternalNumber, Operator, out responseCode);

            if (responseCode == 0)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            if (responseCode == -1)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.TheExternalNumberAlreadyReserved].Result;
                return Result;
            }
            if (responseCode == -2)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidOperatorType].Result;
                return Result;
            }
            if (responseCode == -3)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.TheExternalNumberNotVerified].Result;
                return Result;
            }
            if (responseCode == -4)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                return Result;
            }
            return Result;
        }
    }
}