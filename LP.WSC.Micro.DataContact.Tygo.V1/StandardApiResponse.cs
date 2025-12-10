using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Tygo.V1
{
    /// <summary>
    /// Standard API response format for all Tygo endpoints
    /// Gateway will handle isSucceeded and apiStatusCode fields
    /// </summary>
    [Serializable]
    [DataContract]
    public class StandardApiResponse<T>
    {
        [DataMember]
        public int? errorCode { get; set; }

        [DataMember]
        public string errorMessage { get; set; }

        [DataMember]
        public List<T> returnData { get; set; }

        public StandardApiResponse()
        {
            errorCode = null;
            errorMessage = "";
            returnData = new List<T>();
        }

        /// <summary>
        /// Creates a success response with data
        /// </summary>
        public static StandardApiResponse<T> Success(List<T> data)
        {
            return new StandardApiResponse<T>
            {
                errorCode = null,
                errorMessage = "",
                returnData = data ?? new List<T>()
            };
        }

        /// <summary>
        /// Creates a success response with single item
        /// </summary>
        public static StandardApiResponse<T> Success(T item)
        {
            return new StandardApiResponse<T>
            {
                errorCode = null,
                errorMessage = "",
                returnData = item != null ? new List<T> { item } : new List<T>()
            };
        }

        /// <summary>
        /// Creates an error response
        /// </summary>
        public static StandardApiResponse<T> Error(int? code, string message)
        {
            return new StandardApiResponse<T>
            {
                errorCode = code,
                errorMessage = message ?? "",
                returnData = new List<T>()
            };
        }

        /// <summary>
        /// Creates an error response from ReturnResponse
        /// </summary>
        public static StandardApiResponse<T> ErrorFromReturnResponse(LP.WSC.Core.General.ReturnResponse response)
        {
            if (response == null || response.Response == null)
            {
                return Error(null, "Unknown error occurred");
            }

            return Error(
                response.Response.Code == 8 ? (int?)null : response.Response.Code,
                response.Response.ErrorMessage ?? ""
            );
        }
    }
}

