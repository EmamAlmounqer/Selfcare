using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.FamilyCheckEligibility;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.FamilyCheckEligibility.API
{
    public class FamilyCheckEligibilityOperation : OperationBase
    {
        string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"].ToString();
        private static string ratePlan = ConfigurationManager.AppSettings["RatePlan"];
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private static bool _enableVPPRFields = Convert.ToBoolean(ConfigurationManager.AppSettings["EnableVPPRFields"]);
        private static List<string> _typeIdsForNonEligibleError = ConfigurationManager.AppSettings["TypeIdsForNonEligibleError"].ToStringList();

        public FamilyCheckEligibilityResponse FamilyCheckEligibility()
        {
            FamilyCheckEligibilityResponse familyCheckEligibilityResponse = new FamilyCheckEligibilityResponse();
            int MainAccountRegid = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string lang = HttpClientContext.Get("Lang").ToLower();
            LP.WSC.Micro.FamilyCheckEligibility.API.ActivationService.EngineLanguage language;

            if (MainAccountRegid != 0)
            {
                WSCEntities db = new WSCEntities();
                Booked_Numbers MainAccountMSISD = db.Booked_Numbers.FirstOrDefault(x => x.RegId == MainAccountRegid && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                Access SubAccount = db.Access.FirstOrDefault(x => x.RegID == MainAccountRegid && x.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && x.Booked_Numbers.BookingStatus == 1 && x.AccessTypeID == 1);

                if (MainAccountMSISD != null)
                {
                    SubscribtionData subscribtionDetails = null;
                    int result = NobillCustomerDetails.GetSubscribtionData(MainAccountMSISD.BookedNumber, out subscribtionDetails);

                    if (result == 0)
                    {
                        string accountNumber = subscribtionDetails.account_number;

                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {
                            try
                            {
                                ActivationService.ActivationSubscriptionType _SubscriptionType;

                                if (ratePlan == "postpaid")
                                    _SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid;
                                else
                                    _SubscriptionType = ActivationService.ActivationSubscriptionType.Prepaid;

                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                client.ClientCredentials.UserName.UserName = _activationUsername;
                                client.ClientCredentials.UserName.Password = _activationPassword;

                                if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                                else language = ActivationService.EngineLanguage.Local;
                                var checkEligibilityServiceRequest = new ActivationService.CheckEligibilityServiceByMSISDNRequest
                                {
                                    MSISDN = MainAccountMSISD.BookedNumber,
                                    NobillAccountNumber = accountNumber,
                                    SubscriptionType = _SubscriptionType,
                                    Language = language
                                };
                                ActivationService.CheckEligibilityServiceByMSISDNResponse CheckEligibilityResponse = client.CheckEligibilityServiceByMSISDN(checkEligibilityServiceRequest);

                                //if (CheckEligibilityResponse != null &&
                                //     CheckEligibilityResponse.IsEligible == false &&
                                //    (
                                //    _typeIdsForNonEligibleError.Any(value => value == CheckEligibilityResponse.IDType) &&
                                //    (MainAccountMSISD.IsMNP || postpaidproducts.Any(value => value == MainAccountMSISD.ProductCode))))
                                //{

                                //}
                                //else
                                //{
                                    familyCheckEligibilityResponse.IsEligible = CheckEligibilityResponse.IsEligible;
                                    familyCheckEligibilityResponse.NationalityId = CheckEligibilityResponse.NationalityCode;
                                    familyCheckEligibilityResponse.IDType = CheckEligibilityResponse.IDType;
                                    familyCheckEligibilityResponse.IDNumber = CheckEligibilityResponse.IDNumber;
                                    familyCheckEligibilityResponse.CityId = CheckEligibilityResponse.CityID;
                                    familyCheckEligibilityResponse.CityDescription = CheckEligibilityResponse.City;
                                    familyCheckEligibilityResponse.NationalityDescription = CheckEligibilityResponse.Nationality;
                                //  }

                                if (MainAccountMSISD.Registration.CustomerEligibililtyID == null)
                                {
                                    MainAccountMSISD.Registration.CustomerEligibililty = new CustomerEligibililty()
                                    {
                                        IDNumber = CheckEligibilityResponse.IDNumber,
                                        IDType = CheckEligibilityResponse.IDType,
                                        NationalityID = CheckEligibilityResponse.NationalityCode,
                                        CityID = CheckEligibilityResponse.CityID,
                                        IsEligibile = CheckEligibilityResponse.IsEligible

                                    };


                                    MainAccountMSISD.Registration.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(CheckEligibilityResponse.IDType);
                                    db.SaveChanges();

                                }
                                else if (CheckEligibilityResponse.IsEligible && MainAccountMSISD.Registration.CustomerEligibililty!=null && MainAccountMSISD.Registration.CustomerEligibililty.IsEligibile != true)
                                {
                                    MainAccountMSISD.Registration.CustomerEligibililty.IsEligibile = true;
                                    MainAccountMSISD.Registration.CustomerEligibililty.IDNumber = CheckEligibilityResponse.IDNumber;
                                    MainAccountMSISD.Registration.CustomerEligibililty.IDType = CheckEligibilityResponse.IDType;
                                    MainAccountMSISD.Registration.CustomerEligibililty.NationalityID = CheckEligibilityResponse.NationalityCode;
                                    MainAccountMSISD.Registration.CustomerEligibililty.CityID = CheckEligibilityResponse.CityID;
                                    MainAccountMSISD.Registration.CustomerEligibililty.IsEligibile = CheckEligibilityResponse.IsEligible;
                                    MainAccountMSISD.Registration.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(CheckEligibilityResponse.IDType);
                                    db.SaveChanges();
                                }



                                    familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return familyCheckEligibilityResponse;
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return familyCheckEligibilityResponse;
                            }
                        }
                    }


                    familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return familyCheckEligibilityResponse;
                }
                else if (SubAccount != null && MainAccountMSISD == null)
                {
                    SubscribtionData subscribtionDetails = null;
                    int result = NobillCustomerDetails.GetSubscribtionData(SubAccount.Booked_Numbers.BookedNumber, out subscribtionDetails);

                    if (result == 0)
                    {
                        string accountNumber = subscribtionDetails.account_number;

                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                        {
                            try
                            {
                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                client.ClientCredentials.UserName.UserName = _activationUsername;
                                client.ClientCredentials.UserName.Password = _activationPassword;

                                if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                                else language = ActivationService.EngineLanguage.Local;
                                var checkEligibilityServiceRequest = new ActivationService.CheckEligibilityServiceByMSISDNRequest
                                {
                                    MSISDN = SubAccount.Booked_Numbers.BookedNumber,
                                    NobillAccountNumber = accountNumber,
                                    SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid,
                                    Language = language
                                };
                                ActivationService.CheckEligibilityServiceByMSISDNResponse CheckEligibilityResponse = client.CheckEligibilityServiceByMSISDN(checkEligibilityServiceRequest);

                                familyCheckEligibilityResponse.IsEligible = CheckEligibilityResponse.IsEligible;
                                familyCheckEligibilityResponse.NationalityId = CheckEligibilityResponse.NationalityCode;
                                familyCheckEligibilityResponse.IDType = CheckEligibilityResponse.IDType;
                                familyCheckEligibilityResponse.IDNumber = CheckEligibilityResponse.IDNumber;
                                familyCheckEligibilityResponse.CityId = CheckEligibilityResponse.CityID;
                                familyCheckEligibilityResponse.CityDescription = CheckEligibilityResponse.City;
                                familyCheckEligibilityResponse.NationalityDescription = CheckEligibilityResponse.Nationality;
                                var customerAgeRange= db.CustomerAgeRange.FirstOrDefault(x => x.SubRegId == MainAccountRegid);
                                if (customerAgeRange != null)
                                {
                                    MainAccountMSISD= db.Booked_Numbers.Where(x=>x.RegId==customerAgeRange.MainRegId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary).FirstOrDefault();
                                    if (MainAccountMSISD!=null && MainAccountMSISD.Registration.CustomerEligibililtyID == null)
                                    {
                                        MainAccountMSISD.Registration.CustomerEligibililty = new CustomerEligibililty()
                                        {
                                            IDNumber = CheckEligibilityResponse.IDNumber,
                                            IDType = CheckEligibilityResponse.IDType,
                                            NationalityID = CheckEligibilityResponse.NationalityCode,
                                            CityID = CheckEligibilityResponse.CityID,
                                            IsEligibile = CheckEligibilityResponse.IsEligible

                                        };


                                        MainAccountMSISD.Registration.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(CheckEligibilityResponse.IDType);
                                        db.SaveChanges();

                                    }
                                    else if (MainAccountMSISD!=null && CheckEligibilityResponse.IsEligible && MainAccountMSISD.Registration.CustomerEligibililty != null && MainAccountMSISD.Registration.CustomerEligibililty.IsEligibile != true)
                                    {
                                        MainAccountMSISD.Registration.CustomerEligibililty.IsEligibile = true;
                                        MainAccountMSISD.Registration.CustomerEligibililty.IDNumber = CheckEligibilityResponse.IDNumber;
                                        MainAccountMSISD.Registration.CustomerEligibililty.IDType = CheckEligibilityResponse.IDType;
                                        MainAccountMSISD.Registration.CustomerEligibililty.NationalityID = CheckEligibilityResponse.NationalityCode;
                                        MainAccountMSISD.Registration.CustomerEligibililty.CityID = CheckEligibilityResponse.CityID;
                                        MainAccountMSISD.Registration.CustomerEligibililty.IsEligibile = CheckEligibilityResponse.IsEligible;
                                        MainAccountMSISD.Registration.CustomerEligibililty.IsEligibleForAbsher = client.IsIdTypeEligibleForAbsher(CheckEligibilityResponse.IDType);
                                        db.SaveChanges();
                                    }
                                }

                                familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return familyCheckEligibilityResponse;
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                                familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                                return familyCheckEligibilityResponse;
                            }
                        }
                    }
                    familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return familyCheckEligibilityResponse;
                }
                else
                {
                    familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
                    return familyCheckEligibilityResponse;
                }
            }
            else
            {
                familyCheckEligibilityResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return familyCheckEligibilityResponse;
            }

        }

        public IsEligibleForPostpaidResponse IsEligibleForPostPaid(string MSISDN, string PPLCode, string FirstName, string LastName, DateTime DateOfBirth, int? MaritalStatus, int? Gender, string Residence, string Nationality, string PhoneNumber)
        {
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            IsEligibleForPostpaidResponse Result = new IsEligibleForPostpaidResponse();
            Core.CRMIntegration.EvaluateCustomerResponse evaluateCustomerResponse = null;
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    UserSelectedPlan userplan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == regId && x.ServicePaymentId == null);
                    Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == regId);

                    if (UserDetails.CustomerEligibililty != null)
                    {
                        try
                        {
                            if (!_enableVPPRFields) goto EnableVPPRFields;

                            if (string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName) && /*string.IsNullOrEmpty(DateOfBirth) &&*/ MaritalStatus != 0 && Gender != 0 && string.IsNullOrEmpty(Residence) && string.IsNullOrEmpty(Nationality) && string.IsNullOrEmpty(PhoneNumber))
                            {
                                Result.IsEligible = false;
                                Result.CRMINFOMissing = true;
                                Result.CRMINFO = new CRMINFO()
                                {
                                    DateOfBirth = null,
                                    FirstName = null,
                                    LastName = null,
                                    Gender = 0,
                                    MaritalStatus = 0,
                                    Nationality = null,
                                    PhoneNumber = null,
                                    Residence = null

                                };
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                        EnableVPPRFields:
                            if (userplan != null && postpaidproducts.Contains(userplan.ProductCode))
                            {
                                ResultCode resultCode;
                                List<int> planIds = userplan.SubscriptionTypeIDs.ToIntegerList();
                                POPlanServices POclient = new POPlanServices();

                                List<PredefinedPlan> predefinedPlan = POclient.GetPredefinedPlans(new ServiceRequest { ProductCode = Convert.ToInt16(userplan.ProductCode), ServiceIds = planIds }, out resultCode);
                                if (resultCode.ErrorCode == "000" && predefinedPlan != null && predefinedPlan.Count > 0)
                                {

                                    evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = UserDetails.CustomerEligibililty.IDNumber, MSISDN = null, PPLCode = predefinedPlan.FirstOrDefault().Code, TransactionType = 1, DateOfBirth = DateOfBirth, FirstName = FirstName, FamilyName = LastName, Gender = Gender ?? 0, MaritalStatus = MaritalStatus ?? 0, IdType = UserDetails.CustomerEligibililty.IDType, Nationality = Convert.ToInt16(UserDetails.CustomerEligibililty.NationalityID) });

                                    if (evaluateCustomerResponse == null || evaluateCustomerResponse.AllowPostpaidActivation == false)
                                    {

                                        db.UserSelectedPlan.Remove(userplan);
                                        db.SaveChanges();
                                        Result.IsEligible = false;
                                        Result.CRMINFOMissing = false;
                                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                        return Result;
                                    }
                                    else
                                    {
                                        Result.IsEligible = true;
                                        Result.CRMINFOMissing = false;
                                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Result;
                                    }
                                }
                                else
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.TheSelectedplannotAvailableUnderTheSelectedProduct].Result;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.NoPlansSelected].Result;
                                return Result;
                            }
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Activation-IsIdTypeEligibleForAbsher", regId.ToString(), ex);
                            Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.IsEligible = false;
                        Result.CRMINFOMissing = false;
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

    }
}