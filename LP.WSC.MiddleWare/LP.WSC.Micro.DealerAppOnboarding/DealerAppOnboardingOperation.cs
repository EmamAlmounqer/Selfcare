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

        /// <summary>
        /// old Code
        /// </summary>


        //public booleanResult CheckExistingEmail(string email)
        //{
        //    booleanResult Response = new booleanResult();
        //    DealerAppOnboarding CheckExistingEmailObj = new DealerAppOnboarding();
        //    bool result = CheckExistingEmailObj.CheckEmail(email);
        //    if (result)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}

        //public DetailsResponse GetDetails(string Param, int ID)
        //{
        //    DetailsResponse Response = new DetailsResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    Response = DealerAppOnboardingObj.GetDetails(Param, ID);
        //    if (Response.Response.IsSuccess == true)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}

        //public FlowStatusesResponse FlowStatuses(string email)
        //{
        //    FlowStatusesResponse Response = new FlowStatusesResponse();
        //    string Email = string.Empty;
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();

        //    Response = DealerAppOnboardingObj.FlowStatuses(email);

        //    return Response;
        //}



        //public BookedNumberResponse GetUserBookedNumbers(string Email)
        //{
        //    BookedNumberResponse Response = new BookedNumberResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int result = -1;
        //    Response.ListResult = DealerAppOnboardingObj.GetUserBookedNumbers(Email, out result);
        //    if (result == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}



        //public UpdateEmailRequestResponse UpdateEmailRequest(string NewEmail, string OldEmail)
        //{
        //    UpdateEmailRequestResponse Response = new UpdateEmailRequestResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = DealerAppOnboardingObj.UpdateEmailRequest(NewEmail, OldEmail);
        //    if (responseCode == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == 1)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
        //    }
        //    else if (responseCode == -3)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}

        //public GetSavedRequestMNPResponse GetSavedRequestMNP(string Email)
        //{
        //    GetSavedRequestMNPResponse Response = new GetSavedRequestMNPResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    Response = DealerAppOnboardingObj.GetSavedRequestMNP(Email, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -2)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.youDontHaveAnyNumberReservedToMNP].Result;
        //    }
        //    else if (responseCode == -3)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    else if (responseCode == -4)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.theEmailDoesNotHaveInitialMNP].Result;
        //    }
        //    else if (responseCode == -5)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.SignatureIdNotFound].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}



        //public CheckOperation checkRequestedOperation(string email)
        //{
        //    CheckOperation Response = new CheckOperation();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = 0;
        //    Response = DealerAppOnboardingObj.checkRequestedOperation(email, out responseCode);
        //    if (Response != null && responseCode == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}



        //public RegisterResponse Register(string email, string productCode)
        //{
        //    RegisterResponse booleanResultobj = new RegisterResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    booleanResultobj = DealerAppOnboardingObj.Register(email, "", "", productCode, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -2)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
        //    }
        //    else if (responseCode == -3)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    else if (responseCode == -4)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public booleanResult Terminatenumber(string MSISDN)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    DealerAppOnboardingObj.Terminatenumber(MSISDN, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public booleanResult Redeemnumber(string MSISDN, string token, string deviceIdentifier)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    DealerAppOnboardingObj.Redeemnumber(MSISDN, token, deviceIdentifier, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN)
        //{
        //    GetEmailByMsisdinResponse booleanResultobj = new GetEmailByMsisdinResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    booleanResultobj.email = DealerAppOnboardingObj.GetEmailByMsisdin(MSISDN, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public booleanResult VerifiEmailAddress(string email)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    booleanResultobj.Response.IsSuccess = DealerAppOnboardingObj.VerifiEmailAddress(email);
        //    if (booleanResultobj.Response.IsSuccess == true)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public NotifiDLGeneratorResponse NotificationDeepLinkingGenerator(NotifiDLGeneratorRequest request)
        //{
        //    NotifiDLGeneratorResponse booleanResultobj = new NotifiDLGeneratorResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = 0;
        //    booleanResultobj = DealerAppOnboardingObj.NotificationDeepLinkingGenerator(request, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public booleanResult UpdateSavedMNP(string email, int status)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    bool result = DealerAppOnboardingObj.UpdateSavedMNP(email, status);
        //    if (result)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public GetActiveCreditCardIDsByMSISDNsResponse GetActiveCreditCardIDsByMSISDNs(List<string> MSISDNs)
        //{
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    GetActiveCreditCardIDsByMSISDNsResponse response = new GetActiveCreditCardIDsByMSISDNsResponse();
        //    response.CreditCardIDs = DealerAppOnboardingObj.GetActiveCreditCardIDsByMSISDNs(MSISDNs);
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;
        //}

        //public GetActiveCreditCardIDsByMSISDNsResponse GetCreditCardIDsByMSISDNs(List<string> MSISDNs)
        //{
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    GetActiveCreditCardIDsByMSISDNsResponse response = new GetActiveCreditCardIDsByMSISDNsResponse();
        //    response.CreditCardIDs = DealerAppOnboardingObj.GetCreditCardIDsByMSISDNs(MSISDNs);
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;
        //}

        ///// <summary>
        ///// Getting a credit cards ids by emails
        ///// </summary>
        ///// <param name="emails">Emails for searching</param>
        ///// <returns></returns>
        //public GetCreditCardIDsByEmailsResponse GetCreditCardIDsByEmails(List<string> emails)
        //{
        //    var DealerAppOnboarding = new DealerAppOnboarding();
        //    var creditCardIDsWithEmails = DealerAppOnboarding.GetCreditCardIDsByEmails(emails);
        //    var response = new GetCreditCardIDsByEmailsResponse()
        //    {
        //        CreditCardIDs = creditCardIDsWithEmails,
        //        Response = new ValidationMsg()[ResponseCode.Success].Result
        //    };
        //    return response;
        //}

        //public DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorById(int operationId, string email)
        //{
        //    DeepLinkingGeneratorByIdResponse DeepLinkingGeneratorByIdResponseobj = new DeepLinkingGeneratorByIdResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    DeepLinkingGeneratorByIdResponseobj.URL = DealerAppOnboardingObj.DeepLinkingGeneratorById(operationId, email, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        DeepLinkingGeneratorByIdResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return DeepLinkingGeneratorByIdResponseobj;
        //}

        //public GetMSISDNsByCreditCardIDsResponse GetMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        //{
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    GetMSISDNsByCreditCardIDsResponse response = new GetMSISDNsByCreditCardIDsResponse();
        //    response.CreditCardIDs = DealerAppOnboardingObj.GetMSISDNsByCreditCardIDs(CreditCardIDs);
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //    return response;
        //}

        //public booleanResult SIMActivated(string MSISDN, string IMSI, string dealerCode)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int code = -1;
        //    bool result = DealerAppOnboardingObj.SIMActivated(MSISDN, IMSI, dealerCode, out code);
        //    if (code == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (code == -2)
        //    {

        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.DealerCodeOutOfRange].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;

        //}


        //public booleanResult CancelCommitedNumber(string MSISDN)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;

        //    DealerAppOnboardingObj.CancelCommitedNumber(MSISDN, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public GetDeiveryInfoResponse GetDeiveryInfomation(string email)
        //{
        //    GetDeiveryInfoResponse getDeiveryInfoResponseobj = new GetDeiveryInfoResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    getDeiveryInfoResponseobj = DealerAppOnboardingObj.GetDeiveryInfomation(email, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        getDeiveryInfoResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        getDeiveryInfoResponseobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    return getDeiveryInfoResponseobj;
        //}

        //public booleanResult ExtendInitialNumberToChange(string email)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;

        //    DealerAppOnboardingObj.ExtendInitialNumberToChange(email, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    else if (responseCode == -2)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoReserveNumberToChange].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}


        //public booleanResult TerminationAccount(string email, string terminationReason = "")
        //{
        //    booleanResult Response = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    bool result = DealerAppOnboardingObj.TerminationAccount(email, out responseCode, terminationReason);
        //    if (responseCode == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -1)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
        //    }
        //    else if (responseCode == -2)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.ActiveNumberWasNotTerminated].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}
        //public GetOngoingDeliveryResponse GetOngoingDeliveryData()
        //{
        //    GetOngoingDeliveryResponse GetOngoingDeliveryResponseobj = new GetOngoingDeliveryResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    GetOngoingDeliveryResponseobj = DealerAppOnboardingObj.GetOngoingDeliveryData();
        //    GetOngoingDeliveryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return GetOngoingDeliveryResponseobj;
        //}



        //public booleanResult CancelScheduledActions(string email, eScheduledAction ScheduledAction)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    responseCode = DealerAppOnboardingObj.CancelScheduledActions(email, ScheduledAction);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -2)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        ////public booleanResult UpdateCustomerIdStatus(UpdateIDRequest updateIDRequest)
        ////{
        ////    booleanResult booleanResultobj = new booleanResult();
        ////    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        ////    int responseCode = -1;
        ////    bool result = DealerAppOnboardingObj.UpdateCustomerIdStatus(updateIDRequest, out responseCode);
        ////    if (responseCode == 0 && result)
        ////    {
        ////        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        ////    }
        ////    else if (responseCode == 1)
        ////    {
        ////        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.documentDoesNotExist].Result;
        ////    }
        ////    else
        ////    {
        ////        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        ////    }
        ////    return booleanResultobj;
        ////}


        //public booleanResult AddHomeScreenNotification(int notificationId, string email, DateTime startDate, DateTime? endDate)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    if (DealerAppOnboardingObj.AddHomeScreenNotification(notificationId, email, startDate, endDate))
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public UsageHistoryResponse GetUsageHistorySummary(string msisdn, DateTime fromDate, DateTime toDate)
        //{
        //    UsageHistoryResponse UsageHistoryResponseobj = new UsageHistoryResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    UsageHistoryResponseobj.UsageHistory = DealerAppOnboardingObj.GetUsageHistorySummary(msisdn, fromDate, toDate);

        //    UsageHistoryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //    return UsageHistoryResponseobj;
        //}

        //public UsageHistoryResponse GetUsageHistorySummaryForPayAsYouGo(string msisdn, DateTime fromDate, DateTime toDate)
        //{
        //    UsageHistoryResponse UsageHistoryResponseobj = new UsageHistoryResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    UsageHistoryResponseobj.UsageHistory = DealerAppOnboardingObj.GetUsageHistorySummaryForPayAsYouGo(msisdn, fromDate, toDate);

        //    UsageHistoryResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //    return UsageHistoryResponseobj;
        //}


        //public PaymentHistoryLogs GetPaymentTransactionsHistory(string email, DateTime fromDate, DateTime toDate)
        //{
        //    PaymentHistoryLogs getPaymentTransactionsHistoryeobj = new PaymentHistoryLogs();
        //    ResponseCode responseCode = new ResponseCode();
        //    getPaymentTransactionsHistoryeobj = DealerAppOnboardingObj.GetPaymentTransactionsHistory(email, fromDate, toDate, out responseCode);
        //    getPaymentTransactionsHistoryeobj.Response = (new ValidationMsg())[responseCode].Result;
        //    return getPaymentTransactionsHistoryeobj;
        //}



        //public CustomerAge GetCustomerAge(string email)
        //{
        //    CustomerAge customerageobj = new CustomerAge();
        //    int age = 0;
        //    ResponseCode responseCode = new ResponseCode();
        //    DealerAppOnboardingObj.GetCustomerAge(email, out age, out responseCode);
        //    customerageobj.Age = age;
        //    customerageobj.Response = (new ValidationMsg())[responseCode].Result;
        //    return customerageobj;

        //}


        //public GetMSISDNsByCreditCardIDsResponse GetActiveMSISDNsByCreditCardIDs(List<int> CreditCardIDs)
        //{
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    GetMSISDNsByCreditCardIDsResponse response = new GetMSISDNsByCreditCardIDsResponse();
        //    response.CreditCardIDs = DealerAppOnboardingObj.GetActiveMSISDNsByCreditCardIDs(CreditCardIDs);
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;
        //}


        //public booleanResult UpdateServiceStatus(ServiceStatusObj serviceStatusObj)
        //{
        //    booleanResult response = new booleanResult();
        //    ResponseCode responseCode;
        //    DealerAppOnboardingObj.UpdateServiceStatus(serviceStatusObj.transactionID, serviceStatusObj.status, out responseCode);
        //    response.Response = (new ValidationMsg())[responseCode].Result;
        //    return response;
        //}

        //public CustomerPromoCodesResponse GetCustomerPromoCodes(string email)
        //{
        //    CustomerPromoCodesResponse customerPromoCodesObj = new CustomerPromoCodesResponse();
        //    ResponseCode responseCode = new ResponseCode();
        //    customerPromoCodesObj = DealerAppOnboardingObj.GetCustomerPromoCodes(email, out responseCode);
        //    customerPromoCodesObj.Response = (new ValidationMsg())[responseCode].Result;
        //    return customerPromoCodesObj;
        //}

        //public CustomerScheduledActionResponse GetCustomerScheduledActions(string email)
        //{
        //    CustomerScheduledActionResponse customerScheduledActionObj = new CustomerScheduledActionResponse();
        //    ResponseCode responseCode = new ResponseCode();
        //    customerScheduledActionObj = DealerAppOnboardingObj.GetCustomerScheduledActions(email, out responseCode);
        //    customerScheduledActionObj.Response = (new ValidationMsg())[responseCode].Result;
        //    return customerScheduledActionObj;
        //}

        //public booleanResult ModifyCustomerScheduledAction(string email, eAction action, eScheduledAction scheduledAction, string autoResumePlanDate)
        //{
        //    booleanResult booleanResultObj = new booleanResult();
        //    ResponseCode responseCode = new ResponseCode();
        //    DealerAppOnboardingObj.ModifyCustomerScheduledAction(email, action, scheduledAction, autoResumePlanDate, out responseCode);
        //    booleanResultObj.Response = (new ValidationMsg())[responseCode].Result;


        //    return booleanResultObj;
        //}

        ///// <summary>
        ///// Get registration info
        ///// If registration is not exist - register
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <returns>Registered customer info</returns>
        //public GetRegistrationInfoResponse GetRegistrationInfo(string email)
        //{
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    var response = externalApi.GetRegistrationInfo(email, out responseCode);
        //    response.Response = (new ValidationMsg())[responseCode].Result;
        //    return response;
        //}

        ///// <summary>
        ///// Get number info
        ///// </summary>
        ///// <param name="msisdn">Phone number</param>
        ///// <returns>Phone number info</returns>
        //public GetNumberInfoResponse GetNumberInfo(string msisdn)
        //{
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    var response = externalApi.GetNumberInfo(msisdn, out responseCode);
        //    response.Response = (new ValidationMsg())[responseCode].Result;
        //    return response;
        //}

        ///// <summary>
        ///// Reserve special number for customer
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <param name="msisdn">Phone number</param>
        ///// <param name="vanityLevel">Vanity level</param>
        ///// <returns>Reservation response</returns>
        //public ReserveNumberResponse ReserveNumber(string email, string msisdn, int vanityLevel)
        //{
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    externalApi.ReserveNumber(email, msisdn, vanityLevel, out responseCode);
        //    var response = new ReserveNumberResponse
        //    {
        //        Response = (new ValidationMsg())[responseCode].Result
        //    };
        //    return response;
        //}

        ///// <summary>
        ///// check is the Account Recovery in mode
        ///// </summary>
        ///// <param name="email">Email</param>
        ///// <returns>booleanResult response</returns>
        //public booleanResult IsAccountRecovery(string email)
        //{
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    externalApi.IsAccountRecovery(email, out responseCode);
        //    booleanResult response = new booleanResult
        //    {
        //        Response = (new ValidationMsg())[responseCode].Result
        //    };
        //    return response;
        //}


        ///// <summary>
        ///// to retrieve the customer platform (Android, iOS)
        ///// </summary>
        ///// <param name="email">email address</param>
        ///// <returns></returns>
        //public GetCustomerChannelResponse GetCustomerChannel(string email)
        //{
        //    var externalApi = new DealerAppOnboarding();
        //    GetCustomerChannelResponse response = new GetCustomerChannelResponse();
        //    response.ChannelId = externalApi.GetCustomerChannel(email);
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;
        //}

        //public booleanResult SendVerificationCode(string email)
        //{
        //    var externalApi = new DealerAppOnboarding();
        //    booleanResult response = new booleanResult();
        //    response = externalApi.SendVerificationCode(email);
        //    return response;
        //}

        //public SendVerificationCodeForVVIPCustomerResponse SendVerificationCodeForVVIPCustomer(string email)
        //{
        //    var externalApi = new DealerAppOnboarding();
        //    SendVerificationCodeForVVIPCustomerResponse response = new SendVerificationCodeForVVIPCustomerResponse();
        //    response = externalApi.SendVerificationCodeForVVIPCustomer(email);
        //    return response;
        //}


        //public booleanResult VVIPSignUp(string msisdn, string email)
        //{
        //    var externalApi = new DealerAppOnboarding();
        //    booleanResult response = new booleanResult();
        //    response = externalApi.VVIPSignUp(msisdn, email);
        //    return response;
        //}



        //public booleanResult UpdateProduct(string productCode, string email)
        //{
        //    var externalApi = new DealerAppOnboarding();
        //    booleanResult response = new booleanResult();
        //    response = externalApi.UpdateProduct(productCode, email);
        //    return response;
        //}


        //public TerminationAccounts TerminationAccounts(List<AccountDetails> accounts)
        //{
        //    var externalApi = new DealerAppOnboarding();
        //    TerminationAccounts response = new TerminationAccounts();
        //    response.TerminationResult = externalApi.TerminationAccounts(accounts);
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;
        //}

        //public booleanResult CancelReservation(string MSISDN)
        //{
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    externalApi.CancelReservation(MSISDN);
        //    booleanResult response = new booleanResult
        //    {
        //        Response = (new ValidationMsg())[responseCode].Result
        //    };
        //    return response;
        //}

        //public booleanResult HandleSRETrigger(string MSISDN, string trigertype, string triggerKey)
        //{
        //    booleanResult Result = new booleanResult();
        //    if (trigertype == TriggerType.BeforeRenew.ToString())
        //    {

        //        int regId = 0;

        //        using (WSCEntities db = new WSCEntities())
        //        {

        //            var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);
        //            if (bookedNumber != null)
        //            {
        //                regId = (int)bookedNumber.RegId;
        //                var threshold = db.Threshold.FirstOrDefault(p => p.RegId == regId);

        //                if (threshold != null && threshold.IsActive == 1)
        //                {
        //                    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"BeforeRenew.{triggerKey}day.AutoTopup");
        //                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;


        //                    //return Result;
        //                }

        //                else
        //                {
        //                    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", $"BeforeRenew.{triggerKey}day.WithoutAutoTopup");
        //                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;


        //                }

        //                LP.WSC.Core.SessionsManagement.HttpClientContext.Add("uniqueDeviceId", bookedNumber.BookedNumber);
        //                return Result;
        //            }
        //        }
        //    }
        //    else if (trigertype == TriggerType.Renew.ToString())
        //    {

        //        int regId = 0;

        //        using (WSCEntities db = new WSCEntities())
        //        {

        //            var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && p.ReservationStatus == 3 && p.BookingStatus == 1);
        //            if (bookedNumber != null)
        //            {
        //                regId = (int)bookedNumber.RegId;
        //                var threshold = db.Threshold.FirstOrDefault(p => p.RegId == regId);

        //                if (threshold != null && threshold.IsActive == 1)
        //                {
        //                    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "Renew-withAutoTopup");
        //                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                    //return Result;
        //                }

        //                else
        //                {
        //                    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "Renew-WithoutAutoTopup");
        //                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //                }
        //                LP.WSC.Core.SessionsManagement.HttpClientContext.Add("uniqueDeviceId", bookedNumber.BookedNumber);
        //                return Result;
        //            }
        //        }
        //    }
        //    LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "0");
        //    Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    return Result;


        //}

        //public void OnbordingRefund(string email)
        //{
        //    LP.WSC.Core.Integration.CAS_ServicesIntegration CAS_ServicesIntegrationobj = new Core.Integration.CAS_ServicesIntegration();
        //    Core.CASService.BusinessBaseResponse NumberChangeResult = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);


        //        if (registration != null)
        //        {
        //            int regId = registration.ID;

        //            var bookednumbers = db.Booked_Numbers.Where(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial).ToList();
        //            if (bookednumbers.All(x => x.RegId == regId && x.BookingStatus == 1))
        //            {
        //                throw new Exception("NUmber is Active or in use");
        //            }
        //            var inActivenumbers = bookednumbers.Where(x => x.BookingStatus == 0);

        //            foreach (var bookednumber in inActivenumbers)
        //            {
        //                if (bookednumber.ReservationStatus == (int)ReservationType.commit)

        //                    CancelCommitedNumber(bookednumber.BookedNumber);
        //                else
        //                    CancelReservation(bookednumber.BookedNumber);

        //                //CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
        //            }

        //            if (!bookednumbers.Any(x => x.BookingStatus == 1))
        //            {
        //                UserCreditCard usercreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);

        //                if (usercreditcard != null)
        //                    usercreditcard.IsActive = false;

        //                CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);

        //                registration.IsActive = false;
        //                registration.TerminationDate = DateTime.Now;
        //                registration.AccountStatus = (int)AccountStatus.Terminated;
        //                db.SaveChanges();
        //            }
        //        }
        //        else
        //        {
        //            throw new Exception("Email is not valid");
        //        }


        //    }
        //}

        //public FatherAccountId GetFatherAccountId(string Email)
        //{
        //    FatherAccountId Response = new FatherAccountId();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    Response = DealerAppOnboardingObj.GetFatherAccountId(Email, out responseCode);

        //    if (responseCode == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -3)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}

        //public booleanResult ValidateAndRegisterFamily(ValidateAndRegisterFMRequest request)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    booleanResultobj = DealerAppOnboardingObj.ValidateAndRegisterFamily(request, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -2)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
        //    }
        //    else if (responseCode == -3)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }
        //    else if (responseCode == -4)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
        //    }
        //    else if (responseCode == -5)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
        //    }
        //    else if (responseCode == -6)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
        //    }
        //    else if (responseCode == -7)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FMEmailExist].Result;
        //    }
        //    else if (responseCode == -8)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoFreeNumberToReserve].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public booleanResult CancelDealerRegistertion(string MSISDN)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    booleanResultobj = DealerAppOnboardingObj.CancelDealerRegistertion(MSISDN, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }

        //    else if (responseCode == -3)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        //    }
        //    else if (responseCode == -4)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
        //    }
        //    else if (responseCode == -5)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
        //    }
        //    else if (responseCode == -6)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
        //    }
        //    else if (responseCode == -7)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FMEmailExist].Result;
        //    }
        //    else if (responseCode == -8)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoFreeNumberToReserve].Result;
        //    }
        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}


        //public booleanResult ChangeEmail(string OldEmail, string NewEmail)
        //{
        //    booleanResult booleanResultobj = new booleanResult();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    booleanResultobj = DealerAppOnboardingObj.ChangeEmail(OldEmail, NewEmail, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -2)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.ThisEmailIsAlreadyInUse].Result;
        //    }
        //    else if (responseCode == -3)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //    }

        //    else if (responseCode == -4)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
        //    }
        //    else if (responseCode == -5)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
        //    }

        //    else if (responseCode == -6)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }

        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        //public CreditCardDetailsResponse GetCreditCardDetails(string CRMAccountNumber)
        //{
        //    CreditCardDetailsResponse booleanResultobj = new CreditCardDetailsResponse();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int responseCode = -1;
        //    booleanResultobj = DealerAppOnboardingObj.GetCreditCardDetails(CRMAccountNumber, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }

        //    else if (responseCode == -3)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.InvalidCreditCard].Result;
        //    }

        //    else if (responseCode == -5)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
        //    }
        //    else if (responseCode == -6)
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
        //    }

        //    else
        //    {
        //        booleanResultobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return booleanResultobj;
        //}

        ////public booleanResult MNPStatus(string MSISDN, int statusId)
        ////{
        ////    booleanResult Results = new booleanResult();
        ////    using (WSCEntities db = new WSCEntities())
        ////    {
        ////        Booked_Numbers UpdateBookedNumberStatus = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.IsMNP == true);
        ////        if (UpdateBookedNumberStatus != null)
        ////        {
        ////            UpdateBookedNumberStatus.MNPStatusID = statusId;
        ////            db.SaveChanges();
        ////            switch (statusId)
        ////            {

        ////                case 2:
        ////                    HttpClientContext.Add("ResponseCode", "Rejected");
        ////                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        ////                    break;
        ////                case 3:
        ////                    HttpClientContext.Add("ResponseCode", "Activated");
        ////                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        ////                    break;
        ////                case 1:
        ////                    HttpClientContext.Add("ResponseCode", "Accepted");
        ////                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        ////                    break;
        ////                default:
        ////                    HttpClientContext.Add("ResponseCode", "8");
        ////                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        ////                    break;
        ////            }
        ////            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        ////        }
        ////        else
        ////        {

        ////            Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
        ////        }

        ////    }

        ////    return Results;
        ////}

        //public void MNPStatus(string MSISDN, int statusId)
        //{
        //    booleanResult Results = new booleanResult();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Booked_Numbers UpdateBookedNumberStatus = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.IsMNP == true);
        //        if (UpdateBookedNumberStatus != null)
        //        {
        //            UpdateBookedNumberStatus.MNPStatusID = statusId;
        //            UpdateBookedNumberStatus.MNPStatusUpdateTime = DateTime.Now;

        //            switch (statusId)
        //            {
        //                case 2:
        //                    HttpClientContext.Add("ResponseCode", "Rejected");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
        //                    UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
        //                    UpdateBookedNumberStatus.BookingStatus = 0;
        //                    break;
        //                case 3:
        //                    HttpClientContext.Add("ResponseCode", "Activated");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    UpdateBookedNumberStatus.BookingStatus = 1;
        //                    break;
        //                case 4:
        //                    HttpClientContext.Add("ResponseCode", "Cancelled");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    UpdateBookedNumberStatus.ReservationStatus = (int)ReservationType.cancel;
        //                    UpdateBookedNumberStatus.BookingExpiryDate = DateTime.Now;
        //                    UpdateBookedNumberStatus.BookingStatus = 0;
        //                    break;
        //                case 5:
        //                    HttpClientContext.Add("ResponseCode", "Accepted");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    UpdateBookedNumberStatus.BookingStatus = 1;
        //                    break;
        //                default:
        //                    HttpClientContext.Add("ResponseCode", "Pending");
        //                    HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                    break;
        //            }

        //            db.SaveChanges();
        //            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //        }
        //        else
        //        {

        //            Results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

        //        }

        //    }


        //}

        //public booleanResult CancelInitialReservation(string MSISDN, string Email)
        //{
        //    booleanResult response = new booleanResult();
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    response = externalApi.CancelInitialReservation(MSISDN, Email);

        //    return response;
        //}

        //public booleanResult ExtendNumberReservation(string MSISDN, string Email, int ExtensionPeriodinDays)
        //{
        //    booleanResult response = new booleanResult();
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    response = externalApi.ExtendNumberReservation(MSISDN, Email, ExtensionPeriodinDays);


        //    return response;
        //}

        //public BookedNumberResponseV2 GetAllUserBookedNumbers(string Email)
        //{
        //    BookedNumberResponseV2 Response = new BookedNumberResponseV2();
        //    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        //    int result = -1;
        //    Response.ListResult = DealerAppOnboardingObj.GetAllUserBookedNumbers(Email, out result);
        //    if (result == 0)
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }
        //    return Response;
        //}

        ////public BookedNumberResponseV2 GetAllUserBookedNumbersV2(string Email)
        ////{
        ////    BookedNumberResponseV2 Response = new BookedNumberResponseV2();
        ////    DealerAppOnboarding DealerAppOnboardingObj = new DealerAppOnboarding();
        ////    int result = -1;
        ////    Response.ListResult = DealerAppOnboardingObj.GetAllUserBookedNumbersV2(Email, out result);
        ////    if (result == 0)
        ////    {
        ////        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        ////    }
        ////    else
        ////    {
        ////        Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        ////    }
        ////    return Response;
        ////}

        //public booleanResult ReBookExpiredNumber(string expiredNumber, string email, int extensionPeriodinDays)
        //{
        //    booleanResult response = new booleanResult();
        //    var responseCode = new ResponseCode();
        //    var externalApi = new DealerAppOnboarding();
        //    response = externalApi.ReBookExpiredNumber(expiredNumber, email, extensionPeriodinDays);

        //    return response;
        //}

        //public PaymentbooleanResult PaymentTool(string PaymentId)
        //{
        //    int count = 0;
        //    PaymentbooleanResult response = new PaymentbooleanResult();
        //    // var responseCode = new ResponseCode();
        //    List<string> notpayed = new List<string>();
        //    List<String> payids = PaymentId.ToStringList();
        //    WSCEntities context = new WSCEntities();
        //    List<ServicePayment> payments = context.ServicePayment.Where(x => payids.Contains(x.PAYID)).ToList();
        //    foreach (string payid in payids)
        //    {
        //        var payment1 = payments.FirstOrDefault(x => x.PAYID == payid);
        //        if (payment1 != null)
        //        {
        //            count += 1;
        //            payment1.IsConfirmed = true;
        //            payment1.IsServiceDelivered = true;
        //            payment1.PaymentStatus = 4;
        //        }
        //        else
        //        {
        //            notpayed.Add(payid);
        //        }

        //    }
        //    context.SaveChanges();
        //    response.Count = count;
        //    response.Payids = notpayed;
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;
        //}

        //public AddpaymentResult AddPaymentTool(string PaymentTransactionid)
        //{
        //    int count = 0;
        //    AddpaymentResult response = new AddpaymentResult();
        //    // var responseCode = new ResponseCode();
        //    List<string> notpayed = new List<string>();
        //    List<int> payids = new List<int>();
        //    payids = PaymentTransactionid.ToIntegerList();
        //    WSCEntities context = new WSCEntities();
        //    PaymentEntities db = new PaymentEntities();
        //    List<PaymentTransaction> paymentT = db.PaymentTransactions.Where(x => payids.Contains(x.ID)).ToList();
        //    List<ServicePayment> userSerPayRecords = context.ServicePayment.Where(x => payids.Contains(x.PaymentTransactionId ?? 0)).ToList();
        //    foreach (int payid in payids)
        //    {
        //        var paS = userSerPayRecords.FirstOrDefault(x => x.PaymentTransactionId == payid);
        //        var paT = paymentT.FirstOrDefault(x => x.ID == payid);
        //        if (paS != null)
        //        {
        //            if (paS.IsConfirmed == false || paS.IsConfirmed == null)
        //            {
        //                count += 1;
        //                paS.IsConfirmed = true;
        //                paS.IsServiceDelivered = true;
        //                paS.PaymentStatus = 4;
        //                paS.OrderID = paT.OrderID;
        //                paS.PAYID = paT.PaymentID;

        //            }
        //            if (paT.StatusID != 4)
        //            {
        //                paT.StatusID = 4;
        //                paT.ErrorDescription = "Success";
        //            }
        //        }
        //        else
        //        {
        //            Registration regid = context.Registration.FirstOrDefault(x => x.Email == paT.UserEmail);
        //            var servicepayment = new ServicePayment
        //            {

        //                ServiceId = 2,
        //                MSISDN = regid.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.IsPrimary == true).BookedNumber ?? null,
        //                PaymentTransactionId = paT.ID,
        //                Amount = paT.Amount,
        //                ChannelId = null,
        //                CreationDate = DateTime.Now,
        //                RegId = regid.ID,
        //                PAYID = paT.PaymentID,
        //                OrderID = paT.OrderID,
        //                PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed,
        //                IsConfirmed = true,
        //                IsServiceDelivered = true,

        //            };
        //            paT.StatusID = 4;
        //            paT.ErrorDescription = "Success";
        //            count += 1;
        //            context.ServicePayment.Add(servicepayment);

        //        }


        //    }



        //    db.SaveChanges();
        //    context.SaveChanges();
        //    response.Count = count;
        //    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    return response;

        //}


        //public static bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        //{
        //    bool response = false;
        //    //var responseCode = new ResponseCode();
        //    int responseCode1 = 1;
        //    var externalApi = new DealerAppOnboarding();
        //    response = externalApi.ConfirmOneTimeRecharge(paymentTransactionId, orderID, status, out responseCode1);
        //    responseCode = responseCode1;
        //    // if(responseCode1 == 0)
        //    return response;
        //}

        //public static GetInitialCustomersForCertainPeriodResponse GetInitialCustomersForCertainPeriod(DateTime fromDate, DateTime toDate)
        //{
        //    GetInitialCustomersForCertainPeriodResponse response = new GetInitialCustomersForCertainPeriodResponse();
        //    var responseCode = 0;
        //    var externalApi = new DealerAppOnboarding();
        //    response = externalApi.GetInitialCustomersForCertainPeriod(fromDate, toDate, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else
        //    {
        //        response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //    }

        //    return response;
        //}

        //public static GetCustomerPropertiesResponse GetCustomerProperties(string MSISDN, List<string> properties)
        //{
        //    GetCustomerPropertiesResponse response = new GetCustomerPropertiesResponse();
        //    int responseCode = 0;
        //    var externalApi = new DealerAppOnboarding();
        //    response = externalApi.GetCustomerProperties(MSISDN, properties, out responseCode);
        //    if (responseCode == 0)
        //    {
        //        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
        //    else if (responseCode == -4)
        //    {
        //        response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result; ;
        //    }
        //    else
        //    {
        //        response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result; ;
        //    }

        //    return response;
        //}


        //public bool IsCustomerDownloadedApp(string MSISDN)
        //{
        //    WSCEntities context = new WSCEntities();
        //    //Get Booked Number Details 
        //    Booked_Numbers NumberDetails = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
        //    if(NumberDetails!=null)
        //    {
        //        //Get Registration Details 
        //        Registration UserRegistrtation = context.Registration.FirstOrDefault(x => x.ID == NumberDetails.RegId);
        //        if(UserRegistrtation!=null && UserRegistrtation.Email!=null && UserRegistrtation.ChannelID!=null)
        //        {
        //            if(UserRegistrtation.ChannelID.ToLower()=="web")
        //            {
        //                bool UserDevice = context.UserDevices.Any(x => x.RegID == UserRegistrtation.ID && x.ChannelID.ToLower() != "web");
        //                return UserDevice;
        //            }
        //            else
        //            {
        //                return true;
        //            }
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    else
        //    {
        //        return false;
        //    }


        //}

        //public static  PaymentTestToolResponse PaymentTestTool(string Regids)
        //{
        //    PaymentTestToolResponse Results = new PaymentTestToolResponse();
        //    int CommitCounte = 0;
        //    int InitialCounte = 0;
        //    int CanceldCounte = 0;

        //    List<int> ListIDs = Regids.ToIntegerList();
        //    ListIDs = ListIDs.Distinct().ToList();
        //    WSCEntities db = new WSCEntities();

        //    List<Booked_Numbers> CommitedNumber = db.Booked_Numbers.Where(x => ListIDs.Contains(x.RegId ?? 0) && x.ReservationStatus == 3).ToList();
        //    List<int> ComitR=CommitedNumber.Select(x => x.RegId??0).ToList();

        //   foreach (int comitR in ComitR)
        //    {
        //       ListIDs.Remove(comitR);
        //    }


        //    List<Booked_Numbers> InitialNUmber  = db.Booked_Numbers.Where(x => ListIDs.Contains(x.RegId ?? 0) && x.ReservationStatus == 1).ToList();
        //    List<int> InitialomitR = InitialNUmber.Select(x => x.RegId ?? 0).ToList();

        //    foreach (int initialomitR in InitialomitR)
        //    {
        //        ListIDs.Remove(initialomitR);
        //    }

        //    List<Booked_Numbers> CanceldNUmber = db.Booked_Numbers.Where(x => ListIDs.Contains(x.RegId ?? 0) && x.ReservationStatus == 4).OrderByDescending(x => x.ReservationTime).DistinctBy(x=>x.RegId).ToList();
        //    List<int> canceledR = CanceldNUmber.Select(x => x.RegId ?? 0).ToList();

        //    foreach (int CanceledR in canceledR)
        //    {
        //        ListIDs.Remove(CanceledR);
        //    }



        //    Results.CommitedNumber = new List<PaymentTestList>();
        //    Results.InitialNumber = new List<PaymentTestList>();
        //    Results.CanceledNumber = new List<PaymentTestList>();
        //    Results.ExpiredNumber = new List<PaymentTestList>();
        //    foreach (var Cnumber in CommitedNumber)
        //    {

        //        PaymentTestList nuberdetails = new PaymentTestList()
        //        {
        //            Regid = Cnumber.RegId ?? 0,
        //            Email = Cnumber.Email,
        //            MSISDN = Cnumber.BookedNumber,
        //            BookedNumberid = Cnumber.ID,
        //            Stutas=Cnumber.ReservationStatus??0


        //        };
        //        CommitCounte++;
        //        Results.CommitedNumber.Add(nuberdetails);

        //    }
        //    Results.CommitedCounter = CommitCounte;

        //    foreach (var Innumber in InitialNUmber)
        //    {

        //        PaymentTestList nuberdetails = new PaymentTestList()
        //        {
        //            Regid = Innumber.RegId ?? 0,
        //            Email = Innumber.Email,
        //            MSISDN = Innumber.BookedNumber,
        //            BookedNumberid = Innumber.ID,
        //            Stutas= Innumber.ReservationStatus??0

        //        };
        //        InitialCounte++;
        //        Results.InitialNumber.Add(nuberdetails);
        //    }
        //    Results.InitialCounter = InitialCounte;

        //    foreach (var canceldNUmber in CanceldNUmber)
        //    {

        //        PaymentTestList nuberdetails = new PaymentTestList()
        //        {
        //            Regid = canceldNUmber.RegId ?? 0,
        //            Email = canceldNUmber.Email,
        //            MSISDN = canceldNUmber.BookedNumber,
        //            BookedNumberid = canceldNUmber.ID,
        //            Stutas = canceldNUmber.ReservationStatus ?? 0

        //        };
        //        CanceldCounte++;
        //        Results.CanceledNumber.Add(nuberdetails);
        //    }
        //    Results.InitialCounter = CanceldCounte;



        //    return Results;
        //}


        //public static CustomerIdentityResponse CustomerIdentity(string email)
        //{
        //    CustomerIdentityResponse result = new CustomerIdentityResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration registration = db.Registration.FirstOrDefault(x => x.Email == email);
        //        if (registration == null)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
        //            return result;
        //        }
        //        else
        //        {
        //            UserIdentity userIdentity = db.UserIdentity.FirstOrDefault(x => x.RegId == registration.ID);

        //            if (userIdentity == null)
        //            {
        //                result.Response = (new ValidationMsg())[ResponseCode.NoIdentityData].Result;
        //                return result;
        //            }
        //            else
        //            {
        //                result.IDNumber = userIdentity.IDNumber;
        //                result.IDType = userIdentity.IDType;
        //                result.FirstName = userIdentity.FirstName;
        //                result.SecondName = userIdentity.SecondName;
        //                result.ThirdName = userIdentity.ThirdName;
        //                result.LastName = userIdentity.LastName;
        //                result.DateOfBirth = userIdentity.DateOfBirth;
        //                result.ExpiryDate = userIdentity.ExpiryDate;
        //                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                return result;
        //            }
        //        }
        //    }
        //}

    }
}


