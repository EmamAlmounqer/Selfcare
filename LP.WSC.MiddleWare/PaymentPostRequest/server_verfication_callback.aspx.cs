using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using System.Configuration;
using LP.Core.Utilities;
using LP.Core.Utilities.Logging;

namespace PaymentPostRequest
{
    public partial class server_verfication_callback : System.Web.UI.Page
    {
    
        protected void Page_Load(object sender, EventArgs e)
        {
            ConfirmCommitReservation();
        }
        public void ConfirmCommitReservation()
        {
            string NCERROR = "";
            string PAYID = "";
            string ORDERID = "";
            string STATUS = "";
            // string [] keys = Request.Form.AllKeys;
            if (!string.IsNullOrEmpty(Request.Form["NCERROR"]))
            {
                NCERROR = Request.Form["NCERROR"];
            }
            if (!string.IsNullOrEmpty(Request.Form["PAYID"]))
            {
                PAYID = Request.Form["PAYID"];
            }
            if (!string.IsNullOrEmpty(Request.Form["ORDERID"]))
            {
                ORDERID = Request.Form["ORDERID"];
            }
            if (!string.IsNullOrEmpty(Request.Form["STATUS"]))
            {
                STATUS = Request.Form["STATUS"];
            }
            try
            {
                if (Session["LoginID"] == null)
                    connect();
                string Value = "";
                Value = CallRequest(ORDERID, STATUS);
              


                if (Value.ToString() == ConfigurationManager.AppSettings["UnauthorizedCall"] || Value.ToString() == ConfigurationManager.AppSettings["LoginIdExpired"])
                {
                    connect();
                    CallRequest(ORDERID, STATUS);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void connect()
        {
            LPLogger.Information(string.Format("Invoke method {0}", "connect"));
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["connectrequest"] + "?username=" + ConfigurationManager.AppSettings["username"] + "&password=" + ConfigurationManager.AppSettings["password"]);

                request.Headers.Add("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
                //string postData = "username=wsc&password=P@ssw0rd0";
                // var data = Encoding.ASCII.GetBytes(postData);
                request.Method = "GET";
                request.ContentType = "application/x-www-form-urlencoded";
                //request.ContentLength = data.Length;
                //using (var stream = request.GetRequestStream())
                //{
                //    stream.Write(data, 0, data.Length);
                //}
                var response_ReConn = (HttpWebResponse)request.GetResponse();
                var responseString_ReConn = new StreamReader(response_ReConn.GetResponseStream()).ReadToEnd();
                string xx = responseString_ReConn.ToString().Substring(responseString_ReConn.IndexOf("\"LoginID\":"));
                string id = xx.Substring(11);
                string loginId = id.Remove(id.IndexOf("\""), 2);
                Session["LoginID"] = loginId;
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);
            }
        }

        private string CallRequest(string ORDERID, string STATUS)
        {
            string Value = "";

            LPLogger.Information(string.Format("Invoke method {0},Time {1} ,Parameter:ORDERID={2} And STATUS={3}", "CallRequest", DateTime.Now, ORDERID, STATUS));
           try
           {
               if (Convert.ToInt32(STATUS.Trim()) == 9 || Convert.ToInt32(STATUS.Trim()) == 2 || Convert.ToInt32(STATUS.Trim()) == 6 || Convert.ToInt32(STATUS.Trim()) == 61)
               {
                   HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["request"] + "?ORDERID=" + ORDERID + "&STATUS=" + STATUS + "");
                   request.Headers.Add("LoginID", (string)Session["LoginID"]);

                   request.Headers.Add("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
                   request.Headers.Add("UserIP", "127.0.0.1");
                   //string postData = "ORDERID=" + ORDERID + "&STATUS=" + STATUS + "";
                   //var data = Encoding.ASCII.GetBytes(postData);
                   request.Method = "GET";
                   request.ContentType = "application/x-www-form-urlencoded";
                   // request.ContentLength = data.Length;

                   //using (var stream = request.GetRequestStream())
                   //{
                   //    stream.Write(data, 0, data.Length);
                   //}
                   var response = (HttpWebResponse)request.GetResponse();

                   var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                   string CodeValue = "";

                   if (responseString.Contains("\"Code\"" + ":"))
                   {

                       CodeValue = responseString.Substring(responseString.IndexOf("\"Code\"" + ":"));
                       int index = CodeValue.IndexOf(',') - CodeValue.IndexOf(":");
                       Value = CodeValue.Substring(CodeValue.IndexOf(":") + 1, index - 1);

                   }
               }
               else if (Convert.ToInt32(STATUS.Trim()) == 6 || Convert.ToInt32(STATUS.Trim()) == 63)
               {
                   HttpWebRequest request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["request"] + "?ORDERID=" + ORDERID + "&STATUS=" + STATUS + "");
                   request.Headers.Add("LoginID", (string)Session["LoginID"]);

                   request.Headers.Add("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
                   request.Headers.Add("UserIP", "127.0.0.1");
                   //string postData = "ORDERID=" + ORDERID + "&STATUS=" + STATUS + "";
                   //var data = Encoding.ASCII.GetBytes(postData);
                   request.Method = "GET";
                   request.ContentType = "application/x-www-form-urlencoded";
                   // request.ContentLength = data.Length;

                   //using (var stream = request.GetRequestStream())
                   //{
                   //    stream.Write(data, 0, data.Length);
                   //}
                   var response = (HttpWebResponse)request.GetResponse();

                   var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                   string CodeValue = "";

                   if (responseString.Contains("\"Code\"" + ":"))
                   {

                       CodeValue = responseString.Substring(responseString.IndexOf("\"Code\"" + ":"));
                       int index = CodeValue.IndexOf(',') - CodeValue.IndexOf(":");
                       Value = CodeValue.Substring(CodeValue.IndexOf(":") + 1, index - 1);
                   }

               }
           }
           catch (Exception ex)
           {
               LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

           }
           return Value;
        }
    }
}