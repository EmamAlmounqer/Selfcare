using LP.WSC.Micro.Family.DataContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using RestSharp;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using Newtonsoft.Json;
using LP.WSC.DataAccess;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.Family
{
    public class Family
    {
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        public CommitResult commitReservation(List<string> bookingCode, out int responseCode)
        {
            CommitResult commitResult = new CommitResult();
            responseCode = 100;
            using (WSCEntities db = new WSCEntities())
            {
                foreach (string _bookingCode in bookingCode)
                {
                    var booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == _bookingCode).OrderByDescending(x => x.ID).FirstOrDefault();
                    if(booked_numbers.ReservationStatus==(int)ReservationType.commit)
                    {
                        responseCode = 0;
                        return commitResult;
                    }

                    string FatherSession = "";
                    int FatherRegidInt = 0;
                    IRestResponse response = null;
                    RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseCommitURL"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CommitApiURL"], Method.POST);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddParameter("bookingCode", _bookingCode, ParameterType.QueryString);

                    response = client1.Execute(request);

                    var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                    dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());

                    //Core.ActvationService.ActivationServiceClient client = new Core.ActvationService.ActivationServiceClient();
                    if (response.IsSuccessful == true)
                    {
                       
                        FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                        var FatherBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == FatherRegidInt && x.ReservationStatus == (int)ReservationType.commit);
                        Registration Registrtationdetails = db.Registration.FirstOrDefault(x => x.ID == booked_numbers.RegId);
                        AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { EmailAddress = Registrtationdetails.Email, ContactID = Convert.ToInt32(FatherRegistration.CustomerID) });


                        if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccount, in Register API , Email=" + booked_numbers.Registration.Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                            throw new ApplicationException();
                        }

                        //ServicePayment payment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.ServiceId == 22 && x.IsServiceDelivered == true && x.IsConfirmed == true && x.RegId == booked_numbers.RegId);
                        //if (payment!=null)
                        //{
                        //    booked_numbers.ServicePaymentId = payment.ID;
                        //    UserSelectedPlan UserPaln = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID);
                        //    if(UserPaln!=null)
                        //    {
                        //        UserPaln.ServicePaymentId = payment.ID;
                        //    }
                        //}
                        // booked_numbers.Registration.AccountNumber = AddAccounts.Data.AccountNo;
                        Registrtationdetails.CustomerID = FatherRegistration.CustomerID;
                        booked_numbers.CRMAccountID = AddAccounts.Data.AccountNo;


                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = FatherRegistration.CustomerID, description = "Booked Number: " + booked_numbers.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        // MSISDN = booked_numbers.BookedNumber;
                        db.SaveChanges();

                        responseCode = 0;

                    }

                    else
                    {

                        commitResult.Response.Code = int.Parse(checkResponse.ErrorCode);
                        commitResult.Response.ErrorMessage = checkResponse.ErrorMessage;
                        commitResult.Response.IsSuccess = false;
                        return commitResult;


                    }



                }
            }
            return commitResult;

        }
    }
}