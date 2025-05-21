using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.GetUserProfile
{
    [DataContract]
    public enum eBalanceInfoNotification
    {
        [EnumMember]
        AlwaysOn = 0,
        [EnumMember]
        WhenBalanceLow = 1,
        [EnumMember]
        Never = 2,
    }

    [Serializable]
    [DataContract]
    public enum eMissedCallNotification
    {
        [EnumMember]
        On,
        [EnumMember]
        Off
    }

    [Serializable]
    [DataContract]
    public enum eAcceptPromotionalEmail
    {
        [EnumMember]
        yes = 0,
        [EnumMember]
        no = 1
    }

    [Serializable]
    [DataContract]
    public enum eAcceptPromotionalSMS
    {
        [EnumMember]
        yes = 0,
        [EnumMember]
        no = 1
    }

    [Serializable]
    [DataContract]
    public enum eDirectoryListing
    {
        [EnumMember]
        yes = 0,
        [EnumMember]
        no = 1
    }

    [Serializable]
    [DataContract]
    public enum eLanguage
    {
        [EnumMember]
        NOT_SET = -1,
        [EnumMember]
        ENGLISH = 0,
        [EnumMember]
        ARABIC = 1,
        [EnumMember]
        URDU = 2,
        [EnumMember]
        HINDI = 3,
        [EnumMember]
        BENGALI = 4,
        [EnumMember]
        MALAYALAM = 5
    }

    [Serializable]
    [DataContract]
    public enum StatusCode
    {
        [EnumMember]
        Undefined = -1,
        [EnumMember]
        Valid = 0,
        [EnumMember]
        Invalid = 1,
        [EnumMember]
        RegisteredInWSC = 2,
        [EnumMember]
        NotRegisteredInWSC = 3,
        [EnumMember]
        ValidVirginUser = 4,
        [EnumMember]
        InvalidVirginUser = 5,
        [EnumMember]
        VirginAccountActive = 6,
        [EnumMember]
        VirginAccountNotActive = 7,
        [EnumMember]
        Blocked = 8,
        [EnumMember]
        Unblocked = 9,
        [EnumMember]
        LoggedIn = 10,
        [EnumMember]
        LoggedOut = 11,
        [EnumMember]
        Success = 12,
        [EnumMember]
        Failure = 13,
        [EnumMember]
        RegisteredInWSC_Uncompleted = 14,
    }

    [Serializable]
    [DataContract]
    public enum LoginStatus
    {
        [EnumMember]
        Loggedin,
        [EnumMember]
        Faild,
        [EnumMember]
        EmailAddressNotVerfied,
        [EnumMember]
        WrongUserNameOrPassword,
        [EnumMember]
        NumberBlockedDueToFailureRetry,
        [EnumMember]
        yourPasswordIsNotSet,
        [EnumMember]
        NewlyRegistered,
    }
    [Serializable]
    [DataContract]
    public enum NobillResponseCode
    {
        [EnumMember]
        UNKNOWN_ERROR = -1,
        [EnumMember]
        OK = 0,
        [EnumMember]
        ACCESS_METHOD_NOT_FOUND = 1,
        [EnumMember]
        ACCESS_METHOD_PARAMETER_NOT_PRESENT = 2,
        [EnumMember]
        ACCOUNT_NOT_FOUND = 3,
        [EnumMember]
        ACCOUNT_NUMBER_PARAMETER_NOT_PRESENT = 4,
        [EnumMember]
        ACCOUNT_TYPE_NOT_FOUND = 5,
        [EnumMember]
        ACCOUNT_TYPE_PARAMETER_NOT_PRESENT = 6,
        [EnumMember]
        ADJUSTMENT_REASON_NOT_FOUND = 7,
        [EnumMember]
        ADJUSTMENT_REASON_PARAMETER_NOT_PRESENT = 8,
        ADJUSTMENT_TYPE_NOT_FOUND = 9,
        [EnumMember]
        ADJUSTMENT_TYPE_PARAMETER_NOT_PRESENT = 10,
        [EnumMember]
        AMOUNT_PARAMETER_NOT_PRESENT = 11,
        [EnumMember]
        CURRENCY_NOT_FOUND = 12,
        [EnumMember]
        CURRENCY_PARAMETER_NOT_PRESENT = 13,
        [EnumMember]
        CUSTOMER_KEY_PARAMETER_NOT_PRESENT = 14,
        [EnumMember]
        CUSTOMER_NOT_FOUND = 15,
        [EnumMember]
        CUSTOMER_NUMBER_PARAMETER_NOT_PRESENT = 16,
        [EnumMember]
        CUSTOMER_SERVICE_CANNOT_BE_REMOVED = 17,
        [EnumMember]
        CUSTOMER_SERVICE_NOT_ALLOWED = 18,
        [EnumMember]
        CUSTOMER_SERVICE_NOT_FOUND = 19,
        [EnumMember]
        CUSTOMER_TEMPLATE_NOT_FOUND = 20,
        [EnumMember]
        DESTINATION_ACCOUNT_NOT_FOUND = 21,
        [EnumMember]
        DESTINATION_CUSTOMER_NOT_FOUND = 22,
        [EnumMember]
        DESTINATION_PARAMETER_NOT_PRESENT = 23,
        [EnumMember]
        DESTINATION_PHONE_NUMBER_NOT_FOUND = 24,
        [EnumMember]
        DESTINATION_SUBSCRIPTION_NOT_FOUND = 25,
        [EnumMember]
        EKI_PARAMETER_NOT_PRESENT = 26,
        [EnumMember]
        ERROR_IN_SERVICE_SPECIFIC_PARAMETERS = 27,
        [EnumMember]
        FAMILY_AND_FRIENDS_ARE_NOT_ALLOWED = 28,
        [EnumMember]
        FAMILY_AND_FRIENDS_NUMBER_ALREADY_IN_LIST = 29,
        [EnumMember]
        FAMILY_AND_FRIENDS_NUMBER_BARRED = 30,
        [EnumMember]
        FAMILY_AND_FRIENDS_NUMBER_PARAM_NOT_PRESENT = 31,
        [EnumMember]
        ICCID_PARAMETER_NOT_PRESENT = 32,
        [EnumMember]
        ILLEGAL_ACCOUNT_TYPE_CHANGE = 33,
        [EnumMember]
        ILLEGAL_AMOUNT = 34,
        [EnumMember]
        ILLEGAL_BLOCKED_PARAMETER = 35,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_ACCOUNT_NUMBER = 36,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_AMOUNT = 37,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_AMOUNT_DIFF = 38,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_BATCH = 39,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_BIRTH_DATE = 40,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_CELL_PHONE_NUMBER = 41,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_CUSTOMER_NUMBER = 42,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_DEST_ACCOUNT_NUMBER = 43,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_DESTI_PHONE_NUMBER = 44,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_FAMILY_AND_FRIENDS_NUMBER = 45,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_FAX_NUMBER = 46,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_HOME_LOCATION = 47,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_HOME_PHONE_NUMBER = 48,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_ICCID = 49,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_IMSI = 50,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_INITIAL_AMOUNT = 51,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_ITEM = 52,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_NEW_AMOUNT = 53,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_NEW_PHONE_NUMBER = 54,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_OFFICE_PHONE_NUMBER = 55,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_OLD_PHONE_NUMBER = 56,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_PHONE_NUMBER = 57,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_PORT_IN = 58,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_POST_BOX = 59,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_PROPERTY_VALUE = 60,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_SERIAL_NUMBER = 61,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_SOURCE_ACCOUNT_NUMBER = 62,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_SOURCE_PHONE_NUMBER = 63,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_START_TIME = 64,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_THRESHOLD = 65,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_VOUCHER_PIN = 66,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_ZIP_CODE = 67,
        [EnumMember]
        ILLEGAL_VOUCHER_TYPE = 68,
        [EnumMember]
        IMSI_NOT_FOUND = 69,
        [EnumMember]
        IMSI_OR_ICCID_PARAMETER_NOT_PRESENT = 70,
        [EnumMember]
        IMSI_PARAMETER_NOT_PRESENT = 71,
        [EnumMember]
        INVALID_MOVE_TO_PARAMETER = 72,
        [EnumMember]
        INVALID_PORT_IN_PARAMETER = 73,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_STATUS = 74,
        [EnumMember]
        INVALID_VOUCHER_STATUS = 75,
        [EnumMember]
        KIND_PARAMETER_NOT_PRESENT = 76,
        [EnumMember]
        LOCALE_NOT_FOUND = 77,
        [EnumMember]
        LOCALE_PARAMETER_NOT_PRESENT = 78,
        [EnumMember]
        NEW_ICCID_PARAMETER_NOT_PRESENT = 79,
        [EnumMember]
        NEW_PHONE_NUMBER_IN_WRONG_STATE = 80,
        [EnumMember]
        NEW_PHONE_NUMBER_NOT_FOUND = 81,
        [EnumMember]
        NEW_PHONE_NUMBER_PARAMETER_NOT_PRESENT = 82,
        [EnumMember]
        NEW_SIM_IN_WRONG_STATE = 83,
        [EnumMember]
        NEW_SIM_NOT_FOUND = 84,
        [EnumMember]
        NO_AVAILABLE_PHONE_NUMBERS_FOUND = 85,
        [EnumMember]
        NO_AVAILABLE_SIMS_FOUND = 86,
        [EnumMember]
        NO_MORE_FAMILY_AND_FRIENDS_NUMBERS_ALLOWED = 87,
        [EnumMember]
        OLD_IMSI_PARAMETER_NOT_PRESENT = 88,
        [EnumMember]
        OLD_PHONE_NUMBER_NOT_FOUND = 89,
        [EnumMember]
        OLD_SIM_NOT_FOUND = 90,
        [EnumMember]
        PHONE_NUMBER_AND_ACCOUNT_NUMBER_PARAMETER_NOT_PRESENT = 91,
        [EnumMember]
        PHONE_NUMBER_IN_WRONG_STATE = 92,
        [EnumMember]
        PHONE_NUMBER_NOT_FOUND = 93,
        [EnumMember]
        PHONE_NUMBER_NOT_IN_PORTED_OUT_STATE = 94,
        [EnumMember]
        PHONE_NUMBER_OR_ACCOUNT_NUMBER_PARAMETER_NOT_PRESENT = 95,
        [EnumMember]
        PHONE_NUMBER_PARAMETER_NOT_PRESENT = 96,
        [EnumMember]
        PORT_IN_PARAMETER_NOT_PRESENT = 97,
        [EnumMember]
        PROPERTY_NAME_PARAMETER_NOT_PRESENT = 98,
        [EnumMember]
        PROPERTY_TYPE_NOT_ALLOWED = 99,
        [EnumMember]
        PROPERTY_TYPE_NOT_FOUND = 100,
        [EnumMember]
        PROPERTY_VALUE_NOT_ALLOWED = 101,
        [EnumMember]
        REFERENCE_ID_NOT_FOUND = 102,
        [EnumMember]
        RETAILER_NOT_FOUND = 103,
        [EnumMember]
        RETAILER_PARAMETER_NOT_PRESENT = 104,
        [EnumMember]
        SERIAL_NUMBER_PARAMETER_NOT_PRESENT = 105,
        [EnumMember]
        SERVICE_NAME_PARAMETER_NOT_PRESENT = 106,
        [EnumMember]
        SIM_CARDS_NOT_MANAGED_BY_NOBILL = 107,
        [EnumMember]
        SIM_ILLEGAL_STATUS = 108,
        [EnumMember]
        SIM_NOT_FOUND = 109,
        [EnumMember]
        SOG_NO_ROUTING = 110,
        [EnumMember]
        SOG_OPERATION_FAILED_NOT_RECOVERED = 111,
        [EnumMember]
        SOG_OPERATION_FAILED_RECOVERED = 112,
        [EnumMember]
        SOURCE_ACCOUNT_NOT_FOUND = 113,
        [EnumMember]
        SOURCE_AND_DESTINATION_IS_THE_SAME_ACCOUNT = 114,
        [EnumMember]
        SOURCE_AND_DESTINATION_IS_THE_SAME_CUSTOMER = 115,
        [EnumMember]
        SOURCE_PARAMETER_NOT_PRESENT = 116,
        [EnumMember]
        SOURCE_PHONE_NUMBER_NOT_FOUND = 117,
        [EnumMember]
        SOURCE_SUBSCRIPTION_NOT_FOUND = 118,
        [EnumMember]
        SPECIFIED_AMOUNT_IS_NOT_AVAILABLE_AT_SOURCE = 119,
        [EnumMember]
        START_TIME_PARAMETER_NOT_PRESENT = 120,
        [EnumMember]
        SUBSCRIPTION_NOT_FOUND = 121,
        [EnumMember]
        SUBSCRIPTION_TERMINATED = 122,
        [EnumMember]
        SUBSCRIPTION_TYPE_NOT_FOUND = 123,
        [EnumMember]
        SUBSCRIPTION_TYPE_PARAMETER_NOT_PRESENT = 124,
        [EnumMember]
        TEMPLATE_NAME_PARAMETER_NOT_PRESENT = 125,
        [EnumMember]
        TEMPLATE_NOT_SUITABLE = 126,
        [EnumMember]
        VOUCHER_HAS_ALREADY_BEEN_USED = 127,
        [EnumMember]
        VOUCHER_HAS_EXPIRED = 128,
        [EnumMember]
        VOUCHER_NOT_FOUND = 129,
        [EnumMember]
        VOUCHER_PIN_PARAMETER_NOT_PRESENT = 130,
        [EnumMember]
        VOUCHER_TYPE_NOT_FOUND = 131,
        [EnumMember]
        VOUCHER_TYPE_PARAMETER_NOT_PRESENT = 132,
        [EnumMember]
        WRONG_VOUCHER_PIN = 133,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_SUBSCRIPTION_STATUS = 134,
        [EnumMember]
        VOUCHER_TYPE_NOT_ALLOWED = 135,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_FINALIZE_ADJUSTMENT = 136,
        [EnumMember]
        STATUS_PARAMETER_NOT_PRESENT = 137,
        [EnumMember]
        REFERENCE_ID_PARAMETER_NOT_PRESENT = 138,
        [EnumMember]
        BATCH_PARAMETER_NOT_PRESENT = 139,
        [EnumMember]
        ITEM_PARAMETER_NOT_PRESENT = 140,
        [EnumMember]
        USERNAME_NOT_FOUND = 142,
        [EnumMember]
        VOUCHER_CREATION_TYPE_NOT_ALLOWED = 143,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_END_TIME = 144,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_RECORD_TYPE = 145,
        [EnumMember]
        FAMILY_AND_FRIEND_NOT_FOUND = 146,
        [EnumMember]
        SUBSCRIPTION_IN_WRONG_STATE = 153,
        [EnumMember]
        INSUFFICIENT_FUNDS = 154,
        [EnumMember]
        CUSTOMER_SERVICE_ALREADY_EXISTS = 155,
        [EnumMember]
        ILLEGAL_VALUE_TYPE = 156,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_VALUE_DIFF = 157,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_COUNTER_ID = 158,
        [EnumMember]
        COUNTER_NOT_FOUND = 159,
        [EnumMember]
        COUNTER_TYPE_NOT_FOUND = 160,
        [EnumMember]
        COUNTER_TYPE_PARAMETER_NOT_PRESENT = 161,
        [EnumMember]
        VALUE_DIFF_PARAMETER_NOT_PRESENT = 162,
        [EnumMember]
        PROPERTY_VALUE_PARAMETER_NOT_PRESENT = 163,
        [EnumMember]
        UPPER_LIMIT_EXCEEDED = 164,
        [EnumMember]
        EXPIRYDATE_IN_PAST = 165,
        [EnumMember]
        EXPIRYDATE_ILLEGAL_FORMAT = 166,
        [EnumMember]
        PAYMENTDAY_NOT_IN_PERIOD = 167,
        [EnumMember]
        PAYMENTDAY_LIMIT_EXCEEDED = 168,
        [EnumMember]
        PAYMENTDAY_ILLEGAL_FORMAT = 169,
        [EnumMember]
        REFILL_NOT_ALLOWED = 170,
        [EnumMember]
        EXPIRYDATE_NOT_ALLOWED = 171,
        [EnumMember]
        PAYMENTDAY_NOT_ALLOWED = 172,
        [EnumMember]
        CONCURRENT_UPDATE_DETECTED = 173,
        [EnumMember]
        PHONE_NUMBER_ALREADY_EXISTS = 174,
        [EnumMember]
        PHONE_NUMBER_OR_IMSI_OR_ICCID_PARAMETER_NOT_PRESENT = 175,
        [EnumMember]
        ICCID_NOT_FOUND = 176,
        [EnumMember]
        NUMBER_SERIES_NOT_FOUND = 177,
        [EnumMember]
        BILL_GROUP_NOT_FOUND = 178,
        [EnumMember]
        ACCOUNT_TYPE_NOT_BILLABLE = 179,
        [EnumMember]
        CHANGE_SCHEDULE_PARAMETER_NOT_PRESENT = 180,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_CHANGE_SCHEDULE = 181,
        [EnumMember]
        NEXTPAYMENTDATE_IN_PAST = 182,
        [EnumMember]
        NEXTPAYMENTDATE_TOO_FAR_IN_FUTURE = 183,
        [EnumMember]
        NEXTPAYMENTDATE_ILLEGAL_FORMAT = 184,
        [EnumMember]
        SUBSCRIPTION_STATE_NOT_KNOWN = 185,
        [EnumMember]
        SUBSCRIPTION_STATE_TRANSITION_NOT_ALLOWED = 186,
        [EnumMember]
        EXTENSION_INTERVAL_PARAMETER_NOT_PRESENT = 187,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_EXTENSION_INTERVAL_PARAMETER = 188,
        [EnumMember]
        EXTENSION_TYPE_PARAMETER_NOT_PRESENT = 189,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_EXTENSION_TYPE_PARAMETER = 190,
        [EnumMember]
        PHONE_OR_CUSTOMER_OR_ACCOUNT_NUMBER_PARAMETER_NOT_PRESENT = 191,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_KIND_PARAMETER = 192,
        [EnumMember]
        SIM_ALREADY_EXISTS = 193,
        [EnumMember]
        ACCESS_TYPE_NOT_ALLOWED = 195,
        [EnumMember]
        BILL_GROUP_NOT_ALLOWED = 196,
        [EnumMember]
        BILL_GROUP_REMOVAL_NOT_ALLOWED = 197,
        [EnumMember]
        ACCOUNT_TYPE_OR_BILL_GROUP_CHANGE_NOT_ALLOWED = 198,
        [EnumMember]
        BILL_GROUP_PARAMETER_NOT_PRESENT = 199,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_DATE = 200,
        [EnumMember]
        MISSING_PARAMETERS_FOR_PORT_IN_ORDER = 201,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_INDIVIDUAL_LOWER_LIMIT = 202,
        [EnumMember]
        LICENSED_FEATURE = 203,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_USERNAME = 204,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_PASSWORD = 205,
        [EnumMember]
        USERNAME_ALREADY_EXISTS = 206,
        [EnumMember]
        PARTIAL_VOUCHER_REFILL_NOT_ALLOWED = 207,
        [EnumMember]
        SOURCE_COUNTER_NOT_FOUND = 208,
        [EnumMember]
        DESTINATION_COUNTER_NOT_FOUND = 209,
        [EnumMember]
        SOURCE_AND_TARGET_OF_DIFFERENT_VALUE_TYPES = 210,
        [EnumMember]
        SUBSCRIPTION_KEY_PARAMETER_NOT_PRESENT = 211,
        [EnumMember]
        USERNAME_OR_PASSWORD_PARAMETER_NOT_PRESENT = 212,
        [EnumMember]
        INDIVIDUAL_PERIOD_ENDDAY_PARAMETER_NOT_PRESENT = 213,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_INDIVIDUAL_PERIOD_ENDDAY = 214,


        // Response codes for Nobill APIs 
        // create_customer_service  , [EnumMember] modify_customer_service  , [EnumMember] customer_service_data
        [EnumMember]
        MAX_AMOUNT_PARAMETER_INVALID = 1300,
        [EnumMember]
        PIN_PARAMETER_INVALID = 1301,


        // Nobill API submit_sm Response codes...
        [EnumMember]
        SUBMIT_SM_COMMAND_STATUS_NO_ERROR = 0,
        [EnumMember]
        SUBMIT_SM_COMMAND_STATUS_ERROR = 1,


        // Nobill API subscription_data status codes...
        [EnumMember]
        SUBSCRIPTION_DATA_STATUS_ACTIVE_IN_USE = 3,
        [EnumMember]
        SUBSCRIPTION_DATA_STATUS_ACTIVE_COOLING = 4,
        [EnumMember]
        SUBSCRIPTION_DATA_STATUS_ACTIVE_COLD = 5,


        //Nobill API available_numbers Response codes
        [EnumMember]
        ILLEGAL_FORMAT_FOR_FROM_PHONE_NUMBER = 1100,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_MAX_NUMBERS = 1101,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_SEARCH_PATTERN = 1102,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_EXCLUDE_NUMBERS_RETURNED_WITHIN = 1103,
        [EnumMember]
        ILLEGAL_FORMAT_FOR_GOLDNUMBERLEVEL = 1104,


        //Nobill API reserve_phonenumbers
        [EnumMember]
        ILLEGAL_PHONE_NUMBER_RANGE = 215,
        [EnumMember]
        PHONE_NUMBER_ALREADY_RESERVED = 216
    }
    [Serializable]
    [DataContract]
    public class StatusInformation
    {
        [DataMember]
        public StatusCode Status;
        [DataMember]
        public string Message;
    }
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }
    [Serializable]
    [DataContract]
    public class LoginData : ReturnResponse
    {
        public RegistrationValidationResponse ValidationResponse { get; set; }
        [DataMember]
        public UserProfileData Profile { get; set; }

        [DataMember]
        public string SessionID { get; set; }
        [DataMember]
        public string ReleaseBlockedTime { get; set; }
        public LoginData()
        {
            ValidationResponse = new RegistrationValidationResponse();
            Profile = new UserProfileData();
        }
    }

    [Serializable]
    [DataContract]
    public class LoginDatav2 : ReturnResponse
    {
        public RegistrationValidationResponse ValidationResponse { get; set; }
        [DataMember]
        public UserProfileDataV2 Profile { get; set; }

        [DataMember]
        public string SessionID { get; set; }
        [DataMember]
        public string ReleaseBlockedTime { get; set; }
        [DataMember]
        public string IdNumber { get; set; }
        public LoginDatav2()
        {
            ValidationResponse = new RegistrationValidationResponse();
            Profile = new UserProfileDataV2();
        }
    }
    [Serializable]
    [DataContract]
    public class RegistrationValidationResponse
    {
        public LoginStatus loginStatus;

        public StatusCode VirginUserStatus;

        public StatusCode VirginAccountStatus;

        public int CustomerNumber;

        public DateTime DateOfBirth;

        public StatusCode WSCUserStatus;

        public NumberBlockResponse PreRegistrationStatus;

        public NobillResponseCode NobillResponseCode;

        public StatusInformation Result;
        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string ReleaseBlockedTime { get; set; }
        [DataMember]
        public string SessionID { get; set; }
        [DataMember]
        public string IdNumber { get; set; }
    }
    [Serializable]
    [DataContract]
    public class NumberBlockResponse
    {
        [DataMember]
        public StatusCode NumberStatus;
        [DataMember]
        public int TotalAllowedAttempts;
        [DataMember]
        public int TotalFailedAttempts;
        [DataMember]
        public int BlockingDuration;
        [DataMember]
        public DateTime ReleaseTime;
    }

    [Serializable]
    [DataContract]
    public class UserProfileData
    {
        [DataMember]
        public int UID { get; set; }
        [DataMember]
        public decimal MaximumCreditTransferAmount { get; set; }
        [DataMember]
        public string EmailAddress { get; set; }
        [DataMember]
        public string AlternatePhone { get; set; }
        [DataMember]
        public string PUK1Code { get; set; }

        public string WSCAccountPassword { get; set; }

        public eDirectoryListing eIncludeInDirectoryListings { get; set; }

        public eAcceptPromotionalEmail eAcceptPromotionalEmail { get; set; }

        public eAcceptPromotionalSMS eAcceptPromotionalSMS { get; set; }

        public eLanguage eMessagingLanguagePreference { get; set; }

        public eLanguage eSpokenLanguage { get; set; }


        [DataMember]
        public string IncludeInDirectoryListings { get; set; }
        [DataMember]
        public string AcceptPromotionalEmail { get; set; }
        [DataMember]
        public string AcceptPromotionalSMS { get; set; }
        [DataMember]
        public string MessagingLanguagePreference { get; set; }
        [DataMember]
        public string SpokenLanguage { get; set; }
        public string CreditTransferPassword { get; set; }
        public eBalanceInfoNotification eBalanceInformation { get; set; }
        public eMissedCallNotification eMissedCallNotificationStatus { get; set; }
        [DataMember]
        public string BalanceInformation { get; set; }
        [DataMember]
        public string MissedCallNotificationStatus { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public string BirthDate { get; set; }
        [DataMember]
        public string AccountNumber { get; set; }
        [DataMember]
        public string PhotoURL { get; set; }
        [DataMember]
        public bool isSocialLogin { get; set; }
        [DataMember]
        public bool isPasswordSet { get; set; }
        [DataMember]
        public bool isSubscribed { get; set; }
        [DataMember]
        public string JoiningDate { get; set; }
        [DataMember]
        public bool AnyFrozenNumber { get; set; }
        [DataMember]
        public int FlowStatus { get; set; }
        [DataMember]
        public string nationality { get; set; }
        [DataMember]
        public string gender { get; set; }
        [DataMember]
        public bool force_3ds { get; set; }
        [DataMember]
        public int IDStatus { get; set; }
        [DataMember]
        public int IDType { get; set; }
        [DataMember]
        public string IDRenewDate { get; set; }
        [DataMember]
        public string IDExpiryDate { get; set; }
        [DataMember]
        public string SuspensionDate { get; set; }
        [DataMember]
        public string INTerminationDate { get; set; }
        [DataMember]
        public int ScheduledAction { get; set; }
        [DataMember]
        public string ScheduledActionDate { get; set; }
        [DataMember]
        public bool IsUnderRecurringPaymentAge { get; set; }
        [DataMember]
        public string RefererCode { get; set; }
        [DataMember]
        public VATDetails VATDetails { get; set; }

        [DataMember]
        public bool IsEmailVerified { get; set; }

        [DataMember]
        public string CardExpiryDate { get; set; }

        [DataMember]
        public Dictionary<string, bool> FlowStatusFlages { get; set; }

        public UserProfileData()
            : base()
        {
            VATDetails = new VATDetails
            {
                TaxRegistrationNumber = string.Empty,
                CompanyName = string.Empty,
                CompanyAddress = string.Empty
            };
            FlowStatusFlages = new Dictionary<string, bool>();
        }
        [DataMember]
        public string OwnerName { get; set; }
        [DataMember]
        public string OwnerEmail { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UserProfileDataV2
    {
        [DataMember]
        public int UID { get; set; }
        [DataMember]
        public decimal MaximumCreditTransferAmount { get; set; }
        [DataMember]
        public string EmailAddress { get; set; }
        [DataMember]
        public bool is_email_generated { get; set; }
        [DataMember]
        public string AlternatePhone { get; set; }
        [DataMember]
        public string PUK1Code { get; set; }

        public string WSCAccountPassword { get; set; }
      

        public eDirectoryListing eIncludeInDirectoryListings { get; set; }

        public eAcceptPromotionalEmail eAcceptPromotionalEmail { get; set; }

        public eAcceptPromotionalSMS eAcceptPromotionalSMS { get; set; }

        public eLanguage eMessagingLanguagePreference { get; set; }

        public eLanguage eSpokenLanguage { get; set; }


        [DataMember]
        public string IncludeInDirectoryListings { get; set; }
        [DataMember]
        public string AcceptPromotionalEmail { get; set; }
        [DataMember]
        public string AcceptPromotionalSMS { get; set; }
        [DataMember]
        public string MessagingLanguagePreference { get; set; }
        [DataMember]
        public string SpokenLanguage { get; set; }
        public string CreditTransferPassword { get; set; }
        public eBalanceInfoNotification eBalanceInformation { get; set; }
        public eMissedCallNotification eMissedCallNotificationStatus { get; set; }
        [DataMember]
        public string BalanceInformation { get; set; }
        [DataMember]
        public string MissedCallNotificationStatus { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public string BirthDate { get; set; }
        [DataMember]
        public string AccountNumber { get; set; }
        [DataMember]
        public string PhotoURL { get; set; }
        [DataMember]
        public bool isSocialLogin { get; set; }
        [DataMember]
        public bool isPasswordSet { get; set; }
        [DataMember]
        public bool isSubscribed { get; set; }
        [DataMember]
        public string JoiningDate { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public bool AnyFrozenNumber { get; set; }
        [DataMember]
        public int FlowStatus { get; set; }
        [DataMember]
        public string nationality { get; set; }
        [DataMember]
        public string gender { get; set; }
        [DataMember]
        public bool force_3ds { get; set; }
        [DataMember]
        public int IDStatus { get; set; }
        [DataMember]
        public int IDType { get; set; }
        [DataMember]
        public string IDRenewDate { get; set; }
        [DataMember]
        public string IDExpiryDate { get; set; }
        [DataMember]
        public string SuspensionDate { get; set; }
        [DataMember]
        public string INTerminationDate { get; set; }
        [DataMember]
        public int ScheduledAction { get; set; }
        [DataMember]
        public string ScheduledActionDate { get; set; }
        [DataMember]
        public bool IsUnderRecurringPaymentAge { get; set; }
        [DataMember]
        public string RefererCode { get; set; }
        [DataMember]
        public VATDetails VATDetails { get; set; }

        [DataMember]
        public bool IsEmailVerified { get; set; }

        [DataMember]
        public string CardExpiryDate { get; set; }
        [DataMember]
        public string TypeId { get; set; }

        [DataMember]
        public Dictionary<string, bool> FlowStatusFlages { get; set; }

        public UserProfileDataV2()
            : base()
        {
            VATDetails = new VATDetails
            {
                TaxRegistrationNumber = string.Empty,
                CompanyName = string.Empty,
                CompanyAddress = string.Empty
            };
            FlowStatusFlages = new Dictionary<string, bool>();
        }
        [DataMember]
        public string OwnerName { get; set; }
        [DataMember]
        public string OwnerEmail { get; set; }
        [DataMember]
        public string PassportID { get; set; }
        [DataMember]
        public string isoCode { get; set; }
    }


    [Serializable]
    [DataContract]
    public class GetFlowStatusResponse : ReturnResponse
    {
        [DataMember]
        public int Status { set; get; }
        [DataMember]
        public bool IsCustomerAssisted { set; get; }
        [DataMember]
        public bool force_3ds { get; set; }
        [DataMember]
        public Dictionary<string, bool> FlowStatusFlages { get; set; }
        public GetFlowStatusResponse() : base()
        {
            FlowStatusFlages = new Dictionary<string, bool>();
        }
    }

    [Serializable]
    [DataContract]
    public class GetFlowStatusV2Response : ReturnResponse
    {
        [DataMember]
        public int Status { set; get; }
        [DataMember]
        public bool IsCustomerAssisted { set; get; }
        [DataMember]
        public bool force_3ds { get; set; }
        [DataMember]
        public string ProdactCode { get; set; }
        [DataMember]
        public string PendingEmail { get; set; }
        [DataMember]
        public string TagName { get; set; }
        [DataMember]
        public Dictionary<string, bool> FlowStatusFlags { get; set; }
        public GetFlowStatusV2Response() : base()
        {
            FlowStatusFlags = new Dictionary<string, bool>();
        }
    }

    [Serializable]
    [DataContract]
    public class GetFlowStatusV4Response : ReturnResponse
    {

        [DataMember]
        public Dictionary<string, bool> FlowStatusFlags { get; set; }
        public GetFlowStatusV4Response() : base()
        {
            FlowStatusFlags = new Dictionary<string, bool>();
        }
    }

    [Serializable]
    [DataContract]
    public class IspasswordSetResponse : ReturnResponse
    {
        [DataMember]
        public bool IsPasswordSet { set; get; }

    }


    [Serializable]
    [DataContract]
    public class IsDigitalOfferResponse : ReturnResponse
    {
        [DataMember]
        public bool IsDigitalOffer { set; get; }

    }


    public class VATDetails
    {
        [DataMember]
        public string CompanyName { set; get; }
        [DataMember]
        public string CompanyAddress { set; get; }
        [DataMember]
        public string TaxRegistrationNumber { set; get; }
    }



    [DataContract]
    [Serializable]
    public class Flage
    {
        [DataMember]
        public string Key { get; set; }
        [DataMember]
        public bool Value { get; set; }
    }


    [Serializable]
    [DataContract]
    public class PromotionIDs
    {
        [DataMember]
        public int PromotionId { get; set; }

        [DataMember]
        public string PluginCode { set; get; }

    }

    [Serializable]
    [DataContract]
    public class LineValidityStatusResponse : ReturnResponse
    {
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public string Status { get; set; }

    }
}
