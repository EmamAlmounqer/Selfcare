using System;
using System.Collections.Generic;
using System.Linq;

using System.Dynamic;
using System.Text;


using System.ServiceModel.Web;
using System.Text.RegularExpressions;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace LP.WSC.DataContracts
{
    [Serializable]
    [DataContract]
    public class ResponseResult
    {
        [DataMember]
        public bool IsSuccess { get; set; }
        [DataMember]
        public string SuccessMessage { get; set; }
        [DataMember]
        public int Code { get; set; }
        [DataMember]
        public string ErrorMessage { get; set; }


        public ResponseResult()
        {

            IsSuccess = false;
            SuccessMessage = string.Empty;
            Code = 0;
            ErrorMessage = string.Empty;
        }


    }

    [Serializable]
    [DataContract]

    public abstract class ReturnedResult<T>
    {
        [DataMember]
        public ResponseResult response { get; set; }
        public List<T> ListResult { get; set; }
    }


    [Serializable]
    [DataContract]
    public abstract class ReturnResponse
    {
        [DataMember]
        public ResponseResult Response { get; set; }

        public ReturnResponse()
        {
            Response = new ResponseResult();
        }

    }

    [Serializable]
    [DataContract]
    public class RegisterResponse : ReturnResponse
    {
        [DataMember]
        public string SessionId { set; get; }

    }
    [Serializable]
    [DataContract]
    public class CheckEmailResponse : ReturnResponse
    {
        [DataMember]
        public int? EmailStatusCode { set; get; }
        [DataMember]
        public string EmailStatus { set; get; }
    }

    //public class CRMResponse : ReturnResponse
    //{


    //    [DataMember]
    //    public string WebServiceName { get; set; }
    //    [DataMember]
    //    public string WebServiceMethodName { get; set; }
    //    [DataMember]
    //    public string ErrorCode { get; set; }
    //    [DataMember]
    //    public string ErrorMessage { get; set; }
    //    [DataMember]
    //    public string ResultValue { get; set; }
    //}
    [Serializable]
    [DataContract]
    [XmlRoot("CRMResponse")]
    public class CRMResponse
    {
        [XmlElement("WebServiceName")]
        public string WebServiceName { get; set; }
        [XmlElement("WebServiceMethodName")]
        public string WebServiceMethodName { get; set; }
        [XmlElement("ErrorCode")]
        public string ErrorCode { get; set; }
        [XmlElement("ErrorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement("ResultValue")]
        public string ResultValue { get; set; }
    }


    [Serializable]
    [DataContract]
    [XmlRoot("CRMResponse")]
    public class CRM_YouSave
    {
        [XmlElement("WebServiceName")]
        public string WebServiceName { get; set; }
        [XmlElement("WebServiceMethodName")]
        public string WebServiceMethodName { get; set; }
        [XmlElement("ErrorCode")]
        public string ErrorCode { get; set; }
        [XmlElement("ErrorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement("Results")]
        public Results Results { get; set; }
    }


    [Serializable]
    [DataContract]
    public class Results
    {
        [XmlElement("SavedAmount")]
        public string SavedAmount { get; set; }
        [XmlElement("Balance")]
        public string Balance { get; set; }
    }


    [Serializable]
    [DataContract]
    public class umsprot
    {
        [XmlElement("exec_rsp")]
        public exec_rsp exec_rsp { get; set; }
    }

    public class exec_rsp
    {
        [XmlElement("data", Order = 1)]
        public string ErrorCode { get; set; }
        [XmlElement("data", Order = 2)]
        public string ErrorMessage { get; set; }
        [XmlElement("data", Order = 3)]
        public string ResultValue { get; set; }
        [XmlElement("data", Order = 4)]
        public string Value { get; set; }
        [XmlElement("data", Order = 5)]
        public string CreditLimit { get; set; }
        [XmlAttribute("result")]
        public string result { get; set; }
    }


    #region SnowWite

    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "root", Namespace = "", IsNullable = false)]
    public partial class InitSessionResponse
    {

        private rootWs_properties ws_propertiesField;

        private InitSessionResponse_results ws_resultsField;

        /// <remarks/>
        public rootWs_properties ws_properties
        {
            get
            {
                return this.ws_propertiesField;
            }
            set
            {
                this.ws_propertiesField = value;
            }
        }

        /// <remarks/>
        public InitSessionResponse_results ws_results
        {
            get
            {
                return this.ws_resultsField;
            }
            set
            {
                this.ws_resultsField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class rootWs_properties
    {

        private string ws_statusField;

        private string ws_formatField;

        private string ws_quantityField;

        private string error_messageField;

        private string error_full_messageField;

        private string error_detailsField;

        private string error_codeField;

        /// <remarks/>
        public string ws_status
        {
            get
            {
                return this.ws_statusField;
            }
            set
            {
                this.ws_statusField = value;
            }
        }

        /// <remarks/>
        public string ws_format
        {
            get
            {
                return this.ws_formatField;
            }
            set
            {
                this.ws_formatField = value;
            }
        }

        /// <remarks/>
        public string ws_quantity
        {
            get
            {
                return this.ws_quantityField;
            }
            set
            {
                this.ws_quantityField = value;
            }
        }

        /// <remarks/>
        public string error_message
        {
            get
            {
                return this.error_messageField;
            }
            set
            {
                this.error_messageField = value;
            }
        }

        /// <remarks/>
        public string error_full_message
        {
            get
            {
                return this.error_full_messageField;
            }
            set
            {
                this.error_full_messageField = value;
            }
        }

        /// <remarks/>
        public string error_details
        {
            get
            {
                return this.error_detailsField;
            }
            set
            {
                this.error_detailsField = value;
            }
        }

        /// <remarks/>
        public string error_code
        {
            get
            {
                return this.error_codeField;
            }
            set
            {
                this.error_codeField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class InitSessionResponse_results
    {

        private string apiVersionField;

        private string randomstringField;

        private string timestampField;

        private string sessionidField;

        private string serverField;

        private string server_idField;

        private string server_nameField;

        private string server_ipField;

        /// <remarks/>
        public string apiVersion
        {
            get
            {
                return this.apiVersionField;
            }
            set
            {
                this.apiVersionField = value;
            }
        }

        /// <remarks/>
        public string randomstring
        {
            get
            {
                return this.randomstringField;
            }
            set
            {
                this.randomstringField = value;
            }
        }

        /// <remarks/>
        public string timestamp
        {
            get
            {
                return this.timestampField;
            }
            set
            {
                this.timestampField = value;
            }
        }

        /// <remarks/>
        public string sessionid
        {
            get
            {
                return this.sessionidField;
            }
            set
            {
                this.sessionidField = value;
            }
        }

        /// <remarks/>
        public string server
        {
            get
            {
                return this.serverField;
            }
            set
            {
                this.serverField = value;
            }
        }

        /// <remarks/>
        public string server_id
        {
            get
            {
                return this.server_idField;
            }
            set
            {
                this.server_idField = value;
            }
        }

        /// <remarks/>
        public string server_name
        {
            get
            {
                return this.server_nameField;
            }
            set
            {
                this.server_nameField = value;
            }
        }

        /// <remarks/>
        public string server_ip
        {
            get
            {
                return this.server_ipField;
            }
            set
            {
                this.server_ipField = value;
            }
        }
    }


    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "root", Namespace = "", IsNullable = false)]
    public partial class StartSessionResponse
    {

        private rootWs_properties ws_propertiesField;

        private StartSessionResponse_results ws_resultsField;

        /// <remarks/>
        public rootWs_properties ws_properties
        {
            get
            {
                return this.ws_propertiesField;
            }
            set
            {
                this.ws_propertiesField = value;
            }
        }

        /// <remarks/>
        public StartSessionResponse_results ws_results
        {
            get
            {
                return this.ws_resultsField;
            }
            set
            {
                this.ws_resultsField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class StartSessionResponse_results
    {

        private string authenticationField;

        private string buddy_checkField;

        /// <remarks/>
        public string authentication
        {
            get
            {
                return this.authenticationField;
            }
            set
            {
                this.authenticationField = value;
            }
        }

        /// <remarks/>
        public string buddy_check
        {
            get
            {
                return this.buddy_checkField;
            }
            set
            {
                this.buddy_checkField = value;
            }
        }
    }


    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "root", Namespace = "", IsNullable = false)]
    public partial class AddBuddiesResponse
    {

        private rootWs_properties ws_propertiesField;

        private AddBuddies_results ws_resultsField;

        /// <remarks/>
        public rootWs_properties ws_properties
        {
            get
            {
                return this.ws_propertiesField;
            }
            set
            {
                this.ws_propertiesField = value;
            }
        }

        /// <remarks/>
        public AddBuddies_results ws_results
        {
            get
            {
                return this.ws_resultsField;
            }
            set
            {
                this.ws_resultsField = value;
            }
        }
    }

    /// <remarks/>


    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AddBuddies_results
    {

        private string ws_resultField;

        /// <remarks/>
        public string ws_result
        {
            get
            {
                return this.ws_resultField;
            }
            set
            {
                this.ws_resultField = value;
            }
        }
    }


    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "root", Namespace = "", IsNullable = false)]
    public partial class DisableBuddyResponse
    {

        private rootWs_properties ws_propertiesField;

        private DisableBuddy_results ws_resultsField;

        /// <remarks/>
        public rootWs_properties ws_properties
        {
            get
            {
                return this.ws_propertiesField;
            }
            set
            {
                this.ws_propertiesField = value;
            }
        }

        /// <remarks/>
        public DisableBuddy_results ws_results
        {
            get
            {
                return this.ws_resultsField;
            }
            set
            {
                this.ws_resultsField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class DisableBuddy_results
    {

        private string ws_resultField;

        /// <remarks/>
        public string ws_result
        {
            get
            {
                return this.ws_resultField;
            }
            set
            {
                this.ws_resultField = value;
            }
        }
    }


    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "root", Namespace = "", IsNullable = false)]
    public partial class AddSubscription
    {

        private rootWs_properties ws_propertiesField;

        private AddSubscription_results ws_resultsField;

        /// <remarks/>
        public rootWs_properties ws_properties
        {
            get
            {
                return this.ws_propertiesField;
            }
            set
            {
                this.ws_propertiesField = value;
            }
        }

        /// <remarks/>
        public AddSubscription_results ws_results
        {
            get
            {
                return this.ws_resultsField;
            }
            set
            {
                this.ws_resultsField = value;
            }
        }
    }



    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class AddSubscription_results
    {

        private bool ws_resultField;

        /// <remarks/>
        public bool ws_result
        {
            get
            {
                return this.ws_resultField;
            }
            set
            {
                this.ws_resultField = value;
            }
        }
    }

    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(ElementName = "root", Namespace = "", IsNullable = false)]
    public partial class SnowiteLoginResponse
    {

        private rootWs_properties ws_propertiesField;

        private LoginResponse_results ws_resultsField;

        /// <remarks/>
        public rootWs_properties ws_properties
        {
            get
            {
                return this.ws_propertiesField;
            }
            set
            {
                this.ws_propertiesField = value;
            }
        }

        /// <remarks/>
        public LoginResponse_results ws_results
        {
            get
            {
                return this.ws_resultsField;
            }
            set
            {
                this.ws_resultsField = value;
            }
        }
    }

    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class LoginResponse_results
    {

        private LoginResponse_resultsItem_0 item_0Field;

        /// <remarks/>
        public LoginResponse_resultsItem_0 item_0
        {
            get
            {
                return this.item_0Field;
            }
            set
            {
                this.item_0Field = value;
            }
        }
    }


    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class LoginResponse_resultsItem_0
    {

        private rootWs_resultsItem_0Buddy buddyField;

        private rootWs_resultsItem_0Optins optinsField;

        /// <remarks/>
        public rootWs_resultsItem_0Buddy buddy
        {
            get
            {
                return this.buddyField;
            }
            set
            {
                this.buddyField = value;
            }
        }

        /// <remarks/>
        public rootWs_resultsItem_0Optins optins
        {
            get
            {
                return this.optinsField;
            }
            set
            {
                this.optinsField = value;
            }
        }
    }

    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class rootWs_resultsItem_0Buddy
    {

        private rootWs_resultsItem_0BuddyItem_0 item_0Field;

        /// <remarks/>
        public rootWs_resultsItem_0BuddyItem_0 item_0
        {
            get
            {
                return this.item_0Field;
            }
            set
            {
                this.item_0Field = value;
            }
        }
    }

    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class rootWs_resultsItem_0BuddyItem_0
    {

        private string db_timeField;

        private string buddy_idField;

        private string loginField;

        private string pseudoField;

        private string civilityField;

        private string first_nameField;

        private string last_nameField;

        private string avatarField;

        private string emailField;

        private string phoneField;

        private string addressField;

        private string address2Field;

        private string zipField;

        private string cityField;

        private string birthdateField;

        private string nb_friendsField;

        private string nb_playlistsField;

        private string cloud_optionField;

        private string cloud_tracks_quantityField;

        private string cloud_tracks_sizeField;

        private string optinField;

        private string mailingField;

        private string mailing_genre_idField;

        private string snowkeyField;

        private string admin_multipassField;

        private string categoryField;

        private string statusField;

        private string subscriptionField;

        private string expiration_dateField;

        private string cb_expirationField;

        private string cb_validityField;

        private string cb_hashcodeField;

        private string activityField;

        private string status_profileField;

        private string status_libraryField;

        private string status_activityField;

        private string status_friendsField;

        private string facebook_idField;

        private string moderation_statusField;

        private string moderation_loginField;

        private string moderation_avatarField;

        private string tribe_idField;

        private string nb_connectionField;

        private string last_session_idField;

        private string last_accessField;

        private string last_update_dateField;

        private string last_synchro_dateField;

        private string last_reinit_dateField;

        private string status_snowite_notificationField;

        private string status_facebook_notificationField;

        private string buddy_checkField;

        private string snowite_notificationField;

        private string facebook_notificationField;

        /// <remarks/>
        public string db_time
        {
            get
            {
                return this.db_timeField;
            }
            set
            {
                this.db_timeField = value;
            }
        }

        /// <remarks/>
        public string buddy_id
        {
            get
            {
                return this.buddy_idField;
            }
            set
            {
                this.buddy_idField = value;
            }
        }

        /// <remarks/>
        public string login
        {
            get
            {
                return this.loginField;
            }
            set
            {
                this.loginField = value;
            }
        }

        /// <remarks/>
        public string pseudo
        {
            get
            {
                return this.pseudoField;
            }
            set
            {
                this.pseudoField = value;
            }
        }

        /// <remarks/>
        public string civility
        {
            get
            {
                return this.civilityField;
            }
            set
            {
                this.civilityField = value;
            }
        }

        /// <remarks/>
        public string first_name
        {
            get
            {
                return this.first_nameField;
            }
            set
            {
                this.first_nameField = value;
            }
        }

        /// <remarks/>
        public string last_name
        {
            get
            {
                return this.last_nameField;
            }
            set
            {
                this.last_nameField = value;
            }
        }

        /// <remarks/>
        public string avatar
        {
            get
            {
                return this.avatarField;
            }
            set
            {
                this.avatarField = value;
            }
        }

        /// <remarks/>
        public string email
        {
            get
            {
                return this.emailField;
            }
            set
            {
                this.emailField = value;
            }
        }

        /// <remarks/>
        public string phone
        {
            get
            {
                return this.phoneField;
            }
            set
            {
                this.phoneField = value;
            }
        }

        /// <remarks/>
        public string address
        {
            get
            {
                return this.addressField;
            }
            set
            {
                this.addressField = value;
            }
        }

        /// <remarks/>
        public string address2
        {
            get
            {
                return this.address2Field;
            }
            set
            {
                this.address2Field = value;
            }
        }

        /// <remarks/>
        public string zip
        {
            get
            {
                return this.zipField;
            }
            set
            {
                this.zipField = value;
            }
        }

        /// <remarks/>
        public string city
        {
            get
            {
                return this.cityField;
            }
            set
            {
                this.cityField = value;
            }
        }

        /// <remarks/>
        public string birthdate
        {
            get
            {
                return this.birthdateField;
            }
            set
            {
                this.birthdateField = value;
            }
        }

        /// <remarks/>
        public string nb_friends
        {
            get
            {
                return this.nb_friendsField;
            }
            set
            {
                this.nb_friendsField = value;
            }
        }

        /// <remarks/>
        public string nb_playlists
        {
            get
            {
                return this.nb_playlistsField;
            }
            set
            {
                this.nb_playlistsField = value;
            }
        }

        /// <remarks/>
        public string cloud_option
        {
            get
            {
                return this.cloud_optionField;
            }
            set
            {
                this.cloud_optionField = value;
            }
        }

        /// <remarks/>
        public string cloud_tracks_quantity
        {
            get
            {
                return this.cloud_tracks_quantityField;
            }
            set
            {
                this.cloud_tracks_quantityField = value;
            }
        }

        /// <remarks/>
        public string cloud_tracks_size
        {
            get
            {
                return this.cloud_tracks_sizeField;
            }
            set
            {
                this.cloud_tracks_sizeField = value;
            }
        }

        /// <remarks/>
        public string optin
        {
            get
            {
                return this.optinField;
            }
            set
            {
                this.optinField = value;
            }
        }

        /// <remarks/>
        public string mailing
        {
            get
            {
                return this.mailingField;
            }
            set
            {
                this.mailingField = value;
            }
        }

        /// <remarks/>
        public string mailing_genre_id
        {
            get
            {
                return this.mailing_genre_idField;
            }
            set
            {
                this.mailing_genre_idField = value;
            }
        }

        /// <remarks/>
        public string snowkey
        {
            get
            {
                return this.snowkeyField;
            }
            set
            {
                this.snowkeyField = value;
            }
        }

        /// <remarks/>
        public string admin_multipass
        {
            get
            {
                return this.admin_multipassField;
            }
            set
            {
                this.admin_multipassField = value;
            }
        }

        /// <remarks/>
        public string category
        {
            get
            {
                return this.categoryField;
            }
            set
            {
                this.categoryField = value;
            }
        }

        /// <remarks/>
        public string status
        {
            get
            {
                return this.statusField;
            }
            set
            {
                this.statusField = value;
            }
        }

        /// <remarks/>
        public string subscription
        {
            get
            {
                return this.subscriptionField;
            }
            set
            {
                this.subscriptionField = value;
            }
        }

        /// <remarks/>
        public string expiration_date
        {
            get
            {
                return this.expiration_dateField;
            }
            set
            {
                this.expiration_dateField = value;
            }
        }

        /// <remarks/>
        public string cb_expiration
        {
            get
            {
                return this.cb_expirationField;
            }
            set
            {
                this.cb_expirationField = value;
            }
        }

        /// <remarks/>
        public string cb_validity
        {
            get
            {
                return this.cb_validityField;
            }
            set
            {
                this.cb_validityField = value;
            }
        }

        /// <remarks/>
        public string cb_hashcode
        {
            get
            {
                return this.cb_hashcodeField;
            }
            set
            {
                this.cb_hashcodeField = value;
            }
        }

        /// <remarks/>
        public string activity
        {
            get
            {
                return this.activityField;
            }
            set
            {
                this.activityField = value;
            }
        }

        /// <remarks/>
        public string status_profile
        {
            get
            {
                return this.status_profileField;
            }
            set
            {
                this.status_profileField = value;
            }
        }

        /// <remarks/>
        public string status_library
        {
            get
            {
                return this.status_libraryField;
            }
            set
            {
                this.status_libraryField = value;
            }
        }

        /// <remarks/>
        public string status_activity
        {
            get
            {
                return this.status_activityField;
            }
            set
            {
                this.status_activityField = value;
            }
        }

        /// <remarks/>
        public string status_friends
        {
            get
            {
                return this.status_friendsField;
            }
            set
            {
                this.status_friendsField = value;
            }
        }

        /// <remarks/>
        public string facebook_id
        {
            get
            {
                return this.facebook_idField;
            }
            set
            {
                this.facebook_idField = value;
            }
        }

        /// <remarks/>
        public string moderation_status
        {
            get
            {
                return this.moderation_statusField;
            }
            set
            {
                this.moderation_statusField = value;
            }
        }

        /// <remarks/>
        public string moderation_login
        {
            get
            {
                return this.moderation_loginField;
            }
            set
            {
                this.moderation_loginField = value;
            }
        }

        /// <remarks/>
        public string moderation_avatar
        {
            get
            {
                return this.moderation_avatarField;
            }
            set
            {
                this.moderation_avatarField = value;
            }
        }

        /// <remarks/>
        public string tribe_id
        {
            get
            {
                return this.tribe_idField;
            }
            set
            {
                this.tribe_idField = value;
            }
        }

        /// <remarks/>
        public string nb_connection
        {
            get
            {
                return this.nb_connectionField;
            }
            set
            {
                this.nb_connectionField = value;
            }
        }

        /// <remarks/>
        public string last_session_id
        {
            get
            {
                return this.last_session_idField;
            }
            set
            {
                this.last_session_idField = value;
            }
        }

        /// <remarks/>
        public string last_access
        {
            get
            {
                return this.last_accessField;
            }
            set
            {
                this.last_accessField = value;
            }
        }

        /// <remarks/>
        public string last_update_date
        {
            get
            {
                return this.last_update_dateField;
            }
            set
            {
                this.last_update_dateField = value;
            }
        }

        /// <remarks/>
        public string last_synchro_date
        {
            get
            {
                return this.last_synchro_dateField;
            }
            set
            {
                this.last_synchro_dateField = value;
            }
        }

        /// <remarks/>
        public string last_reinit_date
        {
            get
            {
                return this.last_reinit_dateField;
            }
            set
            {
                this.last_reinit_dateField = value;
            }
        }

        /// <remarks/>
        public string status_snowite_notification
        {
            get
            {
                return this.status_snowite_notificationField;
            }
            set
            {
                this.status_snowite_notificationField = value;
            }
        }

        /// <remarks/>
        public string status_facebook_notification
        {
            get
            {
                return this.status_facebook_notificationField;
            }
            set
            {
                this.status_facebook_notificationField = value;
            }
        }

        /// <remarks/>
        public string buddy_check
        {
            get
            {
                return this.buddy_checkField;
            }
            set
            {
                this.buddy_checkField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
        public string snowite_notification
        {
            get
            {
                return this.snowite_notificationField;
            }
            set
            {
                this.snowite_notificationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
        public string facebook_notification
        {
            get
            {
                return this.facebook_notificationField;
            }
            set
            {
                this.facebook_notificationField = value;
            }
        }
    }

    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class rootWs_resultsItem_0Optins
    {

        private rootWs_resultsItem_0OptinsItem_0 item_0Field;

        /// <remarks/>
        public rootWs_resultsItem_0OptinsItem_0 item_0
        {
            get
            {
                return this.item_0Field;
            }
            set
            {
                this.item_0Field = value;
            }
        }
    }

    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class rootWs_resultsItem_0OptinsItem_0
    {

        private byte optinsField;

        /// <remarks/>
        public byte optins
        {
            get
            {
                return this.optinsField;
            }
            set
            {
                this.optinsField = value;
            }
        }
    }


    #endregion SnowWite


    [Serializable]
    [DataContract]
    [XmlRoot("umsprot")]
    public class umsprot_PaymentWebMethod
    {
        [XmlElement("exec_rsp")]
        public exec_rsp_PaymentWebMethod exec_rsp { get; set; }
    }
    public class exec_rsp_PaymentWebMethod
    {
        [XmlElement("data", Order = 1)]
        public string ErrorCode { get; set; }
        [XmlElement("data", Order = 2)]
        public string ErrorMessage { get; set; }
        [XmlElement("data", Order = 3)]
        public string ResultValue { get; set; }
        [XmlElement("data", Order = 4)]
        public string PaidAmount { get; set; }
        [XmlElement("data", Order = 5)]
        public string AdvanceAmount { get; set; }
        [XmlElement("data", Order = 6)]
        public string RemainingAmount { get; set; }
        [XmlElement("data", Order = 7)]
        public string UnBillChargesAmount { get; set; }

    }


    [Serializable]
    [DataContract]
    [XmlRoot("umsprot")]
    public class umsprot_PaymentWebMethod_success
    {
        [XmlElement("exec_rsp")]
        public exec_rsp_PaymentWebMethod_success exec_rsp { get; set; }
    }
    public class exec_rsp_PaymentWebMethod_success
    {
        [XmlElement("data", Order = 1)]
        public string ErrorCode { get; set; }
        [XmlElement("data", Order = 2)]
        public string ErrorMessage { get; set; }
        [XmlElement("data", Order = 3)]
        public exec_rsp_PaymentWebMethod_success_ResultValue ResultValue { get; set; }
        //[XmlElement("data", Order = 4)]
        //public string PaidAmount { get; set; }
        //[XmlElement("data", Order = 5)]
        //public string AdvanceAmount { get; set; }
        //[XmlElement("data", Order = 6)]
        //public string RemainingAmount { get; set; }
        //[XmlElement("data", Order = 7)]
        //public string UnBillChargesAmount { get; set; }

    }
    public class exec_rsp_PaymentWebMethod_success_ResultValue
    {
        [XmlElement("data", Order = 1)]
        public string PaidAmount { get; set; }
        [XmlElement("data", Order = 2)]
        public string AdvanceAmount { get; set; }
        [XmlElement("data", Order = 3)]
        public string RemainingAmount { get; set; }
        [XmlElement("data", Order = 4)]
        public string UnBillChargesAmount { get; set; }
    }



    [Serializable]
    [DataContract]
    [XmlRoot("umsprot")]
    public class umsprot_UpdateOOBUAWebMethod_success
    {

        [XmlElement("exec_rsp")]
        public exec_rsp_UpdateOOBUAWebMethod_success exec_rsp { get; set; }
    }
    public class exec_rsp_UpdateOOBUAWebMethod_success
    {
        [XmlElement("data", Order = 1)]
        public string ErrorCode { get; set; }
        [XmlElement("data", Order = 2)]
        public string ErrorMessage { get; set; }
        [XmlElement("data", Order = 3)]
        public ResultValue_ data { set; get; }

        //[XmlElement("data", Order = 3)]
        //public string ResultValue { get; set; }
        //[XmlElement("data", Order = 4)]
        //public string Value { get; set; }
        //[XmlElement("data", Order = 5)]
        //public string CreditLimit { get; set; }

    }
    public class ResultValue_
    {

        [XmlElement("data", Order = 1)]
        public string Value { get; set; }
        [XmlElement("data", Order = 2)]
        public string CreditLimit { get; set; }
        //[XmlElement("data", Order = 1)]
        //public string ResultValue { get; set; }
    }


    [Serializable]
    [DataContract]
    [XmlRoot("umsprot")]
    public class umsprot_UpdateOOBUAWebMethod
    {

        [XmlElement("exec_rsp")]
        public exec_rsp_UpdateOOBUAWebMethod exec_rsp { get; set; }
    }
    public class exec_rsp_UpdateOOBUAWebMethod
    {
        [XmlElement("data", Order = 1)]
        public string ErrorCode { get; set; }
        [XmlElement("data", Order = 2)]
        public string ErrorMessage { get; set; }
        [XmlElement("data", Order = 3)]
        public string ResultValue { get; set; }
        [XmlElement("data", Order = 4)]
        public string Value { get; set; }
        [XmlElement("data", Order = 5)]
        public string CreditLimit { get; set; }

    }




}
