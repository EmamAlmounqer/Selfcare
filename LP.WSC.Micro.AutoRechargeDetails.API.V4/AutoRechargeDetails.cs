using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;
using LP.WSC.DataAccess;
using LP.WSC.Core.General;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using System.Configuration;

namespace LP.WSC.Micro.AutoRechargeDetails.API.v4
{
    public class AutoRechargeDetails
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string adjustmentReason = System.Configuration.ConfigurationManager.AppSettings["ThresholdAdjustmentReason"];
        private int CounterID = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["ThresholdCounterID"]);
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];
        private int MinimumRechargeBalance = Convert.ToInt16(System.Configuration.ConfigurationManager.AppSettings["MinimumRechargeBalance"]);
        private string period = System.Configuration.ConfigurationManager.AppSettings["period"];
        /// <summary>
        /// Get Auto Recharge Details
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        //public GetAutoRechargeDetailsResponse GetAutoRechargeDetails(string MSISDN, int regId, out int responseCode)
        //{
        //    GetAutoRechargeDetailsResponse GetAutoRechargeDetailsResponseObj = new GetAutoRechargeDetailsResponse();
        //    NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();

        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        if (!MSISDN.StartsWith(COUNTRY_CODE))
        //        {
        //            MSISDN = COUNTRY_CODE + MSISDN;
        //        }
        //        var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //        if (Booked_Numbers != null)
        //        {
        //            Threshold objThreshold = db.Threshold.FirstOrDefault(x => x.RegId == Booked_Numbers.RegId && x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 1 );
        //            if (objThreshold != null)
        //            {

        //                List<string> strList = WhiteListNumber.Split(',').ToList();
        //                if (strList != null)
        //                {
        //                    string items = strList.Find(item => item == MSISDN);
        //                    if (items == null)
        //                    {
        //                        if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
        //                        {
        //                            MSISDN = TestPhoneNumber;
        //                        }
        //                    }
        //                }
        //                if (objThreshold.MinimumRechargeBalance > 0)
        //                {
        //                    //string counterID = NobillCustomerDetailsObj.GetCounterValue(MSISDN, CounterID);
        //                    GetAutoRechargeDetailsResponseObj.MinimumRechargeBalance = Convert.ToDecimal(Convert.ToDouble(10));
        //                    GetAutoRechargeDetailsResponseObj.RechargeAmount = objThreshold.Amount;
        //                    GetAutoRechargeDetailsResponseObj.AutoRechargeStatus = objThreshold.IsActive == 1 ? true : false;
        //                    GetAutoRechargeDetailsResponseObj.Response.IsSuccess = true;
        //                }
        //                else
        //                {
        //                    GetAutoRechargeDetailsResponseObj.MinimumRechargeBalance = 10;
        //                    GetAutoRechargeDetailsResponseObj.RechargeAmount = objThreshold.Amount;
        //                    GetAutoRechargeDetailsResponseObj.AutoRechargeStatus = objThreshold.IsActive == 1 ? true : false;
        //                    GetAutoRechargeDetailsResponseObj.Response.IsSuccess = true;
        //                }
        //            }
        //            else
        //            {
        //                responseCode = 0;
        //                GetAutoRechargeDetailsResponseObj.Response.IsSuccess = true;
        //                GetAutoRechargeDetailsResponseObj.RechargeAmount = 0;
        //                GetAutoRechargeDetailsResponseObj.MinimumRechargeBalance = 0;
        //                return GetAutoRechargeDetailsResponseObj;
        //            }
        //        }
        //        else
        //        {
        //            responseCode = -3;
        //            return GetAutoRechargeDetailsResponseObj;

        //        }
        //    }
        //    responseCode = 0;
        //    return GetAutoRechargeDetailsResponseObj;
        //}
        ///// <summary>
        ///// Set Auto Recharg eDetails
        ///// </summary>
        ///// <param name="MSISDN"></param>
        ///// <param name="minimumRechargeBalance"></param>
        ///// <param name="Amount"></param>
        ///// <param name="AutoRechargeStatus"> true,false(off,on)</param>
        ///// <param name="RegId"></param>
        ///// <param name="response"></param>
        ///// <returns></returns>
        //public bool SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool AutoRechargeStatus, int RegId, out int response)
        //{
        //    NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
        //    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
        //    Threshold objThreshold = new Threshold();
        //    bool resultFinal = false;
        //    decimal? ChangeminimumRechargeBalance = 0;
        //    if (!MSISDN.StartsWith(COUNTRY_CODE)) { MSISDN = COUNTRY_CODE + MSISDN; }
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.RegId == RegId);
        //        if (Booked_Numbers != null)
        //        {
        //            response = -1;
        //            List<string> strList = WhiteListNumber.Split(',').ToList();
        //            if (strList != null)
        //            {
        //                string items = strList.Find(item => item == MSISDN);
        //                if (items == null)
        //                {
        //                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
        //                    {
        //                        MSISDN = TestPhoneNumber;
        //                    }
        //                }
        //            }
        //            if (db.UserCreditCard.Any(x => x.RegID == Booked_Numbers.RegId && x.IsActive && x.PaymentType == 1))
        //            {
        //                var userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == Booked_Numbers.RegId && x.IsActive && x.PaymentType == 1);
        //                var ExpiredCreditCard = paymentGateWayAPIs.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID);
        //                if (ExpiredCreditCard == 3)
        //                {
        //                    Threshold CheckThreshold = db.Threshold.FirstOrDefault(x => x.RegId == Booked_Numbers.RegId && x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 1);
        //                    if (CheckThreshold == null)
        //                    {
        //                        if (Amount == 0)
        //                        {
        //                            HttpClientContext.Add("ResponseCode", "9");
        //                            response = 0;
        //                            return true;
        //                        }
        //                        objThreshold = new Threshold()
        //                        {
        //                            RegId = RegId,
        //                            Amount = Amount,
        //                            MinimumRechargeBalance = Convert.ToDecimal(minimumRechargeBalance),
        //                            IsActive = 1,
        //                            LastUpdate = DateTime.Now,
        //                            CardId = userCreditCard.CreditID,
        //                            TypeID = 1,
        //                            BookedNumberID = Booked_Numbers.ID


        //                        };
        //                        db.Threshold.Add(objThreshold);
        //                        db.SaveChanges();
        //                        response = 0;
        //                        return true;
        //                        //int result = NobillCustomerDetails.AddCustomerService(MSISDN, "CS.LBT_Ctr");
        //                        //if (result == 0)
        //                        //{
        //                        //    resultFinal = NobillCustomerDetailsObj.AdjustCounterBalance(MSISDN, Convert.ToDecimal(minimumRechargeBalance), Convert.ToInt16(CounterID), adjustmentReason, "");
        //                        //    if (resultFinal == true)
        //                        //    {

        //                        //        response = 0;
        //                        //        resultFinal = true;
        //                        //    }
        //                        //    else
        //                        //    {
        //                        //        db.Threshold.Remove(objThreshold);
        //                        //        db.SaveChanges();
        //                        //        response = -1;
        //                        //        resultFinal = false;
        //                        //    }
        //                        //}
        //                        //else
        //                        //{
        //                        //    db.Threshold.Remove(objThreshold);
        //                        //    db.SaveChanges();
        //                        //    response = -13;
        //                        //    resultFinal = false;
        //                        //}
        //                    }
        //                    else
        //                    {
        //                        //if (CheckThreshold.Amount == 0)
        //                        //{
        //                        //    int result = NobillCustomerDetails.AddCustomerService(MSISDN, "CS.LBT_Ctr");
        //                        //}
        //                        //string counterID = NobillCustomerDetailsObj.GetCounterValue(MSISDN, CounterID);
        //                        //ChangeminimumRechargeBalance = Convert.ToDecimal(minimumRechargeBalance) - Convert.ToInt16(Convert.ToDouble(counterID));
        //                        //resultFinal = NobillCustomerDetailsObj.AdjustCounterBalance(MSISDN, Convert.ToDecimal(ChangeminimumRechargeBalance), Convert.ToInt16(CounterID), adjustmentReason, "");
        //                        if (AutoRechargeStatus == true && Amount != 0)
        //                        {
        //                            CheckThreshold.LastUpdate = DateTime.Now;
        //                            CheckThreshold.Amount = Amount;
        //                            CheckThreshold.IsActive = 1;
        //                            CheckThreshold.CardId = userCreditCard.CreditID;
        //                            CheckThreshold.MinimumRechargeBalance = Convert.ToDecimal(minimumRechargeBalance);
        //                            db.SaveChanges();
        //                            response = 0;
        //                            resultFinal = true;
        //                        }
        //                        else
        //                        {

        //                            //int result = NobillCustomerDetails.RemoveCustomerService(MSISDN, "CS.LBT_Ctr");
        //                            //if (result == 0)
        //                            //{
        //                            CheckThreshold.LastUpdate = DateTime.Now;
        //                            CheckThreshold.Amount = 0;
        //                            CheckThreshold.MinimumRechargeBalance = 0;
        //                            CheckThreshold.IsActive = 0;
        //                            HttpClientContext.Add("ResponseCode", "9");
        //                            db.SaveChanges();
        //                            response = 0;
        //                            resultFinal = true;
        //                            //}
        //                            //else
        //                            //{
        //                            //    response = -14;
        //                            //    resultFinal = false;
        //                            //}
        //                        }
        //                    }

        //                    //        else
        //                    //        {
        //                    //        response = -1;
        //                    //        resultFinal = false;
        //                    //    }
        //                    //}

        //                }
        //                else
        //                {
        //                    response = -2;
        //                    resultFinal = false;
        //                }
        //            }
        //            else
        //            {
        //                response = -3;
        //                resultFinal = false;
        //            }

        //        }
        //        else
        //        {
        //            response = -5;
        //            resultFinal = false;
        //        }
        //        return resultFinal;
        //    }
        //}
        //public bool SetScheduleRechargeDetails(string MSISDN, decimal amount, out int response)
        //{
        //    NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
        //    //PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
        //    Threshold objThreshold = new Threshold();
        //    bool resultFinal = false;
        //    if (!MSISDN.StartsWith(COUNTRY_CODE))
        //    {
        //        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    }
        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
        //        string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
        //        int FatherRegidInt = int.Parse(FatherRegid);
        //        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1) || (x.BookedNumber == MSISDN && x.ReservationStatus == 1));
        //        int RegId = (int)RegIdForMSISDN.RegId;
        //        if (RegIdForMSISDN == null)
        //        {
        //            response = -5;
        //            resultFinal = false;
        //        }
        //        var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1) || (x.BookedNumber == MSISDN && x.ReservationStatus == 1) && x.RegId == RegId);

        //        var checkMSISDNIfActive = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //        var access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.RegID == FatherRegidInt);
        //        if ((Booked_Numbers != null && access != null) || (Booked_Numbers != null && RegId == FatherRegidInt))
        //        {
        //            response = -1;
        //            List<string> strList = WhiteListNumber.Split(',').ToList();
        //            if (strList != null)
        //            {
        //                string items = strList.Find(item => item == MSISDN);
        //                if (items == null)
        //                {
        //                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
        //                    {
        //                        MSISDN = TestPhoneNumber;
        //                    }
        //                }
        //            }
        //            //if (db.UserCreditCard.Any(x => x.RegID == FatherRegidInt && x.IsActive && x.PaymentType == 1))
        //            //{
        //            //    var userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsActive && x.PaymentType == 1); //option to link with parent card
        //            //    var ExpiredCreditCard = paymentGateWayAPIs.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID);
        //            //    if (ExpiredCreditCard == 3)
        //            //    {
        //            var CheckThreshold = db.Threshold.Where(x => x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 3);
        //            if (CheckThreshold == null)
        //            {
        //                if (amount == 0)
        //                {
        //                    HttpClientContext.Add("ResponseCode", "9");
        //                    response = 0;
        //                    return true;
        //                }
        //                objThreshold = new Threshold()
        //                {
        //                    RegId = RegId,
        //                    Amount = amount,
        //                    MinimumRechargeBalance = 0,
        //                    IsActive = 1,
        //                    LastUpdate = DateTime.Now,
        //                    //CardId = userCreditCard.CreditID,
        //                    TypeID = 3,
        //                    BookedNumberID = Booked_Numbers.ID
        //                };
        //                db.Threshold.Add(objThreshold);
        //                db.SaveChanges();

        //                using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
        //                {
        //                    DateTime FromDateNew = DateTime.Now;
        //                    var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
        //                    DateTime FirstDataOftheNextMonth = firstDayOfMonth.AddMonths(1);
        //                    //int periodInt = Int32.Parse(period);
        //                    bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, FirstDataOftheNextMonth);
        //                }
        //                //using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
        //                //{
        //                //    int periodInt = Int32.Parse(period);
        //                //    bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, DateTime.Now.AddMinutes(periodInt)); //make the period configured based on the recharge type 
        //                //                                                                                                      //TODO: log the response in the request context.
        //                //}

        //            }
        //            else
        //            {
        //                foreach (Threshold oldThreshold in CheckThreshold) // if there any threshold value it deleted first then save the new value for the same user
        //                {
        //                    oldThreshold.LastUpdate = DateTime.Now;
        //                    oldThreshold.IsActive = 0;
        //                }
        //                if (amount == 0)
        //                {
        //                    var CheckThresholdLastOneActive = db.Threshold.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.TypeID == 3 && x.IsActive == 1);
        //                    if (CheckThresholdLastOneActive != null)
        //                    {
        //                        CheckThresholdLastOneActive.IsActive = 0;
        //                        CheckThresholdLastOneActive.LastUpdate = DateTime.Now;
        //                        db.SaveChanges();
        //                        //HttpClientContext.Add("ResponseCode", "9");

        //                    }
        //                    response = 0;
        //                    return true;
        //                }
        //                objThreshold = new Threshold()
        //                {
        //                    RegId = RegId,
        //                    Amount = amount,
        //                    MinimumRechargeBalance = 0,
        //                    IsActive = 1,
        //                    LastUpdate = DateTime.Now,
        //                    //CardId = userCreditCard.CreditID,
        //                    TypeID = 3,
        //                    BookedNumberID = Booked_Numbers.ID
        //                };
        //                db.Threshold.Add(objThreshold);
        //                db.SaveChanges();

        //                using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
        //                {
        //                    DateTime FromDateNew = DateTime.Now;
        //                    var firstDayOfMonth = new DateTime(FromDateNew.Year, FromDateNew.Month, 1);
        //                    DateTime FromDate = firstDayOfMonth.AddMonths(-1);
        //                    DateTime FirstDataOftheNextMonth = firstDayOfMonth.AddMonths(1);
        //                    //int periodInt = Int32.Parse(period);
        //                    bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, FirstDataOftheNextMonth);
        //                }
        //                //using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
        //                //{
        //                //    int periodInt = Int32.Parse(period);
        //                //    bool scheduleResponse = client.ScheduleRecharge(objThreshold.Id, DateTime.Now.AddMinutes(periodInt)); //make the period configured based on the recharge type 
        //                //                                                                                                      //TODO: log the response in the request context.
        //                //}
        //                if (checkMSISDNIfActive == null) // if the number is not active he will take ontime recharge
        //                {
        //                    AutoRechargeDetails _oneTime = new AutoRechargeDetails();
        //                    _oneTime.OneTime(MSISDN, amount, out response);
        //                    if (response != 0)
        //                    {
        //                        response = -1;
        //                        resultFinal = false;
        //                    }

        //                }

        //                //if (amount > 0)
        //                //{
        //                //    CheckThreshold.Amount = amount;

        //                //    db.SaveChanges();

        //                //}
        //                //else // disable recharge
        //                //{
        //                //    CheckThreshold.IsActive = 0;
        //                //    db.SaveChanges();
        //                //}
        //                response = 0;
        //                resultFinal = true;
        //            }

        //        }
        //        //    else
        //        //    {
        //        //        response = -2;
        //        //        resultFinal = false;
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    response = -3;
        //        //    resultFinal = false;
        //        //}

        //        //}
        //        else
        //        {
        //            response = -5;
        //            resultFinal = false;
        //        }
        //        return resultFinal;
        //    }
        //}
        //public bool OneTime(string MSISDN, decimal amount, out int response)
        //{
        //    // NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
        //    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
        //    Threshold objThreshold = new Threshold();
        //    bool resultFinal = false;
        //    if (!MSISDN.StartsWith(COUNTRY_CODE))
        //    {
        //        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    }
        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
        //        string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
        //        int FatherRegidInt = int.Parse(FatherRegid);
        //        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3) && x.BookingStatus == 1 || (x.BookedNumber == MSISDN && x.ReservationStatus == 1));
        //        int RegId = (int)RegIdForMSISDN.RegId;
        //        if (RegIdForMSISDN == null)
        //        {
        //            response = -5;
        //            resultFinal = false;
        //        }
        //        // var checkMSISDNIfActive = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //        var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => (x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1) || (x.BookedNumber == MSISDN && x.ReservationStatus == 1) && x.RegId == RegId);
        //        var access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.RegID == FatherRegidInt);
        //        if ((Booked_Numbers != null && access != null) || (Booked_Numbers != null && RegId == FatherRegidInt))
        //        {
        //            response = -1;
        //            List<string> strList = WhiteListNumber.Split(',').ToList();
        //            if (strList != null)
        //            {
        //                string items = strList.Find(item => item == MSISDN);
        //                if (items == null)
        //                {
        //                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
        //                    {
        //                        MSISDN = TestPhoneNumber;
        //                    }
        //                }
        //            }
        //            //if (db.UserCreditCard.Any(x => x.RegID == FatherRegidInt && x.IsActive && x.PaymentType == 1))
        //            //{
        //            //    var userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsActive && x.PaymentType == 1); //option to link with parent card
        //            //    var ExpiredCreditCard = paymentGateWayAPIs.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID);
        //            //    if (ExpiredCreditCard == 3)
        //            //    {

        //            int regId = RegId;


        //            // List the selected types


        //            //Get the customer already selected add ons
        //            var customerAddOns = db.UserSelectedAddOns.Where(p => p.RegID == regId && p.ProcessID == 2 && p.StatusId == 1 && p.BookedNumberId == Booked_Numbers.ID).OrderByDescending(p => p.CreationDate).FirstOrDefault();

        //            //Remove the un selected Add ons in case it is not paid

        //            if (customerAddOns != null /*&& customerAddOns.ServicePaymentId == null*/)
        //            {
        //                db.UserSelectedAddOnsDetails.RemoveRange(customerAddOns.UserSelectedAddOnsDetails);
        //                db.UserSelectedAddOns.Remove(customerAddOns);
        //            }


        //            var userAddOn = new UserSelectedAddOns() { RegID = regId, CreationDate = DateTime.Now, ProcessID = 2, StatusId = 1, BookedNumberId = Booked_Numbers.ID };
        //            userAddOn.UserSelectedAddOnsDetails = new List<UserSelectedAddOnsDetails>();
        //            userAddOn.UserSelectedAddOnsDetails.Add(new UserSelectedAddOnsDetails()
        //            {
        //                AddOnID = 2,
        //                Value = amount.ToString()
        //            });
        //            db.UserSelectedAddOns.Add(userAddOn);
        //            db.SaveChanges();


        //            response = 0;
        //            resultFinal = true;
        //            //}
        //            //else
        //            //{

        //            //    response = -2;
        //            //    resultFinal = false;
        //            //}

        //            //}
        //            //else
        //            //{
        //            //    response = -3;
        //            //    resultFinal = false;

        //            //}
        //        }
        //        else
        //        {
        //            response = -5;
        //            resultFinal = false;
        //        }
        //        return resultFinal;
        //    }
        //}
        ///// <summary>
        ///// can't be used now
        ///// </summary>
        ///// <param name="transactionNumber"></param>
        ///// <returns></returns>
        //public ConfirmRechargeResponse ConfirmRecharge(int transactionNumber)
        //{
        //    return new ConfirmRechargeResponse();
        //}
        ///// <summary>
        ///// if the user low balance customer (trigger from nobil)
        ///// </summary>
        ///// <param name="msisdn"></param>
        ///// <param name="responseCode"></param>
        ///// <returns></returns>
        public bool AutomaticRechargeFromCard(string msisdn, decimal Amount, out int responseCode)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            AccountData accountDetails = null;
            // UserCreditCard userCreditCard=null;
            string ChannelID = "Web";
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }
            string emailAddresss = string.Empty;

            bool operationStatus = false;
            responseCode = 6;
            using (var db = new WSCEntities())
            {

                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1);


                if (Booked_Numbers != null)
                {
                    Registration user = db.Registration.FirstOrDefault(x => x.ID == Booked_Numbers.RegId && x.IsActive);
                    List<string> strList = WhiteListNumber.Split(',').ToList();
                    if (strList != null)
                    {
                        string items = strList.Find(item => item == msisdn);
                        if (items == null)
                        {
                            if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                            {
                                msisdn = TestPhoneNumber;
                            }
                        }
                    }
                    var nobillRechargeConfiguration = db.NobillRechargeConfiguration.FirstOrDefault(x => x.ID == (int)RechargService.Plan_Price_Auto_Refill);
                    const int WaitingpaymentconfirmationThresholdRecord = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                    // if(paymentTypeId == 3)
                    // {
                    //     var Access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID);
                    //     if (Access!=null)

                    //         {
                    //         userCreditCard = db.UserCreditCard.FirstOrDefault(ccr => ccr.RegID == Access.RegID && ccr.IsActive);
                    //         }
                    // }

                    //else
                    // {

                    //    userCreditCard = db.UserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive);
                    // }
                    List<UserCreditCard> ListOfUserCreditCard = db.UserCreditCard.Where(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive).ToList();
                    if (ListOfUserCreditCard.Count > 0 && ListOfUserCreditCard != null)
                    {
                        UserCreditCard userCreditCard = ListOfUserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive && ccr.SupportRecurringPayment == true);
                        if (userCreditCard == null) userCreditCard = ListOfUserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive );
                        if (userCreditCard != null)
                        {
                            emailAddresss = user.Email;
                            Threshold itemThreshold = db.Threshold.FirstOrDefault(x => x.RegId == Booked_Numbers.RegId && x.BookedNumberID == Booked_Numbers.ID && x.IsActive == 1);
                            if (itemThreshold != null)
                            {
                                if(itemThreshold.CardId!=null && itemThreshold.CardId!=0)
                                {
                                    UserCreditCard ThresholdCard = ListOfUserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive && ccr.CreditID == itemThreshold.CardId);
                                    if(ThresholdCard!=null)
                                    {
                                        userCreditCard = ThresholdCard;
                                    }
                                }
                                int AllowedRecurringPayment = userCreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(userCreditCard.CreditID) : 2;
                                if (AllowedRecurringPayment != 0)
                                {
                                    HttpClientContext.Add("uniqueDeviceId", emailAddresss);
                                    HttpClientContext.Add("ResponseCode", "CreditCardNotSupportRecurringPayment");
                                    itemThreshold.IsActive = 0;
                                    db.SaveChanges();
                                    responseCode = -16;
                                    return false;

                                }
                                itemThreshold.Status = WaitingpaymentconfirmationThresholdRecord;
                                decimal VATPercent = decimal.Parse(ConfigurationManager.AppSettings["VATPercent"]);
                                decimal? amount = itemThreshold.Amount + (itemThreshold.Amount * VATPercent);
                                //--------------------------------------------Check If the AutoPlanTop True And The Amount From Po Higher The Threshold Amount we will take the Po Amount-------------------- 
                                if (itemThreshold.TopUpPlanAmount == true && Amount > itemThreshold.Amount)
                                {
                                    amount = Amount + (Amount * VATPercent);
                                }
                                //--------------------------------------------------------------------------------------------------------------------------------------------------------
                                if (amount != 0)
                                {
                                    
                                    if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                                    {
                                        responseCode = -15;
                                        HttpClientContext.Add("uniqueDeviceId", emailAddresss);
                                        HttpClientContext.Add("ResponseCode", "-7100");
                                        return false;
                                    }
                                    string BenefitedUID = user.AccountNumber;
                                    if (Booked_Numbers != null && (Booked_Numbers.CRMAccountID != null && Booked_Numbers.CRMAccountID != string.Empty))
                                    {
                                        BenefitedUID = Booked_Numbers.CRMAccountID;
                                    }
                                    string MainUaid = user.AccountNumber;
                                    if (MainUaid == null)
                                    {
                                        MainUaid = Booked_Numbers.CRMAccountID;
                                    }

                                    List<PaymentItem> lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = Convert.ToDecimal(amount), CallbackData = "", ServiceType = Core.wsPaymentGateWay.eServiceTypes.THRESHOLD_TOPUP } };
                                    PaymentRequest paymentRequest = new PaymentRequest();
                                    paymentRequest.Items = lstpayment.ToArray();
                                    paymentRequest.EmailAddresss = user.Email;
                                    paymentRequest.UserIp = "10.0.0.0";
                                    paymentRequest.UID = MainUaid;
                                    paymentRequest.Channel = ChannelID;
                                    paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                                    var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                    else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.THRESHOLD_TOPUP.ToString();
                                    paymentRequest.CardId = userCreditCard.CreditID;
                                    paymentRequest.PaymentTransActionId = -1;
                                    paymentRequest.IsOnlinePayment = false;


                                     PaymentClientResponse paymentresponse = paymentgateway.Pay(paymentRequest, msisdn);
                                    //PaymentClientResponse paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.THRESHOLD_TOPUP.ToString(), user.Email, -1, "", "", msisdn, "", "10.0.0.0", lstpayment.ToArray(), user.AccountNumber);
                                    if (paymentresponse.Status == "-11")
                                    {
                                        responseCode = -11;
                                        return false;
                                    }
                                    if (Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        responseCode = -12;
                                        HttpClientContext.Add("ResponseCode", "-12");//INSUFFICIENTFUNDS
                                        return false;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.Status) == 13)
                                    {
                                        responseCode = -7;
                                        HttpClientContext.Add("ResponseCode", "-7");//Spendlimitreached
                                        return false;
                                    }
                                    ThresholdTransaction thresholdTransaction = AddNewThresholdTransaction(itemThreshold.Id, paymentresponse.PaymentTransactionsId, db);
                                    var obj = new ServicePayment
                                    {
                                        ServiceId = (int)eServiceTypes.THRESHOLD_TOPUP,
                                        IsServiceDelivered = false,
                                        MSISDN = msisdn,
                                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                        Amount = amount,
                                        ChannelId = ChannelID,
                                        CreationDate = DateTime.Now,
                                        RegId = Booked_Numbers.RegId
                                    };
                                    db.ServicePayment.Add(obj);
                                    db.SaveChanges();

                                    if (paymentresponse.Status.Equals("9", StringComparison.OrdinalIgnoreCase))
                                    {
                                        var paymentsManagement = new PaymentsManagement();
                                        if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(paymentresponse.PaymentTransactionsId, db))
                                        {
                                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                                            //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                            DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                            string comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                            int accountAdjustment = responseCode = CreditManagementAPIs.AccountAdjustment(msisdn, Convert.ToDecimal(amount), paymentresponse.OrderId/*Guid.NewGuid().ToString()*/, nobillRechargeConfiguration.Adjustment_Reason, nobillRechargeConfiguration.Adjustment_Type, comment);
                                            if (accountAdjustment == 0 || accountAdjustment == 15)
                                            {
                                                obj.IsServiceDelivered = true;
                                                itemThreshold.Status = (int)RechargServiceStatus.Confirmcharged;
                                                thresholdTransaction.StatusId = (int)RechargServiceStatus.Confirmcharged;
                                                db.SaveChanges();
                                                responseCode = 0;
                                                operationStatus = true;

                                            }
                                            else
                                            {
                                                obj.IsServiceDelivered = false;
                                                thresholdTransaction.StatusId = (int)RechargServiceStatus.PaidNotCharged;
                                                itemThreshold.Status = (int)RechargServiceStatus.PaidNotCharged;
                                                db.SaveChanges();
                                                responseCode = -6;
                                            }

                                        }
                                        else if (paymentresponse.Status.Equals("0", StringComparison.OrdinalIgnoreCase))
                                        {
                                            obj.IsServiceDelivered = false;
                                            itemThreshold.Status = (int)RechargServiceStatus.Failed;
                                            thresholdTransaction.StatusId = (int)RechargServiceStatus.Failed;
                                            db.SaveChanges();
                                            responseCode = -7;
                                        }
                                        db.SaveChanges();
                                    }

                                }
                                else
                                {
                                    operationStatus = true;
                                    responseCode = 0;
                                }
                                //}
                                //else {

                                //    LP.WSC.Core.Logs.Logs.IntegrationError("AutomaticRechargeFromCard", "StatusCode: " + 100, "The Balance That Get From Nobill Is Bigger than Minimum Recharge Balance for the User.");
                                //    responseCode = 100;
                                //}

                            }
                            //else {
                            //    LP.WSC.Core.Logs.Logs.IntegrationError("AutomaticRechargeFromCard", "StatusCode: " + finalData, accountDetails.response_description);
                            //    responseCode = 100;
                            //}


                            else
                            {
                                responseCode = -2;

                            }
                        }
                        else
                        {
                            responseCode = -3;
                        }
                    }
                    else
                    {
                        responseCode = -3;
                    }
                }
                else
                {
                    responseCode = -5;
                    HttpClientContext.Add("ResponseCode", "-5");//number not found

                }
            }
            HttpClientContext.Add("uniqueDeviceId", emailAddresss);//to NotificationEngine
            return operationStatus;
        }
        ///// <summary>
        ///// Add New Threshold Transaction log
        ///// </summary>
        ///// <param name="thresholdId"></param>
        ///// <param name="transId"></param>
        ///// <param name="db"></param>
        ///// <returns></returns>
        private ThresholdTransaction AddNewThresholdTransaction(int thresholdId, int transId, WSCEntities db)
        {
            var thresholdTransaction = new ThresholdTransaction()
            {
                ThresholdId = thresholdId,
                PaymentTransactionId = transId,
                CreationDate = DateTime.Now,
                StatusId = (int)RechargServiceStatus.Initial,
                CheckPaymentDate = DateTime.Now,
            };
            db.ThresholdTransaction.Add(thresholdTransaction);
            db.SaveChanges();
            var returnData = db.ThresholdTransaction.FirstOrDefault(x => x.Id == thresholdTransaction.Id);
            return returnData;

        }

        //public Scheduled Scheduled(string MSISDN)
        //{
        //    NobillCustomerDetails NobillCustomerDetailsObj = new NobillCustomerDetails();
        //    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
        //    Threshold objThreshold = new Threshold();
        //    Scheduled resultFinal = new Scheduled();
        //    if (!MSISDN.StartsWith(COUNTRY_CODE))
        //    {
        //        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    }
        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
        //        string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
        //        int FatherRegidInt = int.Parse(FatherRegid);
        //        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && ((x.ReservationStatus == 3 && x.BookingExpiryDate > DateTime.Now) || x.BookingStatus == 1));

        //        if (RegIdForMSISDN == null)
        //        {
        //            resultFinal.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //            return resultFinal;
        //        }
        //        int RegId = (int)RegIdForMSISDN.RegId;
        //        var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.RegId == RegId);

        //        // var checkMSISDNIfActive = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
        //        var access = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_Numbers.ID && x.RegID == FatherRegidInt);
        //        if ((Booked_Numbers != null && access != null) || (Booked_Numbers != null && RegId == FatherRegidInt))
        //        {
        //            var _threshold = db.Threshold.FirstOrDefault(x => x.RegId == RegId && x.IsActive == 1 && x.TypeID == 3);
        //            if (_threshold != null)
        //            {
        //                resultFinal = new Scheduled()
        //                {
        //                    Amount = (decimal)_threshold.Amount,
        //                    MSISDN = MSISDN


        //                };

        //                resultFinal.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //            }
        //            else
        //            {
        //                resultFinal = new Scheduled()
        //                {
        //                    Amount = 0,
        //                    MSISDN = MSISDN


        //                };
        //                resultFinal.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            }
        //        }
        //    }
        //    return resultFinal;

        //}
    }
}