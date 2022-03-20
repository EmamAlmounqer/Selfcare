using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.NBO.GetBookedNumbers;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.GetBookedNumbers
{
    public class _GetBookedNumbers : IGetBookedNumbers
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetBookedNumbers";

        private Service<ISCGetBookedNumbers> service;

        public _GetBookedNumbers()
        {
            service = new Service<ISCGetBookedNumbers>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        CommitedBookingNumbersResponse IGetBookedNumbers.GetUserCommitedBookingNumbers()
        {
            CommitedBookingNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserCommitedBookingNumbers();
            });
            return returnData;
        }

        InitialBookingNumbersResponse IGetBookedNumbers.GetUserInitialBookingNumbers()
        {
            InitialBookingNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserInitialBookingNumbers();
            });
            return returnData;
        }

        IsUserCommitedBookingNumbers IGetBookedNumbers.IsUserCommitedBookingNumbers()
        {
            IsUserCommitedBookingNumbers returnData = null;
            service.Use(client =>
            {
                returnData = client.IsUserCommitedBookingNumbers();
            });
            return returnData;
        }
    }

    public class _GetBookedNumbersV2 : IGetBookedNumbersV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetBookedNumbersV2";

        private Service<ISCGetBookedNumbersV2> service;

        public _GetBookedNumbersV2()
        {
            service = new Service<ISCGetBookedNumbersV2>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        CommitedBookingNumbersResponse IGetBookedNumbersV2.GetUserCommitedBookingNumbers()
        {
            CommitedBookingNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserCommitedBookingNumbers();
            });
            return returnData;
        }

        InitialBookingNumbersResponse IGetBookedNumbersV2.GetUserInitialBookingNumbers()
        {
            InitialBookingNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserInitialBookingNumbers();
            });
            return returnData;
        }

        IsUserCommitedBookingNumbers IGetBookedNumbersV2.IsUserCommitedBookingNumbers()
        {
            IsUserCommitedBookingNumbers returnData = null;
            service.Use(client =>
            {
                returnData = client.IsUserCommitedBookingNumbers();
            });
            return returnData;
        }

        GetRandomNumberDetailsResponse IGetBookedNumbersV2.GetRandomNumberForMNP()
        {
            GetRandomNumberDetailsResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetRandomNumberForMNP();
            });
            return returnData;
        }

        GetMyNumbersResponse IGetBookedNumbersV2.GetMyNumbers(string reservationTypes)
        {
            GetMyNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetMyNumbers(reservationTypes);
            });
            return returnData;
        }
    
    }
}