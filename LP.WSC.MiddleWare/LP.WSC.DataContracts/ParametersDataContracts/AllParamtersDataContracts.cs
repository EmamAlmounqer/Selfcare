
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;


namespace LP.WSC.DataContracts.ParametersDataContracts
{
    
    public abstract class MethodParamBase
    {

        public void setValues(object[] values, string[] paramNames)
        {
            var AllClassProp = this.GetType().GetProperties();
            foreach (var prop in AllClassProp)
            {
                for (int i = 0; i < paramNames.Length; i++)
                {
                    if (prop.Name.ToLower() == paramNames[i].ToLower())
                    {
                        prop.SetValue(this, values[i], null);
                    }
                }


            }
        }
    }



    [DataContract]
    public class ConnectMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "User name is required")]
        public string UserName { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }



    #region Regestration
    [DataContract]
    public class RegisterMethodParam : MethodParamBase
    {
        //[DataMember]
        //[Required(ErrorMessage = "MSISDN is required")]
        //public string MSISDN { get; set; }
        [DataMember]
        [RegularExpression(@"^[a-zA-Z0-9][-a-zA-Z0-9.!#$%&'*+-=?^_`{|}~\/]+@([-a-zA-Z0-9]+\.)+[a-zA-Z]{2,5}$", ErrorMessage = "Incorrect Email Format")]
        [Required(ErrorMessage = "Email  is required")]
        public string Email { get; set; }
        //[DataMember]
        //[Required(ErrorMessage = "IDNumber  is required")]
        //public string IDNumber { get; set; }
        //[DataMember]
        //[Required(ErrorMessage = "lang is required")]
        //public string lang { get; set; }
        
    }
    [DataContract]
    public class ValidateLoginCodeMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "LoginCode is required")]
        public string LoginCode { get; set; }
        [DataMember]
        [Required(ErrorMessage = "MSISDN  is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [Required(ErrorMessage = "IDNumber  is required")]
        public string IDNumber { get; set; }

    }
    [DataContract]
    public class SetPasswordMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "LoginCode is required")]
        public string LoginCode { get; set; }
        [DataMember]
        [Required(ErrorMessage = "MSISDN  is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Password  is required")]
        public string Password { get; set; }

    }
    [DataContract]
    public class SendLoginCodeMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [Required(ErrorMessage = "IDNumber is required")]
        public string IDNumber { get; set; }
          [DataMember]
          [Required(ErrorMessage = "lang is required")]
        public string lang { get; set; }
       
    }
    [DataContract]
    public class ResetOrChangePasswordMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [Required(ErrorMessage = "newPassword  is required")]
        public string newPassword { get; set; }
         [DataMember]
        [Required(ErrorMessage = "oldPassword  is required")]
        public string oldPassword { get; set; }

    }

   
    [DataContract]
    public class LogOutSessionMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "sessionId is required")]
        public string sessionId { get; set; } 
    }
    [DataContract]
    public class LogOutMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "AllSessions is required")]
        public bool AllSessions { get; set; } 
    }
    [DataContract]
    public class LoginMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "Phone Number or E-mail is required")]
        public string loginID { get; set; }
        [DataMember]
        public string Password { get; set; }
    }
    [DataContract]
    public class PasswordRecoveryMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "LoginID is required")]
        public string LoginID { get; set; }
       
    }
    [DataContract]
    public class ValidateMSISDNMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
        
    }

    //[DataContract]
    //public class RegisteredInWSCMethodParam : MethodParamBase
    //{
    //    [DataMember]
    //    [Required(ErrorMessage = "MSISDN is required")]
    //    public string MSISDN { get; set; }

    //}

    [DataContract]
    public class SendRegPinMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[a-zA-Z0-9][-a-zA-Z0-9.!#$%&'*+-=?^_`{|}~\/]+@([-a-zA-Z0-9]+\.)+[a-zA-Z]{2,5}$", ErrorMessage = "Incorrect Email Format")]
        public string Email { get; set; }
        [DataMember]
        [Required(ErrorMessage = "SendPinVia is required")]
        public string SendPinVia { get; set; }
    }
    [DataContract]
    public class ReSendRegPinMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [Required(ErrorMessage = "SendCodeVia is required")]
        public string SendCodeVia { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[a-zA-Z0-9][-a-zA-Z0-9.!#$%&'*+-=?^_`{|}~\/]+@([-a-zA-Z0-9]+\.)+[a-zA-Z]{2,5}$", ErrorMessage = "Incorrect Email Format")]
        public string Email { get; set; }
    }
    [DataContract]
    public class ValidateRegPinMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "Registration_Pin is required")]
        public string Registration_Pin { get; set; }
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
    }
    [DataContract]
    public class RegisterNewUserAccountType1MethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[a-zA-Z0-9][-a-zA-Z0-9.!#$%&'*+-=?^_`{|}~\/]+@([-a-zA-Z0-9]+\.)+[a-zA-Z]{2,5}$", ErrorMessage = "Incorrect Email Format")]
        public string Email { get; set; }
        [DataMember]
        [Required(ErrorMessage = "IDType is required")]
        public string IDType { get; set; }
        [DataMember]
        [Required(ErrorMessage = "IDNumber is required")]
        public string IDNumber { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

    }
    [DataContract]
    public class RegisterNewUserAccountType2MethodParam : MethodParamBase
    {
        [DataMember]
        [RegularExpression(@"^[a-zA-Z0-9][-a-zA-Z0-9.!#$%&'*+-=?^_`{|}~\/]+@([-a-zA-Z0-9]+\.)+[a-zA-Z]{2,5}$", ErrorMessage = "Incorrect Email Format")]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

    }
    [DataContract]
    public class VerifyEmailAddressMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "Code is required")]
        public string Code { get; set; }

    }
    [DataContract]
    public class UpdateUserProfileRegistrationMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }
        [DataMember]
        [RegularExpression(@"^[a-zA-Z0-9][-a-zA-Z0-9.!#$%&'*+-=?^_`{|}~\/]+@([-a-zA-Z0-9]+\.)+[a-zA-Z]{2,5}$", ErrorMessage = "Incorrect Email Format")]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [DataMember]
        [Required(ErrorMessage = "IDType is required")]
        public string IDType { get; set; }
        [DataMember]
        [Required(ErrorMessage = "IDNumber is required")]
        public string IDNumber { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

    }

   
    [DataContract]
    public class RegisterDeviceNotificationMethodParam : MethodParamBase
    {
  
        [DataMember]
        [Required(ErrorMessage = "RegId is required")]
        public string RegId { get; set; }
        [DataMember]
        [Required(ErrorMessage = "deviceId is required")]
        public string deviceId { get; set; }
        [DataMember]
        [Required(ErrorMessage = "accessTaken is required")]
        public string accessTaken { get; set; }

    }
   
    #endregion

    #region CustomerDetails
    //[DataContract]
    //public class UpdateUserProfileMethodParam : MethodParamBase
    //{
    //    [DataMember]
    //    [Required(ErrorMessage = "userProfileAltPhone is required")]
    //    public string userProfileAltPhone { get; set; }
    //    //[DataMember]
    //    //[Required(ErrorMessage = "firstName is required")]
    //    //public string firstName { get; set; }
    //    //[DataMember]
    //    //[Required(ErrorMessage = "lastName is required")]
    //    //public string lastName { get; set; }
    //    //[DataMember]
    //    //[Required(ErrorMessage = "birthDate is required")]
    //    //public string birthDate { get; set; }
    //    [DataMember]
    //    [Required(ErrorMessage = "email is required")]
    //    public string email { get; set; }
    //}
    [DataContract]
    public class UpdateUserProfilrAirtimeTransferPasswordMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "userPreferenceOldPassword is required")]
        public string userPreferenceOldPassword { set; get; }
        [DataMember]
        [Required(ErrorMessage = "userPreferenceNewPassword is required")]
        public string userPreferenceNewPassword { set; get; }
    }
    [DataContract]
    public class UpdateUserProfilePasswordMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "old Password is required")]
        public string oldPassword { set; get; }
        [DataMember]
        [Required(ErrorMessage = "Password is required")]
        public string newPassword { set; get; }
    }
    [DataContract]
    public class UpdateUserProfileSmsSpokenLangMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "SMS language is required")]
        public string SMSLang { set; get; }
        [DataMember]
        [Required(ErrorMessage = "spoken language is required")]
        public string spokenLan { set; get; }
    }
    [DataContract]
    public class UpdateReceiveNotificationsMethodMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "IsSMS is required")]
        public bool IsSMS { set; get; }
        [DataMember]
        [Required(ErrorMessage = "IsEmail is required")]
        public bool IsEmail { set; get; }
    }
    [DataContract]
    public class UpdateMissedCallNotificationStatusMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "IsOn is required")]
        public bool IsOn { set; get; }
    }
    [DataContract]
    public class UpdatePostCallBalanceMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "IsOn is required")]
        public bool IsOn { set; get; }
        [DataMember]
        [Required(ErrorMessage = "On Low balance is required")]
        public bool OnLowbalance { set; get; }
    }
    [DataContract]
    public class UpdateDirectoryListingMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "IsOn is required")]
        public bool IsOn { set; get; }
    }
    [DataContract]
    public class UpdateUserProfilePromotionMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "IsEmail is required")]
        public bool IsEmail { set; get; }
        [DataMember]
        [Required(ErrorMessage = "IsSMS is required")]
        public bool IsSMS { set; get; }

    }
   
     [DataContract]
    public class NotifyDeActivationMethodParam : MethodParamBase
    {
      
  [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { get; set; }

    }

     [DataContract]
    public class NotifyChangeNumberMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "OldMSISDN is required")]
        public string OldMSISDN { get; set; }

        [DataMember]
        [Required(ErrorMessage = "NewMSISDN is required")]
        public string NewMSISDN { get; set; }
    }
   
    #endregion

    #region ============ NumberBooking =============
    [DataContract]
    public class GetAvailableNumbersByVanityLevelMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "VanityLevel is required")]
        public VanityLevel VanityLevel { set; get; }

    }

    [DataContract]
    public class searchAvailableNumberMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "VanityLevel is required")]
        public string searchNumber { set; get; }

    }


    [DataContract]
    public class initialReservationMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { set; get; }
        [DataMember]
        [Required(ErrorMessage = "Vanity Level is required")]
        public VanityLevel vanityLevel { set; get; }
    }


    [DataContract]
    public class UpdateWorkFlowTransactionsesStatusMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "recordid is required")]
        public string recordid { set; get; }
        [DataMember]
        [Required(ErrorMessage = "status Level is required")]
        public bool status { set; get; }
    }

    [DataContract]
    public class extendReservationMethodParam : MethodParamBase
    {
        [DataMember]
        //[Required(MaxLengthAttribute=10)]
        [Required(ErrorMessage = "bookingCode is required")]
        public string bookingCode { set; get; }
        [DataMember]
        [Required(ErrorMessage = "salutation is required")]
        public string salutation { set; get; }
        [DataMember]
        [Required(ErrorMessage = "name is required")]
        public string name { set; get; }
        [DataMember]
        [Required(ErrorMessage = "nationality is required")]
        public string nationality { set; get; }
        [DataMember]
        [Required(ErrorMessage = "ID is required")]
        public string ID { set; get; }
        [DataMember]
        [Required(ErrorMessage = "IDType is required")]
        public string IDType { set; get; }
        [DataMember]
        [Required(ErrorMessage = "existingMSISDN is required")]
        public string existingMSISDN { set; get; }
        [DataMember]
        [Required(ErrorMessage = "email is required")]
        public string email { set; get; }
        //[DataMember]
        //[Required(ErrorMessage = "address is required")]
        //public string address { set; get; }
        //[DataMember]
        //[Required(ErrorMessage = "city is required")]
        //public string city { set; get; }
        [DataMember]
        [Required(ErrorMessage = "language is required")]
        public string lang { set; get; }
        [DataMember]
        [Required(ErrorMessage = "province is required")]
        public string province { set; get; }



    }
    //[DataContract]
    //public class ResendBookingCodesMethodParam : MethodParamBase
    //{
    //    [DataMember]
    //    [Required(ErrorMessage = "IdNumber is required")]
    //    public string IdNumber { set; get; }
    //    [DataMember]
    //    [Required(ErrorMessage = "Email is required")]
    //    public string Email { set; get; }
    //}


    [DataContract]
    public class commitReservationMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "bookingCode is required")]
        public string bookingCode { set; get; }
        [DataMember]
        [Required(ErrorMessage = "ALIAS is required")]
        public string ALIAS { set; get; }
        [DataMember]
        [Required(ErrorMessage = "PaymentTypeId is required")]
        public string PaymentTypeId { set; get; }
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "invalid idExpiryDate fromat. the format should be yyyy-MM-dd HH:mm:ss.")]
        public string idExpiryDate { set; get; }
    }
    [DataContract]
    public class SendSmsMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "desMSISDN is required")]
        public string desMSISDN { set; get; }
        [DataMember]
        [Required(ErrorMessage = "message is required")]
        public string message { set; get; }
        [DataMember]
        [Required(ErrorMessage = "isLatin is required")]
        public string isLatin { set; get; }
    }
    [DataContract]
    public class cancelReservationMethodParam : MethodParamBase
    {
        [DataMember]
        //[StringLength(maximumLength= 10,MinimumLength=10,ErrorMessage="")]
        [Required(ErrorMessage = "MSISDN is required")]
        public string MSISDN { set; get; }
    }
    [DataContract]
    public class cancelReservationByBookingCodeMethodParam : MethodParamBase
    {
        [DataMember]
        //[StringLength(maximumLength= 10,MinimumLength=10,ErrorMessage="")]
        [Required(ErrorMessage = "BookingCode is required")]
        public string BookingCode { set; get; }
    }
    [DataContract]
    public class ConfirmCommitReservationMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "orderId is required")]
        public string orderId { set; get; }
        [DataMember]
        [Required(ErrorMessage = "ALIAS is required")]
        public string status { set; get; }
    }


    [DataContract]
    public class getLookUpsMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "language is required")]
        public string lang { get; set; }
    }

    [DataContract]
    public class GetCitiesMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "language is required")]
        public string Lang { get; set; }
    }

    [DataContract]
    public class GetReservedNumberByBookingCodeMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "bookingCode is required")]
        public string bookingCode { get; set; }
    }

    [DataContract]
    public class UpdateBookingStatusMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "Booking Code is required")]
        public string BookingCode { get; set; }
    }

    [DataContract]
    public class UpdateRedemptionStatusMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "Booking Code is required")]
        public string BookingCode { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Dealer Code is required")]
        public string DealerCode { get; set; }
        [DataMember]
        [Required(ErrorMessage = "Channel is required")]
        public RedemptionChannel Channel { get; set; }
    }

    [DataContract]
    public class ResendBookingCodesMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "idNumber Code is required")]
        public string idNumber { get; set; }
        [DataMember]
        [Required(ErrorMessage = "email Code is required")]
        public string email { get; set; }

    }

    [DataContract]
    public class RedeemPromoCodeMethodParam : MethodParamBase
    {
          [DataMember]
          [Required(ErrorMessage = "promo code is required")]
        public string promocode { get; set; }
        [DataMember]
        [Required(ErrorMessage = "lang is required")]
        public string lang { get; set; }


    }
    #endregion

    #region  =========== CreditManagement ===========

    #region Validation :: RegisterCreditCard
    [DataContract]
    public class RegisterCreditCardMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "ALIAS is required")]
        public string ALIAS { set; get; }

        [DataMember]
        [Required(ErrorMessage = "CARDNO is required")]
        public string CARDNO { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Card Type is required")]
        public string CardType { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Holder Name is required")]
        public string HolderName { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Expiry Date is required yyyy-mm-dd hh:mm:ss")]
        [RegularExpression(@"^([\+-]?\d{4}(?!\d{2}\b))((-?)((0[1-9]|1[0-2])(\3([12]\d|0[1-9]|3[01]))?|W([0-4]\d|5[0-2])(-?[1-7])?|(00[1-9]|0[1-9]\d|[12]\d{2}|3([0-5]\d|6[1-6])))([T\s]((([01]\d|2[0-3])((:?)[0-5]\d)?|24\:?00)([\.,]\d+(?!:))?)?(\17[0-5]\d([\.,]\d+)?)?([zZ]|([\+-])([01]\d|2[0-3]):?([0-5]\d)?)?)?)?$", ErrorMessage = "Expiry Date Invalid Format yyyy-mm-dd hh:mm:ss")]

        public string ExpiryDate { set; get; }

    }

    [DataContract]
    public class RegisterCreditCardWithVerificationMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "Alias is required")]
        public string ALIAS { set; get; }

        [DataMember]
        [Required(ErrorMessage = "CardNo is required")]
        public string CARDNO { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Card Type is required")]
        public string CardType { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Holder Name is required")]
        public string HolderName { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Expiry Date is required yyyy-mm-dd hh:mm:ss")]
        [RegularExpression(@"^([\+-]?\d{4}(?!\d{2}\b))((-?)((0[1-9]|1[0-2])(\3([12]\d|0[1-9]|3[01]))?|W([0-4]\d|5[0-2])(-?[1-7])?|(00[1-9]|0[1-9]\d|[12]\d{2}|3([0-5]\d|6[1-6])))([T\s]((([01]\d|2[0-3])((:?)[0-5]\d)?|24\:?00)([\.,]\d+(?!:))?)?(\17[0-5]\d([\.,]\d+)?)?([zZ]|([\+-])([01]\d|2[0-3]):?([0-5]\d)?)?)?)?$", ErrorMessage = "Expiry Date Invalid Format yyyy-mm-dd hh:mm:ss")]

        public string ExpiryDate { set; get; }

    }

    [DataContract]
    public class ConfirmRegisterCreditCardWithVerificationMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "orderId is required")]
        public string orderId { set; get; }

        [DataMember]
        [Required(ErrorMessage = "status is required")]
        public string status { set; get; }

        public string ExpiryDate { set; get; }

    }

    #endregion

    #region Validation :: ChangeCreditCardInfo
    [DataContract]
    public class ChangeCreditCardInfoMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "ID is required")]
        public string ID { set; get; }

        [DataMember]
        [Required(ErrorMessage = "ALIAS is required")]
        public string ALIAS { set; get; }

        [DataMember]
        [Required(ErrorMessage = "CARDNO is required")]
        public string CARDNO { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Card Type is required")]
        public string CardType { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Holder Name is required")]
        public string HolderName { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Expiry Date is required")]
        [RegularExpression(@"^([\+-]?\d{4}(?!\d{2}\b))((-?)((0[1-9]|1[0-2])(\3([12]\d|0[1-9]|3[01]))?|W([0-4]\d|5[0-2])(-?[1-7])?|(00[1-9]|0[1-9]\d|[12]\d{2}|3([0-5]\d|6[1-6])))([T\s]((([01]\d|2[0-3])((:?)[0-5]\d)?|24\:?00)([\.,]\d+(?!:))?)?(\17[0-5]\d([\.,]\d+)?)?([zZ]|([\+-])([01]\d|2[0-3]):?([0-5]\d)?)?)?)?$", ErrorMessage = "Expiry Date Invalid Format ")]

        public string ExpiryDate { set; get; }

    }

    #endregion


    #region Validation ::ChangeVirginPin
    [DataContract]
    public class changeVirginPinMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "PIN is required")]
        public string PIN { set; get; }

    }
    #endregion

    #region Validation ::CheckSubscribeThreshold
    [DataContract]
    public class CheckSubscribeThresholdMethodParam : MethodParamBase
    {
        //[DataMember]
        //[Required(ErrorMessage = "MSISDN is required")]
        //public string msisdn { set; get; }

    }
    #endregion

    #region Validation ::CheckSubscribeRecurrent
    [DataContract]
    public class CheckSubscribeRecurrentMethodParam : MethodParamBase
   {
    //    [DataMember]
    //    [Required(ErrorMessage = "MSISDN is required")]
    //    public string msisdn { set; get; }

    }
    #endregion

    #region Validation ::CheckSubscribeThreshold
    [DataContract]
    public class CheckSubscribebillRecurrentMethodParam : MethodParamBase
    {
        //[DataMember]
        //[Required(ErrorMessage = "MSISDN is required")]
        //public string msisdn { set; get; }

    }
    #endregion

    #region Validation ::RechargOnThresholdAmountLow
    [DataContract]
    public class RechargOnThresholdAmountLowMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string msisdn { set; get; }

    }
    #endregion

    #region Validation :: SubscribeRecurrent
    [DataContract]
    public class SubscribeRecurrentMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "dayOfMonth is required")]
        public int dayOfMonth { set; get; }

        [DataMember]
        [Required(ErrorMessage = "MSISDN is required")]
        public string denominationID { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Card Id is required")]
        public int cardid { set; get; }

    }

    #endregion

    #region Validation :: SubscribBilling
    [DataContract]
    public class SubscribBillingMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "dayOfMonth is required")]
        public int dayOfMonth { set; get; }

        [DataMember]
        [Required(ErrorMessage = "amount is required")]
        public string amount { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Card Id is required")]
        public int cardid { set; get; }

    }

    #endregion

    #region Validation :: SubscribeThreshold
    [DataContract]
    public class SubscribeThresholdMethodParam : MethodParamBase
    {
        //[DataMember]
        //[Required(ErrorMessage = "threSholdAmount is required")]
        //public int threSholdAmount { set; get; }

        [DataMember]
        [Required(ErrorMessage = "denominationID is required")]
        public string denominationID { set; get; }

        //[DataMember]
        //[Required(ErrorMessage = "Card Id is required")]
        //public int cardid { set; get; }

    }
    #endregion



    #region Method :: ConfirmDeleteAuthentication
    [DataContract]
    public class ConfirmDeleteAuthenticationMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "OrderId is required")]
        public string OrderId { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Status is required")]
        public string Status { set; get; }

        //[DataMember]
        //[Required(ErrorMessage = "Card Id is required")]
        //public int cardid { set; get; }

    }
    #endregion Method :: ConfirmDeleteAuthentication

    #region Validation :: creditTransfer
    [DataContract]
    public class CreditTransferMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "SourcePin is required")]
        public string SourcePin { set; get; }

        [DataMember]
        [Required(ErrorMessage = "DestinationPhoneNumber is required")]
        public string DestinationPhoneNumber { set; get; }

        [DataMember]
        [Required(ErrorMessage = "AmountToTransfer is required")]
        public decimal AmountToTransfer { set; get; }
        //[DataMember]
        //[Required(ErrorMessage = "DestinationIdNumber is required")]
        //public decimal DestinationIdNumber { set; get; }
    }
    #endregion

    #region Validation :: oneTimeRechargeByCard
    [DataContract]
    public class OneTimeRechargeByCardMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "alias is required")]
        public string alias { set; get; }

        [DataMember]
        [Required(ErrorMessage = "denominationID is required")]
        public string denominationID { set; get; }
    }
    #endregion

    #region Validation :: PayPostPaidBill
    [DataContract]
    public class PayPostPaidBillMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "alias is required")]
        public string alias { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Amount is required")]
        public string amount { set; get; }
    }
    #endregion

    #region Validation :: internationalAirtimeTransfe
    [DataContract]
    public class InternationalAirtimeTransfeMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "DesitnationMSISDN is required")]
        public string DesitnationMSISDN { set; get; }

        //[DataMember]
        //[Required(ErrorMessage = "DenominationID is required")]
        //public int DenominationID { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Currency is required")]
        public string destCurrency { set; get; }

        //[DataMember]
        //[Required(ErrorMessage = "CountryID is required")]
        //public string CountryID { set; get; }

        [DataMember]
        [Required(ErrorMessage = "localValue is required")]
        public string localValue { set; get; }

        [DataMember]
        [Required(ErrorMessage = "destAmount is required")]
        public bool destAmount { set; get; }
    }
    #endregion

    #region Validation ::  RechargeByVoucher
    [DataContract]
    public class RechargeByVoucherMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "voucherCode is required")]
        public string voucherCode { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Destination Id Number is required")]
        public string DestinationIdNumber { set; get; }

    }
    #endregion


    #region Validation ::  GetVoucherDenomination
    [DataContract]
    public class GetVoucherDenominationMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "voucherCode is required")]
        public string voucherCode { set; get; }
    }
    #endregion

    #region Validation ::  PaymentsWebMethod
    [DataContract]
    public class PaymentsWebMethodMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "pinCode is required")]
        public string pinCode { set; get; }
    }
    #endregion

    #region Validation ::  UpdateOOBUAWebMethod
    [DataContract]
    public class UpdateOOBUAWebMethodMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "OperationType is required")]
        public string OperationType { set; get; }
    }
    #endregion
   
    [DataContract]
    public class CreditLimitMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "PINCode is required")]
        public string PINCode { set; get; }
        [DataMember]
        [Required(ErrorMessage = "Amount is required")]
        public string Amount { set; get; }
        [DataMember]
        [Required(ErrorMessage = "OperationType is required")]
        public string OperationType { set; get; }


    }

    [DataContract]
    public class IncreaseCreditLimitByCardMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "alias is required")]
        public string alias { set; get; }
        [DataMember]
        [Required(ErrorMessage = "Amount is required")]
        public string Amount { set; get; }
    }

    [DataContract]
    public class ConfirmIncreaseCreditLimitByCardMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "orderId is required")]
        public string orderId { set; get; }
        [DataMember]
        [Required(ErrorMessage = "status is required")]
        public string status { set; get; }
    }

    [DataContract]
    public class DecreaseCreditLimitMethodParam : MethodParamBase
    {
        
        [DataMember]
        [Required(ErrorMessage = "Amount is required")]
        public string Amount { set; get; }
    }


    #region Validation ::  getReFillDenomination
    [DataContract]
    public class getReFillDenominationMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "Denomination Id is required")]
        public int DenominationID { set; get; }

    }
    #endregion


    #region Validation ::  ChangeVirginPin
    [DataContract]
    public class ChangeVirginPinMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "Pin is required")]
        public int pin { set; get; }

    }
    #endregion


    #endregion

    #region  =========== Account Management ===========

    [DataContract]
    public class GetAccountHistoryByTypeMethodParam : MethodParamBase
    {
        

        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "FromDate Invalid Format ")]
        [Required(ErrorMessage = "fromDate is required")]
        public string fromDate { set; get; }
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "ToDate Invalid Format ")]
        [Required(ErrorMessage = "toDate is required")]
        public string toDate { set; get; }
        [DataMember]
        [Required(ErrorMessage = "eventType is required")]
        public string eventType { set; get; }
        //[DataMember]
        //[Required(ErrorMessage = "quantity is required")]
        //public string quantity { set; get; }
    }

    [DataContract]
    public class PrintAccountHistoryByTypeMethodParam : MethodParamBase
    {
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "FromDate Invalid Format ")]
        [Required(ErrorMessage = "fromDate is required")]
        public string fromDate { set; get; }
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "Todate Invalid Format ")]
        [Required(ErrorMessage = "toDate is required")]
        public string toDate { set; get; }
        [DataMember]
        [Required(ErrorMessage = "eventType is required")]
        public string eventType { set; get; }
        //[DataMember]
        //[Required(ErrorMessage = "quantity is required")]
        //public string quantity { set; get; }
    }

    [DataContract]
    public class GetPaymentAccountHistoryMethodParam : MethodParamBase
    {
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "FromDate Invalid Format ")]
        [Required(ErrorMessage = "fromDate is Required")]
        public string fromDate { set; get; }
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "Todate Invalid Format ")]
        [Required(ErrorMessage = "toDate is Required")]
        public string toDate { set; get; }
    }

    [DataContract]
    public class PrintPaymentAccountHistoryMethodParam : MethodParamBase
    {
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "FromDate Invalid Format ")]
        [Required(ErrorMessage = "fromDate is required")]
        public string fromDate { set; get; }
        [DataMember]
        [RegularExpression(@"^[0-9]{4}\-[0-1][0-9]\-[0-3][0-9] [0-1][0-9]:[0-5][0-9]:[0-5][0-9]$", ErrorMessage = "Todate Invalid Format ")]
        [Required(ErrorMessage = "toDate is required")]
        public string toDate { set; get; }
    }

    [DataContract]
    public class DownloadBillInvoiceMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "Invoice Number is required")]
        public string InvoiceNumber { set; get; }
    }

    [DataContract]
    public class PostpaidBillHistoryMethodParam : MethodParamBase
    {   
        
        [DataMember]
        [Required(ErrorMessage = "language is required")]
        public string Lang { set; get; }
        [DataMember]
        [Required(ErrorMessage = "Number Of Records is required")]
        public string NumberOfRecords { set; get; }
    }




     #endregion

    #region  =========== Subscription Management ===========
    [DataContract]
    public class SIMReplacementMethodParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "OldMSISDN is required")]
        public string OldMSISDN { set; get; }
        [DataMember]
        [Required(ErrorMessage = "NewMSISDN is required")]
        public string NewMSISDN { set; get; }
        [DataMember]
        [Required(ErrorMessage = "OldSimPUK is required")]
        public string OldSimPUK { set; get; }

    }
    [DataContract]
    public class ChangeNumberMethodParam : MethodParamBase
    {

        //[DataMember]
        //[Required(ErrorMessage = "OldMSISDN is required")]
        //public string OldMSISDN { set; get; }
        [DataMember]
        [Required(ErrorMessage = "BookingCode is required")]
        public string BookingCode { set; get; }
    }

    [DataContract]
    public class MigratePreToPostMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "PPLcode is required")]
          public string PPLcode { set; get; }
    }
    [DataContract]
    public class MigratePostToPreMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "PPLcode is required")]
        public string PPLcode { set; get; }
    }

    [DataContract]
    public class ExchangePricePlanMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "PPLcode is required")]
        public string PPLcode { set; get; }

        [DataMember]
        [Required(ErrorMessage = "alias is required")]
        public string alias { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Amount is required")]
        public string Amount { set; get; }

    }

    [DataContract]
    public class ConfirmExchangePricePlanMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "orderID is required")]
        public string orderID { set; get; }

        [DataMember]
        [Required(ErrorMessage = "status is required")]
        public string status { set; get; }
    }

    [DataContract]
    public class GetPostPaidPricePlansMethodParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "lang is required")]
        public string lang { set; get; }
    }
    
    [DataContract]
    public class GetReservedNumbersParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "idNumber is required")]
        public string idNumber { set; get; }
        [DataMember]
        [Required(ErrorMessage = "idType is required")]
        public idType idType { set; get; }
    }
    [DataContract]
    public class GetReservedNumberParam : MethodParamBase
    {

        [DataMember]
        [Required(ErrorMessage = "idNumber is required")]
        public string idNumber { set; get; }
        [DataMember]
        [Required(ErrorMessage = "idType is required")]
        public idType idType { set; get; }
        [DataMember]
        [Required(ErrorMessage = "bookingCode is required")]
        public string bookingCode { set; get; }
    }
    [DataContract]
    public class ReturnVanityNumberParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "reservationCode is required")]
        public string reservationCode { set; get; }
    }

    [DataContract]
    public class ReturnVanityNumberWithReasonParam : MethodParamBase
    {
        [DataMember]
        [Required(ErrorMessage = "reservationCode is required")]
        public string reservationCode { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Reservation Code is required")]
        public string returnByUser { set; get; }

        [DataMember]
        [Required(ErrorMessage = "Return Reason is required")]
        public string returnReason { set; get; }
    }

    #endregion
}
