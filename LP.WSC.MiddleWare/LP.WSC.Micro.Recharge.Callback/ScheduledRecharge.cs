using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Linq;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using RestSharp;
using LP.WSC.Core.SessionsManagement;
using Newtonsoft.Json;
using System.Configuration;

namespace LP.WSC.Micro.Recharge.Callback
{
    public class ScheduledRecharge : IScheduledRecharge
    {
        private string period = System.Configuration.ConfigurationManager.AppSettings["period"];

        public void ScheduleRecharge(int thresholdID)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "thresholdID", thresholdID } };
            LP.WSC.Micro.DataContact.RechargeAccountBalance.booleanResult returnParam = new LP.WSC.Micro.DataContact.RechargeAccountBalance.booleanResult();
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    try
                    {
                        var objThreshold = db.Threshold.FirstOrDefault(x => x.Id == thresholdID);
                        string MSISDN = db.Booked_Numbers.FirstOrDefault(x => x.ID == objThreshold.BookedNumberID && x.ReservationStatus == 3 && x.BookingStatus == 1)?.BookedNumber;
                        if (objThreshold.IsActive != null && objThreshold.IsActive == 1)
                        {
                            using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                            {
                                int periodInt = Int32.Parse(period);
                                bool scheduleResponse = client.ScheduleRecharge(thresholdID, DateTime.Now.AddMonths(periodInt)); //make the period configured based on the recharge type 
                                                                                                                         //TODO: log the response in the request context.
                            }
                            if (objThreshold.CardId != null && objThreshold.CardId.Value > 0  )
                            {
                                

                                int responseCode = 0;
                                RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRechargeURL"]);
                                RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RechargeFromOtherCardApiURL"], Method.POST);
                                //var request = new RestRequest(Method.POST);
                                request.AddHeader("Sectokn", ConfigurationManager.AppSettings["Sectokn"]);
                                request.AddHeader("Userip", "00.1.0.0");
                                request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
                                request.AddParameter("amount", objThreshold.Amount, ParameterType.QueryString);
                                request.AddParameter("thresholdID", objThreshold.Id, ParameterType.QueryString);
                                IRestResponse response = client1.Execute(request);



                                //IRestResponse response = null;
                                //RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRechargeURL"]);
                                //RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RechargeFromOtherCardApiURL"], Method.POST);
                                //request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                //request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                //request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                //request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                //request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                //request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                //request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                //request.AddParameter("MSISDN", objThreshold.Booked_Numbers, ParameterType.QueryString);
                                //request.AddParameter("amount", objThreshold.Amount, ParameterType.QueryString);
                                // request.AddParameter("thresholdID", thresholdID, ParameterType.QueryString);

                                //response = client1.Execute(request);

                                var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                                dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());

                            }

                            //else
                            //{
                            //    IRestResponse response = null;
                            //    RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRechargeURL"]);
                            //    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RechargeApiURL"], Method.POST);
                            //    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                            //    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                            //    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                            //    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                            //    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                            //    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                            //    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                            //    request.AddParameter("MSISDN", objThreshold.Booked_Numbers, ParameterType.QueryString);
                            //    request.AddParameter("amount", objThreshold.Amount, ParameterType.QueryString);

                            //    response = client1.Execute(request);

                            //    var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                            //    dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
                            //}
                        }



                        //TODO : create and call new method that do simply do a recharge but with option to specify the CC which might be parent or customer card.
                        // we need to make sure to retrive the threshold record by id, make sure that it is active. 


                        //if the threshold is active, schedule for next month.
                        //if (false)
                        //{
                        //    using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                        //    {
                        //        bool scheduleResponse = client.ScheduleRecharge(thresholdID, DateTime.Now.AddMonths(1)); //make the period configured based on the recharge type 
                        //                                                                                                 //TODO: log the response in the request context.
                        //    }
                        //}


                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                        returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    }

                }

            }
            catch (FaultException ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
            }
            catch (SessionTimeOutException stoe)
            {
                LP.WSC.Core.Logs.Logs.Error(stoe, null);
                returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
            }
            catch (UnAuthorizedException e)
            {
                LP.WSC.Core.Logs.Logs.Error(e, null);
                returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
            }
            catch (LoginIdExpireException)
            {
                returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);

                returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
            }
        }
    }
}