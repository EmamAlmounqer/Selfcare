using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Micro.DataContact.CheckEmail;
using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using System.Net;
using System.IO;
using LP.WSC.Core.POPlanServices;
using System.Runtime.Remoting.Messaging;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.CheckEmail.API
{
    public class CheckEmailOpreation : OperationBase
    {
        private string APIURl = ConfigurationManager.AppSettings["APIURl"];
        private string APIKey = ConfigurationManager.AppSettings["APIKey"];
        private string[] AcceptedEmailStatus = ConfigurationManager.AppSettings["AcceptedEmailStatus"].Split('|');
        private static bool SkipVerificationEmail = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SkipVerificationEmail"]);
        private string _VVIP_ProductCategoryValue = ConfigurationManager.AppSettings["VVIP_ProductCategoryValue"];
        private string _productCategoryKey = ConfigurationManager.AppSettings["ProductCategoryKey"];
        private bool _SREWrapperFlag = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SREWrapperFlag"] ?? "false");



        APIResponse APIResultResponse = null;
        public CheckEmailResponse CheckEmail(string email)
        {
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id") /*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            CheckEmailResponse checkemailresp = new CheckEmailResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result
            };
            ResponseResult status = null;
            RegexUtilities regUtil = new RegexUtilities();
            if (!regUtil.IsValidEmail(email))
            {
                status = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                checkemailresp.Status.Code = status.Code;
                checkemailresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
                return checkemailresp;
            }

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).FirstOrDefault();

                if (user != null)
                {
                    if (DeviceId != null)
                    {
                        new System.Threading.Tasks.Task(() => CommonUtilites.UpdateNotification(user.ID, DeviceId, "CheckEmail")).Start();
                    }
                    if (user != null && user.TerminationDate != null)
                    {
                        status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                    }
                    else if (user.IsEmailVerified == false && string.IsNullOrEmpty(user.Password) && !SkipVerificationEmail)
                    {
                        status = (new ValidationMsg())[ResponseCode.NotVerifiedEmaild].Result;
                    }
                    else if (!string.IsNullOrEmpty(user.Password))
                    {
                        status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                    }
                    else
                    {
                        if (_SREWrapperFlag)
                        {
                            // because of this story(BA-8780)
                            using (POPlanServices client = new POPlanServices())
                            {
                                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                if (client.GetProductByCode(client.GetProductCode(user), out resultCode).ProductAttributes.Any(p => p.Key == _productCategoryKey && p.Value == _VVIP_ProductCategoryValue))
                                {
                                    status = (new ValidationMsg())[ResponseCode.VVIP_PasswordIsNotSet].Result;
                                }
                                else
                                {
                                    status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                                }
                            }
                        }
                        else
                        {
                            status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                        }

                    }


                }
                else
                {
                    VerifiEmailAddress(email);
                    user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase));
                    if (user != null && user.TerminationDate != null && user.IsActive == false)
                    {
                        status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                    }
                    else if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                    {
                        status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    }
                    else
                    {
                        status = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                    }
                }
            }

            checkemailresp.Status.Code = status.Code;
            checkemailresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
            return checkemailresp;
        }

        private void VerifiEmailAddress(string email)
        {
            var requestUrl = string.Format("{0}?e={1}&k={2}", APIURl, email, APIKey);
            var myRequest = (HttpWebRequest)WebRequest.Create(requestUrl);
            WebResponse webResponse = null;
            APIResultResponse = new APIResponse();
            try
            {
                webResponse = myRequest.GetResponse();

                using (var reader = new StreamReader(webResponse.GetResponseStream()))
                {
                    dynamic result = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<dynamic>(reader.ReadToEnd());
                    APIResultResponse.result = result["result"];
                }
            }
            catch (Exception exception)
            {
                LP.WSC.Core.Logs.Logs.Error(exception, "Email : " + email);
                LP.WSC.Core.Logs.Logs.IntegrationError("the check email- " + APIURl, "Email : " + email);
            }
            finally
            {
                if (webResponse != null)
                {
                    webResponse.Dispose();
                }
            }
        }

        public CheckMSISDNResponse CheckMSISDN(string MSISDN)
        {
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id") /*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            CheckMSISDNResponse checkmsisdnresp = new CheckMSISDNResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result
            };
            ResponseResult status = null;
            RegexUtilities regUtil = new RegexUtilities();

            string email = null;

            using (WSCEntities db = new WSCEntities())
            {
                var BookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber.Equals(MSISDN, StringComparison.CurrentCultureIgnoreCase) && z.ReservationStatus == (int)ReservationType.commit).LastOrDefault();

                if (BookedNumber != null)
                {
                    var user = db.Registration.Where(z => z.ID.Equals(BookedNumber.ID) && z.IsActive == true).FirstOrDefault();

                    if (user != null)
                    {
                        email = user.Email;

                        //if (DeviceId != null)
                        //{
                        //    new System.Threading.Tasks.Task(() => CommonUtilites.UpdateNotification(user.ID, DeviceId, "CheckEmail")).Start();
                        //}
                        if (user != null && user.TerminationDate != null)
                        {
                            status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                        }
                        else if (user.IsEmailVerified == false && string.IsNullOrEmpty(user.Password) && !SkipVerificationEmail)
                        {
                            status = (new ValidationMsg())[ResponseCode.NotVerifiedEmaild].Result;
                        }
                        else if (!string.IsNullOrEmpty(user.Password))
                        {
                            status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                        }
                        else
                        {
                            if (_SREWrapperFlag)
                            {
                                // because of this story(BA-8780)
                                using (POPlanServices client = new POPlanServices())
                                {
                                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                    if (client.GetProductByCode(client.GetProductCode(user), out resultCode).ProductAttributes.Any(p => p.Key == _productCategoryKey && p.Value == _VVIP_ProductCategoryValue))
                                    {
                                        status = (new ValidationMsg())[ResponseCode.VVIP_PasswordIsNotSet].Result;
                                    }
                                    else
                                    {
                                        status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                                    }
                                }
                            }
                            else
                            {
                                status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                            }

                        }
                    }
                }
                else
                {
                    Core.ActvationService.ActivationServiceClient client = new Core.ActvationService.ActivationServiceClient();

                    Core.ActvationService.ActivationDetailsResponse response = client.GetActivationDetails(MSISDN);
                    if (!string.IsNullOrEmpty(response.CRMCustomerID))
                    {
                        status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;

                    }
                    else
                    {
                        status = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                    }
                }
            }

            checkmsisdnresp.Status.Code = status.Code;
            checkmsisdnresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
            checkmsisdnresp.Status.Email = email;
            return checkmsisdnresp;
        }
    }
    internal class APIResponse
    {
        public string result { get; set; }
        public string reason { get; set; }
        public bool role { get; set; }
        public bool free { get; set; }
        public string email { get; set; }
        public bool success { get; set; }
    }
}