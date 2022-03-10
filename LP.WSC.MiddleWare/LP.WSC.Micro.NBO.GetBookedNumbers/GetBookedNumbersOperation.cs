using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.GetBookedNumbers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using System.Data;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

namespace LP.WSC.Micro.NBO.GetBookedNumbers
{
    public class GetBookedNumbersOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];


        public CommitedBookingNumbersResponse GetUserCommitedBookingNumbers()
        {
            CommitedBookingNumbersResponse response = new CommitedBookingNumbersResponse();

            int RegId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = int.Parse(ClientContext.Instance["RegId"]);
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }

            response.ListResult = GetUserBookedNumbers_Commit(RegId);

            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return response;
        }

        public InitialBookingNumbersResponse GetUserInitialBookingNumbers()
        {
            InitialBookingNumbersResponse response = new InitialBookingNumbersResponse();
            int RegId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = int.Parse(ClientContext.Instance["RegId"]);
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }
            response.ListResult = GetUserBookedNumbers_Initial(RegId);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        private List<BookedNumberOld> GetUserBookedNumbers_Initial(int RegId)
        {
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Booked_Numbers> externalNumbers = new List<Booked_Numbers>();

            using (WSCEntities context = new WSCEntities())
            {
                numbers = context.Booked_Numbers.Where(x =>x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber) && x.BookingExpiryDate > DateTime.Now ).ToList<Booked_Numbers>();
                externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();
            }
            List<BookedNumberOld> response = new List<BookedNumberOld>();
            foreach (var number in numbers)
            {
                LP.WSC.Core.Utilites.ReservationType status = number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial ?
                    LP.WSC.Core.Utilites.ReservationType.initial : LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber;

                string reservationDate = string.Empty;
                reservationDate = number.ReservationTime.HasValue ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(number.ReservationTime.Value.ToUniversalTime().ToString())) : "";
                var GetSubscriptionDataObj = GetSubscriptionData(number);
                BookedNumberOld bookedNumber = new BookedNumberOld()
                {
                    MSISDN = number.BookedNumber != null ? number.BookedNumber : "",
                    BookingCode = number.NumberBookingCode,
                    ExpiryDate = number.BookingExpiryDate.HasValue ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(number.BookingExpiryDate.Value.ToUniversalTime().ToString())) : "",
                    ReservationDate = reservationDate,
                    StatusDesc = status.ToString(),
                    TagName = number.TagName,
                    PUKCode = ViewPUKcode(number.BookedNumber),
                    SubscriptionStatus = GetSubscriptionDataObj.SubscriptionStatus,
                    NumberStatus = GetSubscriptionDataObj.NumberStatus,
                    BookingStatus = status,
                    SubscriptionStatusChangeDays = GetSubscriptionDataObj.SubscriptionStatusChangeDays,
                    TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted


                };
                foreach (Booked_Numbers item in externalNumbers)
                {
                    if (item.MNPReferenceId == number.ID)
                    {
                        bookedNumber.InTransferTo = item.BookedNumber;
                        if (number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.commit)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted;
                        }
                        else if (number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.InProgress;
                        }
                        else if (number.BookingExpiryDate < DateTime.Now)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Expired;
                        }
                        else if (number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.Termination)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Approved;
                        }
                        else
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Rejected;
                        }
                    }
                }
                response.Add(bookedNumber);
            }
            return response;
        }

        private List<BookedNumberOld> GetUserBookedNumbers_Commit(int RegId)
        {

            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Booked_Numbers> externalNumbers = new List<Booked_Numbers>();

            using (WSCEntities context = new WSCEntities())
            {
                numbers = context.Booked_Numbers.Where(x => (x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && x.BookingExpiryDate > DateTime.Now) || (x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && x.BookingStatus == 1)).ToList<Booked_Numbers>();
                externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();

            }
            List<BookedNumberOld> response = new List<BookedNumberOld>();
            foreach (var number in numbers)
            {
                LP.WSC.Core.Utilites.ReservationType status = LP.WSC.Core.Utilites.ReservationType.commit;
                string reservationDate = string.Empty;

                reservationDate = number.CommitReservationTime.HasValue ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(number.CommitReservationTime.Value.ToUniversalTime().ToString())) : "";

                if (number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && number.BookingStatus == 1)
                {
                    status = LP.WSC.Core.Utilites.ReservationType.Activated;
                }
                var GetSubscriptionDataObj = GetSubscriptionData(number);
                BookedNumberOld bookedNumber = new BookedNumberOld()
                {
                    MSISDN = number.BookedNumber != null ? number.BookedNumber : "",
                    BookingCode = number.NumberBookingCode,
                    ExpiryDate = number.BookingExpiryDate.HasValue ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(number.BookingExpiryDate.Value.ToUniversalTime().ToString())) : "",
                    ReservationDate = reservationDate,
                    StatusDesc = status.ToString(),
                    TagName = number.TagName,
                    PUKCode = ViewPUKcode(number.BookedNumber),
                    SubscriptionStatus = GetSubscriptionDataObj.SubscriptionStatus,
                    NumberStatus = GetSubscriptionDataObj.NumberStatus,
                    BookingStatus = status,
                    SubscriptionStatusChangeDays = GetSubscriptionDataObj.SubscriptionStatusChangeDays,
                    TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted


                };
                foreach (Booked_Numbers item in externalNumbers)
                {
                    if (item.MNPReferenceId == number.ID)
                    {
                        bookedNumber.InTransferTo = item.BookedNumber;

                        bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Rejected;

                        if (number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.commit)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted;
                        }
                        if (number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.InProgress;
                        }
                        if (number.BookingExpiryDate < DateTime.Now)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Expired;
                        }
                        if (number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.Termination)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Approved;
                        }

                    }
                }
                response.Add(bookedNumber);
            }
            return response;
        }

        public IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers()
        {
            IsUserCommitedBookingNumbers response = new IsUserCommitedBookingNumbers();

            int RegId;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = int.Parse(ClientContext.Instance["RegId"]);
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }


            response.Response.IsSuccess = GetUserCuontBookedNumbers(LP.WSC.Core.Utilites.ReservationType.commit, RegId);
            if (response.Response.IsSuccess)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.Nobookingreservationfound].Result;
            }
            return response;
        }

        private bool GetUserCuontBookedNumbers(LP.WSC.Core.Utilites.ReservationType resType, int RegId)
        {
            bool response = false;
            LP.WSC.Core.Utilites.ReservationType status =
                resType == LP.WSC.Core.Utilites.ReservationType.commit ?
                   LP.WSC.Core.Utilites.ReservationType.commit
                    : LP.WSC.Core.Utilites.ReservationType.initial;

            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            using (WSCEntities context = new WSCEntities())
            {
                numbers = context.Booked_Numbers.Where(x => x.RegId == RegId && x.ReservationStatus == (int)resType && x.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();
            }

            if (numbers.Count > 0)
            {
                response = true;
            }

            return response;
        }

        public string ViewPUKcode(string msisdn)
        {
            string ViewPUKcode = null;

            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }

            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == msisdn);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        msisdn = TestPhoneNumber;
                    }
                }
            }

            SIMData SIMDataDetails = null;
            int result = -1;
            result = NobillCustomerDetails.GetSimeData(msisdn, out SIMDataDetails);
            if (result == 0)
            {
                ViewPUKcode = SIMDataDetails.puk1;
            }
            return ViewPUKcode;
        }

        public GetSubscriptionDataResponse GetSubscriptionData(Booked_Numbers booked_numbers)
        {
            string msisdn = booked_numbers.BookedNumber;
            GetSubscriptionDataResponse GetSubscriptionDataResponseObj = new GetSubscriptionDataResponse();

            List<string> strList = WhiteListNumber.Split(',').ToList();
            if (strList != null)
            {
                string items = strList.Find(item => item == msisdn);
                if (items == null)
                {
                    if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                    {
                        msisdn = TestPhoneNumber;
                    }
                }
            }

            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }

            SubscribtionData subscribtionDetails = null;
            
            int result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
            if(result != 1 && result == 0)
            {

                if (Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), NobillCommunicator.VMNobillAPIs.status.activeInUse))
                {
                    GetSubscriptionDataResponseObj.SubscriptionStatus = (int)Core.Utilites.SubscriptionStatus.active;
                   
                }

                if (Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), NobillCommunicator.VMNobillAPIs.status.activeForzen) || Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), NobillCommunicator.VMNobillAPIs.status.activeCooling) || Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), NobillCommunicator.VMNobillAPIs.status.activeCold))
                {
                    GetSubscriptionDataResponseObj.SubscriptionStatus = (int)Core.Utilites.SubscriptionStatus.Frozen;
                    
                }

                if (booked_numbers.ReservationStatus == (int)ReservationType.commit && booked_numbers.BookingStatus == 1)
                {
                    if (Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), subscribtionDetails.blocked) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), NobillCommunicator.VMNobillAPIs.blocked.notBlocked))
                    {
                        GetSubscriptionDataResponseObj.NumberStatus = (int)Core.Utilites.NumberStatus.active;

                    }
                    else
                    {
                        GetSubscriptionDataResponseObj.NumberStatus = (int)Core.Utilites.NumberStatus.Deactivated;
                    }
                }
                else if (booked_numbers.ReservationStatus == (int)ReservationType.commit && booked_numbers.BookingStatus == 0)
                {
                    GetSubscriptionDataResponseObj.NumberStatus = (int)Core.Utilites.NumberStatus.NotActiveYet;
                    
                }
                else if (booked_numbers.ReservationStatus == (int)ReservationType.initial)
                {
                    GetSubscriptionDataResponseObj.NumberStatus = (int)Core.Utilites.NumberStatus.NotBookedYet;
                    
                }

                GetSubscriptionDataResponseObj.SubscriptionStatusChangeDays = Convert.ToInt32((subscribtionDetails.expiry_date - DateTime.Now).TotalDays);

            }
            else
            {
                GetSubscriptionDataResponseObj.NumberStatus= (int)Core.Utilites.NumberStatus.Terminated;
                GetSubscriptionDataResponseObj.SubscriptionStatus= (int)Core.Utilites.SubscriptionStatus.Terminated;
                GetSubscriptionDataResponseObj.SubscriptionStatusChangeDays = 0;

            }

            return GetSubscriptionDataResponseObj;
        }

    }
}