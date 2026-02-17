using LP.WSC.Core.SematiIntegration;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoNafath
    {
        private static readonly string _action = System.Configuration.ConfigurationManager.AppSettings["NafathLogin.Action"];
        public bool NafathLogin(string nationality_id_number, string service, out int result, out string transID, out string random)
        {
            result = 0;

            AuthorizationRequest request = new AuthorizationRequest() { id = nationality_id_number, action = _action, service = service };
            var authReponse = SematiWrapper.Authorization(request);

            transID = authReponse.transId;
            random = authReponse.random;

            if (string.IsNullOrEmpty(transID) && string.IsNullOrEmpty(random))
            {
                if (authReponse.status == "400-N100")
                    result = 1;
                else result = 2;
            }
            return true;
        }

        public bool CheckNafathRandomNumber(string nafathTransactionId, out int result, out string transID, out string status)
        {
            result = 0;

            CheckStatusRequest request = new CheckStatusRequest() { transId = nafathTransactionId };
            var statusResponse = SematiWrapper.CheckStatus(request);

            transID = statusResponse.transId;
            status = statusResponse.status;

            if(statusResponse.status == null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks the Nafath transaction status via Semati
        /// </summary>
        /// <param name="nafathTransactionId">The Nafath transaction ID (IAMToken value from activation request)</param>
        /// <returns>Status string (PENDING, COMPLETED, FAILED, EXPIRED) or null if status is unavailable</returns>
        public string CheckNafathStatus(string nafathTransactionId)
        {
            CheckStatusRequest request = new CheckStatusRequest() { transId = nafathTransactionId };
            var statusResponse = SematiWrapper.CheckStatus(request);

            return statusResponse.status;
        }

        /// <summary>
        /// Gets the full Nafath status response from Semati including token for CAS activation.
        /// </summary>
        /// <param name="nafathTransactionId">The Nafath transaction ID (IAMToken value from activation request)</param>
        /// <returns>CheckStatusResponse with status, token, etc. or null if unavailable</returns>
        public CheckStatusResponse GetNafathStatusResponse(string nafathTransactionId)
        {
            CheckStatusRequest request = new CheckStatusRequest() { transId = nafathTransactionId };
            return SematiWrapper.CheckStatus(request);
        }

    }

}