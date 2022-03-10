using System.ServiceModel;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    public class CustomerController : ApiController
    {

        /// <summary>
        /// to get customer numbers.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCustomerNumbers_V1")]
        public Customer_V1.CustomerNumbersResponse GetCustomerNumbers(string sessionID, string loginId)
        {
            Customer_V1.CustomerNumbersResponse ObjResponse = null;
            using (Customer_V1.SCCustomerClient client = new Customer_V1.SCCustomerClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {

                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetCustomerNumbers();
                }
            }
            return ObjResponse;
        }

        /// <summary>
        /// to get customer promotions.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="msisdn">phone number</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCustomerPromotions_V1")]
        public Customer_V1.CustomerPromotionsResponse GetCustomerPromotions(string sessionID, string loginId, string msisdn)
        {
            Customer_V1.CustomerPromotionsResponse ObjResponse = null;
            using (Customer_V1.SCCustomerClient client = new Customer_V1.SCCustomerClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {

                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetCustomerPromotions(msisdn);
                }
            }
            return ObjResponse;
        }

        /// <summary>
        /// to phone number for terminated account.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="email">email address</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetTerminatedAccountMSISDN_V1")]
        public Customer_V1.TerminatedAccountMSISDNResponse GetTerminatedAccountMSISDN(string email, string loginId, string sessionID = null)
        {
            Customer_V1.TerminatedAccountMSISDNResponse ObjResponse = null;
            using (Customer_V1.SCCustomerClient client = new Customer_V1.SCCustomerClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {

                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetTerminatedAccountMSISDN(email);
                }
            }
            return ObjResponse;
        }

        /// <summary>
        /// to save VAT details.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="email">email address</param>
        /// <param name="companyName">companyName</param>
        /// <param name="companyAddress">companyAddress</param>
        /// <param name="taxRegistrationNumber">taxRegistrationNumber</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SaveVATDetails_V1")]
        public Customer_V1.SaveVATDetailsResponse SaveVATDetails(string sessionID, string loginId, string email, string companyName, string companyAddress, string taxRegistrationNumber)
        {
            Customer_V1.SaveVATDetailsResponse ObjResponse = null;
            using (Customer_V1.SCCustomerClient client = new Customer_V1.SCCustomerClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {

                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.SaveVATDetails(companyName, companyAddress, taxRegistrationNumber);
                }
            }
            return ObjResponse;
        }

    }
}