using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;

namespace LP.CMS.UI
{
    public enum WebAPiStatusCode
    {
        ClientError = 499,
        ServerError = 599
    }

    public enum ClinetErrorStatusCode
    {
        OK = 200,
        Empty = 1001,
        EmptyContent = 1007,
        Items = 1003,
        Duplicated = 1004,
        UnexpectedError = 1005
    }

    public enum ServerErrorStatusCode
    {
        Empty = 520,
        InternalServerError = 500,
        GoogleError
    }

    public class CustomHttpResponseModel
    {
        public int EntityID { get; set; }
        public string Message { get; set; }
        public object Content { get; set; }
    }

    public class ClientErrorResponse : CustomHttpResponseModel
    {
        public ClientErrorResponse(ClinetErrorStatusCode val)
        {
            myHttpResponseCode = val;
            Message = Enum.GetName(typeof(ClinetErrorStatusCode), val); ;
        }

        private ClinetErrorStatusCode myHttpResponseCode;

        public HttpStatusCode ResponseCode
        {
            get { return (HttpStatusCode)myHttpResponseCode; }

            set { myHttpResponseCode = (ClinetErrorStatusCode)value; Message = Enum.GetName(typeof(ClinetErrorStatusCode), value); }
        }

        public string ResponseName
        {
            get { return Enum.GetName(typeof(ClinetErrorStatusCode), myHttpResponseCode); }
        }
    }

    public class ServerErrorResponse : CustomHttpResponseModel
    {
        public ServerErrorResponse(ServerErrorStatusCode val)
        {
            myHttpResponseCode = val;
        }

        private ServerErrorStatusCode myHttpResponseCode;

        public HttpStatusCode GetHttpResponseCode
        {
            get { return (HttpStatusCode)myHttpResponseCode; }
        }

        public string MyHttpResponseName
        {
            get { return Enum.GetName(typeof(ServerErrorStatusCode), myHttpResponseCode); }
        }
    }

    public class MyHttpResponse
    {
        public static HttpResponseMessage CreateClientErrorResponse(HttpRequestMessage message, ClientErrorResponse model)
        {
            List<ClientErrorResponse> myList = new List<ClientErrorResponse>();
            myList.Add(model);
            return message.CreateResponse((HttpStatusCode)WebAPiStatusCode.ClientError, myList);
        }

        public static HttpResponseMessage CreateClientErrorResponse(HttpRequestMessage message, List<ClientErrorResponse> myList)
        {
            return message.CreateResponse((HttpStatusCode)WebAPiStatusCode.ClientError, myList);
        }

        public static HttpResponseMessage CreateServerErrorResponse(HttpRequestMessage message, ServerErrorResponse model)
        {
            List<ServerErrorResponse> myList = new List<ServerErrorResponse>();
            myList.Add(model);
            return message.CreateResponse((HttpStatusCode)WebAPiStatusCode.ServerError, myList);
        }

        public static HttpResponseMessage CreateServerErrorResponse(HttpRequestMessage message, List<ServerErrorResponse> myList)
        {
            return message.CreateResponse((HttpStatusCode)WebAPiStatusCode.ServerError, myList);
        }

        public static HttpResponseMessage CreateSuccessResponse(HttpRequestMessage message)
        {
            return message.CreateResponse(HttpStatusCode.OK);
        }

        public static HttpResponseMessage CreateSuccessResponse(HttpRequestMessage message, object obj)
        {
            return message.CreateResponse(HttpStatusCode.OK, obj);
        }

        public static HttpResponseMessage CreateHttpResponseMessage(HttpRequestMessage message, HttpStatusCode StatusCode, object obj)
        {
            return message.CreateResponse(StatusCode, obj);
        }

        public static HttpResponseMessage CreateHttpResponseMessage(HttpRequestMessage message, HttpStatusCode StatusCode)
        {
            return message.CreateResponse(StatusCode);
        }
    }
}