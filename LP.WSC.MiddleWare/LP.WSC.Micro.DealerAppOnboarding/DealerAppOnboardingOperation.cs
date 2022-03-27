using System.Collections.Generic;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.DealerAppOnboarding;
using LP.WSC.Core.Utilites;
using System;
using LP.WSC.DataAccess;
using System.Linq;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.DealerAppOnboarding
{
    public class DealerAppOnboardingOperation
    {
        DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();


        public OnboardingDetailsResponse GetOnboardingDetails(string Email)
        {
            {
                OnboardingDetailsResponse Response = new OnboardingDetailsResponse();
                DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
                int responseCode = -1;
                Response = DealerAppOnboardingObj.GetOnboardingDetails(Email, out responseCode);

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
            Response = DealerAppOnboardingObj.OCRData(Email, IDNumber, IDType, FirstName, SecondName, ThirdName, LastName, NationalityID, NationalityName, DateOfBirth, ExpiryDate, Gender, Signature,provider, PACINumber, ContactNumber, out responseCode);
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
    }
}


