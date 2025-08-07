using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.FraudManagement;
using LP.WSC.NobillCommunicator;

namespace LP.WSC.Micro.FraudManagement.API.v2
{
    public class FraudManagmaentoperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string TestOTP = System.Configuration.ConfigurationManager.AppSettings["TestOTP"];
        private string VerficationCodeExpiryPeriod = System.Configuration.ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string TestEnviromentRegisterationOTP = System.Configuration.ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");
        public List<GetLookupsV2Response> GetLookups(out ResponseResult ListResult)
        {
            List<GetLookupsV2Response> getLookups = new List<GetLookupsV2Response>();
            FraudmanagmentWrapper FraudmanagmentWrapperObj = new FraudmanagmentWrapper();
            var ogetLookupsResults = FraudmanagmentWrapper.GetLookups();
            if (ogetLookupsResults != null && ogetLookupsResults.Count > 0)
            {
                var fraudTypes = ogetLookupsResults.FirstOrDefault(x => x.LookupID == "fraudTypes");
                var fraudSubTypes = ogetLookupsResults.FirstOrDefault(x => x.LookupID == "fraudSubTypes");

                if (fraudTypes != null)
                {
                    GetLookupsV2Response _lookup = new GetLookupsV2Response
                    {
                        LookupID = fraudTypes.LookupID,
                        LookupNameAR = fraudTypes.LookupNameAR,
                        LookupNameEN = fraudTypes.LookupNameEN,
                        LookupItems = new List<LookupItemV2>()
                    };

                    foreach (var lookupitem in fraudTypes.LookupItems)
                    {
                        var parentItem = new LookupItemV2
                        {
                            ID = lookupitem.ID,
                            NameAR = lookupitem.NameAR,
                            NameEN = lookupitem.NameEN,
                            RequestTypeID = lookupitem.RequestTypeID ?? 0,
                            FraudGenericType = Convert.ToInt16(lookupitem.FraudGenericType) == (int)FraudGenericType.Call
                                ? FraudGenericType.Call.ToString()
                                : FraudGenericType.SMS.ToString(),
                            LookupSubItems = new List<LookupSubItem>()
                        };

                        // Add matching subtypes
                        if (fraudSubTypes != null)
                        {
                            var matchingSubTypes = fraudSubTypes.LookupItems
                                .Where(sub => sub.RequestTypeID == lookupitem.ID)
                                .ToList();

                            foreach (var sub in matchingSubTypes)
                            {
                                var child = new LookupSubItem
                                {
                                    ID = sub.ID,
                                    NameAR = sub.NameAR,
                                    NameEN = sub.NameEN,
                                    RequestTypeID = sub.RequestTypeID ?? 0,
                                    FraudGenericType = Convert.ToInt16(sub.FraudGenericType) == (int)FraudGenericType.Call
                                        ? FraudGenericType.Call.ToString()
                                        : FraudGenericType.SMS.ToString()
                                };

                                parentItem.LookupSubItems.Add(child);
                            }
                        }

                        _lookup.LookupItems.Add(parentItem);
                    }

                    getLookups.Add(_lookup);
                }






            }
            ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            return getLookups;


        }

        public booleanResult CheckCustomerWithOTP(string MSISDN, string FraudType)
        {

            booleanResult Results = new booleanResult();
            string verficationCode = string.Empty;
            NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails;
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            int customerDetails = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDataDetails);
            if (customerDetails == 0)
            {
                WSCEntities db = new WSCEntities();
                //Booked_Numbers bookedNumbers = new Booked_Numbers();
                //bookedNumbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && )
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
                parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = VerficationCodeExpiryPeriod });
                parameterList.Add(new EventParam() { Name = "Lang", Value = "en" });
                parameterList.Add(new EventParam() { Name = "VerficationCode", Value = verficationCode });

                notification.CallNotification(FraudType + "/OTP", MSISDN, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }

            return Results;

        }


        public InsertFraudResult InsertFraud(string ReportingMSISDN,
            string ReportedMSISDN,
            /* int ReportedOperatorID,*/ string UserName,
            int FraudRequestTypeID,
            int fraudSubTypeID,
            /*int FraudRequestSubTypeID,*/
            /*int CategoryID,*/ string Notes, string OTP)
        {
            int Brand;
            string subscriptionType;
            InsertFraudResult Results = new InsertFraudResult();
            WSCEntities db = new WSCEntities();
            int ReportingChannel = 3;
            string ChannelID = "Web";
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            if (ChannelID.ToLower() == "web")
            {
                ReportingChannel = 4;
            }
            if (!ReportedMSISDN.StartsWith(COUNTRY_CODE) && !ReportedMSISDN.StartsWith("+") && /*ChannelID.ToLower() == "web" &&*/ !ReportedMSISDN.StartsWith("00"))
                ReportedMSISDN = CommonUtilites.AddCountryCodeToMSISDN(ReportedMSISDN);
            if (ReportedMSISDN.StartsWith("+"))
            {
                // Remove the "+" by taking a substring starting from the 1st index
                ReportedMSISDN = ReportedMSISDN.Substring(1);
            }
            else if (ReportedMSISDN.StartsWith("00"))
            {
                // Remove the "00" by taking a substring starting from the 2nd index
                ReportedMSISDN = ReportedMSISDN.Substring(2);
            }

            if (ReportedMSISDN.StartsWith("9660"))
            {
                ReportedMSISDN = ReportedMSISDN.Substring(4);
                ReportedMSISDN = CommonUtilites.AddCountryCodeToMSISDN(ReportedMSISDN);
            }

            ReportedMSISDN = Regex.Replace(ReportedMSISDN, @"\s+", "");


            if (ReportedMSISDN == ReportingMSISDN)
            {
                Results.Response = (new ValidationMsg())[ResponseCode.Reportingandreportednumbersmustbedifferent].Result;
                return Results;
            }

            VerificationOTP ExistVerification = db.VerificationOTP.FirstOrDefault(p => p.MSISDN == ReportedMSISDN && p.Code == OTP && p.Status == 1);
            if (ChannelID.ToLower() == "web")
            {
                if (ExistVerification != null || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP))
                {
                    if (!(((ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now) || (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP))))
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



            FraudmanagmentWrapper FraudmanagmentWrapperObj = new FraudmanagmentWrapper();

            InsertFraudResponse InsertFraud = FraudmanagmentWrapper.InsertFraud(new InsertFraudRequest()
            {
                ReportingMSISDN = ReportingMSISDN,
                ReportedMSISDN = ReportedMSISDN,
                UserName = UserName,
                IsReportedByOtherOperator = false,
                FraudRequestTypeID = FraudRequestTypeID,
                ReceivedDate = DateTime.Now,
                FraudRequestSubTypeID= fraudSubTypeID,
                reportingChannel = ReportingChannel,
                SMSContent = Notes
            });

            if (InsertFraud.IsSuccess == true)
            {
                Results.OperatorTCN = InsertFraud.OperatorTCN;

                if (ExistVerification != null)
                {
                    ExistVerification.Status = 0;
                    db.SaveChanges();
                }

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
            else
            {
                // ---------- i need error code 
                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Results;
            }


        }


        public booleanResult SubmitFraudSurveyFeedback(string ServiceRating, string ServiceFeedback, string OperatorTCN)
        {
            SubmitFraudSurveyFeedbackRequest request = new SubmitFraudSurveyFeedbackRequest()
            {
                ServiceRating = ServiceRating,
                ServiceFeedback = ServiceFeedback,
                OperatorTCN = OperatorTCN
            };

            var fraudResponse = FraudmanagmentWrapper.SubmitFraudSurveyFeedback(request);
            
            booleanResult Results = new booleanResult();
            if (fraudResponse.Message == "Reports not delivered to TCC")
            {
                Results.Response = (new ValidationMsg())[ResponseCode.ReportsnotdeliveredtoTCC].Result;
            }
            else if (fraudResponse.Message == "Invalid Operator Tcn")
            {
                Results.Response = (new ValidationMsg())[ResponseCode.InvalidOperatorTcn].Result;

            }
            else if (fraudResponse.Message == "No compliance record for reporter number")
            {
                Results.Response = (new ValidationMsg())[ResponseCode.Nocompliancerecordforreporternumber].Result;

            }
            else if (fraudResponse.Message == "Error with submit feedback, please try again")
            {
                Results.Response = (new ValidationMsg())[ResponseCode.Errorwithsubmitfeedback].Result;

            }
            else 
            {
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }

                return Results;

        }
    }
}



