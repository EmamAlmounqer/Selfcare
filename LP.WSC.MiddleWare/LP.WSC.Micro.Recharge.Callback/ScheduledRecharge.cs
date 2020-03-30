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
            int FatherCreditCardId = 0;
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

                        Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == objThreshold.BookedNumberID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        if (bookedNumber == null)
                        {
                            return;
                        }
                        if (objThreshold.IsActive != null && objThreshold.IsActive == 1)
                        {
                            //if (ConfigurationManager.AppSettings["ScheduleNextMonth"]?.ToString().ToLower() == true.ToString())
                            //{
                                using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                                {
                                    int periodInt = Int32.Parse(period);
                                    bool scheduleResponse = client.ScheduleRecharge(thresholdID, DateTime.Now.AddMonths(periodInt)); //make the period configured based on the recharge type 
                                                                                                                                      //TODO: log the response in the request context.
                                }
                            //}

                            int FatheRegId = bookedNumber.Access.Select(x => x.RegID).FirstOrDefault();
                            FatherCreditCardId = db.UserCreditCard.FirstOrDefault(x => x.RegID == FatheRegId && x.IsActive && x.CreditID == objThreshold.CardId).CreditID;
                            if (FatherCreditCardId != 0)
                            {
                                objThreshold.CardId = FatherCreditCardId;
                                db.SaveChanges();
                            }

                            if ((objThreshold.CardId != null && objThreshold.CardId.Value > 0) || FatherCreditCardId != 0)
                            {


                                RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRechargeURL"]);
                                RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RechargeFromOtherCardApiURL"], Method.POST);
                                request.AddHeader("Sectokn", ConfigurationManager.AppSettings["Sectokn"]);
                                request.AddHeader("Userip", "00.1.0.0");
                                request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                request.AddParameter("MSISDN", bookedNumber.BookedNumber, ParameterType.QueryString);
                                request.AddParameter("amount", objThreshold.Amount, ParameterType.QueryString);
                                request.AddParameter("thresholdID", objThreshold.Id, ParameterType.QueryString);
                                IRestResponse response = client1.Execute(request);

                            }

                        }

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