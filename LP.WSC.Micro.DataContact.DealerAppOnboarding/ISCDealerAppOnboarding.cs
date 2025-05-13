using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.DealerAppOnboarding
{
    [ServiceContract]
    public interface ISCDealerAppOnboarding
    {
        [OperationContract]
        OnboardingDetailsResponse GetOnboardingDetails(string Email, bool isSummary = false);

        [OperationContract]
        CustomerDetailsResponse GetCustomerDetails(string Email);

        [OperationContract]
        SavedPlanResponse GetSavedPlan(string MSISDN);

        [OperationContract]
        BookedNumberResponseV2 GetUserBookedNumbersV2(string Email);

        [OperationContract]
        RandomNumberResponse GetRandomNumber(string email);

        [OperationContract]
        ReservationResponse NumberReservation(string email, string MSISDN);

        [OperationContract]
        VanityDetailsResponse VanityDetails(string email);

        [OperationContract]
        booleanResult CommitReservation(string Email, string MSISDN);

        [OperationContract]
        booleanResult CancelReservation(string Email, string MSISDN);

        [OperationContract]
        booleanResult SaveSelectedPlan(string Email, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode);

        [OperationContract]
        booleanResult MNPSubmitFormAndVerify(string Email, string process, string MNPNumber, string ContactNumber, int OperatorId, string OTP);

        [OperationContract(Name = "RegisterWithContact")]
        RegisterResponse Register(string email, string contactNumber, string ProductCode);

        [OperationContract(Name = "Payment")]
        booleanResult Payment(string email, int transactionID);

        [OperationContract]
        List<GovernoratesAreasResponse> GetGovernoratesAreas();

        [OperationContract(Name = "SaveCustomerIdentity")]
        booleanResult OCRData(string Email, string IDNumber, int IDType, string FirstName, string SecondName, string ThirdName, string LastName, string NationalityID, string NationalityName, DateTime DateOfBirth, DateTime ExpiryDate, int? Gender, string Signature, DataContact.DealerAppOnboarding.IdentityProvider provider, string PACINumber = "", string ContactNumber = "");

        [OperationContract(Name = "SaveCustomerAddress")]
        booleanResult SubmitAddress(string Email, string GovernorateID, string AreaID, string Area, string Block, string Street, string Building, string Floor = "", string Direction = "");

        [OperationContract(Name = "UploadCustomerImage")]
        booleanResult UploadCustomerImage(string Email, IdentityImageType ImageType, string ImageBase64);

        [OperationContract(Name = "UpdateSimReplacement")]
        booleanResult UpdateSimReplacement(string MSISDN);

        [OperationContract(Name = "SIM")]
        simResult SIM(bool IsESIM, string IMSI, string Email);

        [OperationContract(Name = "ScanSimReplacement")]
        simResult ScanSimReplacement(bool IsESIM, string IMSI, string MSISDN);

        [OperationContract(Name = "BlockSIM")]
        booleanResult BlockSIM(string MSISDN, bool block);

        [OperationContract(Name = "ReserveNumberforChangeOwner")]
        booleanResult ReserveNumberforChangeOwner(string MSISDN, string Email);

        [OperationContract(Name = "GetEmailByMsisdin")]
        GetEmailByMsisdinResponse GetEmailByMsisdin(string MSISDN);

        //[OperationContract(Name = "CheckEligiiblityStatus")]
        //CheckEligiiblityStatusResponse CheckEligiiblityStatus(string MSISDN);


        [OperationContract(Name = "NotifyChangeOwnerLogin")]
        booleanResult NotifyChangeOwnerLogin(string MSISDN);

        [OperationContract(Name = "RegisterWithoutCRMAccountCreation")]
        booleanResult RegisterWithoutCRMAccountCreation(string email, string contactNumber, string productCode);

        [OperationContract(Name = "CheckMNPNumber")]
        CheckMNPNumberResponse CheckMNPNumber(string MSISDN);

        [OperationContract(Name = "CheckOutStandingMNPNumber")]
        CheckMNPNumberResponse CheckOutStandingMNPNumber(string Email, string MSISDN, string OTP);

        [OperationContract(Name = "CheckMNPStatus")]
        CheckMNPStatusResponse CheckMNPStatus(string MSISDN);

        [OperationContract(Name = "ReserveMNPNumber")]
        booleanResult ReserveMNPNumber(string Email, string MNPNumber, string ContactNumber);
        
        [OperationContract(Name = "ReserveMNPNumberV2")]
        booleanResult ReserveMNPNumberV2(string Email, string MNPNumber, string ContactNumber, int OperatorId);

        [OperationContract]
        EvaluateDealerAppPromoResponse EvaluateDealerAppPromo(string MSISDN, string promoCode, int DummyID);
        [OperationContract]
        booleanResult RedeemDealerAppPromoCode(string MSISDN, string promoCode);
        [OperationContract]
        booleanResult AssignPromo(string MSISDN, int UID, int DummyID);

        [OperationContract(Name = "CheckMNPNumberV2")]
        CheckMNPNumberResponse CheckMNPNumberV2(string Email,string MSISDN);
    }
}