using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.Tygo.V1;
using System;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoNafathOperation : IDisposable
    {

        /// <summary>
        /// Initiates Nafath login for identity verification
        /// Note: Nafath transaction ID will be linked to specific Booked_Numbers record during PlaceOrder
        /// This supports multiple bookings per Registration (family account) with different ID cards
        /// </summary>
        public NafathLoginResponse NafathLogin(NafathLoginRequest request)
        {
            NafathLoginResponse response = new NafathLoginResponse();
            TygoNafath tygoNafath = new TygoNafath();

            int result = 0;
            string transId, random;
            bool loginResult = tygoNafath.NafathLogin(request.nationality_id_number, request.service, out result, out transId, out random);
            if (loginResult && result == 0)
            {
                response.transId = transId;
                response.random = random;
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (loginResult && result == 1)
            {
                response.Response = (new ValidationMsg())[ResponseCode.NafathTransactionHasExpired].Result;
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.NafathServiceNotAvailable].Result;
            }

            return response;
        }

        /// <summary>
        /// Checks Nafath random number verification status
        /// Note: Transaction ID is linked to specific TygoOrders record (per booking) during PlaceOrder
        /// This supports multiple bookings per Registration with different ID cards
        /// </summary>
        public CheckNafathRandomNumberResponse CheckNafathRandomNumber(string nafathTransactionId)
        {
            CheckNafathRandomNumberResponse response = new CheckNafathRandomNumberResponse();
            TygoNafath tygoNafath = new TygoNafath();

            int result = 0;
            string transId, status;
            bool loginResult = tygoNafath.CheckNafathRandomNumber(nafathTransactionId, out result, out transId, out status);
            if (loginResult && result == 0)
            {
                response.transId = transId;
                response.status = status;
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                response.transId = transId;
                if(status == null) 
                {
                    response.status = "INVALID";
                }                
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