using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NBO.GetBookedNumbers
{
    [ServiceContract]
    public interface ISCGetBookedNumbers
    {
        [OperationContract]
        CommitedBookingNumbersResponse GetUserCommitedBookingNumbers();

        [OperationContract]
        InitialBookingNumbersResponse GetUserInitialBookingNumbers();

        [OperationContract]
        IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers();

    }

    [ServiceContract]
    public interface ISCGetBookedNumbersV2
    {
        [OperationContract]
        CommitedBookingNumbersResponse GetUserCommitedBookingNumbers();

        [OperationContract]
        InitialBookingNumbersResponse GetUserInitialBookingNumbers();

        [OperationContract]
        IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers();

        [OperationContract]
        GetRandomNumberDetailsResponse GetRandomNumberForMNP();

        [OperationContract]
        GetMyNumbersResponse GetMyNumbers(string reservationTypes);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetBookedNumbers/V1")]
    public interface IGetBookedNumbers
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUserCommitedBookingNumbers")]
        CommitedBookingNumbersResponse GetUserCommitedBookingNumbers();

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUserInitialBookingNumbers")]
        InitialBookingNumbersResponse GetUserInitialBookingNumbers();

        [OperationContract()]
        [WebInvoke(Method = "GET",
       ResponseFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "IsUserCommitedBookingNumbers")]
        IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers();


    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetBookedNumbers/V2")]
    public interface IGetBookedNumbersV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUserCommitedBookingNumbers")]
        CommitedBookingNumbersResponse GetUserCommitedBookingNumbers();

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUserInitialBookingNumbers")]
        InitialBookingNumbersResponse GetUserInitialBookingNumbers();

        [OperationContract()]
        [WebInvoke(Method = "GET",
       ResponseFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "IsUserCommitedBookingNumbers")]
        IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers();

        [OperationContract()]
        [WebInvoke(Method = "GET",
       ResponseFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetRandomNumberForMNP")]
        GetRandomNumberDetailsResponse GetRandomNumberForMNP();

        [OperationContract()]
        [WebInvoke(Method = "GET",
       ResponseFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetMyNumbers?reservationTypes={reservationTypes}")]
        GetMyNumbersResponse GetMyNumbers(string reservationTypes);
    }
}
