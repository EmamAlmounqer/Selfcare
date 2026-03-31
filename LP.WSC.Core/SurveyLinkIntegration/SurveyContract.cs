using System;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace LP.WSC.Core.SurveyLinkIntegration
{
    /// Metadata payload for the secure-links API (nested under "metadata" in request)
    [Serializable]
    [DataContract]
    public class SecureLinksMetadata
    {
        [DataMember(Name = "customerName")]
        public string CustomerName { get; set; }

        [DataMember(Name = "civilId")]
        public string CivilId { get; set; }

        [DataMember(Name = "totalAmount")]
        public decimal TotalAmount { get; set; }

        [DataMember(Name = "billsCount")]
        public int BillsCount { get; set; }

        [DataMember(Name = "purpose")]
        public string Purpose { get; set; }
    }

    /// Request DTO for the secure-links API (POST /id/secure-links)
    [Serializable]
    [DataContract]
    public class SecureLinksRequest
    {
        [DataMember(Name = "linkType")]
        public string LinkType { get; set; }
        [DataMember(Name = "metadata")]
        public SecureLinksMetadata Metadata { get; set; }
        [DataMember(Name = "ttlSeconds")]
        public int TtlSeconds { get; set; }
    }

    /// Response DTO from the secure-links API
    [Serializable]
    [DataContract]
    public class SecureLinksResponse
    {
        [DataMember]
        public string SecureLinkId { get; set; }
        [DataMember]
        public string LinkType { get; set; }
        [DataMember]
        public string ExpiresAt { get; set; }
        /// Set by wrapper: true when HTTP 2xx and response deserialized successfully
        [JsonIgnore]
        public bool Success { get; set; }
        /// Set by wrapper: error or status message when call fails
        [JsonIgnore]
        public string Message { get; set; }
        /// Set by wrapper: true when the HTTP call failed due to a thrown exception (e.g. timeout, connection refused)
        [JsonIgnore]
        public bool ExceptionThrown { get; set; }
    }

    /// Metadata in the Retrieve Secure Link API response (GET id/secure-links/{id})
    [Serializable]
    [DataContract]
    public class RetrieveSecureLinkMetadata
    {
        [JsonProperty("customerName")]
        public string CustomerName { get; set; }

        [JsonProperty("civilId")]
        public string CivilId { get; set; }

        [JsonProperty("totalAmount")]
        public decimal TotalAmount { get; set; }

        [JsonProperty("billsCount")]
        public int BillsCount { get; set; }

        [JsonProperty("purpose")]
        public string Purpose { get; set; }
    }

    /// Success response (200) from Retrieve Secure Link API
    [Serializable]
    [DataContract]
    public class RetrieveSecureLinkResponse
    {
        [JsonProperty("secureLinkId")]
        public string SecureLinkId { get; set; }

        [JsonProperty("linkType")]
        public string LinkType { get; set; }

        [JsonProperty("metadata")]
        public RetrieveSecureLinkMetadata Metadata { get; set; }

        [JsonProperty("expiresAt")]
        public string ExpiresAt { get; set; }
    }

    /// Error response (404, 410, 400) from Retrieve Secure Link API
    [Serializable]
    [DataContract]
    public class RetrieveSecureLinkErrorResponse
    {
        public string Error { get; set; }
        public string Message { get; set; }
        public string SecureLinkId { get; set; }
        public string ExpiredAt { get; set; }
    }

    /// Result wrapper for RetrieveSecureLink method
    [Serializable]
    [DataContract]
    public class RetrieveSecureLinkResult
    {
        public bool Success { get; set; }
        public RetrieveSecureLinkResponse Data { get; set; }
        public int HttpStatusCode { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
    }
}
