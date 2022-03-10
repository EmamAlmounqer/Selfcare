
using System.Configuration;
using System.ServiceModel;
using System.ServiceModel.Web;
using RemindersSchedulerServices.SCConnect;
using RemindersSchedulerServices.SCGetAllWorkFlowTransactions;
using RemindersSchedulerServices.SCGetReservationByBookedNumberID;



namespace RemindersSchedulerServices
{
    public class NumberBookingProxy : INumberBookingProxy
    {
        #region Member:: properties And Field

        private static readonly string LoginUser = ConfigurationManager.AppSettings.Get("Login_User");
        private static readonly string LoginPw = ConfigurationManager.AppSettings.Get("Login_PW");
        private static readonly string SecTokn = ConfigurationManager.AppSettings.Get("SecTokn");
        public string LoginId { get; set; }

        #endregion

        #region Constructor
        public NumberBookingProxy()
        {
            this.LoginId = GetLogingId();
        }

        #endregion

        #region Method :: GetReservationByBookedNumberID
        public ReservationByBookedNumberID GetReservationByBookedNumberID(int bookedNumber_ID)
        {
            using (SCGetReservationByBookedNumberID.SCGetReservationByBookedNumberIDClient numberBookingService = new SCGetReservationByBookedNumberID.SCGetReservationByBookedNumberIDClient())
            {
                using (var nbScope = new OperationContextScope(numberBookingService.InnerChannel))
                {
                  
                    AddHeaderToRequest(this.LoginId);
                    var response = numberBookingService.GetReservationByBookedNumberID(bookedNumber_ID);
                    if (!response.Response.IsSuccess)
                    {
                        response = null;
                    }
                    return response;
                }
            }
        }
        #endregion

        #region Method :: GetAllFlowTransactionses
        public WorkFlowTransactionsResponse GetAllFlowTransactionses(int noRcord)
        {
            using (SCGetAllWorkFlowTransactions.SCGetAllWorkFlowTransactionsClient numberBookingService = new SCGetAllWorkFlowTransactions.SCGetAllWorkFlowTransactionsClient())
            {
                using (var nbScope = new OperationContextScope(numberBookingService.InnerChannel))
                {
                    AddHeaderToRequest(this.LoginId);
                    var response = numberBookingService.GetAllWorkFlowTransactions(noRcord);
                    return response;
                }
            }
        }
        #endregion

        #region Method :: UpdateWorkFlowTransactionsesStatus

        public SCUpdateWFTransactionsStatus.booleanResult UpdateWorkFlowTransactionsesStatus(int recordid, bool status)
        {
            using (SCUpdateWFTransactionsStatus.SCUpdateWFTransactionsStatusClient numberBookingService = new SCUpdateWFTransactionsStatus.SCUpdateWFTransactionsStatusClient())
            {
                using (var nbScope = new OperationContextScope(numberBookingService.InnerChannel))
                {
                    AddHeaderToRequest(this.LoginId);
                    var response = numberBookingService.UpdateWorkFlowTransactionsStatus(recordid, status);
                    return response;
                }
            }

        }
        #endregion

        #region Method :: GetLogingId
        private static string GetLogingId()
        {

            ServicesLoginData serviceLoginResponse;
            using (SCConnect.SCConnectClient client = new SCConnect.SCConnectClient())
            {
                using (var scop = new OperationContextScope(client.InnerChannel))
                {
                    if (WebOperationContext.Current != null)
                        WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                    serviceLoginResponse = client.Connect(LoginUser, LoginPw);
                }
            }
            return serviceLoginResponse.LoginID;
            return "";
        }
        #endregion

        #region Method :: AddHeaderToRequest
        private static void AddHeaderToRequest(string loginid)
        {
            if (WebOperationContext.Current == null) return;
            WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
            WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", loginid);
            WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
        }
        #endregion

    }
}
