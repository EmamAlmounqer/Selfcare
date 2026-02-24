using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.WebComplaints;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Web;
using Method = RestSharp.Method;

namespace LP.WSC.Micro.WebComplaints.API
{
    public class WebComplaintsOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string TestOTP = System.Configuration.ConfigurationManager.AppSettings["TestOTP"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string DummyPhoneNumberForFrindiNumbers = ConfigurationManager.AppSettings["DummyPhoneNumberForFrindiNumbers"].ToString();
        private static List<string> _lstVirginDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _lstFRiEnDiDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiEnDiDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static string DummyPhoneNumberForNONVirginNumbers = ConfigurationManager.AppSettings["DummyPhoneNumberForNONVirginNumbers"].ToString();
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");
        public CheckCustomerWithOTPResponse CheckCustomerWithOTP(string MSISDN, string process)
        {
            CheckCustomerWithOTPResponse Results = new CheckCustomerWithOTPResponse();
            string verficationCode = string.Empty;
            NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails;
            SubscribtionData subscribtionDetails = null;
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            if (!string.IsNullOrEmpty(process) && process.ToLower() == "bill_payment")
            {
                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked)
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.Blocked].Result;
                        return Results;

                    }
                    
                    if (subscribtionDetails.subscriptiontype == ConfigurationManager.AppSettings["HBBSubType"])
                    {
                        Results.ISHBB = true;

                        RestClient client = new RestClient(ConfigurationManager.AppSettings["HbbCasBaseAddress"]);
                        RestRequest request = new RestRequest("/api/hbb/customerDetails", Method.POST); // Change to GET if needed

                        request.AddParameter("msisdn", MSISDN, ParameterType.GetOrPost);

                        IRestResponse response = client.Execute(request);

                        Console.WriteLine(response.Content);

                        if (response.StatusCode != HttpStatusCode.OK)
                        {
                            Results.Response = new ValidationMsg()[ResponseCode.LpGeneralerror].Result;
                            return Results;
                        }

                        HBBResponseAPIResponse hbbResponse =
                            JsonConvert.DeserializeObject<HBBResponseAPIResponse>(response.Content);

                        if (hbbResponse.contactNumber != null)
                        {
                            hbbResponse.contactNumber =
                                CommonUtilites.AddCountryCodeToMSISDN(hbbResponse.contactNumber);

                            Results.ContactNumber = hbbResponse.contactNumber;

                            string maskContactNumber = MaskContactNumber(hbbResponse.contactNumber);
                            Results.MaskContactNumber = maskContactNumber;
                        }
                    }

                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.NumberIsTerminatedOrIncorrect].Result;
                    return Results;
                }

                string ProductCode = "1";
                string value;
                int PropertyValue = NobillCustomerDetails.GetPropertyValue(MSISDN, "ProductCode", out value);
                if (value != null)
                    ProductCode = value;

                if (ProductCode != "10")
                {
                    if (ProductCode != "11")
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.BillPaymentForpostpaidAccountOnly].Result;
                        return Results;
                    }
                }
            }

            WSCEntities db = new WSCEntities();
            VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1);
            if (ExistVerification != null)
            {
                if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                    return Results;
                }
                ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                if (ExistVerification.RetryCount > RetryRequestOTPCount)
                {
                    ExistVerification.RetryCount = 1;
                }
                ExistVerification.LastRetryDatetime = DateTime.Now;
                verficationCode = ExistVerification.Code;
                db.SaveChanges();

            }

            else
            {
                int retryCount = 1;
                VerificationOTP oldVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);
                if (oldVerification != null)
                {
                    if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                        return Results;
                    }
                    retryCount = (oldVerification.RetryCount ?? 1) + 1;
                    if (retryCount > RetryRequestOTPCount)
                    {
                        retryCount = 1;
                    }
                }

                verficationCode = CommonUtilites.GeneratePin();
                //ADD RECORD TO VERFICATION TABLE
                VerificationOTP verficationOTPTbl = (new VerificationOTP
                {
                    MSISDN = MSISDN,
                    Code = verficationCode,
                    CodeDateTime = DateTime.Now,
                    ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                    Status = 1,
                    RetryCount = retryCount,
                    LastRetryDatetime = DateTime.Now
                });
                db.VerificationOTP.Add(verficationOTPTbl);
                db.SaveChanges();
            }


            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();

            parameterList = new List<EventParam>();
            parameterList.Add(new EventParam() { Name = "VerficationCode", Value = verficationCode });
            parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = VerficationCodeExpiryPeriod });
            parameterList.Add(new EventParam() { Name = "Lang", Value = "en" });
            //parameterList.Add(new EventParam() { Name = "MSISDN", Value = MSISDN });

            notification.CallNotification("Complaints/OTP", MSISDN, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            //}
            //else
            //{
            //    Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            //}

            return Results;

        }

        public booleanResult VerifyOTP(string MSISDN, string OTP)
        {
            booleanResult Results = new booleanResult();
            WSCEntities db = new WSCEntities();
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            VerificationOTP ExistVerification = db.VerificationOTP.FirstOrDefault(p => p.MSISDN == MSISDN && p.Code == OTP && p.Status == 1);
            if (ExistVerification != null || OTP == TestOTP)
            {
                if ((ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now) || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP))
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Results;
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                    return Results;
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                return Results;
            }


        }

        public SubmitTicketResponse SubmitTicket(string PhoneNo, string Summary, string Description, string TicketCategory, string TicketSubCategory, string ContactPhone, string Email, string OTP)
        {

            int Brand;
            string subscriptionType;
            SubmitTicketResponse Results = new SubmitTicketResponse();
            WSCEntities db = new WSCEntities();
            if (!PhoneNo.StartsWith(COUNTRY_CODE)) PhoneNo = CommonUtilites.AddCountryCodeToMSISDN(PhoneNo);
            VerificationOTP ExistVerification = db.VerificationOTP.FirstOrDefault(p => p.MSISDN == PhoneNo && p.Code == OTP && p.Status == 1);
            ////-------------------------------check if User Exist in SC --------------------------//
            //Booked_Numbers UserNmber = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.BookedNumber == PhoneNo);
            //if (UserNmber != null)
            //{
            //    Email = UserNmber.Email;
            //}

            ////------------------------------------------------------------------------------------//


            if (ExistVerification != null || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP))
            {
                if (((ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now) || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP)))
                {
                    //--------------Check If the number is Virgin Or FRINDI-------------------------------------------------------------------------------/
                    subscriptionType = string.Empty;
                    string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(PhoneNo, out subscriptionType);
                    if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                    {
                        //Validate the subscription type before proceed with registrtion
                        if (_lstFRiEnDiDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                        {

                            Brand = Brand = (int)eBrand.FA;
                            ContactPhone = PhoneNo;
                            PhoneNo = DummyPhoneNumberForFrindiNumbers;
                            Summary = "Summary" + " " + ":" + " " + Summary + "," + " " + "Description" + " " + ":" + " " + Description + "," + " " + "ContactPhone" + " " + ":" + " " + ContactPhone;

                        }
                        else if (_lstVirginDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                        {
                            Brand = Brand = (int)eBrand.VM;
                            Summary = "Summary" + " " + ":" + " " + Summary + "," + " " + "Description" + " " + ":" + " " + Description;
                        }
                        else
                        {
                            Brand = Brand = (int)eBrand.NONVirgin;
                            ContactPhone = PhoneNo;
                            PhoneNo = DummyPhoneNumberForNONVirginNumbers;
                            Summary = "Summary" + " " + ":" + " " + Summary + "," + " " + "Description" + " " + ":" + " " + Description + "," + " " + "ContactPhone" + " " + ":" + " " + ContactPhone;
                        }
                    }
                    else
                    {
                        Brand = Brand = (int)eBrand.NONVirgin;
                        ContactPhone = PhoneNo;
                        PhoneNo = DummyPhoneNumberForNONVirginNumbers;
                        Summary = "Summary" + " " + ":" + " " + Summary + "," + " " + "Description" + " " + ":" + " " + Description + "," + " " + "ContactPhone" + " " + ":" + " " + ContactPhone;
                    }
                    //----------------------------------------------------CRM Call------------------------------------------------------------------------/
                    AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
                    {
                        PhoneNo = PhoneNo,
                        Summary = Summary,
                        Description = Description,
                        Group_ID = "",
                        Priorty = "",
                        Status = "",
                        TicketType = "",
                        TicketCategory = TicketCategory,
                        SubTicketCategory = TicketSubCategory,
                        Attachment = "",
                        ContactPhone = ContactPhone == null ? string.Empty : ContactPhone,
                        PendingFor = "",
                        Source = "",
                        numberLimit = "",
                        FileName = "",
                        Brand = Brand,
                        Email = Email



                    });

                    if (AddTicket.ErrorCode == "0")
                    {
                        if (ExistVerification != null)
                        {
                            ExistVerification.Status = 0;
                            db.SaveChanges();
                        }


                        Results.TicketId = AddTicket.ResultValue;
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        switch (AddTicket.ErrorCode)
                        {
                            case "API1021":
                                Results.Response = (new ValidationMsg())[ResponseCode.Exceededthelimitofdailyduplicatedticketsatthesamesource].Result;
                                return Results;
                            case "API1022":
                                Results.Response = (new ValidationMsg())[ResponseCode.SameTickethasbeenreportedDuplicatedTicketsarenotallowed].Result;
                                return Results;
                            case "-999":
                                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return Results;
                            default:
                                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return Results;
                        }
                    }
                    //------------------------------------------------------------------------------------------------------------------------------------/

                    //ExistVerification.Status = 0;
                    //db.SaveChanges();

                    //Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //return Results;

                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                    return Results;
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                return Results;
            }




        }

        public List<CategoiresResponse> GetCategoires(out ResponseResult ListResult)
        {
            List<CategoiresResponse> listofmainCategoires = new List<CategoiresResponse>();
            List<SubCategory> listofsubCategory = new List<SubCategory>();
            CategoiresResponse mainCategoires = new CategoiresResponse();
            SubCategory subCategory = new SubCategory();
            string Language = HttpClientContext.Get("Lang");
            if (string.IsNullOrEmpty(Language))
            {
                Language = "en";
            }
            List<TicketCategories> GetTicketLookups = CRMWrapper.GetTicketLookups(2);

            if (GetTicketLookups.Count > 0)
            {
                foreach (var Ticket in GetTicketLookups)
                {
                    mainCategoires = new CategoiresResponse();
                    mainCategoires.SubCategory = new List<SubCategory>();

                    mainCategoires.Id = Ticket.TicketCategory.ID.ToString();
                    mainCategoires.Category = Language.ToLower() == "ar"? Ticket.TicketCategory.NameAr: Ticket.TicketCategory.Name;
                    listofsubCategory = new List<SubCategory>();
                    if (Ticket.TicketSubCategories.Count > 0)
                    {
                        foreach (var subCategories in Ticket.TicketSubCategories)
                        {
                            subCategory = new SubCategory()
                            {
                                Id = subCategories.ID.ToString(),
                                Category = Language.ToLower() == "ar" ? subCategories.NameAr : subCategories.Name

                            };
                            listofsubCategory.Add(subCategory);
                        }
                    }
                    else
                    {
                        subCategory = new SubCategory();
                    }

                    mainCategoires.SubCategory.AddRange(listofsubCategory);
                    listofmainCategoires.Add(mainCategoires);



                }
                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                return listofmainCategoires;
            }
            else
            {
                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
                return listofmainCategoires;
            }


        }

        public string MaskContactNumber(string contactNumber)
        {
            if (string.IsNullOrEmpty(contactNumber) || contactNumber.Length <= 6)
            {
                return contactNumber;
            }
            string text = contactNumber.Substring(3);
            string arg = text.Substring(0, 2);
            string arg2 = text.Substring(text.Length - 4);
            return $"{arg}***{arg2}";
        }
    }
}