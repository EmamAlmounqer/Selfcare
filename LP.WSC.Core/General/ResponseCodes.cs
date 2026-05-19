using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LP.WSC.Core.General
{


    public enum ResponseCode
    {
        [Description("User IP should be provided.")]
        [WSCEnumAttribute("-1002")]
        UserIPMissingError,
        [Description("Data validation error.")]
        [WSCEnumAttribute("-1001")]
        DataValiationError,
        [Description("Unknown error.")]
        [WSCEnumAttribute("-1000")]
        UnkonwnError,
        [Description("Login Id Expired.")]
        [WSCEnumAttribute("-999")]
        LoginIdExpired,
        [Description("Phone number already registered.")]
        [WSCEnumAttribute("-1")]
        PhoneNumberAlreadyRegistered,
        [Description("Invalid mobile number.")]
        [WSCEnumAttribute("-2")]
        Invalidmobilenumber,
        [Description("Undefined.")]
        [WSCEnumAttribute("-1001")]
        Undefined,
        [Description("Valid.")]
        [WSCEnumAttribute("1")]
        Valid,
        [Description("This email is registered in WSC")]
        [WSCEnumAttribute("2")]
        registeredEmail,
        [Description("Warning")]
        [WSCEnumAttribute("0")]
        Warning,
        [Description("Not registered in WSC.")]
        [WSCEnumAttribute("-3")]
        NotRegisteredInWSC,
        [Description("Valid virgin user.")]
        [WSCEnumAttribute("3")]
        ValidVirginUser,
        [Description("The Password is Correct.")]
        [WSCEnumAttribute("5")]
        CorrecrPassword,
        [Description("your Password is Not Set.")]
        [WSCEnumAttribute("4")]
        yourPasswordIsNotSet,
        [Description("InValid Phone Number.")]
        [WSCEnumAttribute("-4")]
        InvalidVirginUser,
        [Description("Valid")]
        [WSCEnumAttribute("5")]
        VirginAccountActive,
        [Description("Virgin account not active.")]
        [WSCEnumAttribute("-5")]
        VirginAccountNotActive,
        [Description("Blocked.")]
        [WSCEnumAttribute("-6")]
        Blocked,
        [Description("Unblocked.")]
        [WSCEnumAttribute("6")]
        Unblocked,
        [Description("Logged In.")]
        [WSCEnumAttribute("7")]
        LoggedIn,
        [Description("Logged Out.")]
        [WSCEnumAttribute("-7")]
        LoggedOut,
        [Description("Success.")]
        [WSCEnumAttribute("8")]
        Success,
        [Description("Failure.")]
        [WSCEnumAttribute("-8")]
        Failure,
        [Description("No record found.")]
        [WSCEnumAttribute("-9")]
        NoRecordFound,
        [Description("The e-mail address cannot be empty.")]
        [WSCEnumAttribute("-10")]
        EmailAddressRequired,
        [Description("Invalid e-mail address format.")]
        [WSCEnumAttribute("-11")]
        EmailFormatInvalid,

        [Description("VVIP Password is not Set.")]
        [WSCEnumAttribute("11")]
        VVIP_PasswordIsNotSet,

        [Description("Secret question is required.")]
        [WSCEnumAttribute("-12")]
        SceQuestionEmpty,
        [Description("Secret question invalid.")]
        [WSCEnumAttribute("-13")]
        SceQuestionInvalid,
        [Description("Secret question answer is required.")]
        [WSCEnumAttribute("-84")]
        SecAnswerEmpty,
        [Description("Secret question answer is invalid.")]
        [WSCEnumAttribute("-14")]
        SecAnswerInvalid,
        [Description("This number is blocked.")]
        [WSCEnumAttribute("-15")]
        RegAttemptExceeded,
        [Description("Login Code mismatch.")]
        [WSCEnumAttribute("-16")]
        PinMismatch,
        [Description("Invalid Login Code  or Login Code has been expired.")]
        [WSCEnumAttribute("-17")]
        PinExpired,
        [Description("Pin code sending error,please renew pin code.")]
        [WSCEnumAttribute("-18")]
        RegSmsSending,
        [Description("Failed to send pin via sms")]
        [WSCEnumAttribute("-19")]
        FailedToSendPIN,
        [Description("Registered password invalid ,the Password should have LowerCase,UpperCase,Numbers. and its Length should be More than 8 Characters.")]
        [WSCEnumAttribute("-20")]
        RegPasswordInvalid,
        [Description("Registered password has special characters.")]
        [WSCEnumAttribute("-21")]
        RegPasswordSplChar,
        [Description("Password and password confirmation does not matched.")]
        [WSCEnumAttribute("-22")]
        PasswordRepeatMismatch,
        [Description("MSISDN already registered.")]
        [WSCEnumAttribute("-23")]
        MsisdnAlreadyRegistered,
        [Description("Please call ValidateRegPin first.")]
        [WSCEnumAttribute("-24")]
        CallValidateRegPinFirst,
        [Description("Please call ValidateMSISDN first.")]
        [WSCEnumAttribute("-25")]
        CallValidateMSISDNFirst,
        [Description("You are already connected.")]
        [WSCEnumAttribute("-26")]
        YouAreAlreadyConnected,
        [Description("Please call login first.")]
        [WSCEnumAttribute("-27")]
        CallloginFirst,
        [Description("Missing return value(BCRM).")]
        [WSCEnumAttribute("-28")]
        MissingReturnValue,

        [Description("SendPinVia parameter should be Sms or Email.")]
        [WSCEnumAttribute("-31")]
        FailedToSendPinviaChooseSmsOrEmail,

        [Description("Incorrect Phone Number or E-mail.")]
        [WSCEnumAttribute("-32")]
        IncorrectPhoneNumberOrEmail,

        [Description("Phone Number and ID-Number are not correlated.")]
        [WSCEnumAttribute("-33")]
        PhoneNumberAndIDNumberNotCorrelated,

        [Description("Incorrect ID-Number.")]
        [WSCEnumAttribute("-34")]
        IncorrectIDNumber,

        [Description("Incorrect Phone Number.")]
        [WSCEnumAttribute("-35")]
        Incorrect_PhoneNumber,

        [Description("You Already Have a Password.")]
        [WSCEnumAttribute("-36")]
        YouAlreadyHavePassword,

        [Description("The New Password is Invalid ,the Password should have LowerCase,Numbers. and its Length should be More than 6 Characters.")]
        [WSCEnumAttribute("-37")]
        NewPasswordInvalid,
        [Description("Incorrect Old Password.")]
        [WSCEnumAttribute("-38")]
        OldPasswordInvalid,

        [Description("This Number Already Registered.")]
        [WSCEnumAttribute("-39")]
        ThisNumberAlreadyRegistered,

        [Description("Update Data Failed.")]
        [WSCEnumAttribute("-40")]
        UpdateDataFailed,
        [Description("id verified is expired.")]
        [WSCEnumAttribute("-41")]
        IdVerifiedIsExpired,

        [Description("Invalid username or password(BCRM).")]
        [WSCEnumAttribute("-926")]
        Invalidusernameorpassword,
        [Description("No data found(BCRM).")]
        [WSCEnumAttribute("-989")]
        BCRMNodatafound,
        [Description("Missing information (BCRM).")]
        [WSCEnumAttribute("API025")]
        Missinginformation,
        [Description("Incorrect Phone number (BCRM).")]
        [WSCEnumAttribute("API026")]
        IncorrectPhonenumber,
        [Description("General error (BCRM).")]
        [WSCEnumAttribute("API027")]
        BCRMGeneralerror,

        [Description("General error.")]
        [WSCEnumAttribute("-29")]
        LpGeneralerror,
        [Description("Failed to send the password.")]
        [WSCEnumAttribute("-85")]
        FailedToSendPassword,
        [Description("Secret question is wrong.")]
        [WSCEnumAttribute("-86")]
        SecQuesMismatch,
        [Description("Secret answer is wrong.")]
        [WSCEnumAttribute("-87")]
        SecAnsMismatch,
        [Description("No data found.")]
        [WSCEnumAttribute("-52")]
        LpNoDataFound,
        [Description("Login Id cannot be empty.")]
        [WSCEnumAttribute("-30")]
        LoginIdEmptyErrMsg,

        [Description("This Number Is Not Redeemed")]
        [WSCEnumAttribute("-53")]
        ThisNumberIsNotRedeemed,

        [Description("Add SnowWite Account Failed.")]
        [WSCEnumAttribute("-106")]
        AddSnowWiteAccountFailed,

        [Description("Delete SnowWite Account Failed.")]
        [WSCEnumAttribute("-105")]
        DeleteSnowWiteAccountFailed,



        [Description("Old password cannot be blank.")]
        [WSCEnumAttribute("-34")]
        OldPasswordEmpty,
        [Description("New password cannot be blank.")]
        [WSCEnumAttribute("-35")]
        NewPasswordEmpty,
        [Description("Repeated password cannot be blank.")]
        [WSCEnumAttribute("-36")]
        RepNewPasswordEmpty,
        [Description("Password should be 4 digit numeric.")]
        [WSCEnumAttribute("-37")]
        NewPasswordFormatInvalid,




        [Description("Please select your call balance.")]
        [WSCEnumAttribute("-42")]
        CallBalanceNotSelected,

        [Description("Failed to generate deepLinking.")]
        [WSCEnumAttribute("-43")]
        FailedToGenerateDeepLinking,

        [Description("Phone number empty.")]
        [WSCEnumAttribute("-44")]
        PhonNumberEmpty,
        [Description("New member added to community list.")]
        [WSCEnumAttribute("9")]
        NewMemberAddedMs,
        [Description("Special characters and spaces are not allowed.")]
        [WSCEnumAttribute("-45")]
        SpclCharNotAllowed,
        [Description("Length of the first name must be less than 30 characters.")]
        [WSCEnumAttribute("-46")]
        NameLengthLimit,
        [Description("Length of the last name must be less than 30 characters.")]
        [WSCEnumAttribute("-47")]
        LastLengthLimit,
        [Description("Mode must be add or edit mode.")]
        [WSCEnumAttribute("-48")]
        AddEditModeNotSelected,
        [Description("Description cannot be blank.")]
        [WSCEnumAttribute("-50")]
        DescriptionEmpty,
        [Description("Title cannot exceed 50 Characters.")]
        [WSCEnumAttribute("-51")]
        DescriptionLength,
        [Description("Email address is required for payment process.")]
        [WSCEnumAttribute("-54")]
        CustumerEmailAddressRequired,
        [Description("Payment is already confirmed")]
        [WSCEnumAttribute("-55")]
        PaymentIsAlreadyConfirmed,



        #region CustomerDetails

        [Description("Please select a promotion notification method.")]
        [WSCEnumAttribute("-4000")]
        AcceptPromotionViaNotSelected,
        [Description("An error occurred while updating promotional SMS option.")]
        [WSCEnumAttribute("-4001")]
        UserProfilePromoSMSUpdateErr,
        [Description("An error occurred while updating promotional email option.")]
        [WSCEnumAttribute("-4002")]
        UserProfilePromoEmailUpdateErr,
        [Description("your preferred language can be arabic or english")]
        [WSCEnumAttribute("-4003")]
        preferredlanguageAR_EN,
        [Description("Please select your preferred language.")]
        [WSCEnumAttribute("-4004")]
        LocalSpokenLangNotSelected,
        [Description("Your password has been successfully changed.")]
        [WSCEnumAttribute("-4005")]
        UserProfileCreditPwdChangeSuccess,
        [Description("Old password incorrect.")]
        [WSCEnumAttribute("-4006")]
        OldPasswordMismatch,
        [Description("Credit transfer Password cannot be empty.")]
        [WSCEnumAttribute("-4007")]
        RefillPinEmpty,
        [Description("Credit transfer password is incorrect.")]
        [WSCEnumAttribute("-4008")]
        RefillPinMismatch,
        [Description("Alternate phone number cannot be empty.")]
        [WSCEnumAttribute("-4009")]
        AltPhoneEmpty,
        [Description("Invalid, Please enter your 10 digit Virgin Mobile number.")]
        [WSCEnumAttribute("-4010")]
        LoginIdLength,
        [Description("The first name field cannot be empty.")]
        [WSCEnumAttribute("-4011")]
        FirstNameEmpty,
        [Description("The last name field cannot be empty.")]
        [WSCEnumAttribute("-4012")]
        LastNameEmpty,
        [Description("Incorrect birth date format,please enter the date in yyyyMMdd format.")]
        [WSCEnumAttribute("-4013")]
        IncorecctDateFormat,
        [Description("No changes have been made.")]
        [WSCEnumAttribute("-4014")]
        UserProfileUpdateNoChg,
        [Description("Please select your preferred SMS language.")]
        [WSCEnumAttribute("-4015")]
        LocalSmsLangNotSelected,
        [Description("Invalid Username or Password.")]
        [WSCEnumAttribute("-4016")]
        InvalidUsernameOrPasswords,
        [Description("Email Update Failed.")]
        [WSCEnumAttribute("-4017")]
        EmailUpdateFaileds,
        [Description("Incorrect Phone Number.")]
        [WSCEnumAttribute("-4018")]
        IncorrectPhone_Numbers,
        [Description("Subscription Not Found From Nobil .")]
        [WSCEnumAttribute("-4019")]
        SubscriptionNotFoundFromNobil,
        [Description("Unknown Error .")]
        [WSCEnumAttribute("-4020")]
        UnknownErrorFromNobil,
        [Description("Phone Number Not Found From Nobil .")]
        [WSCEnumAttribute("-4021")]
        PHONE_NUMBER_NOT_FOUND_FROM_NOBIL,
        [Description("Property Type Not Found From Nobil .")]
        [WSCEnumAttribute("-4022")]
        PROPERTY_TYPE_NOT_FOUND_FROM_NOBIL,
        [Description("Old Password Can not Be The Same Result With New Password.")]
        [WSCEnumAttribute("-4023")]
        OldPasswordCantBeTheSameResultWithNewPassword,
        [Description("The Length Of Your Password Should Be Only Four Digits.")]
        [WSCEnumAttribute("-4024")]
        TheLengthOfYourPasswordShouldBeOnlyFourDigits,
        [Description("You Can't Add This Service For PostPaid Subscription.")]
        [WSCEnumAttribute("-4025")]
        YouCantAddThisServiceForPostPaidSubscription,

        [Description("You Can't cancel redeemed number.")]
        [WSCEnumAttribute("-4026")]
        YouCantCancelRedeemedNumber,

        [Description("No notification for this account.")]
        [WSCEnumAttribute("-4027")]
        NoNotificationForThisAccount,








        #endregion CustomerDetails

        [Description("An error occurred while updating Messaging Language.")]
        [WSCEnumAttribute("-56")]
        UserProfileSMSLangUpdateErr,
        [Description("An error occurred while updating spoken Language.")]
        [WSCEnumAttribute("-57")]
        UserProfileSpokenLangUpdateErr,
        [Description("Failed to update email address.")]
        [WSCEnumAttribute("-58")]
        EmailUpdateFailed,
        [Description("An error occurred while updating your alternate phone number.")]
        [WSCEnumAttribute("-59")]
        AltPhoneUpdateFailed,
        [Description("An error occurred while updating your birth date.")]
        [WSCEnumAttribute("-60")]
        BirthDateUpdateFailed,
        [Description("Nobill returned error code.")]
        [WSCEnumAttribute("-61")]
        NobillReturnedErrCode,
        [Description("Recharge voucher cannot be empty")]
        [WSCEnumAttribute("-62")]
        VoucherPinEmpty,
        [Description("Invalid voucher pin ,it must be numeric.")]
        [WSCEnumAttribute("-63")]
        VoucherPinNotInteger,
        [Description("Invalid voucher pin length.")]
        [WSCEnumAttribute("-86")]
        VoucherPinInvalidLength,
        [Description("This account is blocked for recharge.")]
        [WSCEnumAttribute("-70")]
        UserBlockedForRefill,
        [Description("Please enter recipient phone number.")]
        [WSCEnumAttribute("-88")]
        DestinationPhoneEmpty,
        [Description("Recipient's phone number should be 10 digit integers.")]
        [WSCEnumAttribute("-64")]
        DestinationPhoneNotInteger,
        [Description("Recipient's phone number should be 10 digit integers.")]
        [WSCEnumAttribute("-65")]
        DestinationPhoneInvalidLength,
        [Description("Transfer amount cannot be empty.")]
        [WSCEnumAttribute("-66")]
        TransferAmountEmpty,
        [Description("Transfer amount should be positive decimal value.")]
        [WSCEnumAttribute("-67")]
        TransferAmountNotDecimal,

        [Description("Credit transfer password should be 4 digit numeric.")]
        [WSCEnumAttribute("-69")]
        RefillPinNotInteger,

        #region CreditManagement

        [Description("Source and destination phone numbers should be different.")]
        [WSCEnumAttribute("-7000")]
        SourceAndDestinationSame,
        [Description("SUBSCRIPTION TYPE NOT FOUND.")]
        [WSCEnumAttribute("-7001")]
        SUBSCRIPTION_TYPE_NOT_FOUND,
        [Description("Invalid Pin.")]
        [WSCEnumAttribute("-7002")]
        InvalidPin,
        [Description("Transfer Amount Above Max.")]
        [WSCEnumAttribute("-7003")]
        TransferAmountAboveMax,
        [Description("Transfer Amount Below Min.")]
        [WSCEnumAttribute("-7004")]
        TransferAmountBelowMin,
        [Description("Insuffient Credit.")]
        [WSCEnumAttribute("-7005")]
        InsuffientCredit,
        [Description("Source Phone Number Not Found.")]
        [WSCEnumAttribute("-7006")]
        SourcePhoneNumberNotFound,
        [Description("Destination Phone Number Not Found.")]
        [WSCEnumAttribute("-7007")]
        DestinationPhoneNumberNotFound,
        [Description("Civil ID is not Matching")]
        [WSCEnumAttribute("-7008")]
        CIVIL_ID_IS_NOT_ATCHING,
        [Description("ID is not Matched")]
        [WSCEnumAttribute("-7009")]
        ID_IS_NOT_MATCHED,
        [Description("UPPER LIMIT EXCEEDED.")]
        [WSCEnumAttribute("-7010")]
        UPPERLIMITEXCEEDED,
        [Description("INSUFFICIENT FUNDS.")]
        [WSCEnumAttribute("-7011")]
        INSUFFICIENTFUNDS,
        [Description("Transaction successful.")]
        [WSCEnumAttribute("-7012")]
        TransactionSuccessful,
        [Description("Transaction incomplete.")]
        [WSCEnumAttribute("-7013")]
        Transactionincomplete,
        [Description("Destination Account is not prepaid.")]
        [WSCEnumAttribute("-7014")]
        DestinationAccountisnotprepaid,
        [Description("Originating Account is not prepaid.")]
        [WSCEnumAttribute("-7015")]
        OriginatingAccountisnotprepaid,
        [Description("Error at debit confirmation.")]
        [WSCEnumAttribute("-7016")]
        Erroratdebitconfirmation,
        [Description("Transaction amount limit exceeded.")]
        [WSCEnumAttribute("-7017")]
        Transactionamountlimitexceeded,
        [Description("Day amount limit exceeded.")]
        [WSCEnumAttribute("-7018")]
        Dayamountlimitexceeded,
        [Description("Total amount limit exceeded.")]
        [WSCEnumAttribute("-7019")]
        Totalamountlimitexceeded,
        [Description("Originator daily limit exceeded.")]
        [WSCEnumAttribute("-7020")]
        Originatordailylimitexceeded,
        [Description("Destination daily limit exceeded.")]
        [WSCEnumAttribute("-7021")]
        Destinationdailylimitexceeded,
        [Description("Destination maximum balance exceeded.")]
        [WSCEnumAttribute("-7022")]
        Destinationmaximumbalanceexceeded,
        [Description("Duplicated transaction.")]
        [WSCEnumAttribute("-7023")]
        Duplicatedtransaction,
        [Description("Topup refused.")]
        [WSCEnumAttribute("-7024")]
        Topuprefused,
        [Description("Denomination currently unavailable.")]
        [WSCEnumAttribute("-7025")]
        Denominationcurrentlyunavailable,
        [Description("Destination number not activated.")]
        [WSCEnumAttribute("-7026")]
        Destinationnumbernotactivated,
        [Description("Destination number expired.")]
        [WSCEnumAttribute("-7027")]
        Destinationnumberexpired,
        [Description("Request timeout.")]
        [WSCEnumAttribute("-7028")]
        Requesttimeout,
        [Description("Key does not exist.")]
        [WSCEnumAttribute("-7029")]
        Keydoesnotexist,
        //[Description("Request timeout.")]
        //[WSCEnumAttribute("-154")]
        //Requesttimeout,
        [Description("Fraud suspicion.")]
        [WSCEnumAttribute("-7030")]
        Fraudsuspicion,
        [Description("Mobile number temporarily barred from refill.")]
        [WSCEnumAttribute("-7031")]
        Mobilenumbertemporarilybarredfromrefill,
        [Description("ID not reserved.")]
        [WSCEnumAttribute("-7032")]
        IDnotreserved,
        [Description("Invalid length of destination MSISDN.")]
        [WSCEnumAttribute("-7033")]
        InvalidlengthofdestinationMSISDN,
        [Description("Recipient reached maximum topup number.")]
        [WSCEnumAttribute("-7034")]
        Recipientreachedmaximumtopupnumber,
        [Description("Recipient reached maximum topup amount.")]
        [WSCEnumAttribute("-7035")]
        Recipientreachedmaximumtopupamount,
        [Description("input_value out of range or invalid product.")]
        [WSCEnumAttribute("-7036")]
        input_valueoutofrangeorinvalidproduct,
        [Description("output_value out of range.")]
        [WSCEnumAttribute("-7037")]
        output_valueoutofrange,
        [Description("This account is blocked for get denomination.")]
        [WSCEnumAttribute("-7038")]
        Denominationblocked,
        [Description("transaction id not found.")]
        [WSCEnumAttribute("-7039")]
        transactionidnotfound,
        [Description("Invalid action.")]
        [WSCEnumAttribute("-7040")]
        Invalidaction,
        [Description("Invalid input_currency.")]
        [WSCEnumAttribute("-7041")]
        Invalidinput_currency,
        [Description("Invalid output_currency.")]
        [WSCEnumAttribute("-7042")]
        Invalidoutput_currency,
        [Description("Invalid input_value.")]
        [WSCEnumAttribute("-7043")]
        Invalidinput_value,
        [Description("Invalid start_date.")]
        [WSCEnumAttribute("-7044")]
        Invalidstart_date,
        [Description("Invalid stop_date.")]
        [WSCEnumAttribute("-7045")]
        Invalidstop_date,
        [Description("Invalid transactionid.")]
        [WSCEnumAttribute("-7046")]
        Invalidtransactionid,
        [Description("Account not configured for this service.")]
        [WSCEnumAttribute("-7047")]
        Accountnotconfiguredforthisservice,
        [Description("Invalid flag.")]
        [WSCEnumAttribute("-7048")]
        Invalidflag,
        [Description("All needed argument not received.")]
        [WSCEnumAttribute("-7049")]
        Allneededargumentnotreceived,
        [Description("Wrong key encoding.")]
        [WSCEnumAttribute("-7050")]
        Wrongkeyencoding,
        [Description("Originating IP not allowed.")]
        [WSCEnumAttribute("-7051")]
        OriginatingIPnotallowed,
        [Description("Key already used or invalid key value.")]
        [WSCEnumAttribute("-7052")]
        Keyalreadyusedorinvalidkeyvalue,
        [Description("Systemnot available. Please retry later.")]
        [WSCEnumAttribute("-7053")]
        SystemnotavailablePleaseretrylater,
        [Description("Unknown error. Please contact support.")]
        [WSCEnumAttribute("-7054")]
        UnknownerrorPleasecontactsupport,
        [Description("Voucher has already been used or not found.")]
        [WSCEnumAttribute("-7055")]
        VoucherHasAlreadyBeenUsedOrNotFound,
        [Description("you are already subscribed.")]
        [WSCEnumAttribute("-7056")]
        Youarealreadysubscribed,
        [Description("you are already not subscribed.")]
        [WSCEnumAttribute("-7057")]
        YouarealreadyNotsubscribed,
        [Description("Not found any data.")]
        [WSCEnumAttribute("-7058")]
        Notfoundanydata,
        [Description("The card is already in use")]
        [WSCEnumAttribute("-7059")]
        Thecardisalreadyinuse,
        [Description("Please update your Email to complete process")]
        [WSCEnumAttribute("-7060")]
        EmailIsNullOrEmpty,
        [Description("A-party and B-party phone numbers are same")]
        [WSCEnumAttribute("-7061")]
        ApartyandBpartyphonenumbersaresame,
        [Description("Invalid credit transfer password")]
        [WSCEnumAttribute("-7062")]
        Invalidcredittransferpassword,
        [Description("Amount requested is less than the minimum transferrable amount by A-party")]
        [WSCEnumAttribute("-7063")]
        AmountrequestedislessthantheminimumtransferrableamountbyAparty,
        [Description("Amount requested is more than the maximum amount that can be transferred by the A-party")]
        [WSCEnumAttribute("-7064")]
        AmountrequestedismorethanthemaximumamountthatcanbetransferredbytheAparty,
        [Description("Miscellaneous error")]
        [WSCEnumAttribute("-7065")]
        Miscellaneouserror,


        [Description("Invalid Source Phone Number")]
        [WSCEnumAttribute("-7066")]
        InvalidSourcePhoneNumber,
        [Description("Invalid Destination Phone Number")]
        [WSCEnumAttribute("-7067")]
        InvalidDestinationPhoneNumber,
        [Description("Invalid PIN")]
        [WSCEnumAttribute("-7068")]
        InvalidPIN,
        [Description("Insufficient Credit")]
        [WSCEnumAttribute("-7069")]
        InsufficientCredit,
        [Description("Subscription Not Found")]
        [WSCEnumAttribute("-7070")]
        SubscriptionNotFound_cridetmanagment,
        [Description("Concurrent Update Detected")]
        [WSCEnumAttribute("-7071")]
        ConcurrentUpdateDetected,
        [Description("Destination Subscription Not Found")]
        [WSCEnumAttribute("-7072")]
        DestinationSubscriptionNotFound,
        [Description("User Not Allowed To Call This Method")]
        [WSCEnumAttribute("-7073")]
        UserNotAllowedToCallThisMethod,
        [Description("Configuration Error")]
        [WSCEnumAttribute("-7074")]
        ConfigurationError,
        [Description("Property Not Found")]
        [WSCEnumAttribute("-7075")]
        PropertyNotFound,
        [Description("Verification code has been expired.")]
        [WSCEnumAttribute("-7076")]
        VerificationCodeHasBeenExpired,
        [Description("Bad Request")]
        [WSCEnumAttribute("-7078")]
        BadRequest,
        [Description("Credit transfer is not allowed to this such account type")]
        [WSCEnumAttribute("-7079")]
        Credittransferisnotallowedtothissuchaccounttype,
        [Description("Subscription has been reached the number of transfers per day")]
        [WSCEnumAttribute("-7080")]
        Subscriptionhasbeenreachedthenumberoftransfersperday,
        [Description("Insufficient Remaining Credit")]
        [WSCEnumAttribute("-7081")]
        InsufficientRemainingCredit,
        [Description("Transfer amount should be a multiple of 5")]
        [WSCEnumAttribute("-7082")]
        Transferamountshouldbeamultipleof5,
        [Description("An error occurred while sending sms to the destination msisdn")]
        [WSCEnumAttribute("-7083")]
        Anerroroccurredwhilesendingsmstothedestinationmsisdn,
        [Description("An error occurred while reserve amount")]
        [WSCEnumAttribute("-7084")]
        Anerroroccurredwhilereserveamount,
        [Description("Failed to credit the amount to the source msisdn")]
        [WSCEnumAttribute("-7085")]
        Failedtocredittheamounttothesourcemsisdn,
        [Description("Your balance remaining should be more than 50%")]
        [WSCEnumAttribute("-7086")]
        Yourbalanceremainingshouldbemorethan50,
        [Description("Unknown Subscriber")]
        [WSCEnumAttribute("-7086")]
        UnknownSubscriber,
        [Description("Source Subscription Not Found")]
        [WSCEnumAttribute("-7087")]
        SourceSubscriptionNotFound,
        [Description("Denomination Not Supported")]
        [WSCEnumAttribute("-7088")]
        DenominationNotSupported,
        [Description("Invalid Credit Card")]
        [WSCEnumAttribute("-7089")]
        InvalidCreditCard,
        [Description("Account not found")]
        [WSCEnumAttribute("-7090")]
        Accountnotfound,
        [Description("Waiting previous request to complete.")]
        [WSCEnumAttribute("-7090")]
        WaitingpreviousRequesttocomplete,
        [Description("Invalid amount.")]
        [WSCEnumAttribute("-7180")]
        Invalidamount,
        [Description("Paid but not charged.")]
        [WSCEnumAttribute("-7091")]
        PaidNotCharged,
        [Description("Invalid order id.")]
        [WSCEnumAttribute("-7092")]
        Invalidorderid,
        [Description("This service only for prepaid.")]
        [WSCEnumAttribute("-7093")]
        Thisserviceonlyforprepaid,
        [Description("This service only for postpaid.")]
        [WSCEnumAttribute("-7094")]
        Thisserviceonlyforpostpaid,
        [Description("There is no card registered.")]
        [WSCEnumAttribute("-7095")]
        Thereisnocardregistered,
        [Description(" Voucher status is not valid.")]
        [WSCEnumAttribute("-7096")]
        VoucherStatusIsNotValid,
        [Description(" Voucher is used.")]
        [WSCEnumAttribute("-7097")]
        VoucherIsUsed,
        [Description("Voucher not found.")]
        [WSCEnumAttribute("-7098")]
        VoucherNotFound,
        [Description("Saved credit card not found.")]
        [WSCEnumAttribute("-7099")]
        SavedCreditCardNotFound,
        [Description("The credit card had been expired.")]
        [WSCEnumAttribute("-7100")]
        TheCreditCardHadBeenExpired,
        [Description("you are already have credit card.")]
        [WSCEnumAttribute("-7101")]
        YouAreAlreadyHaveCreditCard,

        [Description("CVV should not be empty.")]
        [WSCEnumAttribute("-7102")]
        CVVShouldNotBeEmpty,

        [Description("Transaction blocked by fraud check.")]
        [WSCEnumAttribute("-7103")]
        TransactionBlockedByFraud,

        [Description("your credit card already registered.")]
        [WSCEnumAttribute("-7104")]
        YourCreditCardAlreadyRegistered,

        [Description("Wrong Card Info")]
        [WSCEnumAttribute("-7105")]
        WrongCardInfo,
        [Description("Card Expired")]
        [WSCEnumAttribute("-7106")]
        CardExpired,
        [Description("Bank doesnt allow online transactions.")]
        [WSCEnumAttribute("-7107")]
        BankDoesntAllowOnlineTransactions,


        #endregion CreditManagement




        [Description("Transfer amount cannot be greater than")]
        [WSCEnumAttribute("-72")]
        TransferAmountExceedsMaxValue,
        [Description("Transfer respect is blocked.")]
        [WSCEnumAttribute("-73")]
        TransferRespectIsBlocking,
        [Description("Source phone number not found.")]
        [WSCEnumAttribute("-74")]
        ManageCreditsSourcePhoneNotFound,
        [Description("Destination phone number not found.")]
        [WSCEnumAttribute("-75")]
        ManageCreditsDesPhoneNotFound,
        [Description("Currency not found.")]
        [WSCEnumAttribute("-76")]
        ManageCreditsCurrencyNotFound,
        [Description("Destination phone number not found.")]
        [WSCEnumAttribute("-77")]
        ManageCreditsDestPhoneNotFoundErr,
        [Description("Source and destination phone numbers should be different.")]
        [WSCEnumAttribute("-78")]
        ManageCreditsSourceAndDestSameErr,
        [Description("Specified amount is not available in source account.")]
        [WSCEnumAttribute("-79")]
        ManageCreditsInsufficientFundsEr,
        [Description("Unable to transfer amount as destination account is currently not active.")]
        [WSCEnumAttribute("-80")]
        ManageCreditsRefillNotAllowedDestAccountNotActive,
        [Description("An error occurred during credit transfer.")]
        [WSCEnumAttribute("-81")]
        ManageCreditsTransferErr,
        [Description("Credit transfer Password should be 4 digit numeric.")]
        [WSCEnumAttribute("-82")]
        RefillPinInvalidLength,
        [Description("Please call the MSISDN validation first.")]
        [WSCEnumAttribute("-83")]
        ValidateMSISDNFirst,
        [Description("Cannot be empty.")]
        [WSCEnumAttribute("-84")]
        CannotBeEmpty,

        [Description("Email has been successfully updated.")]
        [WSCEnumAttribute("-86")]
        EmailUpdateSucc,
        [Description("No change.")]
        [WSCEnumAttribute("-88")]
        NoChange,
        [Description("Alternate number has been successfully updated.")]
        [WSCEnumAttribute("-89")]
        AltPhoneUpdateSuccess,
        [Description("BirthDate has been successfully updated.")]
        [WSCEnumAttribute("-90")]
        BirthDateUpdateSucc,
        [Description("First name has been successfully updated.")]
        [WSCEnumAttribute("-91")]
        FirstNameUpdateSucc,
        [Description("Last name has been successfully updated.")]
        [WSCEnumAttribute("-92")]
        LastNameUpdateSucc,
        [Description("An error occurred during updating first name.")]
        [WSCEnumAttribute("-93")]
        FirstNameUpdateFailed,
        [Description("An error occurred during updating last name.")]
        [WSCEnumAttribute("-94")]
        LasttNameUpdateFailed,
        [Description("You cannot update un-anonymous Prepaid(First name,Surname, BirthDate).")]
        [WSCEnumAttribute("-95")]
        UnanonymousPrepaid,
        [Description("Unauthorized call,Please connect to the service first.")]
        [WSCEnumAttribute("-96")]
        UnauthorizedCall,
        [Description("The session has been logged off or has expired.")]
        [WSCEnumAttribute("-97")]
        SessionTimeOut,
        [Description("the user loggedin but his Email address still not verifyed.")]
        [WSCEnumAttribute("98")]
        EmailNotVerifyed,
        [Description("the user loggedin but he is logged in from other device also.")]
        [WSCEnumAttribute("-99")]
        loggedInFromOtherDevice,
        [Description("Please call SendRegPin first.")]
        [WSCEnumAttribute("-100")]
        CallSendRegPinFirst,
        [Description("This Email already Exists.")]
        [WSCEnumAttribute("-101")]
        ThisEmailAlreadyExists,
        [Description("Virgin-Device-Id Or SessionID should be provided.")]
        [WSCEnumAttribute("-102")]
        VirginDeviceIdShouldBeProvided,
        [Description("Token should be provided.")]
        [WSCEnumAttribute("-103")]
        VirginTokenshouldbeprovided,

        [Description("There is no reserved for this device-id.")]
        [WSCEnumAttribute("-104")]
        ThereisnoReservedforthisDeviceId,

        [Description("the new email already exists.")]
        [WSCEnumAttribute("-111")]
        TheNewEmailAlreadyExists,
        [Description("you must request update email first.")]
        [WSCEnumAttribute("-122")]
        YouMustRequestUpdateEmailFirst,
        [Description("the verify code has been expired.")]
        [WSCEnumAttribute("-123")]
        TheVerifyCodeHasBeenExpired,

        [Description("the new email not exists OR Cancelled.")]
        [WSCEnumAttribute("-124")]
        TheNewEmailNOtExistsORCancelled,

        [Description("this customer is not verified.")]
        [WSCEnumAttribute("-125")]
        ThisCustomerIsNotVerified,


        [Description("this promo code is already used.")]
        [WSCEnumAttribute("-126")]
        ThisPromoCodeIsAlreadyUsed,

        [Description("there are duplicated promo codes.")]
        [WSCEnumAttribute("-127")]
        ThereAreDuplicatedPromoCodes,

        [Description("this promo code was deleted.")]
        [WSCEnumAttribute("-128")]
        ThisPromoCodeWasDeleted,



        #region ESKA(CRM) ERRORS


        [Description("Email Update Failed")]
        [WSCEnumAttribute("-9000")]
        EmailUpdateFailedC,
        [Description("Incorrect Email format")]
        [WSCEnumAttribute("-9001")]
        IncorrectEmailFormat,
        [Description("Incorrect Phone Number")]
        [WSCEnumAttribute("-9002")]
        IncorrectPhoneNumber,

        [Description("Error in Performing Transfer from Deposit")]
        [WSCEnumAttribute("-9003")]
        ErrorinPerformingTransferfromDeposit,
        [Description("Error in Increasing OOBUA.")]
        [WSCEnumAttribute("-9004")]
        ErrorinIncreasingOOBUA,
        [Description("OOBUA Amount Update Failed.")]
        [WSCEnumAttribute("-9005")]
        OOBUAAmountUpdateFailed,
        [Description("Additional Deposit Amount Cannot be Negative.")]
        [WSCEnumAttribute("-9006")]
        AdditionalDepositAmountCannotbeNegative,
        [Description("Incorrect Operation Type")]
        [WSCEnumAttribute("-9007")]
        IncorrectOperationType,
        [Description("Deposit Amount Cannot be Decreased by More Than [amount] SAR")]
        [WSCEnumAttribute("-9008")]
        DepositAmountCannotbeDecreasedbyMoreThanAmountSAR,

        [Description("Cannot Proceed, This Account Has Open Invoices")]
        [WSCEnumAttribute("-9009")]
        CannotProceedThisAccountHasOpenInvoices,
        [Description("Account Activation Failed")]
        [WSCEnumAttribute("-9010")]
        AccountActivationFailed,
        [Description("Error in Performing Transfer from Deposit")]
        [WSCEnumAttribute("-9011")]
        ErrorinPerformingTransferfromDepositC,
        [Description("Postpaid Account Must Be Connected")]
        [WSCEnumAttribute("-9012")]
        PostpaidAccountMustBeConnected,
        [Description("Post-to-Pre Migration Failed")]
        [WSCEnumAttribute("-9013")]
        PosttoPreMigrationFailed,

        [Description("Not a Valid Price Plan")]
        [WSCEnumAttribute("-9014")]
        NotAValidPricePlan,
        [Description("Exchange price plan failed")]
        [WSCEnumAttribute("-9015")]
        ExchangePricePlanFailed,
        [Description("The Exchanged Price Plans Should Have The Same Type")]
        [WSCEnumAttribute("-9016")]
        TheExchangedPricePlansShouldHaveTheSameType,
        [Description("You don't have enough balance to proceed with Price Plan Upgrade")]
        [WSCEnumAttribute("-9017")]
        YouDontHaveEnoughBalanceToProceedWithPricePlanUpgrade,
        [Description("This Contract already has a scheduled Downgrade request")]
        [WSCEnumAttribute("-9018")]
        ThisContractAlreadyHasAScheduledDowngradeRequest,
        [Description("Cannot Exchange a Prepaid Price Plan")]
        [WSCEnumAttribute("-9019")]
        CannotExchangeaPrepaidPricePlan,




        [Description("Price Plan Exchange is Allowed for Postpaid Subscriptions Only")]
        [WSCEnumAttribute("-9036")]
        PricePlanExchangeisAllowedforPostpaidSubscriptionsOnly,
        [Description("Cannot Proceed, This Account Has Open Invoices")]
        [WSCEnumAttribute("-9037")]
        CannotProceed_ThisAccountHasOpenInvoices,
        [Description("You Cannot Exchange a Price Plan with Itself")]
        [WSCEnumAttribute("-9038")]
        YouCannotExchangeaPricePlanwithItself,
        [Description("This Price Plan Does not Exist")]
        [WSCEnumAttribute("-9039")]
        ThisPricePlanDoesnotExist_VALIDATION,
        [Description("Cannot Exchange a Price Plan for a Terminated Account")]
        [WSCEnumAttribute("-9040")]
        CannotExchangeaPricePlanforaTerminatedAccount,
        [Description("Cannot Exchange a Postpaid Price Plan for a Prepaid Account")]
        [WSCEnumAttribute("-9041")]
        CannotExchangeaPostpaidPricePlanforaPrepaidAccount,
        [Description("Cannot Add This Price Plan to the Account, There are Account Level Products or Services with no Paying Party")]
        [WSCEnumAttribute("-9042")]
        CannotAddThisPricePlantotheAccount_ThereareAccountLevelProductsorServiceswithnoPayingParty,
        [Description("Cannot Add this Price Plan, There are SUSPENDED Subscription(s) who Use the Old Price Plan")]
        [WSCEnumAttribute("-9043")]
        CannotAddthisPricePlan_ThereareSUSPENDEDSubscriptionwhoUsetheOldPricePlan,




        [Description("Unexpected Error.")]
        [WSCEnumAttribute("-9044")]
        UnexpectedError,
        [Description("Cannot enter a future payment, please change the payment date.")]
        [WSCEnumAttribute("-9045")]
        CannotEnterAFuturePayment_PleaseChangeThePaymentDate,
        [Description("Cannot enter a payment with 0 amount, please change the payment amount.")]
        [WSCEnumAttribute("-9046")]
        CannotEnterAPaymentWithZeroAmountPleaseChangeThePaymentAmount,
        [Description("Cannot perform a payment before a previous payment, please change the payment date.")]
        [WSCEnumAttribute("-9047")]
        CannotPerformAPaymentBeforeAPreviousPaymentPleaseChangeThePaymentDate,
        [Description("Cannot perform a payment before The termination date, please change the payment date.")]
        [WSCEnumAttribute("-9048")]
        CannotPerformAPaymentBeforeTheTerminationDatePleaseChangeThePaymentDate,
        [Description("There is no Advanced Cash in your balance.")]
        [WSCEnumAttribute("-9049")]
        ThereIsNoAdvancedCashInYourBalance,
        [Description("There is not enough Advanced Cash in your balance.")]
        [WSCEnumAttribute("-9050")]
        ThereIsNotEnoughAdvancedCashInYourBalance,
        [Description("Voucher has already been used.")]
        [WSCEnumAttribute("-9051")]
        VoucherHasAlreadyBeenUsed,
        [Description("Refill not allowed.")]
        [WSCEnumAttribute("-9052")]
        RefillNotAllowed,
        [Description("No xml received.")]
        [WSCEnumAttribute("-9054")]
        NoXMLReceived,
        [Description("CRM parameter is missing.")]
        [WSCEnumAttribute("-9055")]
        CRMparameterIsMissing,


        [Description("NOBILL ERROR : REFILL_NOT_ALLOWED.")]
        [WSCEnumAttribute("-9057")]
        NOBILLERROR_REFILL_NOT_ALLOWED,

        [Description("Unexpected Error.")]
        [WSCEnumAttribute("-9058")]
        UnexpectedErrorCRM,


        [Description("Invalid Payment Channel")]
        [WSCEnumAttribute("-9020")]
        InvalidPaymentChannel,
        [Description("Cannot Proceed With Minus Amount")]
        [WSCEnumAttribute("-9021")]
        CannotProceedWithMinusAmount,
        [Description("Cannot enter a future payment, please change the payment date.")]
        [WSCEnumAttribute("-9022")]
        Cannotenterafuturepaymentpleasechangethepaymentdate,
        [Description("Cannot enter a payment with 0 amount, please change the payment amount.")]
        [WSCEnumAttribute("-9023")]
        Cannotenterapaymentwith0amountpleasechangethepaymentamount,
        [Description("Cannot perform a payment before a previous payment, please change the payment date.")]
        [WSCEnumAttribute("-9024")]
        Cannotperformapaymentbeforeapreviouspaymentpleasechangethepaymentdate,
        [Description("Cannot perform a payment before The termination date, please change the payment date.")]
        [WSCEnumAttribute("-9025")]
        CannotperformapaymentbeforeTheterminationdatepleasechangethepaymentdate,
        [Description("There is no Advanced Cash in your balance")]
        [WSCEnumAttribute("-9026")]
        ThereisnoAdvancedCashinyourbalance,
        [Description("There is not enough Advanced Cash in your balance")]
        [WSCEnumAttribute("-9027")]
        ThereisnotenoughAdvancedCashinyourbalance,


        [Description("This Price Plan Does not Exist")]
        [WSCEnumAttribute("-9028")]
        ThisPricePlanDoesnotExist,
        [Description("Customer Must be 18 Years or Older")]
        [WSCEnumAttribute("-9029")]
        CustomerMustbe18YearsorOlder,
        [Description("Customer Must be Saudi Arabian")]
        [WSCEnumAttribute("-9030")]
        CustomerMustbeSaudiArabian,
        [Description("Pre-to-Post Migration Failed")]
        [WSCEnumAttribute("-9031")]
        PretoPostMigrationFailed,
        [Description("Pre-to-Post Migration Failed Account is already of Type Postpaid")]
        [WSCEnumAttribute("-9032")]
        PretoPostMigrationFailedAccountisalreadyofTypePostpaid,
        [Description("The subscriber does not have enough balance")]
        [WSCEnumAttribute("-9033")]
        Thesubscriberdoesnothaveenoughbalance,
        [Description("Not Active / Not Primary Subscription")]
        [WSCEnumAttribute("-9034")]
        NotActiveNotPrimarySubscription,

        [Description("No Invoices found for Inserted Phone Number")]
        [WSCEnumAttribute("-9035")]
        NoInvoicesfoundforInsertedPhoneNumber,







        #endregion


        #region AccountManagement

        [Description("You can get your History for more than 90 days.")]
        [WSCEnumAttribute("-3000")]
        TimeSpanLesThn3Mnth,

        #endregion AccountManagement

        #region NumberBooking

        [Description("No Available Phone Numbers Found.")]
        [WSCEnumAttribute("-2000")]
        NoAvailablePhoneNumbersFound,
        [Description("Illegal Format For Phone Number.")]
        [WSCEnumAttribute("-2001")]
        IllegalFormatForPhoneNumber,
        [Description("Phone Number Already Reserved.")]
        [WSCEnumAttribute("-2002")]
        PhoneNumberAlreadyReserved,
        [Description("you reached the max of Booked Numbers For This Email.")]
        [WSCEnumAttribute("-2003")]
        MaxBookedNumberNumbersLimitationsForEmail,
        [Description("This number is no longer available.")]
        [WSCEnumAttribute("-2004")]
        ThisNumberIsNoLongerAvailable,
        [Description("Please call the initial reservation methods first.")]
        [WSCEnumAttribute("-2005")]
        pleasecalltheinitialreservationmethodsfirst,
        [Description("Please call the extend reservation methods first.")]
        [WSCEnumAttribute("-2006")]
        pleasecalltheextendreservationmethodsfirst,
        [Description("This reservation already commited.")]
        [WSCEnumAttribute("-2007")]
        thisreservationalreadycommited,
        [Description("you can't cancel commited reservation.")]
        [WSCEnumAttribute("-2008")]
        YouCantCancelCommitedReservation,
        [Description("This Number is not reserved.")]
        [WSCEnumAttribute("-2009")]
        ThisNumberIsNotReserved,
        [Description("No Reserved Number")]
        [WSCEnumAttribute("-2010")]
        NoReservedNumber,
        [Description("this number is already activated")]
        [WSCEnumAttribute("-2011")]
        thisNumberIsAlreadyActivated,
        [Description("this number not committed")]
        [WSCEnumAttribute("-2012")]
        thisNumberNotCommitted,
        [Description("Refund Period has been expired")]
        [WSCEnumAttribute("-2013")]
        RefundPeriodHasBeenExpired,
        [Description("Vanity Level Is Not Supported")]
        [WSCEnumAttribute("-2014")]
        VanityLevelIsNotSupported,
        [Description("Phone Number Already Reserved But Not Commitd.")]
        [WSCEnumAttribute("-2015")]
        PhoneNumberAlreadyReservedButNotCommited,
        [Description("you have pending reservations.")]
        [WSCEnumAttribute("-2016")]
        youhavependingreservations,
        [Description("bookedNumber not exist or not commited.")]
        [WSCEnumAttribute("-2017")]
        BookedNumberNotExistOrNotCommited,

        [Description("Number already changed.")]
        [WSCEnumAttribute("-2018")]
        NumberAlreadyChanged,
        [Description("you have reached the maximum number of SMS messages per destination.")]
        [WSCEnumAttribute("-2019")]
        youhavereachedthemaximumnumberofSMSmessagesperdestination,
        [Description("you have reached the maximum number of SMS messages per IP.")]
        [WSCEnumAttribute("-2020")]
        youhavereachedthemaximumnumberofSMSmessagesperIP,
        [Description("you reached the max of Booked Numbers For This ID Number.")]
        [WSCEnumAttribute("-2021")]
        MaxBookedNumberNumbersLimitationsForIDNumber,


        [Description("Unknown Vanity Level for this Number.")]
        [WSCEnumAttribute("-2022")]
        UnknownVanityLevelForThisNumber,
        [Description("This reservation already committed but waiting payment.")]
        [WSCEnumAttribute("-2023")]
        Thisreservationalreadycommitedbutwaitingpayment,
        [Description("Please enter alias.")]
        [WSCEnumAttribute("-2024")]
        Pleaseenteralias,
        [Description("Please enter payment type.")]
        [WSCEnumAttribute("-2025")]
        Pleaseenterpaymenttype,
        [Description("Please enter correct payment type.")]
        [WSCEnumAttribute("-2026")]
        Pleaseentercorrectpaymenttype,
        [Description("committed successfully but waiting payment.")]
        [WSCEnumAttribute("-2027")]
        Thisnumbercommittedsuccessfullybutwaitingpayment,

        [Description("Return User is required.")]
        [WSCEnumAttribute("-2028")]
        ReturnUserIsRequired,

        [Description("Return reason is required.")]
        [WSCEnumAttribute("-2029")]
        ReturnReasonIsRequired,

        [Description("Dealer Does Not Have Permission.")]
        [WSCEnumAttribute("-2030")]
        DealerDoesNotHavePermission,

        [Description("Dealer Code Not Found.")]
        [WSCEnumAttribute("-2031")]
        DealerCodeNotFound,
        [Description("Email Does Not Match Id or Id Not Used.")]
        [WSCEnumAttribute("-2032")]
        EmailDoesNotMatchIdorIdNotUsed,
        [Description("You reached the max of resend email and sms.")]
        [WSCEnumAttribute("-2033")]
        YoureachedthemaxofResendOfEmailAndSms,
        [Description("This user is not in queue or doesn't reserved any number.")]
        [WSCEnumAttribute("-2034")]
        ThisUserIsNotInQueueOrDoesnotReservedAnyNumber,
        [Description("Invalid social sharing type.")]
        [WSCEnumAttribute("-2035")]
        InvalidSocialSharingType,

        [Description("There no booked number for this user.")]
        [WSCEnumAttribute("-2036")]
        ThereNoBookedNumberForThisUser,

        [Description("you already have reserved number to change.")]
        [WSCEnumAttribute("-2037")]
        youAlreadyHaveReservedNumberToChange,

        [Description("You must have active number to change it.")]
        [WSCEnumAttribute("-2038")]
        youMustHaveActiveNumberToChangeIt,

        [Description("You already have committed number to change.")]
        [WSCEnumAttribute("-2039")]
        youAlreadyHaveCommittedNumberToChange,

        [Description("You already have initial number to MNP.")]
        [WSCEnumAttribute("-2040")]
        YouAlreadyHaveInitialNumberToMNP,

        [Description("you don't have any number reserved to MNP.")]
        [WSCEnumAttribute("-2041")]
        youDontHaveAnyNumberReservedToMNP,

        [Description("the Booking code and external Number does not have same reference.")]
        [WSCEnumAttribute("-2042")]
        TheBookingCodeAndExternalNumberDoesNotHaveSameReference,




        [Description("You can't cancel your own number.")]
        [WSCEnumAttribute("-2043")]
        YouCanNotCancelYourOwnNumber,

        [Description("Invalid number of plans.")]
        [WSCEnumAttribute("-2044")]
        InvalidNumberOfPlans,

        #endregion BookingNumber

        #region Payment

        [Description("Waiting Payment Identification.")]
        [WSCEnumAttribute("10000")]
        WaitingPaymentIdentification,
        [Description("Payment Error.")]
        [WSCEnumAttribute("-10001")]
        PaymentError,
        [Description("Payment Pending.")]
        [WSCEnumAttribute("-10002")]
        PaymentPending,
        [Description("Payment Under Processing.")]
        [WSCEnumAttribute("-10003")]
        PaymentUnderProcessing,
        [Description("Payment Order Id doesn't exist.")]
        [WSCEnumAttribute("-10004")]
        PaymentOrderIdNotExist,
        [Description("Payment Refund Error")]
        [WSCEnumAttribute("-10005")]
        PaymentRefundError,



        [Description("Refund was Refused")]
        [WSCEnumAttribute("-10006")]
        RefundWasRefused,

        [Description("Authorization Error")]
        [WSCEnumAttribute("-10007")]
        AuthorizationError,

        [Description("AuthorDeletionRefused")]
        [WSCEnumAttribute("-10008")]
        AuthorDeletionRefused,
        #endregion Payment

        [Description("All fields are required.")]
        [WSCEnumAttribute("-10009")]
        AllFieldsAreRequired,

        [Description("Invalid IdType.")]
        [WSCEnumAttribute("-10010")]
        InvalidIdType,

        [Description("Invalid Scanned Document Page ID.")]
        [WSCEnumAttribute("-10011")]
        InvalidScannedDocumentPageID,

        [Description("Payment declined.")]
        [WSCEnumAttribute("-10012")]
        PaymentDeclined,

        [Description("Offline Payment Failed.")]
        [WSCEnumAttribute("-10013")]
        OfflinePaymentFailed,

        [Description("Document doesn't exist.")]
        [WSCEnumAttribute("-10014")]
        documentDoesNotExist,


        [Description("Pending Payments")]
        [WSCEnumAttribute("-10015")]
        PendingPayments,

        [Description("Wrong user name or password.")]
        [WSCEnumAttribute("-107")]
        WrongUserNameOrPassword,
        [Description("Blocked,{0}")]
        [WSCEnumAttribute("-108")]
        LoginBlocked,
        [Description("You are exceeded the allowed Concurrent Sessions,{0}")]
        [WSCEnumAttribute("-109")]
        exceededConcurrentSessions,
        [Description("Invalid Parameter.")]
        [WSCEnumAttribute("-110")]
        InvalidParameter,



        [Description("Invalid OperationType.")]
        [WSCEnumAttribute("-112")]
        InvalidOperationType,



        [Description("Failed to update password.")]
        [WSCEnumAttribute("-113")]
        PasswordUpdateFailed,

        [Description("There is no delivery for this location.")]
        [WSCEnumAttribute("-114")]
        ThereIsNoDeliveryForThisLocation,

        [Description("No driver available,please try again later.")]
        [WSCEnumAttribute("-115")]
        NoDriverAvailable,

        [Description("this user is black list.")]
        [WSCEnumAttribute("-116")]
        ThisUserIsBlackList,

        [Description("PIN PARAMETER INVALID.")]
        [WSCEnumAttribute("-121")]
        PIN_PARAMETER_INVALID,







        [Description("Destination MSISDN Out Of Range.")]
        [WSCEnumAttribute("-132")]
        DestinationMSISDNOutOfRange,
        [Description("MSISDN in black list.")]
        [WSCEnumAttribute("-133")]
        MSISDNinblacklist,
        [Description("MSISDN in black list.")]//MSISDN refers to destination MSISDN
        [WSCEnumAttribute("-134")]
        MSISDNInBlackList,
        [Description("Not enough credit on your account.")]
        [WSCEnumAttribute("-135")]
        NotEnoughCreditOnYourAccount,
        [Description("Transaction refused.")]
        [WSCEnumAttribute("-136")]
        Transactionrefused,

        [Description("Cancel delivery not allowed.")]
        [WSCEnumAttribute("-137")]
        CancelDeliveryNotAllowed,




        [Description("FAILED.")]
        [WSCEnumAttribute("-180")]
        FAILED,


        [Description("Successful Operation.")]
        [WSCEnumAttribute("-182")]
        SuccessfulOperation,

        #region SubscriptionManagement

        [Description("Subscription not found.")]
        [WSCEnumAttribute("-5000")]
        SubscriptionNotFound,
        [Description("Access denied.")]
        [WSCEnumAttribute("-5001")]
        AccessDenied,
        [Description("Network Connection Error.")]
        [WSCEnumAttribute("-5002")]
        NetworkConnectionError,
        [Description("Phone Number not found.")]
        [WSCEnumAttribute("-5003")]
        PhoneNumberNotFound,
        [Description("Nobill Related Error.")]
        [WSCEnumAttribute("-5004")]
        NobillRelatedError,
        [Description("Transfer Account Fund is Unsuccessful.")]
        [WSCEnumAttribute("-5005")]
        TransferAccountFundIsUnsuccessful,
        [Description("Transfer Counters Funds is not successful.")]
        [WSCEnumAttribute("-5006")]
        TransferCountersFundsIsNotSuccessful,
        [Description("MSISDN Length is not correct it should be 11 Digits.")]
        [WSCEnumAttribute("-5007")]
        MSISDNLengthIsNotCorrectItShouldBe11Digits,
        [Description("Provisioning Error.")]
        [WSCEnumAttribute("-5008")]
        ProvisioningError,

        [Description("Invalid Username or Password.")]
        [WSCEnumAttribute("-5009")]
        InvalidUsernameOrPassword,
        [Description("Post-to-Pre Migration Failed.")]
        [WSCEnumAttribute("-5010")]
        PostToPreMigrationFailed,
        [Description("Incorrect Phone Number.")]
        [WSCEnumAttribute("-5011")]
        IncorrectPhoneNumberC,
        [Description("Cannot Proceed, This Account Has Open Invoices.")]
        [WSCEnumAttribute("-5012")]
        CannotProceedThisAccountHasOpenInvoicesC,
        [Description("Account Activation Failed.")]
        [WSCEnumAttribute("-5013")]
        AccountActivationFailedC,
        [Description("Error in Performing Transfer from Deposit.")]
        [WSCEnumAttribute("-5014")]
        ErrorInPerformingTransferFromDeposit,

        [Description("Customer Must be 18 Years or Older.")]
        [WSCEnumAttribute("-5015")]
        CustomerMustBe18YearsOrOlder,
        [Description("Customer Must be Saudi Arabian.")]
        [WSCEnumAttribute("-5016")]
        CustomerMustBeSaudiArabian,
        [Description("Pre-to-Post Migration Failed.")]
        [WSCEnumAttribute("-5017")]
        PreToPostMigrationFailed,
        [Description("No booking reservation found.")]
        [WSCEnumAttribute("-5018")]
        Nobookingreservationfound,

        [Description("your transaction already under processing.")]
        [WSCEnumAttribute("-5019")]
        yourTransactionIsUnderProcessing,

        [Description("Customer Has No Subscription.")]
        [WSCEnumAttribute("-5020")]
        CustomerHasNoSubscription,

        [Description("you can't redeem initial number.")]
        [WSCEnumAttribute("-5021")]
        youCanNottRedeemInitialNumber,

        [Description("this Number already activated.")]
        [WSCEnumAttribute("-5022")]
        thisNumberAlreadyActivated,

        [Description("you can't redeem canceled number")]
        [WSCEnumAttribute("-5023")]
        youCanNotRedeemCanceledNumber,

        [Description("failed to unfreeze, Id expired.")]
        [WSCEnumAttribute("-5024")]
        FailedToUnfreezeIdExpired,
        [Description("failed to unfreeze, CC expired.")]
        [WSCEnumAttribute("-5025")]
        FailedToUnfreezeCCExpired,
        [Description("failed to unfreeze, Id expired and CC expired.")]
        [WSCEnumAttribute("-5026")]
        FailedToUnfreezeIdExpiredAndCCExpired,


        #endregion SubscriptionManagement

        [Description("General Error. Please try again")]
        [WSCEnumAttribute("-185")]
        GeneralErrorPleaseTryAgain,


        [Description("CRMGeneralError.")]
        [WSCEnumAttribute("-6000")]
        CRMGeneralError,
        [Description("this email already exist in CRM.")]
        [WSCEnumAttribute("-6001")]
        thisEmailAlreadyExistInCRM,



        [Description("There is no Bundle You are Subscribed in.")]
        [WSCEnumAttribute("-8000")]
        ThereisnoBundleYouareSubscribedIn,


        [Description("This user already exist in the queue.")]
        [WSCEnumAttribute("-8001")]
        RegExistInQ,
        [Description("Invalid MSISDN.")]
        [WSCEnumAttribute("-8002")]
        InvalidMSISDN,
        [Description("This user is not moved to queue level 1.")]
        [WSCEnumAttribute("-8003")]
        RegNotInQ1,
        [Description("This user is not exist in queue level 0.")]
        [WSCEnumAttribute("-8004")]
        RegNotInQ0,




        [Description("The promo code you entered is incorrect.")]
        [WSCEnumAttribute("-189")]
        Thepromocodeyouenteredisincorccect,
        [Description("You can't redeem this promo code because you have already signed up.")]
        [WSCEnumAttribute("-187")]
        Youcantredeemthispromocodebecauseyouhavealreadysignedup,
        [Description("You can't redeem your own promo code . but you can send it to all your friend.")]
        [WSCEnumAttribute("-188")]
        Youcantnotredeemyourownpromocodbutyoucansendittoallyourfriend,
        [Description("The promo code has expired.")]
        [WSCEnumAttribute("-190")]
        Thepromocodehasexpiredpleaseenteranewcode,
        [Description("You can't redeem a code sent by someone you invited.")]
        [WSCEnumAttribute("-191")]
        YoucannotredeemthepromocodeforWhoinvitedfriends,
        [Description(" No redemption was found.")]
        [WSCEnumAttribute("-192")]
        Noredemptionwasfound,
        [Description("No prmo code for this number.")]
        [WSCEnumAttribute("-193")]
        Noprmocodeforthisnumber,
        [Description("This Email is Not registered in WSC.")]
        [WSCEnumAttribute("-194")]
        EmailNotregistered,
        [Description("Password not set.")]
        [WSCEnumAttribute("-195")]
        PasswordNotSet,
        [Description("Email not verified.")]
        [WSCEnumAttribute("-196")]
        NotVerifiedEmaild,
        [Description("Failed to integrated.")]
        [WSCEnumAttribute("-197")]
        SocailLoginFailedintegrated,
        [Description("Failed to get data.")]
        [WSCEnumAttribute("-198")]
        SocailLoginFailedgetData,
        [Description("Email not found.")]
        [WSCEnumAttribute("-199")]
        SocailLoginEmailNotFound,
        [Description("Invalid Email.")]
        [WSCEnumAttribute("-200")]
        InvalidEmail,
        [Description("Invalid Code.")]
        [WSCEnumAttribute("-201")]
        InvalidCode,
        [Description("Invalid Login Provider.")]
        [WSCEnumAttribute("-202")]
        InvalidLoginProvidere,
        [Description("The specified password is not correct.")]
        [WSCEnumAttribute("-203")]
        Invalidpassword,
        [Description("Email not verfied and password not set.")]
        [WSCEnumAttribute("-204")]
        EmailNotVerfiedAndPasswordNotSet,
        [Description("This email is not allowed to use this application")]
        [WSCEnumAttribute("-205")]
        ThisEmailIsNotAllowedToUseThisApplication,
        [Description("Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [WSCEnumAttribute("-206")]
        InvalidServiceTypesFormat,

        [Description("Invalid ID Format , please enter the ID separated by comma(,).")]
        [WSCEnumAttribute("-207")]
        InvalidForamtId,

        [Description("Invalid planTypes Format , please enter the planTypes separated by comma(,).")]
        [WSCEnumAttribute("-208")]
        InvalidPlanTypesFormat,
        [Description("Invalid selectedSubscriptionTypeIDs Format , please enter the planTypes separated by comma(,).")]
        [WSCEnumAttribute("-209")]
        InvalidselectedSubscriptionTypeIDsFormat,
        [Description("Invalid SubscriptionTypeIDs Format , please enter the planTypes separated by comma(,).")]
        [WSCEnumAttribute("-210")]
        InvalidSubscriptionTypeIDsFormat,
        [Description("No saved plan for this user.")]
        [WSCEnumAttribute("-211")]
        Nosavedplanforthisuser,

        [Description("the Difference between FromDate and ToDate more than 90 day.")]
        [WSCEnumAttribute("-212")]
        theDifferenceBetweenFromDateAndToDateMoreThan90Day,

        [Description("No Products are available in the location.")]
        [WSCEnumAttribute("-300")]
        NoProductsareavailableinthelocation,
        [Description("Arguments are invalid.")]
        [WSCEnumAttribute("-301")]
        Argumentsareinvalid,
        [Description("An error occured while getting the products, please try again in a short while.")]
        [WSCEnumAttribute("-302")]
        Anerroroccuredwhilegettingtheproducts,
        [Description("Careem does not operate in this area.")]
        [WSCEnumAttribute("-303")]
        Careemdoesnotoperateinthisarea,
        [Description("Invalid latitude, can't have values out of (-90,90).")]
        [WSCEnumAttribute("-304")]
        Invalidlatitude,
        [Description("Invalid longitude, Can't have values out of (-180/180).")]
        [WSCEnumAttribute("-305")]
        Invalidlongitude,


        [Description("No captains found for given product near given location.")]
        [WSCEnumAttribute("-306")]
        Nocaptainsfoundforgivenproductneargivenlocation,
        [Description("No captains found near given location.")]
        [WSCEnumAttribute("-307")]
        Nocaptainsfoundneargivenlocation,

        [Description("Booking type is invalid, should be either Now or Later.")]
        [WSCEnumAttribute("-308")]
        BookingtypeisinvalidshouldbeeitherNoworLater,
        [Description("Pickup time is required for Later bookings.")]
        [WSCEnumAttribute("-309")]
        PickuptimeisrequiredforLaterbookings,
        [Description("Pickup time for later is invalid, it should be atleast 1 hour in future.")]
        [WSCEnumAttribute("-310")]
        Pickuptimeforlaterisinvaliditshouldbeatleast1hourinfuture,
        [Description("Product ID is invalid.")]
        [WSCEnumAttribute("-311")]
        ProductIDisinvalid,
        [Description("The product you requested does not exists or is not open for public.")]
        [WSCEnumAttribute("-312")]
        Theproductyourequesteddoesnotexistsorisnotopenforpublic,



        [Description("Booking detail is missing.")]
        [WSCEnumAttribute("-313")]
        Bookingdetailismissing,
        [Description("Customer is blocked.")]
        [WSCEnumAttribute("-314")]
        Customerisblocked,
        [Description("Please provide a valid pickup location.")]
        [WSCEnumAttribute("-315")]
        Pleaseprovideavalidpickuplocation,
        [Description("The selected dropoff location is not supported.")]
        [WSCEnumAttribute("-316")]
        Theselecteddropofflocationisnotsupported,
        [Description("Product cannot be used for Later booking.")]
        [WSCEnumAttribute("-317")]
        ProductcannotbeusedforLaterbooking,
        [Description("Product cannot be used for Now booking.")]
        [WSCEnumAttribute("-318")]
        ProductCannotBeUsedForNowBooking,
        [Description("Unable to create cash booking.")]
        [WSCEnumAttribute("-319")]
        UnableToCreateCashBooking,
        [Description("The selected pickup time is not allowed.")]
        [WSCEnumAttribute("-320")]
        TheSelectedPickupTimeIsNotAllowed,
        [Description("No specified token exists.")]
        [WSCEnumAttribute("-321")]
        NoSpecifiedTokenExists,
        [Description("Promo code does not apply to this booking, Either it is not applicable or expired or limit has been exceeded.")]
        [WSCEnumAttribute("-322")]
        Promocodedoesnotapply,
        [Description("This Surge confirmation id has already been used.")]
        [WSCEnumAttribute("-323")]
        ThisSurgeconfirmationidhasalreadybeenused,
        [Description("Duplicate Booking.")]
        [WSCEnumAttribute("-324")]
        DuplicateBooking,
        [Description("Surge offer has expired.Please provide updated Surge Confirmation id.")]
        [WSCEnumAttribute("-325")]
        Surgeofferhasexpired,
        [Description("Pick up time differ from surge confirmation.")]
        [WSCEnumAttribute("-326")]
        Pickuptimedifferfromsurgeconfirmation,
        [Description("Customer UUID is missing.")]
        [WSCEnumAttribute("-327")]
        CustomerUUIDismissing,
        [Description("Booking type is invalid, should be either NOW or LATER.")]
        [WSCEnumAttribute("-328")]
        Bookingtypeisinvalid,
        [Description("Invalid Promo Code.")]
        [WSCEnumAttribute("-329")]
        InvalidPromoCode,
        [Description("An error occurred while processing the booking, please try again in a short while.")]
        [WSCEnumAttribute("-330")]
        Anerroroccurredwhileprocessingthebooking,



        [Description("Invalid Booking Id.")]
        [WSCEnumAttribute("-344")]
        InvalidBookingId,
        [Description("Application can not access requested booking.")]
        [WSCEnumAttribute("-331")]
        Applicationcannotaccessrequestedbooking,
        [Description("Pickup time cannot be updated. Driver is assigned to the booking.")]
        [WSCEnumAttribute("-332")]
        PickuptimecannotbeupdatedDriverisassignedtothebooking,
        [Description("Booking cannot be updated, either it is rejected or cancelled or the trip has ended.")]
        [WSCEnumAttribute("-333")]
        Bookingcannotbeupdated,
        [Description("Pickup location cannot be updated as Driver is on his way or trip has started or ended.")]
        [WSCEnumAttribute("-334")]
        PickuplocationcannotbeupdatedasDriverisonhiswayortriphasstartedorended,


        [Description("You have not enough rights to cancel this booking.")]
        [WSCEnumAttribute("-335")]
        Youhavenotenoughrightstocancelthisbooking,
        [Description("Booking can not be cancelled. The trip has either started or ended.")]
        [WSCEnumAttribute("-336")]
        Bookingcannotbecancelled,
        [Description("Booking already cancelled.")]
        [WSCEnumAttribute("-337")]
        Bookingalreadycancelled,

        [Description("You are not authorized to view this booking.")]
        [WSCEnumAttribute("-338")]
        Youarenotauthorizedtoviewthisbooking,

        [Description("The booking does not have the required status that enables it to be tracked, Either the driver is not on his way or the trip has ended or canceled.")]
        [WSCEnumAttribute("-339")]
        Thebookingdoesnothavetherequiredstatusthatenablesittobetracked,
        [Description("No Driver assigned to the booking.")]
        [WSCEnumAttribute("-340")]
        NoDriverassignedtothebooking,
        [Description("No car is assigned to the booking.")]
        [WSCEnumAttribute("-341")]
        Nocarisassignedtothebooking,
        [Description("Unable to locate driver's location.")]
        [WSCEnumAttribute("-342")]
        Unabletolocatedriverslocation,

        [Description("Please provide a pickup time for later booking.")]
        [WSCEnumAttribute("-343")]
        Pleaseprovideapickuptimeforlaterbooking,

        [Description("Booking does not exist.")]
        [WSCEnumAttribute("-345")]
        Bookingdoesnotexist,



        [Description("In Correct Service IDs.")]
        [WSCEnumAttribute("-346")]
        InCorrectServiceIDs,

        [Description("Customer plan status incorrect.")]
        [WSCEnumAttribute("-347")]
        CustomerPlanStatusIncorrect,

        [Description("Customer plan not paid.")]
        [WSCEnumAttribute("-348")]
        CustomerPlanNotPaid,

        [Description("Plan Already Stopped.")]
        [WSCEnumAttribute("-349")]
        PlanAlreadyStopped,

        [Description("Customer has active plan.")]
        [WSCEnumAttribute("-350")]
        CustomerPlanHasActivePlan,

        [Description("Invalid plan")]
        [WSCEnumAttribute("-351")]
        InvalidPlan,

        [Description("Sequence contains no elements.")]
        [WSCEnumAttribute("-352")]
        Sequencecontainsnoelements,

        [Description("Old number not committed OR Not Found")]
        [WSCEnumAttribute("-353")]
        OldNumberNotcommitted,

        [Description("New number not reserved.")]
        [WSCEnumAttribute("-354")]
        NewNumberNotreserved,

        [Description("Change number failed.")]
        [WSCEnumAttribute("-355")]
        ChangeNumberFAILED,

        [Description("Subscription not found.")]
        [WSCEnumAttribute("-356")]
        SUBSCRIPTION_NOT_FOUND,

        [Description("No free captains found to serve this booking.")]
        [WSCEnumAttribute("-357")]
        NoFreeCaptainsFoundToServeThisBooking,

        [Description("Invalid Input Value ContentBase64")]
        [WSCEnumAttribute("-358")]
        InvalidInputValueContentBase64,


        [Description("Customer Has No Active Subscriptions")]
        [WSCEnumAttribute("-359")]
        CustomerHasNoActiveSubscriptions,


        [Description("Spend limit reached.")]
        [WSCEnumAttribute("-360")]
        Spendlimitreached,

        [Description("Number Is Not Active Or Blocked.")]
        [WSCEnumAttribute("-361")]
        NumberIsNotActiveOrBlocked,

        [Description("This Customer Has Active Number.")]
        [WSCEnumAttribute("-362")]
        ThisCustomerHasActiveNumber,


        [Description("Failed to add account CASservice.")]
        [WSCEnumAttribute("-363")]
        FailedtoaddaccountCASservice,

        [Description("device-id not exists.")]
        [WSCEnumAttribute("-364")]
        deviceidnotexists,

        [Description("Failed to Remove AutoRecharge Service.")]
        [WSCEnumAttribute("-365")]
        FailedtoRemoveAutoRechargeService,

        [Description("Failed to Add AutoRecharge Service.")]
        [WSCEnumAttribute("-366")]
        FailedtoAddAutoRechargeService,

        [Description("Failed to Create Trouble Ticket.")]
        [WSCEnumAttribute("-367")]
        FailedtoCreateTroubleTicket,

        [Description("Invalid planIDs Format , please enter the planIDs separated by comma(,).")]
        [WSCEnumAttribute("-368")]
        InvalidplanIDsFormat,

        [Description("Charge Activity Blocked")]
        [WSCEnumAttribute("-369")]
        chargeActivityBlocked,

        [Description("No Reserve Number To Change.")]
        [WSCEnumAttribute("-370")]
        NoReserveNumberToChange,

        [Description("no driver found for delivery now. Try again later.")]
        [WSCEnumAttribute("-400")]
        nodriverfoundfordeliverynowTryagainlater,

        [Description("no delivery available in the selected location. Change the ")]
        [WSCEnumAttribute("-401")]
        nodeliveryavailableintheselectedlocationChangethe,

        [Description("failed changeMNP CAS.")]
        [WSCEnumAttribute("-402")]
        failedChangeMNPCAS,
        [Description("you have pending MNP request.")]
        [WSCEnumAttribute("-403")]
        youHavePendingMNPRequest,
        [Description("your MNP request is submitted.")]
        [WSCEnumAttribute("-404")]
        yourMNPRequestIsSubmitted,

        [Description("The external number already reserved.")]
        [WSCEnumAttribute("-405")]
        TheExternalNumberAlreadyReserved,

        [Description("The external number not found.")]
        [WSCEnumAttribute("-406")]
        TheExternalNumberNotFound,
        [Description("the email don't have active number.")]
        [WSCEnumAttribute("-407")]
        theEmailDonotHaveActiveNumber,
        [Description("the email doesn't have Initial MNP.")]
        [WSCEnumAttribute("-408")]
        theEmailDoesNotHaveInitialMNP,
        [Description("Invalid length for external number.")]
        [WSCEnumAttribute("-409")]
        InvalidLengthForExternalNumber,
        [Description("Invalid length for old number.")]
        [WSCEnumAttribute("-410")]
        InvalidLengthForOldNumber,

        [Description("the old number was requested to MNP.")]
        [WSCEnumAttribute("-411")]
        theOldNumberWasRequestedToMNP,

        [Description("Signature Id Not Found.")]
        [WSCEnumAttribute("-412")]
        SignatureIdNotFound,

        [Description("Invalid ISO3.")]
        [WSCEnumAttribute("-413")]
        InvalidISO3,


        [Description("Carry - Wrong Payment Type.")]
        [WSCEnumAttribute("-414")]
        CarryWrongPaymentType,

        [Description("Carry - Wrong Vehicle Type")]
        [WSCEnumAttribute("-415")]
        CarryWrongVehicleType,

        [Description("Carry - General Error.")]
        [WSCEnumAttribute("-416")]
        CarryGeneralError,

        [Description("Carry - Wrong Pickup Time")]
        [WSCEnumAttribute("-417")]
        CarryWrongPickupTime,


        [Description("Carry - Wrong Drop off Time.")]
        [WSCEnumAttribute("-418")]
        CarryWrongDropoffTime,

        [Description("Carry - Wrong Action.")]
        [WSCEnumAttribute("-419")]
        CarryWrongAction,

        [Description("Carry - Empty External Id.")]
        [WSCEnumAttribute("-420")]
        CarryEmptyExternalId,

        [Description("Carry - Empty Customer Id")]
        [WSCEnumAttribute("-421")]
        CarryEmptyCustomerId,

        [Description("Carry - Invalid cancelation reason")]
        [WSCEnumAttribute("-422")]
        CarryInvalidcancelationreason,

        [Description("Error while getting queue and action from WebID")]
        [WSCEnumAttribute("-423")]
        ErrorwhilegettingqueueandactionfromWebID,

        [Description("ID Expiry")]
        [WSCEnumAttribute("-424")]
        IDExpiry,
        [Description("The IdNumber is empty.")]
        [WSCEnumAttribute("-425")]
        TheIdNumberIsEmpty,

        [Description("The Credit Card Is Not Eligibile.")]
        [WSCEnumAttribute("-426")]
        TheCreditCardIsNotEligibile,


        [Description("It looks like you registered through Facebook before, click on the Facebook icon to Continue")]
        [WSCEnumAttribute("-427")]
        ItlookslikeyouregisteredthroughFacebookbefore,


        [Description("It looks like you registered through Google before, click on the Google icon to Continue")]
        [WSCEnumAttribute("-428")]
        ItlookslikeyouregisteredthroughGooglebefore,


        [Description("Dealer Code Out Of Range")]
        [WSCEnumAttribute("-429")]
        DealerCodeOutOfRange,


        [Description("Your spending limit less than plan price")]
        [WSCEnumAttribute("-430")]
        YourSpendingLimitLessThanPlanPrice,



        [Description("Invalid Service Type")]
        [WSCEnumAttribute("-431")]
        InvalidServiceType,

        [Description("You already requested delivery, your delivery in progress.")]
        [WSCEnumAttribute("-432")]
        YouAlreadyRequestedDeliveryYourDeliveryInProgress,



        [Description("Old and new password cannot be same.")]
        [WSCEnumAttribute("-433")]
        NewPasswordSameAsOldPassword,


        [Description("The External Number Not Verified")]
        [WSCEnumAttribute("-434")]
        TheExternalNumberNotVerified,


        [Description("Your Email Already Terminated.")]
        [WSCEnumAttribute("-435")]
        YourEmailAlreadyTerminated,

        [Description("Your Email Already Not Terminated.")]
        [WSCEnumAttribute("-436")]
        YourEmailAlreadyNotTerminated,

        [Description("Promo Code Already Reserved.")]
        [WSCEnumAttribute("-437")]
        PromoCodeAlreadyReserved,

        [Description("Promo Code Not Exist Or Expired.")]
        [WSCEnumAttribute("-438")]
        PromoCodeNotExistOrExpired,

        [Description("Customer Not Allowed To Change Number.")]
        [WSCEnumAttribute("-439")]
        CustomerNotAllowedToChangeNumber,

        [Description("Invalid Operator Type.")]
        [WSCEnumAttribute("-440")]
        InvalidOperatorType,

        [Description("Maximum Sims For This Id Was Reached.")]
        [WSCEnumAttribute("-441")]
        MaximumSimsForThisIdWasReached,

        [Description("Maximum Sims For This CustomerId Was Reached.")]
        [WSCEnumAttribute("-442")]
        MaximumSimsForThisCustomerIdWasReached,


        [Description("Scheduled Termination Canceled.")]
        [WSCEnumAttribute("-443")]
        ScheduledTerminationCanceled,

        [Description("This User Paying And Saved A Plan From Before")]
        [WSCEnumAttribute("-444")]
        ThisUserPayingAndSavedAPlanFromBefore,


        [Description("Invalid PreferenceID OR Value")]
        [WSCEnumAttribute("-445")]
        InvalidPreferenceIDORValue,


        [Description("Id Mismatch.")]
        [WSCEnumAttribute("-446")]
        IdMismatch,

        [Description("You have to be over 21 years old to sign up.")]
        [WSCEnumAttribute("-447")]
        Youhavetobeover21yearsoldtosignup,

        [Description("You need a valid Saudi ID to validate the promo code.")]
        [WSCEnumAttribute("-448")]
        YouneedavalidEmiratesIDtovalidatethepromocode,

        [Description("You already used this promo code.")]
        [WSCEnumAttribute("-449")]
        Youalreadyusedthispromocode,

        [Description("Invalid Spending Limt value.")]
        [WSCEnumAttribute("-550")]
        InvalidSpendingLimtValue,

        [Description("Customer Not Allowed To Subscribe Service.")]
        [WSCEnumAttribute("-551")]
        CustomerNotAllowedToSubscribeServiec,

        [Description("Invalid vanityLevelIDs Format , please enter the vanityLevelID separated by comma(,).")]
        [WSCEnumAttribute("-552")]
        InvalidvanityLevelIDsFormat,

        [Description("Customer reached the maximum allowed rewards for the current cycle")]
        [WSCEnumAttribute("-553")]
        CustomerReachedTheMaximumAllowedRewardsForTheCurrentCycle,

        [Description("The Number Vanity Not the Same Vanity Plan Selected")]
        [WSCEnumAttribute("-554")]
        TheNumberVanityNotSameVanityPlan,
        [Description("The Promo Is Not Applicable With Social Plan")]
        [WSCEnumAttribute("-555")]
        ThePromoIsNotApplicableWithSocialPlan,
        [Description("you can't select the current month.")]
        [WSCEnumAttribute("-556")]
        YouCanNotSelectCurrentMonth,

        [Description("Customer reached the Maximum Allowed Wallet Amount.")]
        [WSCEnumAttribute("-556")]
        CustomerReachedTheMaximumAllowedWalletAmount,

        [Description("the vanity number is not match with the paid plan.")]
        [WSCEnumAttribute("-557")]
        TheVanityNumberIsNotMatchWithThePaidPlan,


        [Description("Customer has already activated phone number")]
        [WSCEnumAttribute("-558")]
        CustomerHasActivatedNumber,

        [Description("Selected phone number can not be unreserved")]
        [WSCEnumAttribute("-559")]
        SelectedPhoneNumberCanNotBeUnreserved,

        [Description("This email already activated.")]
        [WSCEnumAttribute("-560")]
        ThisEmailAlreadyActivated,



        [Description("Active number was not terminated successfully")]
        [WSCEnumAttribute("-562")]
        ActiveNumberWasNotTerminated,

        [Description("General Error From CAS.")]
        [WSCEnumAttribute("560")]
        GeneralErrorFromCAS,


        [Description("This Account Is Not Terminated.")]
        [WSCEnumAttribute("-561")]
        ThisAccountIsNotTerminated,
        [Description("No Plans Selected")]
        [WSCEnumAttribute("-563")]
        NoPlansSelected,

        [Description("This email already in reactivate process.")]
        [WSCEnumAttribute("-564")]
        ThisEmailAlreadyInReactivateProcess,

        [Description("You need to update your app to the newest version to use this code.")]
        [WSCEnumAttribute("-565")]
        ThisPromoIsNotCompatibleWithAppVersion,
        // 600 to 650 resreved to ahmmad m 

        [Description("Please use a different email.")]
        [WSCEnumAttribute("-566")]
        PleaseUseDifferentEmail,
        [Description("This email is already in use.")]
        [WSCEnumAttribute("-567")]
        ThisEmailIsAlreadyInUse,

        [Description("Failed To Cancel Schedule Termination.")]
        [WSCEnumAttribute("-568")]
        FailedToCancelScheduleTermination,

        [Description("you reserved number to change.")]
        [WSCEnumAttribute("-569")]
        YouReservedNumberToChange,

        [Description("you reserved number to change MNP.")]
        [WSCEnumAttribute("-570")]
        YouReservedNumberToChangeMNP,

        [Description("Action is not allowed since similar action just performed successfully.")]
        [WSCEnumAttribute("-571")]
        ActionIsNotAllowedSinceSimilarActionJustPerformedSuccessfully,

        [Description("After sale action is not allowed since payment in progress.")]
        [WSCEnumAttribute("-572")]
        AfterSaleActionIsNotAllowedSincePaymentInProgress,


        [Description("Please Enter Valid Flag Code.")]
        [WSCEnumAttribute("-573")]
        PleaseEnterValidFlagCode,


        [Description("Failed select a Plan.")]
        [WSCEnumAttribute("-574")]
        FailedselectaPlan,


        [Description("This Functionality Is Restricted")]
        [WSCEnumAttribute("-580")]
        ThisFunctionalityIsRestricted,

        [Description("Transfer to is not a VM customer")]
        [WSCEnumAttribute("-575")]
        TransferToIsNOTVMCust,

        [Description("Amount to be transfered is greated than wallet")]
        [WSCEnumAttribute("-576")]
        AmountLargerThanWallet,
        [Description("No selected extras")]
        [WSCEnumAttribute("-579")]
        NoSelectedExtras,
        [Description("Invalid sender subscription number status")]
        [WSCEnumAttribute("-578")]
        InvalidCTSenderStatus,

        [Description("only 50% of your Credit can be transferred to other number.")]
        [WSCEnumAttribute("-7181")]
        HalfOfBalanceExceeded,

        [Description("the selected number has no scheduled auto recharge.")]
        [WSCEnumAttribute("-7106")]
        NoScheduledAutoRecharge,

        [Description("there is no upgrade plan for this user.")]
        [WSCEnumAttribute("-7182")]
        NoUpGradePlan,

        [Description("there is no Activated Number For This User")]
        [WSCEnumAttribute("-7108")]
        NoActivation,

        [Description("FM Email Already Used")]
        [WSCEnumAttribute("-7109")]
        FMEmailExist,

        [Description("No Free Number To Reserve")]
        [WSCEnumAttribute("-7110")]
        NoFreeNumberToReserve,

        [Description("This Type Of Extras Already Paid")]
        [WSCEnumAttribute("-7111")]
        ThisTypeOfExtrasAlreadyPaid,
        [Description("This MSISDN can't singup as digital customer")]
        [WSCEnumAttribute("-7112")]
        SubscriptionTypeIsNotDigital,

        [Description("There Is No Plans For This Zones Id’s. ")]
        [WSCEnumAttribute("-7113")]
        ThereIsNoPlansForThisZonesIds,

        [Description("There Is No Active Absher Token. ")]
        [WSCEnumAttribute("-7177")]
        ThereIsNoActiveAbsherToken,

        [Description("There Is No Active IMSI. ")]
        [WSCEnumAttribute("-7178")]
        ThereIsNoActiveIMSI,

        [Description("Plans For This User is Not Paid. ")]
        [WSCEnumAttribute("-7179")]
        PlansNotPaid,

        [Description("There Is No PAYG Serves For This Custoumer. ")]
        [WSCEnumAttribute("-7114")]
        NoPAYGServes,

        [Description("Your Service Already Active. ")]
        [WSCEnumAttribute("-7115")]
        ServiceActive,

        [Description("Your Service Already Not Active. ")]
        [WSCEnumAttribute("-7116")]
        ServiceNotActive,

        [Description("Invalid OTP. ")]
        [WSCEnumAttribute("-7118")]
        InvalidOTP,

        [Description("Empty SIM. ")]
        [WSCEnumAttribute("-7119")]
        EmptySIM,

        [Description("SIMIs Not Associated. ")]
        [WSCEnumAttribute("-7120")]
        SIMIsNotAssociated,

        [Description("In Valid SIM Format. ")]
        [WSCEnumAttribute("-7121")]
        InValidSIMFormat,

        [Description("SIM Is Active. ")]
        [WSCEnumAttribute("-7122")]
        SIMIsActive,

        [Description("SIM Not Allocated For SelfActivation. ")]
        [WSCEnumAttribute("-7123")]
        SIMNotAllocatedForSelfActivation,

        [Description("This User Has Already Booked A Number. ")]
        [WSCEnumAttribute("-7124")]
        UserHasAlreadyBookedANumber,

        [Description("Invalid Process Name. ")]
        [WSCEnumAttribute("-7125")]
        InvalidProcessName,

        [Description("User has Pending Plans. ")]
        [WSCEnumAttribute("-7126")]
        PendingPlans,

        [Description("The Number For This Account Is Not Paid. ")]
        [WSCEnumAttribute("-7127")]
        NumberNotPaid,

        [Description("IMSI Is already Used. ")]
        [WSCEnumAttribute("-7128")]
        IMSIUsed,

        [Description("No Promo Code Set For User. ")]
        [WSCEnumAttribute("-7129")]
        NoPromoCode,

        [Description("User Use The Promo Already. ")]
        [WSCEnumAttribute("-7130")]
        PromoUsed,
        [Description("Promo Code not valid anymore. ")]
        [WSCEnumAttribute("-7131")]
        PromoNotValidAnyMore,

        [Description("SIM has no attached promo.")]
        [WSCEnumAttribute("-7132")]
        SIMHasNoPromo,

        [Description("Unable To Refill Counter.")]
        [WSCEnumAttribute("-7134")]
        UnableToRefillCounter,
        //---------------------------------------------------------------------------Activation Errors-------------------------------------
        [Description("Not Valid In Nobill.")]
        [WSCEnumAttribute("-7135")]
        NotValidInNobill,

        [Description("IMS IN otValidInNobill.")]
        [WSCEnumAttribute("-7137")]
        IMSINotValidInNobill,

        [Description("Invalid Customer Id.")]
        [WSCEnumAttribute("-7138")]
        InvalidCustomerId,

        [Description("Sim / Kit already activated.")]
        [WSCEnumAttribute("-7139")]
        Kitalreadyactivated,

        [Description("There is no available numbers at Nobill..!!")]
        [WSCEnumAttribute("-7140")]
        NoAvailableNumbersAtNobill,

        [Description("Failed to get avilable numbers from nobill.")]
        [WSCEnumAttribute("-7141")]
        FailedToGetAvailableNumbersFromNobill,

        [Description("Cannot activation SIM, associated subscription type is not found.")]
        [WSCEnumAttribute("-7142")]
        SimSubscriptionTypeIsNotFound,

        [Description("Maximum number of Postpaid Basic subscriptions reached.")]
        [WSCEnumAttribute("-7143")]
        MaxNumberOfSubscriptionsReached,

        [Description("Pre assigned number is not available at Nobill !!")]
        [WSCEnumAttribute("-7144")]
        PreAssignedMsisdnNIsNotAvailable,

        [Description("ID not found in NIC.")]
        [WSCEnumAttribute("-7145")]
        IDNotFoundInNIC,

        [Description("DeviceId not registered.")]
        [WSCEnumAttribute("-7146")]
        DeviceIdNotRegistered,

        [Description("Not match NIC.")]
        [WSCEnumAttribute("-7147")]
        NotMatchNIC,

        [Description("Semati Request Error.")]
        [WSCEnumAttribute("-7148")]
        SematiRequestError,

        [Description("Invalid ID Number Format.")]
        [WSCEnumAttribute("-7149")]
        InvalidIdDigits,

        [Description("Invalid ID Type.")]
        [WSCEnumAttribute("-7150")]
        InvalidIDType,

        [Description("Invalid SIM Number.")]
        [WSCEnumAttribute("-7151")]
        InvalidSIMNumber,

        [Description("Mobile Already Activated.")]
        [WSCEnumAttribute("-7152")]
        MobileAlreadyActivated,

        [Description("Mobile number not found.")]
        [WSCEnumAttribute("-7153")]
        MobileNumberNotFound,

        [Description("Mobile Number Activated With Different ID.")]
        [WSCEnumAttribute("-7154")]
        MobileNumberActivatedWithDifferentID,

        [Description("No Active SIM Found For MobileNumber.")]
        [WSCEnumAttribute("-7155")]
        NoActiveSIMFoundForMobileNumber,

        [Description("Minimum One Active SIM Should Remain.")]
        [WSCEnumAttribute("-7156")]
        MinimumOneActiveSIMShouldRemain,

        [Description("The Activation already in progress.")]
        [WSCEnumAttribute("-7157")]
        ActivationAlreadyInProgress,

        [Description("Kit is not a vaild Virgin Kit.")]
        [WSCEnumAttribute("-7158")]
        NotValidVirginKit,

        [Description("Invalid Geo Location.")]
        [WSCEnumAttribute("-7159")]
        InvalidGeoLocation,

        [Description("The Id type is restricted for this activation type.")]
        [WSCEnumAttribute("-7160")]
        RestrictedIdType,

        [Description("Expired Semati Token.")]
        [WSCEnumAttribute("-7161")]
        ExpiredSematiToken,

        [Description("Invalid Semati Geo fence.")]
        [WSCEnumAttribute("-7162")]
        InvalidSematiGeofence,

        [Description("Activation Blocked For Same ID Number.")]
        [WSCEnumAttribute("-7163")]
        ActivationBlockedForSameIDNumber,

        [Description("Semati No Exception Case For Diplomatic.")]
        [WSCEnumAttribute("-7164")]
        SematiNoExceptionCaseForDiplomatic,

        [Description("Not Eligible.")]
        [WSCEnumAttribute("-7165")]
        NotEligible,

        [Description("Invalid Semati OTP.")]
        [WSCEnumAttribute("-7166")]
        InvalidSematiOTP,

        [Description("Invalid Subscription Type.")]
        [WSCEnumAttribute("-7167")]
        InvalidSubscriptionType,

        [Description("No available numbers.")]
        [WSCEnumAttribute("-7168")]
        NoAvailableNumbers,

        [Description("No booking available for email ")]
        [WSCEnumAttribute("-7169")]
        NoBookingAvailable,

        [Description("ActivateVirginByIAMToken is only for paid subscription. ")]
        [WSCEnumAttribute("-7170")]
        PaymentIsNotCompleted,

        [Description("Invalid IAM Token. ")]
        [WSCEnumAttribute("-7171")]
        InvalidIAMToken,

        [Description("Expired IAM Token. ")]
        [WSCEnumAttribute("-7172")]
        ExpiredIAMToken,

        [Description("No Available E-SIM. ")]
        [WSCEnumAttribute("-7173")]
        NoAvailableESIM,

        [Description("Authentication Method Exceeded The Limit. ")]
        [WSCEnumAttribute("-7174")]
        AuthenticationMethodExceededTheLimit,

        //-----------------------------------------------------------------------End of Activation Errors---------------------------------------
        [Description("Old Number Not found. ")]
        [WSCEnumAttribute("-7175")]
        OldNumberNotfound,

        [Description("New Number Not Available Any More. ")]
        [WSCEnumAttribute("-7176")]
        NewNumberNotAvailableAnyMore,
        // ---------------------------------------------- Payment Method New Error -----------------------------------

        [Description("Invalid Payment MethodId. ")]
        [WSCEnumAttribute("-7185")]
        InvalidPaymentMethodId,

        [Description("Payment Method Not Supporting the Recurring Payment. ")]
        [WSCEnumAttribute("-7186")]
        PaymentMethodNotSupportingtheRecurringPayment,

        [Description("Invalid Onboarding Item Type.")]
        [WSCEnumAttribute("-7187")]
        InvalidOnboardingItemType,

        [Description("Primary Terminated And Had Another Active Number")]
        [WSCEnumAttribute("-7188")]
        PrimayTermienatedAndhadAnotherActiveNumber,

        [Description("Faild To Update In CRM")]
        [WSCEnumAttribute("-7189")]
        FaildToUpdateInCRM,

        [Description("There Is NO Sim Replacement Request")]
        [WSCEnumAttribute("-7190")]
        ThereIsNoSimReplacementRequest,

        [Description("Sim Is Not Blocked.")]
        [WSCEnumAttribute("-7191")]
        SimIsNotBlocked,

        [Description("Sim Is Already Blocked.")]
        [WSCEnumAttribute("-7192")]
        SimIsAlreadyBlocked,

        [Description("Activation Not Found For MSISDN .")]
        [WSCEnumAttribute("-7193")]
        ActivationNotFound,

        [Description("Invalid Brand.")]
        [WSCEnumAttribute("-7194")]
        InvalidBrand,

        [Description("MSISDN Not Belong To IDNumber.")]
        [WSCEnumAttribute("-7195")]
        MSISDNNotBelongToIDNumber,

        [Description("ID Type Mismatched.")]
        [WSCEnumAttribute("-7196")]
        IDTypeMismatched,

        [Description("Kit has more than one IMSI or the kit is not mapped.")]
        [WSCEnumAttribute("-7197")]
        KithasmorethanoneIMSIorthekitisnotmapped,

        [Description("Rejected request, you cannot use the SIM {kit code}.")]
        [WSCEnumAttribute("-7198")]
        RejectedrequestYoucannotusetheSIMkitcode,


        [Description("New IMSI Already Activated.")]
        [WSCEnumAttribute("-7199")]
        NewIMSIAlreadyActivated,

        [Description("The Provided SIM Is Already Used.")]
        [WSCEnumAttribute("-7200")]
        TheProvidedSIMIsAlreadyUsed,

        [Description("SIM Replacement Request Is Already In Progress.")]
        [WSCEnumAttribute("-7202")]
        SIMReplacementRequestIsAlreadyInProgress,

        [Description("Use Device Cache.")]
        [WSCEnumAttribute("7200")]
        UseDeviceCache,

        [Description("Incorrect Verification code.")]
        [WSCEnumAttribute("-7201")]
        VerificationCodeIncorrect,

        [Description("There is No Main Number for this User.")]
        [WSCEnumAttribute("-7203")]
        ThereisNoMainNumberforthisUser,

        [Description("you can't pay while the delivery request in progress ")]
        [WSCEnumAttribute("-7204")]
        youcantpaywhilethedeliveryrequestinprogress,

        [Description("This Is A VM Number ")]
        [WSCEnumAttribute("-7205")]
        VMNumber,
        //-----------------------------------------------
        [Description("Data Transfer Is Not Allowed for This Number.")]
        [WSCEnumAttribute("-7206")]
        DataTransferIsNotAllowedforThisNumber,
        [Description("MSISDN Already Received Data.")]
        [WSCEnumAttribute("-7207")]
        MSISDNAlreadyReceivedData,
        [Description("No Agents Available. ")]
        [WSCEnumAttribute("-7208")]
        NoAgentsAvailable,


        [Description("Bad request: API key is missing.")]
        [WSCEnumAttribute("-7213")]
        LoyaltyMissingAPIKey,

        [Description("Authentication failure: API key is invalid.")]
        [WSCEnumAttribute("-7214")]
        LoyaltyInvalidAPIKey,


        //---------------Dont use -7209 Adham request---------------// 
        [Description("Exceeded the limit of daily duplicated tickets at the same source. ")]
        [WSCEnumAttribute("-7210")]
        Exceededthelimitofdailyduplicatedticketsatthesamesource,

        [Description("Same Ticket has been reported. Duplicated Tickets are not allowed.. ")]
        [WSCEnumAttribute("-7211")]
        SameTickethasbeenreportedDuplicatedTicketsarenotallowed,

        [Description("you have pending Request.")]
        [WSCEnumAttribute("-7212")]
        youhavependingRequest,


        [Description("No Plan Share For This Customer. ")]
        [WSCEnumAttribute("-7213")]
        NoPlanShareforthisNumber,


        [Description("you  Dont have pending Request.")]
        [WSCEnumAttribute("-7214")]
        youDonthavependingRequest,

        [Description("Your Plan Should Be Selected")]
        [WSCEnumAttribute("-7222")]
        YourPlanShouldBeSelected,

        [Description("Must Be Active From Month Ago")]
        [WSCEnumAttribute("-7223")]
        MustBeActiveFromMonthAgo,

        [Description("You already generated the code")]
        [WSCEnumAttribute("-7224")]
        YouAlreadyGeneratedTheCode,


        [Description("Renew their plan within 12 hours")]
        [WSCEnumAttribute("-7240")]
        RenewWithin12Hours,

        [Description("Consumed less than threshold")]
        [WSCEnumAttribute("-7241")]
        ConsumedLessThanThreshold,
        [Description("You already have this promo")]
        [WSCEnumAttribute("-7246")]
        YouAluradyhavethispromo,

        [Description("You can not transfer credit to yourself")]
        [WSCEnumAttribute("-7247")]
        Youcannottransfercredittoyourself,

        [Description("You are trying to addduplicate Friend")]
        [WSCEnumAttribute("-7248")]
        YouaretryingtoaddduplicateFriend,

        [Description("The number blocked in nobile")]
        [WSCEnumAttribute("-7253")]
        TheNumberBlocekdInNobile,


        [Description("Invalid or missing ShipmentID ")]
        [WSCEnumAttribute("-7249")]
        InvalidormissingShipmentID,

        [Description("You are not authorized to perform this request")]
        [WSCEnumAttribute("-7250")]
        Youarenotauthorizedtoperformthisrequest,

        [Description("Illegal status update request")]
        [WSCEnumAttribute("-7251")]
        Illegalstatusupdaterequest,

        [Description("You are not allowed to change the data for identity")]
        [WSCEnumAttribute("-7254")]
        NotAllowedToChangeIdentityData,

        [Description("No identity data")]
        [WSCEnumAttribute("-7255")]
        NoIdentityData,

        [Description("Identity is not added")]
        [WSCEnumAttribute("-7256")]
        IdentityIsNotAdded,

        [Description("Invalid Base64, please make sure to send image")]
        [WSCEnumAttribute("-7257")]
        InvalidBase64,

        [Description("No UserSignature data")]
        [WSCEnumAttribute("-7258")]
        NoUserSignatureData,

        [Description("Failed DMS Integration")]
        [WSCEnumAttribute("-7259")]
        FailedDMSIntegration,

        [Description("Invalid NationalityID")]
        [WSCEnumAttribute("-7260")]
        InvalidNationalityID,

        [Description("No area matched")]
        [WSCEnumAttribute("-7261")]
        NoAreaMatched,

        [Description("Invalid Image Type")]
        [WSCEnumAttribute("-7262")]
        InvalidImageType,

        [Description("Customer Not Eligible For AdvanceCredit")]
        [WSCEnumAttribute("-7263")]
        CustomerNotEligibleForAdvanceCredit,

        [Description("Invalid IN Service.")]
        [WSCEnumAttribute("-7264")]
        InvalidINService,

        [Description("Seems you have sufficient funds in your wallet for call.")]
        [WSCEnumAttribute("-7265")]
        Seemsyouhavesufficientfundsinyourwalletforcall,

        [Description("Customer Reached The Limit.")]
        [WSCEnumAttribute("-7266")]
        CustomerReachedTheLimit,

        [Description("Customer Has No Suspended Plan.")]
        [WSCEnumAttribute("-7267")]
        CustomerHasNoSuspendedPlan,

        [Description("Customer Has No Scheduled Extend Suspension Action.")]
        [WSCEnumAttribute("-7268")]
        CustomerHasNoScheduledExtendSuspensionAction,

        [Description("Customer Reached Max Limit Allowed To Pause Plan.")]
        [WSCEnumAttribute("-7269")]
        CustomerReachedMaxLimitAllowedToPausePlan,

        [Description("Customer Does Not Allowed To Do Extend Suspension.")]
        [WSCEnumAttribute("-7270")]
        CustomerDoeasNotAllowedToDoExtendSuspension,

        [Description("Invalid Reason Id.")]
        [WSCEnumAttribute("-7271")]
        InvalidReasonId,

        [Description("Port In Process Not Completed.")]
        [WSCEnumAttribute("-7272")]
        PortInProcessNotCompleted,

        [Description("Not Valid Subscription Type For Termination.")]
        [WSCEnumAttribute("-7273")]
        NotValidSubscriptionTypeForTermination,

        [Description("COD Not Available.")]
        [WSCEnumAttribute("-7271")]
        CODNotAvailable,

        [Description("Customer Does Not Have Suspended Subscription.")]
        [WSCEnumAttribute("-7272")]
        CustomerDoesNotHaveSuspendedSubscription,

        [Description("Customer Has No scheduled Extend Suspension Plan Action.")]
        [WSCEnumAttribute("-7223")]
        CustomerhasNoscheduledextendsuspensionplanaction,

        [Description("Customer Already Has Suspended Plan.")]
        [WSCEnumAttribute("-7224")]
        Customeralreadyhassuspendedplan,

        [Description("Not Eligible Redemption For This Duration.")]
        [WSCEnumAttribute("-7225")]
        Noteligibleredemptionforthisduration,


        [Description("This Customer Already Redeemed MGM Code.")]
        [WSCEnumAttribute("-7226")]
        ThisCustomerAlreadyRedeemedMGMCode,

        [Description("Transferring credit for the selected country is not supported at themoment.")]
        [WSCEnumAttribute("-7227")]
        Transferringcreditfortheselectedcountryisnotsupportedatthemoment,


        [Description("Customer reached the Maximum Allowed Recharge Amount.")]
        [WSCEnumAttribute("-7228")]
        CustomerReachedTheMaximumAllowedRechargeAmount,


        [Description("There Is A Success Payment For This User.")]
        [WSCEnumAttribute("-7229")]
        ThereIsASuccessPaymentForthisUser,

        [Description("There Is A Pending Payment for This User.")]
        [WSCEnumAttribute("-7230")]
        ThereIsAPendingPaymentforthisUser,

        [Description("Customer is not subscribed to the Service.")]
        [WSCEnumAttribute("-7231")]
        CustomerIsNotSubscribedToTheService,

        [Description("Max allowed switch content Reached. ")]
        [WSCEnumAttribute("-7232")]
        MaxAllowedSwitchContentReached,


        [Description("Customer has no active content service")]
        [WSCEnumAttribute("-7233")]
        CustomerHasNoActiveContentService,

        [Description("Sim Replacement Already Paid")]
        [WSCEnumAttribute("-7271")]
        SimReplacementAlreadyPaid,

        [Description("Booking Cancelled.")]
        [WSCEnumAttribute("-7272")]
        BookingCancelled,

        [Description("Payment Failure")]
        [WSCEnumAttribute("-7279")]
        PaymentFailure,

        [Description("Customer has reached his limit for the international Plan")]
        [WSCEnumAttribute("-7280")]
        CustomerhasreachedhislimitfortheinternationalPlan,

        [Description("Invalid Identity")]
        [WSCEnumAttribute("-7281")]
        InvalidIdentity,

        [Description("The switch will be allowed only in case there’s more than 30 days of free promotional subscription left. ")]
        [WSCEnumAttribute("-7282")]
        NotAllowedSwitchContentReachePromoLeftd,


        [Description("This MSISDN can't singup as digital FRiENDi customer")]
        [WSCEnumAttribute("-7283")]
        SubscriptionTypeIsNotFRiENDiDigital,

        [Description("This MSISDN can't singup as digital Virgin customer")]
        [WSCEnumAttribute("-7284")]
        SubscriptionTypeIsNotVirginDigital,

        [Description("The selected plan not available under the selected product")]
        [WSCEnumAttribute("-7285")]
        TheSelectedplannotAvailableUnderTheSelectedProduct,

        [Description("The MGM Promo Reached The Max")]
        [WSCEnumAttribute("-7286")]
        TheMGMPromoReachedTheMax,

        [Description("Must Be Active Less Than Month Ago")]
        [WSCEnumAttribute("-7287")]
        MustBeActiveLessThanMonthAgo,

        [Description("Not allowed becuase of  threshold validation")]
        [WSCEnumAttribute("-7288")]
        Notallowedbecuaseofthresholdvalidation,

        [Description("SelfActivation is not Available")]
        [WSCEnumAttribute("-7289")]
        SelfActivationisnotAvailable,


        [Description("There Is No Contact Number")]
        [WSCEnumAttribute("-7290")]
        ThereIsNoContactNumber,

        [Description("Recharge By Voucher Is Not Allowed For Digital Offer")]
        [WSCEnumAttribute("-7291")]
        RechargeByVoucherIsNotAllowedForDigitalOffers,

        [Description("The refers activation must be less than referrer account")]
        [WSCEnumAttribute("-7292")]
        TheRefersActivationMustBeLessThanReferrerAccount,

        [Description("The User Activation Date Before The Allowed Period")]
        [WSCEnumAttribute("-7293")]
        TheUserActivationDateBeforeTheAllowedPeriod,


        [Description("Referee Older Than Referrer")]
        [WSCEnumAttribute("-7294")]
        RefereeOlderThanReferrer,

        [Description("No Available 5G numbers")]
        [WSCEnumAttribute("-7295")]
        NoAvailable5Gnumbers,

        [Description("Cutomer reached the maximum number of standalone subscriptions")]
        [WSCEnumAttribute("-183")]
        CutomerReachedMaxNumberOfStandaloneSubscriptions,

        [Description("There is no reserved promo to redeem.")]
        [WSCEnumAttribute("-521")]
        ThereIsNoReservedPromoToRedeem,

        [Description("You don't have permission to reserve this promo code.")]
        [WSCEnumAttribute("-522")]
        YouDonotHavePermissionToReserveThisPromoCode,


        [Description("The reservation not exist.")]
        [WSCEnumAttribute("-523")]
        TheReservationNotExist,

        [Description("The Customer Already Redeemed the Code.")]
        [WSCEnumAttribute("-524")]
        TheCustomerAlreadyRedeemedTheCode,

        [Description("DummyID should be greater than ZERO.")]
        [WSCEnumAttribute("-525")]
        DummyIDShouldBeGreaterThanZero,

        [Description("UID should be greater than ZERO.")]
        [WSCEnumAttribute("-526")]
        UIDShouldBeGreaterThanZero,

        [Description("The reservation already exist.")]
        [WSCEnumAttribute("-527")]
        TheReservationAlreadyExist,

        [Description("Dummy ID should be unique.")]
        [WSCEnumAttribute("-528")]
        DummyIDShouldBeUnique,

        //*************************Storefront
        [Description("Main Category Not Found.")]
        [WSCEnumAttribute("-800")]
        MainCategoryNotFound,

        [Description("Id should be greater than ZERO.")]
        [WSCEnumAttribute("-801")]
        IdShouldBeGreaterThanZERO,

        [Description("BrandId should be greater than ZERO.")]
        [WSCEnumAttribute("-802")]
        BrandIdShouldBeGreaterThanZERO,

        [Description("Invalid Name.")]
        [WSCEnumAttribute("-803")]
        InvalidName,

        [Description("Sub Category Not Found.")]
        [WSCEnumAttribute("-804")]
        SubCategoryNotFound,

        [Description("Invalid ShapeId.")]
        [WSCEnumAttribute("-805")]
        InvalidCardShapeId,

        [Description("Card Not Found.")]
        [WSCEnumAttribute("-806")]
        CardNotFound,

        [Description("Invalid ImageSizeId.")]
        [WSCEnumAttribute("-807")]
        InvalidImageSizeId,

        [Description("Invalid CardTypeId.")]
        [WSCEnumAttribute("-808")]
        InvalidCardTypeId,

        [Description("You exceeds max number of change plan cards.")]
        [WSCEnumAttribute("-808")]
        YouExceedsMaxNumberOfChangePlanCards,

        [Description("Invalid number of cards.")]
        [WSCEnumAttribute("-809")]
        InvalidNumberOfCards,

        [Description("Invalid channel.")]
        [WSCEnumAttribute("-810")]
        InvalidChannel,

        [Description("Invalid system.")]
        [WSCEnumAttribute("-811")]
        InvalidSystem,

        [Description("Can't do this action.")]
        [WSCEnumAttribute("-812")]
        CannotDoThisAction,


        [Description("Can not log in with 5G Number.")]
        [WSCEnumAttribute("-7296")]
        Cannotlogingwith5GNumber,

        [Description("Contact Number Not Valid.")]
        [WSCEnumAttribute("-7297")]
        ContactNumberNotValid,

        [Description("You Reached The Maximum Number Of Retry.")]
        [WSCEnumAttribute("-7298")]
        YouReachedTheMaximumNumberOfRetry,

        [Description("Tahaqaq Validation Failed.")]
        [WSCEnumAttribute("-7297")]
        TahaqaqValidationFailed,


        [Description("Balance Not Enough.")]
        [WSCEnumAttribute("-7299")]
        BalanceNotEnough,

        [Description("MNP OTP Expired")]
        [WSCEnumAttribute("-7300")]
        MNPOTPExpired,

        [Description("Customer ID Not Eligible for Postpaid plan.")]
        [WSCEnumAttribute("-7300")]
        CustomerIDNotEligibleforPostpaidplan,

        [Description("Invalid data.")]
        [WSCEnumAttribute("-7301")]
        InvalidData,

        [Description("Invalid InvoiceNo.")]
        [WSCEnumAttribute("-7302")]
        InvalidInvoiceNo,

        [Description("There Is No Eligibility Recourd for that number ")]
        [WSCEnumAttribute("-7302")]
        IsNoEligibilityRecourd,

        [Description("There Is No Downgrade Recourd for that number ")]
        [WSCEnumAttribute("-7303")]
        ThereIsNoDowngradeRecourdforthatnumber,

        [Description("Number Is Terminated Or Incorrect ")]
        [WSCEnumAttribute("-7304")]
        NumberIsTerminatedOrIncorrect,

        [Description("Bill Payment For postpaid Account Only ")]
        [WSCEnumAttribute("-7305")]
        BillPaymentForpostpaidAccountOnly,

        [Description("Invalid Receiver Product Data Transfer")]
        [WSCEnumAttribute("-7306")]
        InvalidReceiverProductDataTransfer,
        [Description("User Has Scheduled Downgrade")]
        [WSCEnumAttribute("-7307")]
        UserHasScheduledDowngrade,

        [Description("This Country included in your purchased Roaming bundle")]
        [WSCEnumAttribute("-7308")]
        ThisCountryincludedinyourpurchasedRoamingbundle,


        [Description("Migration failed, payment refunded to the customer.")]
        [WSCEnumAttribute("-7309")]
        MigrationFailed,


        [Description("Reporting and reported numbers must be different. ")]
        [WSCEnumAttribute("-7310")]
        Reportingandreportednumbersmustbedifferent,
        [Description("PaymentAuthorizeExpired")]
        [WSCEnumAttribute("-7311")]
        PaymentAuthorizedIsExpired,


        #region newPaymentErrorCode
        [Description("Captured")]
        [WSCEnumAttribute("-7312")]
        Captured,
        [Description("Authorized")]
        [WSCEnumAttribute("-7313")]
        Authorized,
        [Description("Initiated")]
        [WSCEnumAttribute("-7314")]
        Initiated,
        [Description("In Progress")]
        [WSCEnumAttribute("-7315")]
        InProgress,
        [Description("Abandoned")]
        [WSCEnumAttribute("301")]
        Abandoned,
        [Description("Canceled")]
        [WSCEnumAttribute("302")]
        Canceled,
        [Description("Deferred")]
        [WSCEnumAttribute("303")]
        Deferred,
        [Description("Expired")]
        [WSCEnumAttribute("304")]
        Expired,
        [Description("Failed")]
        [WSCEnumAttribute("401")]
        Failed,
        [Description("Failed, Invalid Parameter")]
        [WSCEnumAttribute("402")]
        FailedInvalidParameter,
        [Description("Failed, Duplicate")]
        [WSCEnumAttribute("403")]
        FailedDuplicate,
        [Description("Failed, Locked")]
        [WSCEnumAttribute("404")]
        FailedLocked,
        [Description("Failed, Invalid Card No")]
        [WSCEnumAttribute("405")]
        FailedInvalidCardNo,
        [Description("Failed, Invalid Expiry")]
        [WSCEnumAttribute("406")]
        FailedInvalidExpiry,
        [Description("Failed, Expired Card")]
        [WSCEnumAttribute("407")]
        FailedExpiredCard,
        [Description("Failed, Unspecified Failure")]
        [WSCEnumAttribute("408")]
        FailedUnspecifiedFailure,
        [Description("Declined")]
        [WSCEnumAttribute("501")]
        Declined,
        [Description("Declined, Incorrect CSC/CVV")]
        [WSCEnumAttribute("502")]
        DeclinedIncorrectCSCorCVV,
        [Description("Declined, 3D Security - Incorrect")]
        [WSCEnumAttribute("503")]
        Declined3DSecurityIncorrect,
        [Description("Declined, 3D Security - Card not Enrolled")]
        [WSCEnumAttribute("504")]
        Declined3DSecurityCardnotEnrolled,
        [Description("Declined, Insufficient Funds")]
        [WSCEnumAttribute("505")]
        DeclinedInsufficientFunds,
        [Description("Declined, Transaction Type Not Supported")]
        [WSCEnumAttribute("506")]
        DeclinedTransactionTypeNotSupported,
        [Description("Declined, Card Issuer")]
        [WSCEnumAttribute("507")]
        DeclinedCardIssuer,
        [Description("Declined, Card Issuer - No Reply")]
        [WSCEnumAttribute("508")]
        DeclinedCardIssuerNoReply,
        [Description("Declined, Card Issuer - Do not Contact")]
        [WSCEnumAttribute("509")]
        DeclinedCardIssuerDonotContact,
        [Description("Declined, Card Issuer - Referral Response")]
        [WSCEnumAttribute("510")]
        DeclinedCardIssuerReferralResponse,
        [Description("Declined, Card Issuer - Error")]
        [WSCEnumAttribute("511")]
        DeclinedCardIssuerError,
        [Description("Declined, Not Authenticated")]
        [WSCEnumAttribute("512")]
        DeclinedNotAuthenticated,
        [Description("Declined, Card Acquirer - Error")]
        [WSCEnumAttribute("513")]
        DeclinedCardAcquirerError,
        [Description("Declined, Card Issuer - Risk Check")]
        [WSCEnumAttribute("514")]
        DeclinedCardIssuerRiskCheck,
        [Description("Declined, Tap")]
        [WSCEnumAttribute("515")]
        DeclinedTap,
        [Description("Declined, Authentication Failed")]
        [WSCEnumAttribute("516")]
        DeclinedAuthenticationFailed,
        [Description("Restricted")]
        [WSCEnumAttribute("701")]
        Restricted,
        [Description("Restricted, Retry Limit Exceeded")]
        [WSCEnumAttribute("702")]
        RestrictedRetryLimitExceeded,
        [Description("Restricted, Bank")]
        [WSCEnumAttribute("703")]
        RestrictedBank,
        [Description("Restricted, Tap")]
        [WSCEnumAttribute("704")]
        RestrictedTap,
        [Description("Timed Out")]
        [WSCEnumAttribute("801")]
        TimedOut,
        [Description("Unknown")]
        [WSCEnumAttribute("901")]
        Unknown,
        [Description("Card is Removed")]
        [WSCEnumAttribute("-7351")]
        CardIsRemoved,
        [Description("Header values are missing")]
        [WSCEnumAttribute("1100")]
        HeaderValuesAreMissing,

        [Description("Secret API Key and Environment are mismatched")]
        [WSCEnumAttribute("1101")]
        SecretAPIKeyAndEnvironmentAreMismatched,
        [Description("Request values are empty")]
        [WSCEnumAttribute("1102")]
        RequestValuesAreEmpty,

        [Description("Required inputs are invalid")]
        [WSCEnumAttribute("1103")]
        RequiredInputsAreInvalid,

        [Description("Customer id is missing")]
        [WSCEnumAttribute("1104")]
        CustomerIdIsMissing,

        [Description("Customer id is invalid")]
        [WSCEnumAttribute("1105")]
        CustomerIdIsInvalid,

        [Description("Customer not found")]
        [WSCEnumAttribute("1106")]
        CustomerNotFound,

        [Description("Customer id is not matching with existing customer")]
        [WSCEnumAttribute("1107")]
        CustomerIdIsNotMatchingWithExistingCustomer,

        [Description("Save card features are not enabled")]
        [WSCEnumAttribute("1108")]
        SaveCardFeaturesAreNotEnabled,

        [Description("Non-3D secure transactions are not allowed")]
        [WSCEnumAttribute("1109")]
        Non3DSecureTransactionsAreNotAllowed,

        [Description("Redirect URL is missing")]
        [WSCEnumAttribute("1110")]
        RedirectURLIsMissing,

        [Description("Redirect URL is invalid")]
        [WSCEnumAttribute("1111")]
        RedirectURLIsInvalid,

        [Description("Authorize id is missing")]
        [WSCEnumAttribute("1112")]
        AuthorizeIdIsMissing,

        [Description("Authorize id is invalid")]
        [WSCEnumAttribute("1113")]
        AuthorizeIdIsInvalid,

        [Description("Please check the Authorize status")]
        [WSCEnumAttribute("1114")]
        PleaseCheckTheAuthorizeStatus,

        [Description("Authorize not found")]
        [WSCEnumAttribute("1115")]
        AuthorizeNotFound,

        [Description("Save card feature not supported for this transaction")]
        [WSCEnumAttribute("1116")]
        SaveCardFeatureNotSupportedForThisTransaction,

        [Description("Amount is invalid")]
        [WSCEnumAttribute("1117")]
        AmountIsInvalid,

        [Description("Currency code is invalid")]
        [WSCEnumAttribute("1118")]
        CurrencyCodeIsInvalid,

        [Description("Currency code not supported")]
        [WSCEnumAttribute("1119")]
        CurrencyCodeNotSupported,

        [Description("Statement descriptor is invalid or length should be less than 60 characters")]
        [WSCEnumAttribute("1120")]
        StatementDescriptorInvalidOrTooLong,

        [Description("The 'description' should be less than 1000 characters")]
        [WSCEnumAttribute("1121")]
        DescriptionTooLong,

        [Description("Merchant order reference length should be less than 100 characters")]
        [WSCEnumAttribute("1122")]
        MerchantOrderReferenceTooLong,

        [Description("Merchant transaction reference length should be less than 100 characters")]
        [WSCEnumAttribute("1123")]
        MerchantTransactionReferenceTooLong,
        [Description("Source id is missing")]
        [WSCEnumAttribute("1124")]
        SourceIdIsMissing,

        [Description("Source id is invalid")]
        [WSCEnumAttribute("1125")]
        SourceIdIsInvalid,

        [Description("Source already used, Please create the new source")]
        [WSCEnumAttribute("1126")]
        SourceAlreadyUsedPleaseCreateNewSource,

        [Description("The metadata key length should be less than 250 characters")]
        [WSCEnumAttribute("1127")]
        MetadataKeyTooLong,

        [Description("Metadata value length should be less than 1000 characters")]
        [WSCEnumAttribute("1128")]
        MetadataValueTooLong,

        [Description("Customer id or Customer information is required")]
        [WSCEnumAttribute("1129")]
        CustomerIdOrCustomerInformationIsRequired,

        [Description("Customer's first name is required")]
        [WSCEnumAttribute("1130")]
        CustomerFirstNameIsRequired,

        [Description("Customer's first name length should be less than 150 characters")]
        [WSCEnumAttribute("1131")]
        CustomerFirstNameTooLong,

        [Description("Customer last name is required")]
        [WSCEnumAttribute("1132")]
        CustomerLastNameIsRequired,

        [Description("Customer last name length should be less than 150 characters")]
        [WSCEnumAttribute("1133")]
        CustomerLastNameTooLong,

        [Description("Customer middle name length should be less than 150 characters")]
        [WSCEnumAttribute("1134")]
        CustomerMiddleNameTooLong,

        [Description("Phone number is required")]
        [WSCEnumAttribute("1135")]
        PhoneNumberIsRequired,

        [Description("Phone number country code is invalid")]
        [WSCEnumAttribute("1136")]
        PhoneNumberCountryCodeIsInvalid,

        [Description("Phone number is invalid")]
        [WSCEnumAttribute("1137")]
        PhoneNumberIsInvalid,

        [Description("Email Address is invalid")]
        [WSCEnumAttribute("1138")]
        EmailAddressIsInvalid,

        [Description("Customer phone number or email address is required")]
        [WSCEnumAttribute("1139")]
        CustomerPhoneOrEmailRequired,

        [Description("Card number is invalid")]
        [WSCEnumAttribute("1140")]
        CardNumberIsInvalid,

        [Description("Card expiry is invalid")]
        [WSCEnumAttribute("1141")]
        CardExpiryIsInvalid,

        [Description("Charge id is missing")]
        [WSCEnumAttribute("1142")]
        ChargeIdIsMissing,

        [Description("Charge id is invalid")]
        [WSCEnumAttribute("1143")]
        ChargeIdIsInvalid,

        [Description("Charge id not found")]
        [WSCEnumAttribute("1144")]
        ChargeIdNotFound,

        [Description("Authenticate type is missing")]
        [WSCEnumAttribute("1145")]
        AuthenticateTypeIsMissing,

        [Description("Authenticate type is invalid")]
        [WSCEnumAttribute("1146")]
        AuthenticateTypeIsInvalid,

        [Description("Confirmation code is missing")]
        [WSCEnumAttribute("1147")]
        ConfirmationCodeIsMissing,

        [Description("Confirmation code is invalid")]
        [WSCEnumAttribute("1148")]
        ConfirmationCodeIsInvalid,

        [Description("Currency code is not matching with existing currency code")]
        [WSCEnumAttribute("1149")]
        CurrencyCodeNotMatching,

        [Description("Capture amount exceeds with the outstanding authorized amount")]
        [WSCEnumAttribute("1150")]
        CaptureAmountExceedsAuthorized,

        [Description("Gateway timed out")]
        [WSCEnumAttribute("1151")]
        GatewayTimedOut,



        [Description("Invalid authorize auto schedule type")]
        [WSCEnumAttribute("1152")]
        InvalidAuthorizeAutoScheduleType,

        [Description("Invalid authorize auto schedule time")]
        [WSCEnumAttribute("1153")]
        InvalidAuthorizeAutoScheduleTime,

        [Description("BIN is missing")]
        [WSCEnumAttribute("1154")]
        BinIsMissing,

        [Description("BIN is invalid")]
        [WSCEnumAttribute("1155")]
        BinIsInvalid,

        [Description("Refund reason is missing")]
        [WSCEnumAttribute("1156")]
        RefundReasonIsMissing,

        [Description("Refund reason length should be less than 250 characters")]
        [WSCEnumAttribute("1157")]
        RefundReasonTooLong,

        [Description("Refund id is missing")]
        [WSCEnumAttribute("1158")]
        RefundIdIsMissing,

        [Description("Refund id is invalid")]
        [WSCEnumAttribute("1159")]
        RefundIdIsInvalid,

        [Description("Refund not found")]
        [WSCEnumAttribute("1160")]
        RefundNotFound,

        [Description("Requested refund amount exceeds")]
        [WSCEnumAttribute("1161")]
        RequestedRefundAmountExceeds,

        [Description("Invalid row count should be less than or equal to 50")]
        [WSCEnumAttribute("1162")]
        InvalidRowCountTooLarge,

        [Description("Provided card is not supported, Please try with another card")]
        [WSCEnumAttribute("1163")]
        CardNotSupportedTryAnother,

        [Description("Merchant id is invalid")]
        [WSCEnumAttribute("1164")]
        MerchantIdIsInvalid,

        [Description("Transfer id is missing")]
        [WSCEnumAttribute("1165")]
        TransferIdIsMissing,

        [Description("Transfer id is invalid")]
        [WSCEnumAttribute("1166")]
        TransferIdIsInvalid,

        [Description("Transfer not found")]
        [WSCEnumAttribute("1167")]
        TransferNotFound,

        [Description("Requested transfer amount exceeds with charge amount")]
        [WSCEnumAttribute("1168")]
        RequestedTransferAmountExceedsChargeAmount,

        [Description("Destination and Application cannot be applied in the same charge request")]
        [WSCEnumAttribute("1169")]
        DestinationAndApplicationConflict,

        [Description("Transfer Currency code is invalid")]
        [WSCEnumAttribute("1170")]
        TransferCurrencyCodeIsInvalid,

        [Description("Destination id cannot be duplicated")]
        [WSCEnumAttribute("1171")]
        DestinationIdDuplicated,

        [Description("Destination id invalid")]
        [WSCEnumAttribute("1172")]
        DestinationIdInvalid,

        [Description("Invalid JSON request")]
        [WSCEnumAttribute("2100")]
        InvalidJsonRequest,

        [Description("The server is currently unavailable (overloaded or down)")]
        [WSCEnumAttribute("2101")]
        ServerUnavailable,

        [Description("Request not found")]
        [WSCEnumAttribute("2102")]
        RequestNotFound,

        [Description("Application Required")]
        [WSCEnumAttribute("2103")]
        ApplicationRequired,

        [Description("Invalid API Key")]
        [WSCEnumAttribute("2104")]
        InvalidApiKey,

        [Description("API credentials are required")]
        [WSCEnumAttribute("2105")]
        APICredentialsAreRequired,
        [Description("Please use the secret key, the public key given")]
        [WSCEnumAttribute("2106")]
        UseSecretKeyNotPublic,

        [Description("Authorization Required")]
        [WSCEnumAttribute("2107")]
        AuthorizationRequired,

        [Description("It is likely that you need to grant permission_name")]
        [WSCEnumAttribute("2108")]
        PermissionGrantRequired,

        [Description("Required inputs are invalid. Please check the currency or amount")]
        [WSCEnumAttribute("9998")]
        InvalidInputsCurrencyOrAmount,

        [Description("Internal server error")]
        [WSCEnumAttribute("9999")]
        InternalServerError,

        [Description("Card validation failed, card name can only have 10 integer values")]
        [WSCEnumAttribute("4100")]
        CardValidationFailedCardNameCanOnlyHave10IntegerValues,

        [Description("Card validation failed, Card has expired")]
        [WSCEnumAttribute("4101")]
        CardValidationFailedCardHasExpired,

        [Description("Card validation failed, cvc is too short/long")]
        [WSCEnumAttribute("4102")]
        CardValidationFailedCVCIsTooShortLong,
        #endregion

        [Description("Invalid Category.")]
        [WSCEnumAttribute("-7352")]
        InvalidCategory,


        [Description("Absher Request Faild.")]
        [WSCEnumAttribute("-7353")]
        AbsherRequestFaild,

        [Description("Absher EXPIRED.")]
        [WSCEnumAttribute("-7354")]
        AbsherEXPIRED,
        [Description("Absher UNMATCHED.")]
        [WSCEnumAttribute("-7355")]
        AbsherUNMATCHED,

        [Description("No offers available for this customer.")]
        [WSCEnumAttribute("-7356")]
        NoOffersAvailableForThisCustomer,


        [Description("This MSISDN doesn’t exist")]
        [WSCEnumAttribute("-7357")]
        ThisMSISDNDoesnNotExist,

        [Description("Reports not delivered to TCC")]
        [WSCEnumAttribute("-7440")]
        ReportsnotdeliveredtoTCC,


        [Description("Invalid Operator Tcn")]
        [WSCEnumAttribute("-7441")]
        InvalidOperatorTcn,


        [Description("No compliance record for reporter number")]
        [WSCEnumAttribute("-7442")]
        Nocompliancerecordforreporternumber,



        [Description("Error with submit feedback, please try again")]
        [WSCEnumAttribute("-7443")]
        Errorwithsubmitfeedback,

        [Description("Phone number is not eligible for the selected plan")]
        [WSCEnumAttribute("-7444")]
        MSISDNNOTELIGIBLE,

        // for semati integration
        [Description("Nafath Transaction has expired.")]
        [WSCEnumAttribute("-7888")]
        NafathTransactionHasExpired,

        [Description("Nafath service not available.")]
        [WSCEnumAttribute("-7889")]
        NafathServiceNotAvailable,

        [Description("Customer must be Saudi national or Iqama holder")]
        [WSCEnumAttribute("-7890")]
        CustomerNotSaudiOrIqmaHolder,

        [Description("Subscription can't be HBB")]
        [WSCEnumAttribute("-7891")]
        HBBSubscriptionNotAllowed,

        [Description("Validation failed. Missing required fields.")]
        [WSCEnumAttribute("-7895")]
        MissingRequiredFields,

        [Description("Error trying to fetch a booked number against the reservation Id")]
        [WSCEnumAttribute("-7896")]
        BookedNumberLookupFailed,

        [Description("Duplicate Order")]
        [WSCEnumAttribute("-7897")]
        DuplicateOrder,

        [Description("Unable to call internal service")]
        [WSCEnumAttribute("-7898")]
        UnableToCallInternalService,

        [Description("Order not found")]
        [WSCEnumAttribute("-7899")]
        OrderNotFound,
        [Description("HavePendingFamilyNumber")]
        [WSCEnumAttribute("-7900")]
        HavePendingFamilyNumber,

        [Description("There is no otp request for the number")]
        [WSCEnumAttribute("-7901")]
        NoOTPrequest,

        [Description("MaxOTPAttemptsExceeded")]
        [WSCEnumAttribute("-7902")]
        MaxOTPAttemptsExceeded,

        [Description("EmailAndPasswordMatchOTPSent")]
        [WSCEnumAttribute("-7903")]
        EmailAndPasswordMatchOTPSent,

        [Description("Civil ID is required.")]
        [WSCEnumAttribute("-7904")]
        UnpaidBillsCivilIdRequired,

        [Description("Invalid civil ID. Must be 10 digits and start with 1 (KSA citizen) or 2 (iqama holder).")]
        [WSCEnumAttribute("-7905")]
        UnpaidBillsInvalidCivilId,


        [Description("please complete your onboarding process first.")]
        [WSCEnumAttribute("-7906")]
        CompleteYourOnboarding,

        [Description("There is no promissoryNote pinding.")]
        [WSCEnumAttribute("-7907")]
        nopindingpromissoryNote,
        




    }


    public class ValidationMsg
    {

        public validationContant this[ResponseCode code]
        {
            get { return new validationContant(code); }
        }

    }
    [Serializable]
    [DataContract]
    public class validationContant
    {
        internal string Msg;
        internal string Code;
        public ResponseResult Result;
        internal string Jsonresult;
        internal string Xmlresult;
        public validationContant(ResponseCode Code)
        {

            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["IsSuccess"] == null)
            {
                HttpContext.Current.Items.Add("IsSuccess", "false");
            }
            if (HttpContext.Current != null && HttpContext.Current.Items != null)
                HttpContext.Current.Items["IsSuccess"] = "false";

            Result = new ResponseResult();

            string respCode = Code.GetWSCBankEnum<ResponseCode>();
            Msg = (new Described<ResponseCode>(Code)).ToString();

            Result.Code = int.Parse(respCode);

            if (int.Parse(respCode.Replace("API", "")) < 0 && !respCode.Contains("API"))
            {

                Result.ErrorMessage = Msg;
            }
            else
            {
                Result.IsSuccess = true;
                Result.SuccessMessage = Msg;

                if (HttpContext.Current != null && HttpContext.Current.Items != null)
                    HttpContext.Current.Items["IsSuccess"] = "true";

            }

            //  Jsonresult = JsonConvert.SerializeObject(this.Result, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        }
        #region for rest service
        //  public System.IO.Stream GenaratResultFormat()
        //{

        //    if (ClientContext.ContantType() == ContantType.Xml)
        //    {
        //        WebOperationContext.Current.OutgoingResponse.Headers["Content-Type"] = "text/xml";
        //        Xmlresult = DynamicHelper.ToXmlString(this.Result);
        //        return ("<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + Xmlresult).GetStream();
        //    }
        //    else
        //    {
        //        WebOperationContext.Current.OutgoingResponse.Headers["Content-Type"] = "application/json";
        //        Jsonresult = JsonConvert.SerializeObject(this.Result, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        //        return Jsonresult.GetStream();
        //    }


        //}
        #endregion

    }
}

