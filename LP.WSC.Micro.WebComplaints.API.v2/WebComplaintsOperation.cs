using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.WebComplaints;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.WebComplaints.API.v2
{
    public class WebComplaintsOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string TestOTP = System.Configuration.ConfigurationManager.AppSettings["TestOTP"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string DummyPhoneNumberForFrindiNumbers = ConfigurationManager.AppSettings["DummyPhoneNumberForFrindiNumbers"].ToString();
        private static List<string> _lstVirginDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _lstFRiEnDiDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiEnDiDigitalSubsriptionTypes"]?.Split(',').ToList();
        private bool ISKSA = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["ISKSA"]);
        private bool ISOman = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["ISOman"]);
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static string DummyPhoneNumberForNONVirginNumbers = ConfigurationManager.AppSettings["DummyPhoneNumberForNONVirginNumbers"].ToString();
        public booleanResult CheckCustomerWithOTP(string MSISDN)
        {
            booleanResult Results = new booleanResult();
            string verficationCode = string.Empty;
            NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails;
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            int customerDetails = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDataDetails);
            if (customerDetails == 0)
            {
                WSCEntities db = new WSCEntities();
                VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1);
                if (ExistVerification != null)
                    verficationCode = ExistVerification.Code;
                else
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    //ADD RECORD TO VERFICATION TABLE
                    VerificationOTP verficationOTPTbl = (new VerificationOTP
                    {
                        MSISDN = MSISDN,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1
                    });
                    db.VerificationOTP.Add(verficationOTPTbl);
                    db.SaveChanges();
                }


                NotificationEngine notification = new NotificationEngine();
                List<EventParam> parameterList = new List<EventParam>();

                parameterList = new List<EventParam>();
                parameterList.Add(new EventParam() { Name = "VerficationCode", Value = verficationCode });
                //parameterList.Add(new EventParam() { Name = "MSISDN", Value = MSISDN });

                notification.CallNotification("Check/SendOTP", MSISDN, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }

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
                if (ExistVerification.ExpiryDate > DateTime.Now || OTP == TestOTP)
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

        public SubmitTicketResponse SubmitTicket(string PhoneNo, string Summary, string Description, string TicketCategory, string TicketSubCategory, string Method, string ContactPhone, string Email, string OTP)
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
                        Email = Email,
                        RefundMethod = Method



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

        public List<CategoiresResponse> GetCategoires(string MSISDN, out ResponseResult ListResult)
        {
            List<CategoiresResponse> listofmainCategoires = new List<CategoiresResponse>();
            List<SubCategory> listofsubCategory = new List<SubCategory>();
            List<Method> listofMethod = new List<Method>();
            CategoiresResponse mainCategoires = new CategoiresResponse();
            SubCategory subCategory = new SubCategory();
            Method subMethod = new Method();
            int Brand = 0;
            string Language = HttpClientContext.Get("Lang");

            SubscribtionData subscriptionType = null;
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string NobillAccountNo = CommonUtilites.GetNobillAccountNumberV2(MSISDN, out subscriptionType);
            if (!string.IsNullOrWhiteSpace(NobillAccountNo))
            {
                //Validate the subscription type before proceed with registrtion
                if (_lstFRiEnDiDigitalSubsriptionTypes.Any(s => s == subscriptionType.subscriptiontype))
                {
                    Brand = (int)eBrand.FA;
                }
                else if (_lstVirginDigitalSubsriptionTypes.Any(s => s == subscriptionType.subscriptiontype))
                {
                    Brand = (int)eBrand.VM;
                }
                else
                {
                    Brand = (int)eBrand.NONVirgin;
                }

            }
            else
            {
                Brand = (int)eBrand.NONVirgin;
            }

            List<TicketCategories> GetTicketLookups = CRMWrapper.GetTicketLookups(Brand);

            if (string.IsNullOrEmpty(Language))
            {
                Language = "en";
            }

            if (GetTicketLookups.Count > 0)
            {
                foreach (var Ticket in GetTicketLookups)
                {
                    mainCategoires = new CategoiresResponse();
                    mainCategoires.SubCategory = new List<SubCategory>();

                    mainCategoires.Id = Ticket.TicketCategory.ID.ToString();
                    if(Language.ToLower()!="ar")
                    mainCategoires.Category = Ticket.TicketCategory.Name;
                    else
                        mainCategoires.Category = Ticket.TicketCategory.NameAr;

                    listofsubCategory = new List<SubCategory>();
                    listofMethod = new List<Method>();
                    if (Ticket.TicketSubCategories.Count > 0)
                    {
                        foreach (var subCategories in Ticket.TicketSubCategories)
                        {
                            subCategory = new SubCategory()
                            {
                                Id = subCategories.ID.ToString(),
                                Category = Language.ToLower() != "ar" ?subCategories.Name: subCategories.NameAr,

                            };
                            if (subCategories.RefundMethods != null && subCategories.RefundMethods.Count > 0)
                            {
                                foreach (var SubMethod in subCategories.RefundMethods)
                                {
                                    subMethod = new Method()
                                    {
                                        Id = SubMethod.ID.ToString(),
                                        Category = Language.ToLower() != "ar" ? SubMethod.Name: SubMethod.NameAr,
                                    };
                                    listofMethod.Add(subMethod);

                                }
                                subCategory.Method = listofMethod;
                                listofMethod = new List<Method>();
                            }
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
    }
}