using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NPS;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;

namespace LP.WSC.Micro.NPS
{
    public class NPS
    {
        private static string _baseAddress = ConfigurationManager.AppSettings["NPSBaseAddress"];
        private static string _commentCard = ConfigurationManager.AppSettings["CommentCard"];
        private static string _thankYou = ConfigurationManager.AppSettings["ThankYou"];
        private static string _submit = ConfigurationManager.AppSettings["Submit"];
        private static string _url_IOS = ConfigurationManager.AppSettings["URL_IOS"];
        private static string _url_Android = ConfigurationManager.AppSettings["URL_Android"];
        private static string _journey = ConfigurationManager.AppSettings["Journey"];
        private static string _card = ConfigurationManager.AppSettings["Card"];

        private static string _channelID = "ChannelID";
        private static string _ios = "ios";
        private static string _android = "android";

        public bool SubmitNPS(int rating, string comment, int regId, string email, out ResponseCode responseCode)
        {
            byte[] data = Encoding.ASCII.GetBytes(string.Empty);
            string msisdn = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.MNPInitial);
                if (number != null)
                {
                    msisdn = number.BookedNumber;
                }
            }
            string referer = string.Empty;
            string OS = ClientContext.Instance[_channelID];
            if (ClientContext.Instance[_channelID].ToLower() == _ios)
            {
                referer = _url_IOS;
            }
            else if (ClientContext.Instance[_channelID].ToLower() == _android)
            {
                referer = _url_Android;
            }
            string customVars = "{Journey :" + "'"+ _journey+"'"+ ", UserID :" + "'" + regId + "'" + ", OS :" + "'" + OS + "'"+"}";

            WebRequest request = WebRequest.Create(_baseAddress + $"?ccid={_card}&referer={referer}&comment_card={_commentCard}&thank_you={_thankYou}&comments={comment}&overall={rating}&submit={_submit}&customVars={customVars}");
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }
            string responseContent = null;
            using (WebResponse response = request.GetResponse())
            {
                using (Stream stream = response.GetResponseStream())
                {
                    using (StreamReader streamReader = new StreamReader(stream))
                    {
                        responseContent = streamReader.ReadToEnd();
                    }
                }
            }
            AddNPSLog(regId, rating, comment, email, msisdn, ClientContext.Instance[_channelID], HttpContext.Current.Items["UserIP"].ToString(), _journey, referer, _card);

            responseCode = ResponseCode.Success;
            return true;
        }

        private void AddNPSLog(int regId, int rating, string feedback, string email, string msisdn, string channelId, string userIP, string journey, string url, string card)
        {
            using (WSCEntities db = new WSCEntities())
            {
                db.NPSLogs.Add(new NPSLogs() { Card = card, ChannelId = channelId, Datetime = DateTime.Now, Email = email, Feedback = feedback, Journey = journey, PhoneNumber = msisdn, RegId = regId, URL = url,UserIP=userIP,Rating= rating });
                db.SaveChanges();
            }
        }
    }
}