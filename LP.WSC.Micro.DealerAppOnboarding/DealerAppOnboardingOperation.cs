using System.Collections.Generic;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.DealerAppOnboarding;
using LP.WSC.Core.Utilites;
using System;
using LP.WSC.DataAccess;
using System.Linq;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.CRMIntegration;
using System.Configuration;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using IdType = LP.WSC.Micro.DataContact.DealerAppOnboarding.IdType;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Core.MNPIntegration;
using static System.Net.WebRequestMethods;

namespace LP.WSC.Micro.DealerAppOnboarding
{
    public class DealerAppOnboardingOperation
    {
        private string CRMSIMType = ConfigurationManager.AppSettings.Get("CRMSIMType");
        private static string expiryDuration = System.Configuration.ConfigurationManager.AppSettings["ExpiryRedeemedDuration"];
        private static string channles = System.Configuration.ConfigurationManager.AppSettings["Channles"];
        private static int MNPCodeExpiryPeriod = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MNPCodeExpiryPeriod"]);


        DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();


        public OnboardingDetailsResponse GetOnboardingDetails(string Email, bool isSummary)
        {
            {
                OnboardingDetailsResponse Response = new OnboardingDetailsResponse();
                DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
                int responseCode = -1;
                Response = DealerAppOnboardingObj.GetOnboardingDetails(Email, isSummary, out responseCode);

                if (responseCode == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responseCode == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
                else if (responseCode == -4)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.MNPOTPExpired].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return Response;
            }
        }


        public CustomerDetailsResponse GetCustomerDetails(string Email)
        {
            {
                CustomerDetailsResponse Response = new CustomerDetailsResponse();
                DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
                int responseCode = -1;
                Response = DealerAppOnboardingObj.GetCustomerDetails(Email, out responseCode);

                if (responseCode == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responseCode == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return Response;
            }
        }


        public RandomNumberResponse GetRandomNumber(string email)
        {
            RandomNumberResponse Response = new RandomNumberResponse();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.GetRandomNumber(email, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisCustomerHasActiveNumber].Result;
            }

            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }


        public SavedPlanResponse GetSavedPlan(string MSISDN)
        {
            SavedPlanResponse Response = new SavedPlanResponse();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = -1;
            Response = DealerAppOnboardingObj.GetSavedPlan(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public BookedNumberResponseV2 GetUserBookedNumbersV2(string Email)
        {
            BookedNumberResponseV2 Response = new BookedNumberResponseV2();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int result = -1;
            Response.ListResult = DealerAppOnboardingObj.GetUserBookedNumbersV2(Email, out result);
            if (result == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public ReservationResponse NumberReservation(string Email, string MSISDN)
        {
            ReservationResponse Result = new ReservationResponse();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int result = 0;

            string _bookingCode = string.Empty;
            string ReservationDate = string.Empty;
            bool initialreservation = DealerAppOnboardingObj.NumberReservation(Email, MSISDN, "en", out _bookingCode, out ReservationDate, out result);
            Result.bookingCode = _bookingCode;
            Result.ReservationDate = ReservationDate;
            if (result == 0 && initialreservation)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (result == 1)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
                return Result;
            }
            else if (result == 2)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                return Result;
            }
            else if (result == 3)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReservedButNotCommited].Result;
                return Result;
            }
            else if (result == 4)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
                return Result;
            }
            else if (result == 5)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VanityLevelIsNotSupported].Result;
                return Result;
            }
            else if (result == 6)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                return Result;
            }
            else if (result == 7)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                return Result;
            }
            else if (result == 8)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;
                return Result;
            }
            else if (result == 9)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;
                return Result;
            }
            else if (result == 10)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Result;
            }
            else if (result == 11)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.TheVanityNumberIsNotMatchWithThePaidPlan].Result;
                return Result;
            }
            else if (result == 12)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                return Result;
            }
            else if (result == -3)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                return Result;
            }

            Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return Result;
        }


        public VanityDetailsResponse VanityDetails(string Email)
        {
            VanityDetailsResponse Response = new VanityDetailsResponse();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.VanityDetails(Email, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult CommitReservation(string Email, string MSISDN)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.CommitReservation(Email, MSISDN, out responseCode);
            string errorMsg = Response.Response.ErrorMessage;
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else if (Response != null && responseCode == 2)
                Response.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
            else if (Response != null && responseCode == 4)
                Response.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (Response != null && responseCode == 5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                Response.Response.ErrorMessage = errorMsg;
            }
            else if (Response != null && responseCode == 6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                Response.Response.ErrorMessage = errorMsg;
            }
            else if (Response != null && responseCode == 7)
                Response.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;

            else if (Response != null && responseCode == 8)
                Response.Response = (new ValidationMsg())[ResponseCode.PaymentUnderProcessing].Result;
            else if (Response != null && responseCode == 9)
                Response.Response = (new ValidationMsg())[ResponseCode.Pleaseenteralias].Result;
            else if (Response != null && responseCode == 10)
                Response.Response = (new ValidationMsg())[ResponseCode.Pleaseenterpaymenttype].Result;
            else if (Response != null && responseCode == 11)
                Response.Response = (new ValidationMsg())[ResponseCode.Thisreservationalreadycommitedbutwaitingpayment].Result;
            else if (Response != null && responseCode == 12)
                Response.Response = (new ValidationMsg())[ResponseCode.Pleaseentercorrectpaymenttype].Result;
            else if (Response != null && responseCode == 14)
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult CancelReservation(string Email, string MSISDN)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.CancelReservation(Email, MSISDN, out responseCode);
            string errorMsg = Response.Response.ErrorMessage;
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else if (Response != null && responseCode == 2)
                Response.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
            else if (Response != null && responseCode == 4)
                Response.Response = (new ValidationMsg())[ResponseCode.YouAlreadyRequestedDeliveryYourDeliveryInProgress].Result;
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult SaveSelectedPlan(string Email, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();

            int RegID = 0;
            string DeviceId = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);

                if (user != null)
                {
                    RegID = user.ID;
                    DeviceId = user.DeviceId;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                    return Response;
                }
            }


            int responseCode = 0;
            Response = DealerAppOnboardingObj.SaveSelectedPlan(RegID, selectedSubscriptionTypeIDs, PromotionCodes, productCode, DeviceId, out responseCode);

            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (responseCode == 1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidselectedSubscriptionTypeIDsFormat].Result;
                return Response;
            }
            if (responseCode == 2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThereNoBookedNumberForThisUser].Result;
                return Response;
            }
            if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Response;
            }
            if (responseCode == 4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                return Response;
            }
            if (responseCode == 5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidNumberOfPlans].Result;
                return Response;
            }
            if (responseCode == 6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisUserPayingAndSavedAPlanFromBefore].Result;
                return Response;
            }
            if (responseCode == 7)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNumberVanityNotSameVanityPlan].Result;
                return Response;
            }
            if (responseCode == 8)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThePromoIsNotApplicableWithSocialPlan].Result;
                return Response;
            }
            if (responseCode == 9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }
        }

        public booleanResult MNPSubmitFormAndVerify(string Email, string process, string MNPNumber, string ContactNumber, int OperatorId, string OTP)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();

            int RegID = 0;
            string DeviceId = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);

                if (user != null)
                {
                    RegID = user.ID;
                    DeviceId = user.DeviceId;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                    return Response;
                }
            }


            int responseCode = 0;
            Response = DealerAppOnboardingObj.MNPSubmitFormAndVerify(RegID, Email, process, MNPNumber, ContactNumber, OperatorId, OTP, out responseCode);

            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else if (responseCode == 1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidProcessName].Result;
                return Response;
            }
            if (responseCode == 2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                return Response;
            }
            if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                return Response;
            }
            if (responseCode == 4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.VerificationCodeIncorrect].Result;
                return Response;
            }
            if (responseCode == 5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.MsisdnAlreadyRegistered].Result;
                return Response;
            }
            if (responseCode == 6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.UserHasAlreadyBookedANumber].Result;
                return Response;
            }
            if (responseCode == 7)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                return Response;
            }
            if (responseCode == 9)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }
        }


        public RegisterResponse Register(string email, string contactNumber, string productCode)
        {
            RegisterResponse booleanResultobj = new RegisterResponse();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = -1;
            string AccountNo = string.Empty;
            booleanResultobj.CustomerId = DealerAppOnboardingObj.RegisterWithContact(email, "", "", contactNumber, productCode, out AccountNo, out responseCode);
            booleanResultobj.AccountNo = AccountNo;
            //CRMWrapper.UpdateCustomer(new UpdateCustomerRequest { emailaddress = email, contactid = "1034", mobilephone = contactNumber });
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


        public booleanResult Payment(string email, int transactionID)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.Payment(email, transactionID, out responseCode);
            string errorMsg = Response.Response.ErrorMessage;
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.MNPOTPExpired].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public List<GovernoratesAreasResponse> GetGovernoratesAreas(out ResponseResult ListResult)
        {
            List<GovernoratesAreasResponse> Response = new List<GovernoratesAreasResponse>();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.GetGovernoratesAreas(out responseCode);

            if (Response != null && responseCode == 0)
            {
                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                ListResult = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
            }
            else
            {
                ListResult = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult OCRData(string Email, string IDNumber, int IDType, string FirstName, string SecondName, string ThirdName, string LastName, string NationalityID, string NationalityName, DateTime DateOfBirth, DateTime ExpiryDate, int? Gender, string Signature, DataContact.DealerAppOnboarding.IdentityProvider provider, string PACINumber, string ContactNumber)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.OCRData(Email, IDNumber, IDType, FirstName, SecondName, ThirdName, LastName, NationalityID, NationalityName, DateOfBirth, ExpiryDate, Gender, Signature, provider, PACINumber, ContactNumber, out responseCode);
            string errorMsg = Response.Response.ErrorMessage;
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidIDType].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult SubmitAddress(string Email, string GovernorateID, string AreaID, string Area, string Block, string Street, string Building, string Floor, string Direction)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.SubmitAddress(Email, GovernorateID, AreaID, Area, Block, Street, Building, Floor, Direction, out responseCode);
            string errorMsg = Response.Response.ErrorMessage;
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoAreaMatched].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult UploadCustomerImage(string Email, DataContact.DealerAppOnboarding.IdentityImageType ImageType, string ImageBase64)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.UploadCustomerImage(Email, ImageType, ImageBase64, out responseCode);
            string errorMsg = Response.Response.ErrorMessage;
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidBase64].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidImageType].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NotAllowedToChangeIdentityData].Result;
            }
            else if (responseCode == -5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.IdentityIsNotAdded].Result;
            }
            else if (responseCode == -6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FailedDMSIntegration].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public booleanResult UpdateSimReplacement(string MSISDN)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.UpdateSimReplacement(MSISDN, out responseCode);
            string errorMsg = Response.Response.ErrorMessage;
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoSimReplacementRequest].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public simResult SIM(bool IsESIM, string IMSI, string Email)
        {
            ActivationService.ValidateSimCardResponse Result = new ActivationService.ValidateSimCardResponse();
            int ValidateSimCardResponse = 0;
            simResult SIMResult = new simResult();
            //nt regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            //if (regId != 0)
            //{

            using (WSCEntities db = new WSCEntities())
            {
                string strListOfPlanIds;
                UserSelectedPlan UserPlan = new UserSelectedPlan();
                Registration UserRegistration = db.Registration.FirstOrDefault(x => x.Email == Email);
                if (UserRegistration != null)
                {

                    Booked_Numbers UserBookedNumber = UserRegistration.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == UserRegistration.ID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || (x.ReservationStatus == (int)ReservationType.commit /*&& x.BookingStatus == 0*/)) && x.BookingExpiryDate > DateTime.Now);
                    if (UserBookedNumber == null)
                    {
                        UserBookedNumber = new Booked_Numbers();
                        UserBookedNumber.ID = 0;
                    }
                    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                    {
                        //string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                        //string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                        //client.ClientCredentials.UserName.UserName = _activationUsername;
                        //client.ClientCredentials.UserName.Password = _activationPassword;

                        //if (!IsESIM && IMSI != null)
                        //{
                        //    Result = client.ValidateSimCard(new ActivationService.ValidateSimCardRequest { Brand = ActivationService.BrandsEnum.Virgin, SIM = IMSI, ProductCode = !string.IsNullOrEmpty(UserRegistration.ProductCode) ? UserRegistration.ProductCode : "1" });
                        //    ValidateSimCardResponse = Result.ResponseCode;

                        //    if (UserBookedNumber.ID == 0 && ValidateSimCardResponse == 0 && Result.IsValid && Result.Promotion.PromotionID == 0)
                        //    {
                        //        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMHasNoPromo].Result;
                        //        //return SIMResult;
                        //    }
                        //}

                        List<ESimDetails> usereSimDetails = db.ESimDetails.Where(x => x.RegID == UserRegistration.ID).ToList();


                        usereSimDetails.ForEach(x => x.IsValid = false);
                        db.SaveChanges();
                        if (!string.IsNullOrEmpty(IMSI))
                        {
                            bool IMSIUsed = db.ESimDetails.Any(x => x.IMSI == IMSI && x.IsValid == true);
                            if (IMSIUsed)
                            {
                                SIMResult.Response = (new ValidationMsg())[ResponseCode.IMSIUsed].Result;
                                return SIMResult;
                            }
                        }
                        if (IsESIM == true && string.IsNullOrWhiteSpace(IMSI))
                        {
                            ESimDetails eSimDetails = (new ESimDetails
                            {
                                RegID = UserRegistration.ID,
                                //IMSI = IMSI,
                                IsValid = true,
                                IsESIM = IsESIM,
                                BookedNumberID = UserBookedNumber.ID
                            });
                            db.ESimDetails.Add(eSimDetails);
                            db.SaveChanges();

                        }
                        else if (IsESIM == false && !string.IsNullOrEmpty(IMSI))
                        {
                            ESimDetails eSimDetails = (new ESimDetails
                            {
                                RegID = UserRegistration.ID,
                                IMSI = IMSI,
                                IsValid = true,
                                IsESIM = IsESIM,
                                BookedNumberID = UserBookedNumber.ID
                            });
                            if (ValidateSimCardResponse == 0/* && Result.IsValid*/)
                            {
                                //if (Result.Promotion.PromotionID != 0)
                                //{
                                //    List<int> IntListOfPlanIds = Result.Promotion.Services.ToList();
                                //    if (IntListOfPlanIds.Count >= 2)
                                //    {
                                //        strListOfPlanIds = string.Join(",", IntListOfPlanIds);
                                //    }
                                //    else
                                //    {
                                //        SIMResult.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                                //        return SIMResult;
                                //    }
                                //    if (UserBookedNumber.ID != 0) UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == UserBookedNumber.ID && x.RegId == UserRegistration.ID);
                                //    else UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == UserRegistration.ID);
                                //    if (UserPlan != null)
                                //    {
                                //        if (UserPlan.SubscriptionTypeIDs == "1,2" || UserPlan.PromotionId != null)
                                //        {
                                //            UserPlan.RegId = UserRegistration.ID;
                                //            UserPlan.CreationDate = DateTime.Now;
                                //            UserPlan.SubscriptionTypeIDs = strListOfPlanIds;//wait for ValidateSimCard to return the Supscribtion IDs
                                //            UserPlan.PromotionId = Result.Promotion.PromotionID; // wait for ValidateSimCard to return the PromotionId ID
                                //            UserPlan.IsPlanPaid = true;
                                //            eSimDetails.IsQSA = true;
                                //            SIMResult.IsQSA = true;

                                //            if (UserPlan.SubscriptionTypeIDs == "1,2")
                                //            {
                                //                eSimDetails.IsQSA = false;
                                //                SIMResult.IsQSA = false;
                                //                UserPlan.IsPlanPaid = false;
                                //            }

                                //        }
                                //        else
                                //        {
                                //            SIMResult.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                //            return SIMResult;
                                //        }

                                //    }
                                //    else
                                //    {
                                //        UserPlan = new UserSelectedPlan();
                                //        UserPlan.RegId = UserRegistration.ID;
                                //        UserPlan.CreationDate = DateTime.Now;
                                //        UserPlan.SubscriptionTypeIDs = strListOfPlanIds;
                                //        UserPlan.PromotionId = Result.Promotion.PromotionID;
                                //        UserPlan.BookedNumberId = UserBookedNumber.ID;
                                //        UserPlan.IsPlanPaid = true;
                                //        eSimDetails.IsQSA = true;
                                //        SIMResult.IsQSA = true;

                                //        if (strListOfPlanIds == "1,2" || strListOfPlanIds == "2,1")
                                //        {
                                //            UserPlan.IsPlanPaid = false;
                                //            eSimDetails.IsQSA = false;
                                //            SIMResult.IsQSA = false;
                                //        }
                                //        db.UserSelectedPlan.Add(UserPlan);
                                //    }
                                //}
                                db.ESimDetails.Add(eSimDetails);
                                db.SaveChanges();
                            }
                            else
                            {
                                switch (ValidateSimCardResponse)
                                {
                                    case 1:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.EmptySIM].Result;
                                        return SIMResult;
                                    case 2:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsNotAssociated].Result;
                                        return SIMResult;
                                    case 3:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.InValidSIMFormat].Result;
                                        return SIMResult;
                                    case 4:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsActive].Result;
                                        return SIMResult;
                                    case 5:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMNotAllocatedForSelfActivation].Result;
                                        return SIMResult;
                                    default:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                        return SIMResult;

                                }
                            }
                        }
                        else if (IsESIM == false && string.IsNullOrEmpty(IMSI))
                        {

                            usereSimDetails.ForEach(x => x.IsValid = false);
                            db.SaveChanges();
                        }

                        if (SIMResult.Response.Code == 0)
                        {
                            try
                            {
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = UserRegistration.CustomerID.ToString(), customerjourneystatus = CRMSIMType, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = IsESIM ? "eSIM" : "normal SIM" });
                            }
                            catch (Exception e)
                            {

                            }

                            SIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }

                    }

                }
                else
                {
                    SIMResult.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                    return SIMResult;
                }
            }

            return SIMResult;
            //}
            //else
            //{
            //    SIMResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return SIMResult;
            //}

        }
        public simResult ScanSimReplacement(bool IsESIM, string IMSI, string MSISDN)
        {
            ActivationService.ValidateSimCardResponse Result = new ActivationService.ValidateSimCardResponse();
            int ValidateSimCardResponse = 0;
            simResult SIMResult = new simResult();
            using (WSCEntities db = new WSCEntities())
            {
                string strListOfPlanIds;
                UserSelectedPlan UserPlan = new UserSelectedPlan();
                Booked_Numbers UserBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (UserBookedNumber == null)
                {
                    SIMResult.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return SIMResult;
                }
                if (!string.IsNullOrEmpty(IMSI))
                {
                    bool IMSIUsed = db.ESimDetails.Any(x => x.IMSI == IMSI && x.IsValid == true);
                    if (IMSIUsed)
                    {
                        SIMResult.Response = (new ValidationMsg())[ResponseCode.IMSIUsed].Result;
                        return SIMResult;
                    }
                }
                List<ESimDetails> usereSimDetails = db.ESimDetails.Where(x => x.BookedNumberID == UserBookedNumber.ID).ToList();
                usereSimDetails.ForEach(x => x.IsValid = false);
                db.SaveChanges();
                if (IsESIM == true && string.IsNullOrWhiteSpace(IMSI))
                {
                    ESimDetails eSimDetails = (new ESimDetails
                    {
                        RegID = Convert.ToInt32(UserBookedNumber.RegId),
                        IsValid = true,
                        IsESIM = IsESIM,
                        BookedNumberID = UserBookedNumber.ID
                    });
                    db.ESimDetails.Add(eSimDetails);
                    db.SaveChanges();

                }
                else if (IsESIM == false && !string.IsNullOrEmpty(IMSI))
                {
                    ESimDetails eSimDetails = (new ESimDetails
                    {
                        RegID = Convert.ToInt32(UserBookedNumber.RegId),
                        IMSI = IMSI,
                        IsValid = true,
                        IsESIM = IsESIM,
                        BookedNumberID = UserBookedNumber.ID
                    });
                    if (ValidateSimCardResponse == 0)
                    {
                        db.ESimDetails.Add(eSimDetails);
                        db.SaveChanges();
                    }
                }
                else if (IsESIM == false && string.IsNullOrEmpty(IMSI))
                {

                    usereSimDetails.ForEach(x => x.IsValid = false);
                    db.SaveChanges();
                }

                if (SIMResult.Response.Code == 0)
                {
                    try
                    {
                        CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = UserBookedNumber.Registration.CustomerID.ToString(), customerjourneystatus = CRMSIMType, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = IsESIM ? "eSIM" : "normal SIM" });
                    }
                    catch (Exception e)
                    {

                    }

                    SIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }

            }
            return SIMResult;
        }

        public booleanResult BlockSIM(string MSISDN, bool block)
        {
            int result = 0;
            booleanResult Result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);

                if (BookedNumberDetails != null)
                {
                    if (block)
                    {

                        if (BookedNumberDetails.LostSIMsLogs.Count() == 0 || BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced == true)
                        {
                            NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                            if (result == 0)
                            {
                                //if (BookedNumberDetails.LostSIMsLogs.Count() == 0  )
                                //{
                                LostSIMsLogs log = new LostSIMsLogs() { BookedNumberId = BookedNumberDetails.ID, CreationDate = DateTime.Now, IsReplaced = false };
                                db.LostSIMsLogs.Add(log);
                                //}
                                //else
                                //{
                                //    BookedNumberDetails.LostSIMsLogs.FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced =false;
                                //}

                                db.SaveChanges();
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;


                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                                return Result;
                            }
                        }
                        else
                        {

                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }


                    }
                    else
                    {
                        if (BookedNumberDetails.LostSIMsLogs.Count > 0)
                        {
                            if (BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced == false)
                            {
                                NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.unblock);
                                if (result == 0)
                                {
                                    BookedNumberDetails.LostSIMsLogs.OrderByDescending(y => y.CreationDate).FirstOrDefault(x => x.BookedNumberId == BookedNumberDetails.ID).IsReplaced = true;

                                    db.SaveChanges();
                                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Result;


                                }
                                else
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                                    return Result;
                                }
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }


                    }
                }
                else
                {

                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;

                }
            }
        }

        public booleanResult ReserveNumberforChangeOwner(string MSISDN, string Email)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.ReserveNumberforChangeOwner(MSISDN, Email, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisCustomerHasActiveNumber].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -5)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.YouReservedNumberToChange].Result;
            }
            else if (responseCode == -6)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

        public GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN)
        {
            GetEmailByMsisdinResponse booleanResultobj = new GetEmailByMsisdinResponse();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = -1;
            booleanResultobj.email = DealerAppOnboardingObj.GetEmailByMsisdin(MSISDN, out responseCode);
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }

        //public CheckEligiiblityStatusResponse CheckEligiiblityStatus(string MSISDN)
        //{
        //    CheckEligiiblityStatusResponse Result = new CheckEligiiblityStatusResponse();

        //    int regId = 0;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        try
        //        {
        //            Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //            if(NumberDetails!=null)
        //            {
        //                regId = NumberDetails.RegId??0;
        //            }
        //            else
        //            {
        //                Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //                return Result;
        //            }
        //        }
        //        catch
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //            return Result;
        //        }

        //        DataAccess.UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == regId);

        //        if (userIdentity != null)
        //        {
        //            //IdentityImages image = db.IdentityImages.FirstOrDefault(x => x.UserIdentityID == userIdentity.ID && x.Type == (int)IdentityImageType.UserSignature);

        //            //if (image != null)
        //            //{
        //            string IDTypeValue = string.Empty;
        //            switch (userIdentity.IDType.Value)
        //            {
        //                case (int)IdType.Passport:
        //                    IDTypeValue = "P";
        //                    break;
        //                case (int)IdType.CivilID:
        //                    IDTypeValue = "K";
        //                    break;
        //                case (int)IdType.GCCId:
        //                    IDTypeValue = "G";
        //                    break;
        //            }

        //            Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
        //            if (UserRegistration.CustomerEligibililty == null)
        //            {
        //                UserRegistration.CustomerEligibililty = new CustomerEligibililty()
        //                {
        //                    IDNumber = userIdentity.IDNumber,
        //                    IDType = IDTypeValue,
        //                    NationalityID = userIdentity.NationalityID,
        //                    //CityID = CityId
        //                };

        //            }
        //            else
        //            {
        //                UserRegistration.CustomerEligibililty.IDNumber = userIdentity.IDNumber;
        //                UserRegistration.CustomerEligibililty.IDType = IDTypeValue;
        //                UserRegistration.CustomerEligibililty.NationalityID = userIdentity.NationalityID;
        //                //UserRegistration.CustomerEligibililty.CityID = CityId;
        //            }

        //            string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
        //            string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
        //            using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
        //            {
        //                client.ClientCredentials.UserName.UserName = _activationUsername;
        //                client.ClientCredentials.UserName.Password = _activationPassword;


        //                try
        //                {
        //                    ActivationService.EligibilityServiceResponse checkEligibility = new ActivationService.EligibilityServiceResponse();
        //                    checkEligibility = client.CheckEligibilityService(new ActivationService.EligibilityServiceRequest
        //                    {
        //                        IDNumber = userIdentity.IDNumber,
        //                        IDType = userIdentity.IDType.ToString(),
        //                        NationalityCode = userIdentity.NationalityID,
        //                        SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid
        //                    });
        //                    Result.IsEligible = checkEligibility.IsEligible;
        //                    UserRegistration.CustomerEligibililty.IsEligibile = checkEligibility.IsEligible;
        //                    db.SaveChanges();


        //                    Result.IdType = userIdentity.IDType.ToString();
        //                    Result.Nationalitydescription = userIdentity.NationalityName;
        //                    Result.IdNumber = userIdentity.IDNumber;

        //                    int age = 0;
        //                    if (userIdentity.DateOfBirth.HasValue)
        //                        age = DateTime.Now.AddYears(-userIdentity.DateOfBirth.Value.Year).Year;
        //                    Result.Age = age.ToString();

        //                    if (!checkEligibility.IsEligible)
        //                    {
        //                        Result.ResponseCode = checkEligibility.ResponseCode;
        //                        Result.ResponseMessage = checkEligibility.ResponseMessage;

        //                    }

        //                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                    return Result;
        //                }
        //                catch (Exception ex)
        //                {
        //                    LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                    Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //                    db.SaveChanges();
        //                    return Result;
        //                }
        //            }
        //            //}
        //            //else
        //            //{
        //            //    Result.Response = (new ValidationMsg())[ResponseCode.NoUserSignatureData].Result;
        //            //    return Result;
        //            //}
        //        }
        //        else
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.NoIdentityData].Result;
        //            return Result;
        //        }
        //    }
        //}


        public booleanResult NotifyChangeOwnerLogin(string MSISDN)
        {
            booleanResult Response = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = 0;
            Response = DealerAppOnboardingObj.NotifyChangeOwnerLogin(MSISDN, out responseCode);
            if (Response != null && responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;

            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThisCustomerHasActiveNumber].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
            else if (responseCode == -4)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }


        public booleanResult RegisterWithoutCRMAccountCreation(string email, string contactNumber, string productCode)
        {
            booleanResult booleanResultobj = new booleanResult();
            DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
            int responseCode = -1;

            booleanResultobj = DealerAppOnboardingObj.RegisterWithoutCRMAccountCreation(email, "", "", contactNumber, productCode, out responseCode);

            //CRMWrapper.UpdateCustomer(new UpdateCustomerRequest { emailaddress = email, contactid = "1034", mobilephone = contactNumber });
            if (responseCode == 0)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else if (responseCode == -4)
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
            }
            else
            {
                booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return booleanResultobj;
        }


        #region MNP

        public CheckMNPNumberResponse NumberDetails(string MSISDN)
        {
            CheckMNPNumberResponse Result = new CheckMNPNumberResponse();
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }




                    string MSISDN_To_Send = MSISDN.Remove(0, 3);
                    string donorID = string.Empty;
                    string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                    var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                    Dictionary<string, string> dict = new Dictionary<string, string>();
                    foreach (var item in prefixesList)
                    {
                        dict.Add(item[0], item[1]);
                    }

                    List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                    eNETDonorsResponse donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[MSISDN[3].ToString()]);
                    MNPBroadcastResponse broadcast = MNPWrapper.Broadcast(new MNPBroadcastRequest { msisdn = MSISDN_To_Send });
                    if (broadcast.recipientId != null)
                    {
                        donorID = broadcast.recipientId;
                        string mapping = ConfigurationManager.AppSettings["MNPEnetMapping"].ToString();
                        var mappingList = mapping.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                        Dictionary<string, string> mapDict = new Dictionary<string, string>();
                        foreach (var item in mappingList)
                        {
                            mapDict.Add(item[0], item[1]);
                        }
                        donorID = mapDict[donorID];
                        donor = donorsList.FirstOrDefault(x => x.DonorId == Convert.ToInt16(donorID));
                    }
                    else
                    {
                        donorID = donor.DonorId.ToString();
                    }

                    eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID });

                    if (accountVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                        accountVerification.CurrentBalance = 0;
                    Result.Amount = accountVerification.CurrentBalance;
                    Result.OperatorName = donor.CompanyName;
                    Result.OperatorId = donor.CompanyID.ToString();

                    var mnp_details = new MNP_Details()
                    {
                        SubmitDate = DateTime.Now,
                        Operator = donor.CompanyName,
                        MNPRetryCounter = 0,
                        MNPNumber = MSISDN

                    };
                    db.MNP_Details.Add(mnp_details);




                    db.SaveChanges();



                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                LP.WSC.Core.Logs.Logs.Error(ex, "DealerAppOnboarding-MNP-NumberDetails");
                return Result;
            }
        }

        //public CheckMNPStatusResponse CheckStatus(string MSISDN)
        //{
        //    CheckMNPStatusResponse Result = new CheckMNPStatusResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //        Booked_Numbers MNPStatus = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == MSISDN && x.IsMNP == true && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
        //        if (MNPStatus != null)
        //        {
        //            Result.MNPStatus = MNPStatus.MNPStatusID;
        //            if (MNPStatus.MNP_Details != null)
        //            {
        //                Result.Code = MNPStatus.MNP_Details?.MNPErrorCode ?? 0;
        //                Result.Message = MNPStatus?.MNP_Details.MNPErrorMessage;
        //            }
        //            int MNPNumberOfRetries = Convert.ToInt16(ConfigurationManager.AppSettings["MNPNumberOfRetries"]);

        //            if (MNPStatus.MNP_Details.MNPRetryCounter <= MNPNumberOfRetries && (MNPStatus.MNPStatusID == (int)eMNPStatus.SMSNotReceived || MNPStatus.MNPStatusID == (int)eMNPStatus.MNPSubmissionFailed))
        //                Result.CanRetry = true;
        //            else
        //                Result.CanRetry = false;

        //            Result.SubmitDate = MNPStatus?.MNP_Details.SubmitDate.ToWSCFormat();
        //            Result.Operator = MNPStatus?.MNP_Details.Operator;

        //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //            return Result;
        //        }
        //        else
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //            return Result;
        //        }

        //    }
        //}


        public booleanResult ReserveMNPNumber(string Email, string MSISDN, string ContactNumber)
        {
            return DealerAppOnboardingObj.ReserveMNPNumber(Email, MSISDN, ContactNumber);
        }


        public booleanResult ReserveMNPNumbeV2(string Email, string MSISDN, string ContactNumber, int OperatorId)
        {
            return DealerAppOnboardingObj.ReserveMNPNumberV2(Email, MSISDN, ContactNumber, OperatorId);
        }

        public EvaluateDealerAppPromoResponse EvaluateDealerAppPromo(string MSISDN, string promoCode, int DummyID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                EvaluateDealerAppPromoResponse response = new EvaluateDealerAppPromoResponse();
                try
                {
                    if (DummyID <= 0)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DummyIDShouldBeGreaterThanZero].Result;
                        return response;
                    }
                    if (db.DealerAppReservePromo.Where(x => x.DummyID == DummyID).Count() > 0)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.DummyIDShouldBeUnique].Result;
                        return response;
                    }
                    if (promoCode == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result; ;
                        return response;
                    }
                    var promoCodeData = db.PromoCode.FirstOrDefault(x => x.Code == promoCode /*&& x.Status == 1*/ && x.ExpiryDate >= DateTime.Now);
                    if (promoCodeData == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return response;
                    }
                    int numberOfRedeemedPromotionFromSC, maxNumberOfUses, numberOfRedeemedPromotion, promoForLatersCount;
                    maxNumberOfUses = promoCodeData.MaxNumberOfUses;
                    if ((promoCodeData.MaxNumberOfUses != 0 && promoCodeData.MaxNumberOfUses != -1) && db.PromoForLater.Count(z => z.IsReserved == true && z.PromoCodeID == promoCodeData.ID) >= promoCodeData.MaxNumberOfUses)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return response;

                    }
                    if (db.RedeemedPromotion.Count(x => x.PromoCodeID == promoCodeData.ID) >= promoCodeData.MaxNumberOfUses)
                    {
                        if (promoCodeData.MaxNumberOfUses != 0 && promoCodeData.MaxNumberOfUses != -1)
                        {
                            response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                            return response;
                        }
                    }
                    if (promoCodeData.PluginCode == null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoCodeNotExistOrExpired].Result;
                        return response;
                    }

                    List<string> permissionList = promoCodeData.Permission.ToStringList();
                    List<string> channelList = channles.ToStringList();
                    bool permission = permissionList.Any(s => channelList.Contains(s));
                    if (!permission)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.YouDonotHavePermissionToReserveThisPromoCode].Result;
                        return response;
                    }

                    // DummyId will be unique for each reservation
                    var expiredReservedData = db.DealerAppReservePromo.Where(x => x.DummyID == DummyID).FirstOrDefault();
                    if (expiredReservedData != null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.TheReservationAlreadyExist].Result;
                        return response;
                    }
                    var reservedData = db.DealerAppReservePromo.Where(x => x.IsRedeem == true && x.PromoCode == promoCode && x.DummyID == DummyID).FirstOrDefault();
                    if (reservedData != null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.TheCustomerAlreadyRedeemedTheCode].Result;
                        return response;
                    }

                    // if there exist active reservation for the same dummy Id, so he will not be able to make new reservation
                    var activeReservedData = db.DealerAppReservePromo.Where(x => x.IsRedeem == false && x.PromoCode == promoCode && x.ExpiryDate > DateTime.Now && x.DummyID == DummyID).FirstOrDefault();
                    if (activeReservedData != null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoCodeAlreadyReserved].Result;
                        return response;
                    }

                    numberOfRedeemedPromotion = db.RedeemedPromotion.Where(x => x.PromoCodeID == promoCodeData.ID).Count();

                    promoForLatersCount = db.PromoForLater
                        .Where(x => (x.IsReserved == true && x.PromoCodeID == promoCodeData.ID) && !db.RedeemedPromotion.Any(y => y.RegID == x.RegID && y.PromoCodeID == promoCodeData.ID && x.BookedNumberID == y.BookedNumberID))
                        .Count();

                    numberOfRedeemedPromotionFromSC = promoForLatersCount + numberOfRedeemedPromotion;

                    var numberOfReservationsFromDealerApp = db.DealerAppReservePromo.Where(x => x.PromoCode == promoCode && x.IsRedeem == true || (x.ExpiryDate < DateTime.Now && x.IsRedeem == false)).Count();
                    if ((numberOfReservationsFromDealerApp + numberOfRedeemedPromotionFromSC) >= maxNumberOfUses)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.PromoNotValidAnyMore].Result;
                        return response;
                    }

                    DealerAppReservePromo reservePromo = new DealerAppReservePromo()
                    {
                        PromoCode = promoCode,
                        ExpiryDate = Intervalfun(expiryDuration),
                        MSISDN = MSISDN,
                        DummyID = DummyID,
                    };
                    db.DealerAppReservePromo.Add(reservePromo);
                    db.SaveChanges();

                    response.PromoID = promoCodeData.PromoID;
                    response.PluginCode = promoCodeData.PluginCode;

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;


                }
                catch (Exception ex)
                {
                    return new EvaluateDealerAppPromoResponse() { PluginCode = "", PromoID = 0 };

                }
            }
        }
        public booleanResult RedeemDealerAppPromoCode(string MSISDN, string promoCode)
        {
            booleanResult response = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return response;
                }
                var reservedPromoData = db.DealerAppReservePromo.Where(x => x.MSISDN == MSISDN && x.PromoCode == promoCode && x.IsRedeem == false && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                if (reservedPromoData == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoReservedPromoToRedeem].Result;
                    return response;
                }
                else
                {
                    reservedPromoData.IsRedeem = true;
                    db.SaveChanges();

                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return response;
                }
            }
        }

        public booleanResult AssignPromo(string MSISDN, int UID, int DummyID)
        {
            booleanResult response = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return response;
                }
                if (UID <= 0)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.UIDShouldBeGreaterThanZero].Result;
                    return response;
                }
                var reservedData = db.DealerAppReservePromo.Where(x => x.DummyID == DummyID && x.IsRedeem == false && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                if (reservedData == null)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.TheReservationNotExist].Result;
                    return response;
                }
                var numberOfReservationsForThisCustomer = db.DealerAppReservePromo.Where(x => x.MSISDN == MSISDN && x.PromoCode == reservedData.PromoCode && x.IsRedeem == false && x.ExpiryDate > DateTime.Now).Count();
                if (numberOfReservationsForThisCustomer > 1)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.TheReservationAlreadyExist].Result;
                    return response;
                }

                reservedData.MSISDN = MSISDN;
                reservedData.UID = UID;
                db.SaveChanges();

                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }
        }

        private DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }

        public CheckMNPNumberResponse GetOutStandingBalance(string Email, string MSISDN, string otp)
        {
            CheckMNPNumberResponse Result = new CheckMNPNumberResponse();
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    int Regid = 0;
                    if (!string.IsNullOrEmpty(MSISDN))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }

                    if (!string.IsNullOrEmpty(Email))
                    {
                        Registration oRegistration = db.Registration.FirstOrDefault(x => x.Email == Email);
                        if (oRegistration != null)
                        {
                            Regid = oRegistration.ID;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.EmailAddressRequired].Result;
                        return Result;
                    }
                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == Regid && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                    if (ExistVerification != null && ExistVerification.ExpiryDate < DateTime.Now)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PinExpired].Result;
                        return Result;
                    }
                    string MSISDN_To_Send = MSISDN.Remove(0, 3);
                    string donorID = string.Empty;
                    string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                    var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                    Dictionary<string, string> dict = new Dictionary<string, string>();
                    foreach (var item in prefixesList)
                    {
                        dict.Add(item[0], item[1]);
                    }

                    List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                    eNETDonorsResponse donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[MSISDN[3].ToString()]);
                    MNPBroadcastResponse broadcast = MNPWrapper.Broadcast(new MNPBroadcastRequest { msisdn = MSISDN_To_Send });
                    if (broadcast.recipientId != null)
                    {
                        donorID = broadcast.recipientId;
                        string mapping = ConfigurationManager.AppSettings["MNPEnetMapping"].ToString();
                        var mappingList = mapping.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                        Dictionary<string, string> mapDict = new Dictionary<string, string>();
                        foreach (var item in mappingList)
                        {
                            mapDict.Add(item[0], item[1]);
                        }
                        donorID = mapDict[donorID];
                        donor = donorsList.FirstOrDefault(x => x.DonorId == Convert.ToInt16(donorID));
                    }
                    else
                    {
                        donorID = donor.DonorId.ToString();
                    }

                    eNETAccountVerificationResponse OutStandingVerification = eNetWrapper.OutStanding(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID, OTP = otp });
                    if (OutStandingVerification != null && OutStandingVerification.Company != null)
                    {
                        if (OutStandingVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                            OutStandingVerification.CurrentBalance = 0;
                        Result.Amount = OutStandingVerification.CurrentBalance;
                        Result.ServiceChargeAmount = OutStandingVerification.ServiceCharge;
                        Result.MobileType = OutStandingVerification.MobileType;
                        Result.AmountWithCharges = Convert.ToDouble(OutStandingVerification.AmountWithCharges);
                        Result.OperatorName = donor.CompanyName;
                        Result.OperatorId = donor.CompanyID.ToString();
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                        return Result;
                    }

                    if (ExistVerification != null)
                    {
                        ExistVerification.Code = otp;
                        db.SaveChanges();
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PinExpired].Result;
                        return Result;
                    }

                    var mnp_details = new MNP_Details()
                    {
                        SubmitDate = DateTime.Now,
                        Operator = donor.CompanyName,
                        MNPRetryCounter = 0,
                        MNPNumber = MSISDN

                    };
                    db.MNP_Details.Add(mnp_details);
                    db.SaveChanges();



                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                LP.WSC.Core.Logs.Logs.Error(ex, "DealerAppOnboarding-MNP-NumberDetails");
                return Result;
            }
        }


        public CheckMNPNumberResponse NumberDetailsV2(string Email, string MSISDN)
        {
            CheckMNPNumberResponse Result = new CheckMNPNumberResponse();
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    int Regid = 0;
                    if (!string.IsNullOrEmpty(MSISDN))
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }


                    if (!string.IsNullOrEmpty(Email))
                    {
                        Registration oRegistration = db.Registration.FirstOrDefault(x => x.Email == Email);
                        if (oRegistration != null)
                        {
                            Regid = oRegistration.ID;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.EmailAddressRequired].Result;
                        return Result;
                    }

                    string MSISDN_To_Send = MSISDN.Remove(0, 3);
                    string donorID = string.Empty;
                    string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                    var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                    Dictionary<string, string> dict = new Dictionary<string, string>();
                    foreach (var item in prefixesList)
                    {
                        dict.Add(item[0], item[1]);
                    }

                    List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                    eNETDonorsResponse donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[MSISDN[3].ToString()]);
                    MNPBroadcastResponse broadcast = MNPWrapper.Broadcast(new MNPBroadcastRequest { msisdn = MSISDN_To_Send });
                    if (broadcast.recipientId != null)
                    {
                        donorID = broadcast.recipientId;
                        string mapping = ConfigurationManager.AppSettings["MNPEnetMapping"].ToString();
                        var mappingList = mapping.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));
                        Dictionary<string, string> mapDict = new Dictionary<string, string>();
                        foreach (var item in mappingList)
                        {
                            mapDict.Add(item[0], item[1]);
                        }
                        donorID = mapDict[donorID];
                        donor = donorsList.FirstOrDefault(x => x.DonorId == Convert.ToInt16(donorID));
                    }
                    else
                    {
                        donorID = donor.DonorId.ToString();
                    }

                    eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDN_To_Send, DonorId = donorID });

                    if (accountVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                        accountVerification.CurrentBalance = 0;
                    Result.Amount = accountVerification.CurrentBalance;
                    Result.OperatorName = donor.CompanyName;
                    Result.OperatorId = donor.CompanyID.ToString();

                    Verification verficationTbl = (new Verification
                    {
                        RegID = Regid,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.MNP_OTP,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(MNPCodeExpiryPeriod)),
                        Status = 1
                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();

                    var mnp_details = new MNP_Details()
                    {
                        SubmitDate = DateTime.Now,
                        Operator = donor.CompanyName,
                        MNPRetryCounter = 0,
                        MNPNumber = MSISDN

                    };
                    db.MNP_Details.Add(mnp_details);
                    db.SaveChanges();



                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                LP.WSC.Core.Logs.Logs.Error(ex, "DealerAppOnboarding-MNP-NumberDetails");
                return Result;
            }
        }

        #endregion
    }
}


