using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace VideoVerification.Integration
{
    public class WebIDManager
    {
        private static string _noValue = "n/a";
        private static string _webIDBaseURL = "https://vv.virginmobile.ae";
        private static string _getActionIDService = "/cgate/multiform?customer_nr={0}&customer_passwd={1}&customer_params={2}&is_light={3}&form_controller_action={4}&transaction_id={5}&user_action_type={6}&user_data_has_change={7}&lang={8}&agb_confirm={9}&gender={10}&firstname={11}&lastname={12}&dob={13}&birthname={14}&birthplace={15}&nationality={16}&country={17}&street={18}&street_nr={19}&zip={20}&city={21}&email={22}&phone={23}&cell={24}&user_agent={25}&user_ip={26}";
        private static string _getQueueIDService = "/cgate/verifyid?action_id={0}";
        private static string _customerNo = "000210";
        private static string _customerPassword = "wh2B%25Fk68ii291MF";
        private static string _isLight = "false";
        private static string _formControllerAction = "qa";
        private static string _userActionType = "pass";
        private static int _userDataHasChange = 0;
        private static int _agbConfirm = 1;
        private static string _dobFormat = "dd.MM.yyyy";
        private static string _country = "UAE";
        private static string _userAgent = _noValue;
        private static string _city = _noValue;
        private static string _zip = _noValue;
        private static string _street_nr = _noValue;
        private static string _birthplace = _noValue;
        private static string _birthname = _noValue;
        private static string _customerParams = _noValue;

        static WebIDManager()
        {
            //TODO load config of the private values
        }
        public static Response GetVideoVerificationSession(VideoVerificationSessionRequest objVideoVerificationSession)
        {
            Response objResponse = new Response() { ActionID = string.Empty, QueueID = string.Empty };
            ResponseCode responseCode = ResponseCode.success;
            BaseResponse getActionIDResponse = GetActionID(objVideoVerificationSession);
            if (getActionIDResponse.result)
            {
                string queueID = string.Empty, errorMessage = string.Empty;
                getActionIDResponse.SerlizedMSG = JsonConvert.DeserializeObject<Msg>(getActionIDResponse.msg.ToString());

                string url = getActionIDResponse.SerlizedMSG.url;
                objResponse.ActionID = getActionIDResponse.SerlizedMSG.url.Split('?')[0].Split('/').Last();

                BaseResponse getQueueIDResponse = GetQueueID(objResponse.ActionID);
                if (getQueueIDResponse.result)
                {
                    getQueueIDResponse.SerlizedMSG = JsonConvert.DeserializeObject<Msg>(getQueueIDResponse.msg.ToString());
                    objResponse.QueueID = getQueueIDResponse.SerlizedMSG.queue;
                }
                else
                {
                    Enum.TryParse<ResponseCode>(getActionIDResponse.errType, out responseCode);
                    objResponse.ResponseCode = responseCode;
                    objResponse.RrrorMessage = getQueueIDResponse.msg.ToString();
                }
            }
            else
            {
                objResponse.RrrorMessage = getActionIDResponse.msg.ToString();
                Enum.TryParse<ResponseCode>(getActionIDResponse.errType, out responseCode);
                objResponse.ResponseCode = responseCode;

            }
            return objResponse;
        }
        private static string GetGenderMapping(Gender gender)
        {
            if (gender == Gender.Male)
            {
                return "Mr";
            }
            else
            {
                return "Mrs";
            }
        }
        private static BaseResponse GetActionID(VideoVerificationSessionRequest objVideoVerificationSession)
        {
            string gender = GetGenderMapping(objVideoVerificationSession.Gender);

            string getActionURL = string.Format(_getActionIDService, _customerNo, _customerPassword, _customerParams, _isLight, _formControllerAction,
                objVideoVerificationSession.TrasnactionID, _userActionType, _userDataHasChange, objVideoVerificationSession.Lang, _agbConfirm, gender,
                objVideoVerificationSession.FirstName, objVideoVerificationSession.LastName, objVideoVerificationSession.DOB.ToString(_dobFormat),
                _birthname, _birthplace, objVideoVerificationSession.Nationality, _country,(string.IsNullOrWhiteSpace(objVideoVerificationSession.Address)?_noValue: objVideoVerificationSession.Address), _street_nr, _zip, _city,
                objVideoVerificationSession.Email, objVideoVerificationSession.MSISDN, objVideoVerificationSession.MSISDN, _userAgent, objVideoVerificationSession.IPAddress);

            string requestURL = _webIDBaseURL + getActionURL;

            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestURL);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";

            string encodedString = string.Empty;
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                encodedString = streamReader.ReadToEnd();
            }
            byte[] data = Convert.FromBase64String(encodedString);
            string jsonResponse = Encoding.UTF8.GetString(data);
            //TODO Log request and response to database, with link to regID

            BaseResponse objResponse = JsonConvert.DeserializeObject<BaseResponse>(jsonResponse);

            return objResponse;
        }
        private static BaseResponse GetQueueID(string actionID)
        {
            string requestURL = _webIDBaseURL + string.Format(_getQueueIDService, actionID);
            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestURL);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";

            string encodedString = string.Empty;
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                encodedString = streamReader.ReadToEnd();
            }
            byte[] data = Convert.FromBase64String(encodedString);
            string jsonResponse = Encoding.UTF8.GetString(data);
            //TODO Log request and response to database, with link to regID

            BaseResponse objResponse = JsonConvert.DeserializeObject<BaseResponse>(jsonResponse);

            return objResponse;
        }
    }
    public class Response
    {
        public ResponseCode ResponseCode { set; get; }
        public string ActionID { set; get; }
        public string QueueID { set; get; }
        public string RrrorMessage { set; get; }
    }
    public class BaseResponse
    {
        public bool result { get; set; }
        public object msg { get; set; }
        public Msg SerlizedMSG { get; set; }
        public string errType { get; set; }
        public string url { get; set; }

    }

    public class Msg
    {
        public int status { get; set; }
        public string queue { get; set; }
        public string msg_txt { get; set; }
        public string url { get; set; }

    }

    public class VideoVerificationSessionRequest
    {
        public string Lang { get; set; }
        public Gender Gender { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DOB { get; set; }
        public string Nationality { get; set; } // ISO 2
        public string Address { get; set; }
        public string Email { get; set; }
        public string MSISDN { get; set; }
        public string IPAddress { get; set; }
        public string TrasnactionID { get; set; }
        public string IDNumber { get; set; }
    }
    public enum Gender
    {
        Male = 1,
        Female = 2
    }
    public enum ResponseCode : int
    {
        success = 0,
        noAccess = 1,
        actionIdToOld = 2,
        actionIdNotFound = 3,
        customerNrNotFound = 4,
        userIdNotSend = 5,
        appErr = 6,
        hideErr = 7,
        internalErr = 8,
        formFieldMatching = 9,
        formFieldValue = 10
    }
}
