using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.GetBookedNumbers;
using System.Configuration;
using LP.WSC.DataAccess;
using System.Data;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Text.RegularExpressions;
using LP.WSC.Core.Integration;
using LP.WSC.Core.CASService;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.NBO.GetBookedNumbers.API.V3
{
    public class GetBookedNumbersOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private bool IsCustomerAllowedFlag = Convert.ToBoolean(ConfigurationManager.AppSettings["IsCustomerAllowedFlag"]);
        private int ShowRecentMNPStatusInDays = Convert.ToInt32(ConfigurationManager.AppSettings["ShowRecentMNPStatusInDays"] ?? "1");
        private int MNPExpiryDateInMin = Convert.ToInt32(ConfigurationManager.AppSettings["MNPExpiryDateInMin"] ?? "0");

        public CommitedBookingNumbersResponseV3 GetUserCommitedBookingNumbers()
        {
            CommitedBookingNumbersResponseV3 response = new CommitedBookingNumbersResponseV3();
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

            response.ListResult = GetUserBookedNumbers(LP.WSC.Core.Utilites.ReservationType.commit, RegId);

            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public InitialBookingNumbersResponseV3 GetUserInitialBookingNumbers()
        {
            InitialBookingNumbersResponseV3 response = new InitialBookingNumbersResponseV3();
            int RegId = 0;
            string DeviceID = null;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = int.Parse(ClientContext.Instance["RegId"]);
            }
            else if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")/*ClientContext.Instance["Virgin-Device-Id"]*/))
            {
                DeviceID = HttpClientContext.Get("Virgin-Device-Id");
                using (WSCEntities db = new WSCEntities())
                {
                    var user = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && x.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    if (user != null && user.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2")
                    {
                        RegId = user.ID;
                    }
                    else
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return response;
                    }
                }
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return response;
            }
            response.ListResult = GetUserInitialBookedNumbers(RegId);
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        private List<BookedNumberOldV3> GetUserBookedNumbers(LP.WSC.Core.Utilites.ReservationType resType, int RegId)
        {
            LP.WSC.Core.Utilites.ReservationType status =
                resType == LP.WSC.Core.Utilites.ReservationType.commit ? LP.WSC.Core.Utilites.ReservationType.commit : LP.WSC.Core.Utilites.ReservationType.initial;

            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Booked_Numbers> externalNumbers = new List<Booked_Numbers>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            List<Booked_Numbers> _externalNumbersAccess = new List<Booked_Numbers>();


            bool isCustomerAssisted = false;
            using (WSCEntities context = new WSCEntities())
            {

                numbers = context.Booked_Numbers.Include("Registration").Include("VanityLevels").Where(x => (x.RegId == RegId && x.ReservationStatus == (int)resType && x.BookingExpiryDate > DateTime.Now) || (x.RegId == RegId && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && x.BookingStatus == 1)).ToList<Booked_Numbers>();
                List<int> numbersforAccess = context.Access.Where(z => z.RegID == RegId && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                if (numbersforAccess != null)
                {
                    numbersWitheAcces = context.Booked_Numbers.Include("Registration").Include("VanityLevels").Where(y => (numbersforAccess.Contains(y.ID) && y.ReservationStatus == (int)resType && y.BookingExpiryDate > DateTime.Now) || (numbersforAccess.Contains(y.ID) && y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && y.BookingStatus == 1)).ToList<Booked_Numbers>();
                    numbers.AddRange(numbersWitheAcces);
                }

                //externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();
                //List<int> externalNumbersAccess = context.Access.Where(z => z.RegID == RegId).Select(b => b.BookedNumberID).ToList();
                //if (externalNumbersAccess != null)
                //{
                //    _externalNumbersAccess = context.Booked_Numbers.Where(y => externalNumbersAccess.Contains(y.ID) && (y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && y.BookingExpiryDate > DateTime.Now).ToList();
                //    externalNumbers.AddRange(_externalNumbersAccess);
                //}

                if (!context.UserCreditCard.Any(p => p.RegID == RegId && p.IsActive) && numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1))
                {
                    isCustomerAssisted = true;
                }

            }

            List<BookedNumberOldV3> response = new List<BookedNumberOldV3>();
            foreach (var number in numbers)
            {
                string reservationDate = string.Empty;
                if (status == LP.WSC.Core.Utilites.ReservationType.initial)
                {
                    reservationDate = number.ReservationTime.ToWSCFormat();
                }
                else
                {
                    reservationDate = number.CommitReservationTime.ToWSCFormat();
                }
                if (number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && number.BookingStatus == 1)
                {
                    status = LP.WSC.Core.Utilites.ReservationType.Activated;
                }
                var GetSubscriptionDataObj = number.BookingStatus == 1 ? new GetSubscriptionDataResponse { NumberStatus = (int)Core.Utilites.NumberStatus.active } : new GetSubscriptionDataResponse
                {
                    NumberStatus = (int)Core.Utilites.NumberStatus.NotBookedYet
                };
                int Numberstatus = GetStatus(number);
                string inTransferTo = null;
                int? operatorId = null;
                int regid = (int)number.RegId;
                int recentMNPStatus = (int)TransferStatus.noSubmitted;

                int productId = Int32.Parse(number.ProductCode);
                POPlanServices client = new POPlanServices();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                Core.ExternalProductAPIs.Product product = client.GetProductByCode(productId, out resultCode);


                BookedNumberOldV3 bookedNumber = new BookedNumberOldV3()
                {
                    MSISDN = number.BookedNumber != null ? number.BookedNumber : string.Empty,
                    BookingCode = number.NumberBookingCode,
                    ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
                    ReservationDate = reservationDate,
                    StatusDesc = status.ToString(),
                    TagName = number.TagName,
                    PUKCode = "",//ViewPUKcode(number.BookedNumber),
                    SubscriptionStatus = GetSubscriptionDataObj.SubscriptionStatus,
                    NumberStatus = GetSubscriptionDataObj.NumberStatus,
                    BookingStatus = status,
                    SubscriptionStatusChangeDays = GetSubscriptionDataObj.SubscriptionStatusChangeDays,
                    Status = Numberstatus,
                    IsCustomerAllowedToChangeNumber = false,//IsCustomerAllowedToChangeNumber(number.BookedNumber, RegId),
                    VanityLevelId = number.VanityLevels.VanityID /*== (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : (int)number.VanityLevelId*/,
                    InTransferTo = inTransferTo,
                    MNPRecentStatus = recentMNPStatus,
                    OperatorId = operatorId,
                    Email = number.Email,
                    productcategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                    productCode = number.ProductCode,
                    IsMNP = number.IsMNP

                };

                foreach (Booked_Numbers item in externalNumbers)
                {
                    if (item.MNPReferenceId == number.ID)
                    {
                        bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Rejected;

                        if (number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.commit)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted;
                        }
                        if (number.BookingExpiryDate < DateTime.Now && number.BookingStatus != 1)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Expired;
                        }
                        if (number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1)
                        {
                            bookedNumber.TransferStatus = isCustomerAssisted ? bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted : (int)LP.WSC.Core.Utilites.TransferStatus.InProgress;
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

        public List<BookedNumberOldV3> GetUserInitialBookedNumbers(int RegId)
        {
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<Booked_Numbers> externalNumbers = new List<Booked_Numbers>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            List<Booked_Numbers> _externalNumbersAccess = new List<Booked_Numbers>();
            using (WSCEntities context = new WSCEntities())
            {
                numbers = context.Booked_Numbers.Include("Registration").Include("VanityLevels").Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial /*|| x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber*/) && x.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();
                List<int> numbersformAccess = context.Access.Where(z => z.RegID == RegId && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                if (numbersformAccess != null && numbersformAccess.Count > 0)
                {
                    numbersWitheAcces = context.Booked_Numbers.Include("Registration").Where(y => numbersformAccess.Contains(y.ID) && (y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial /*|| y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber*/) && y.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();
                    numbers.AddRange(numbersWitheAcces);
                }
                //externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();
                //List<int> externalNumbersAccess = context.Access.Where(z => z.RegID == RegId).Select(b => b.BookedNumberID).ToList();
                //if (externalNumbersAccess != null)
                //{
                //    _externalNumbersAccess = context.Booked_Numbers.Where(y => externalNumbersAccess.Contains(y.ID) && (y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && y.BookingExpiryDate > DateTime.Now).ToList();
                //    externalNumbers.AddRange(_externalNumbersAccess);
                //}
            }

            List<BookedNumberOldV3> response = new List<BookedNumberOldV3>();
            foreach (var number in numbers)
            {
                LP.WSC.Core.Utilites.ReservationType status = number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial ? LP.WSC.Core.Utilites.ReservationType.initial : LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber;
                string reservationDate = string.Empty;
                reservationDate = number.ReservationTime.ToWSCFormat();
                // var GetSubscriptionDataObj = GetSubscriptionData(number);
                var GetSubscriptionDataObj = number.BookingStatus == 1 ? new GetSubscriptionDataResponse
                {
                    NumberStatus = (int)Core.Utilites.NumberStatus.active
                } : new GetSubscriptionDataResponse
                {
                    NumberStatus = (int)Core.Utilites.NumberStatus.NotBookedYet
                };
                int Numberstatus = (int)ReservationType.initial;//GetStatus(number);
                string inTransferTo = null;
                int? operatorId = null;
                int regid = (int)number.RegId;
                int recentMNPStatus = (int)TransferStatus.noSubmitted;//GetRecentMNPStatus(RegId, out inTransferTo, out operatorId);
                int productId = Int32.Parse(number.ProductCode);
                POPlanServices client = new POPlanServices();
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                Core.ExternalProductAPIs.Product product = client.GetProductByCode(productId, out resultCode);

                BookedNumberOldV3 bookedNumber = new BookedNumberOldV3()
                {
                    MSISDN = number.BookedNumber != null ? number.BookedNumber : string.Empty,
                    BookingCode = number.NumberBookingCode,
                    ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
                    ReservationDate = reservationDate,
                    StatusDesc = status.ToString(),
                    TagName = number.TagName,
                    PUKCode = "",//ViewPUKcode(number.BookedNumber),
                    SubscriptionStatus = GetSubscriptionDataObj.SubscriptionStatus,
                    NumberStatus = GetSubscriptionDataObj.NumberStatus,
                    BookingStatus = status,
                    SubscriptionStatusChangeDays = GetSubscriptionDataObj.SubscriptionStatusChangeDays,
                    Status = Numberstatus,
                    IsCustomerAllowedToChangeNumber = false,//IsCustomerAllowedToChangeNumber(number.BookedNumber, RegId),
                    VanityLevelId = number.VanityLevels.VanityID /*== (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : (int)number.VanityLevelId*/,
                    InTransferTo = inTransferTo,
                    MNPRecentStatus = recentMNPStatus,
                    OperatorId = operatorId,
                    Email = number.Email,
                    productcategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                    productCode = number.ProductCode,
                    IsMNP = number.IsMNP

                    //TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted
                };

                foreach (Booked_Numbers item in externalNumbers)
                {
                    if (item.MNPReferenceId == number.ID)
                    {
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

        public IsUserCommitedBookingNumbers IsUserCommitedBookingNumbersMSISDN(string MSISDN)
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
            response.Response.IsSuccess = GetUserCuontBookedNumbersMSISDN(LP.WSC.Core.Utilites.ReservationType.commit, MSISDN);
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

        private bool GetUserCuontBookedNumbersMSISDN(LP.WSC.Core.Utilites.ReservationType resType, string MSISDN)
        {
            bool response = false;
            LP.WSC.Core.Utilites.ReservationType status = resType == LP.WSC.Core.Utilites.ReservationType.commit ? LP.WSC.Core.Utilites.ReservationType.commit : LP.WSC.Core.Utilites.ReservationType.initial;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            using (WSCEntities context = new WSCEntities())
            {
                numbers = context.Booked_Numbers.Where(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)resType && x.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();
            }
            if (numbers.Count > 0)
            {
                response = true;
            }
            return response;
        }
        private bool GetUserCuontBookedNumbers(LP.WSC.Core.Utilites.ReservationType resType, int RegId)
        {
            bool response = false;
            LP.WSC.Core.Utilites.ReservationType status = resType == LP.WSC.Core.Utilites.ReservationType.commit ? LP.WSC.Core.Utilites.ReservationType.commit : LP.WSC.Core.Utilites.ReservationType.initial;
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
            msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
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
            SubscribtionData subscribtionDetails = null;
            int result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
            if (subscribtionDetails.status == status.created && booked_numbers.ReservationStatus == (int)ReservationType.commit)
            {
                GetSubscriptionDataResponseObj.NumberStatus = (int)Core.Utilites.NumberStatus.NotActiveYet;

            }
            if (subscribtionDetails.status == status.created && booked_numbers.ReservationStatus == (int)ReservationType.initial)
            {
                GetSubscriptionDataResponseObj.NumberStatus = (int)Core.Utilites.NumberStatus.NotBookedYet;
            }
            else if (result != 1 && result == 0)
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
                GetSubscriptionDataResponseObj.NumberStatus = (int)Core.Utilites.NumberStatus.Terminated;
                GetSubscriptionDataResponseObj.SubscriptionStatus = (int)Core.Utilites.SubscriptionStatus.Terminated;
                GetSubscriptionDataResponseObj.SubscriptionStatusChangeDays = 0;
            }
            return GetSubscriptionDataResponseObj;
        }

        public int GetStatus(Booked_Numbers booked_numbers)
        {
            int StatusResult = 1;
            string msisdn = booked_numbers.BookedNumber;


            if (booked_numbers.ReservationStatus == (int)ReservationType.initial)
            {
                StatusResult = (int)NumberBookingStatus.Initial;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.commit)
            {
                StatusResult = (int)NumberBookingStatus.Committed;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.cancel)
            {
                StatusResult = (int)NumberBookingStatus.Canceled;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.autoCancel)
            {
                StatusResult = (int)NumberBookingStatus.AutoCanceled;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.MNPInitial)
            {
                StatusResult = (int)NumberBookingStatus.InitialMNP;
            }
            if (booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
            {
                StatusResult = (int)NumberBookingStatus.InitialNChange;
            }
            if (booked_numbers.BookingStatus == 1)
            {
                SubscribtionData subscribtionDetails = null;
                //int result = NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);

                //if (booked_numbers.ReservationStatus == (int)ReservationType.commit /*&& booked_numbers.BookingStatus == 1*/)
                //{

                //    if (Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), subscribtionDetails.blocked) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), NobillCommunicator.VMNobillAPIs.blocked.notBlocked))
                //    {
                StatusResult = (int)NumberBookingStatus.Activated;
                //}
                //else
                //{
                //    StatusResult = (int)NumberBookingStatus.Deactivated;
                // CAS_ServicesIntegration CallCAS = new CAS_ServicesIntegration();
                ////  IdVerificationResponse Response = CallCAS.IsIdVerification(booked_numbers.Registration.CustomerID);

                //  if ((Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), subscribtionDetails.blocked) != Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked)) && Response.CustomerStatus == (int)CustomerStatus.Verified)
                //  {
                //      using (WSCEntities db = new WSCEntities())
                //      {
                //          LostSIMsLogs log = db.LostSIMsLogs.OrderByDescending(p => p.Id).FirstOrDefault(p => p.BookedNumberId == booked_numbers.ID);
                //          if (log != null && booked_numbers.RedemptionTime != null && log.CreationDate > booked_numbers.RedemptionTime && log.CreationDate > DateTime.Now.AddMonths(-3))
                //          {
                //              StatusResult = (int)NumberBookingStatus.LostSIM;
                //          }
                //      }
                //  }
                //}
                //}

                //if (Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), NobillCommunicator.VMNobillAPIs.status.activeForzen) || Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), NobillCommunicator.VMNobillAPIs.status.activeCooling) || Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), subscribtionDetails.status) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.status), NobillCommunicator.VMNobillAPIs.status.activeCold))
                //{
                //    StatusResult = (int)NumberBookingStatus.Frozen;
                //}
                //if (booked_numbers.ReservationStatus == (int)ReservationType.Termination/* && booked_numbers.BookingStatus == 1*/)
                //{
                //    StatusResult = (int)NumberBookingStatus.Terminated;
                //}
            }
            return StatusResult;
        }

        public GetRandomNumberDetailsResponseV3 GetRandomNumberForMNP()
        {
            GetRandomNumberDetailsResponseV3 Result = new GetRandomNumberDetailsResponseV3();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

            int RegId = int.Parse(ClientContext.Instance["RegId"]);

            BookedNumberOldV3 RandomNumberForMNP = new BookedNumberOldV3();

            List<BookedNumberOldV3> InitialBookedNumbers = GetUserInitialBookedNumbers(RegId);
            List<BookedNumberOldV3> CommitBookedNumbers = GetUserBookedNumbers(LP.WSC.Core.Utilites.ReservationType.commit, RegId);

            if (InitialBookedNumbers.FirstOrDefault(x => x.InTransferTo != null) != null)
            {
                RandomNumberForMNP = InitialBookedNumbers.FirstOrDefault(x => x.TransferStatus == 1);
                Result.ListResult.Add(RandomNumberForMNP);
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (CommitBookedNumbers.FirstOrDefault(x => x.InTransferTo != null) != null)
            {
                RandomNumberForMNP = CommitBookedNumbers.FirstOrDefault(x => x.TransferStatus == 1);
                Result.ListResult.Add(RandomNumberForMNP);
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
        }

        public GetMyNumbersResponseV3 GetMyNumbers(string reservationTypes)
        {
            GetMyNumbersResponseV3 response = new GetMyNumbersResponseV3();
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
            int responseCode = 0;
            response.ListResult = GetNumbers(reservationTypes, RegId, out responseCode);
            if (responseCode == -1)
                response.Response = (new ValidationMsg())[ResponseCode.InvalidForamtId].Result;
            else
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return response;
        }

        private List<BookedNumberV3> GetNumbers(string reservationTypes, int RegId, out int responseCode)
        {
            List<BookedNumberV3> response = new List<BookedNumberV3>();
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            List<Booked_Numbers> _externalNumbersAccess = new List<Booked_Numbers>();
            responseCode = 0;
            LP.WSC.Core.Utilites.ReservationType status;
            if (string.IsNullOrEmpty(reservationTypes) || reservationTypes.StartsWith(",") || !(Regex.Match(reservationTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(reservationTypes.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = -1;
                return response;
            }
            List<Booked_Numbers> externalNumbers = new List<Booked_Numbers>();

            List<int> ListIDs = UINumberStatus(reservationTypes.ToIntegerList());
            ListIDs = ListIDs.Distinct().ToList();
            POPlanServices client = new POPlanServices();
            List<Core.ExternalProductAPIs.Product> products = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
            // Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();

            using (WSCEntities context = new WSCEntities())
            {
                List<Booked_Numbers> numbers = new List<Booked_Numbers>();
                numbers = context.Booked_Numbers.Include("Registration").Include("VanityLevels").Where(x => (x.RegId == RegId && ListIDs.Contains(x.ReservationStatus ?? 0))).OrderBy(x => x.ReservationTime).Distinct().ToList<Booked_Numbers>();
                List<Booked_Numbers> numbersAfterDic = numbers.OrderBy(y => y.ID).GroupBy(x => x.BookedNumber).Select(g => g.Last()).ToList<Booked_Numbers>();
                List<int> numbersforAccess = context.Access.Where(z => z.RegID == RegId && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                if (numbersforAccess != null)
                {
                    numbersWitheAcces = context.Booked_Numbers.Include("Registration").Where(y => (numbersforAccess.Contains(y.ID) && ListIDs.Contains(y.ReservationStatus ?? 0))).OrderBy(x => x.ReservationTime).Distinct().ToList<Booked_Numbers>();
                    List<Booked_Numbers> numbersWitheAccesAfterDic = numbersWitheAcces.GroupBy(x => x.BookedNumber).Select(g => g.Last()).ToList<Booked_Numbers>();
                    numbersAfterDic.AddRange(numbersWitheAccesAfterDic);
                }

                foreach (var number in numbersAfterDic)
                {
                    int productCOde = int.Parse(number.ProductCode);
                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(p => p.ProductCode == productCOde);

                    string reservationDate = string.Empty;
                    if (number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial)
                    {
                        reservationDate = number.ReservationTime.ToWSCFormat();
                    }
                    else
                    {
                        reservationDate = number.CommitReservationTime.ToWSCFormat();
                    }
                    if (number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit && number.BookingStatus == 1)
                    {



                        status = LP.WSC.Core.Utilites.ReservationType.Activated;

                    }
                    else
                    {


                        status = (LP.WSC.Core.Utilites.ReservationType)number.ReservationStatus;


                    }
                    var GetSubscriptionDataObj = number.BookingStatus == 1 ? new GetSubscriptionDataResponse
                    {
                        NumberStatus = (int)Core.Utilites.NumberStatus.active
                    } : new GetSubscriptionDataResponse
                    {
                        NumberStatus = (int)Core.Utilites.NumberStatus.NotBookedYet
                    };
                    int Numberstatus = GetStatus(number);
                    string inTransferTo = null;
                    int? operatorId = null;
                    int regid = (int)number.RegId;
                    int recentMNPStatus = (int)TransferStatus.noSubmitted;
                    DateTime? MNPExpirydate = null;

                    if (number.IsMNP && number.BookingStatus == 0)
                    {
                        if ((number.ReservationStatus == 5 || number.ReservationStatus == 4) && number.MNPStatusID == 1)
                        {
                            number.MNPStatusID = 4;
                            context.SaveChanges();
                        }
                        if (number.ReservationStatus == 1 || number.ReservationStatus == 3)
                        {
                            Verification ExistVerification = context.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == RegId && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.MNP_OTP);
                            if (ExistVerification != null)
                            {
                                MNPExpirydate = ExistVerification.CodeDateTime.Value.AddMinutes(MNPExpiryDateInMin);
                            }
                        }

                    }
                    BookedNumberV3 bookedNumber = new BookedNumberV3()
                    {
                        MSISDN = number.BookedNumber != null ? number.BookedNumber : string.Empty,
                        BookingCode = number.NumberBookingCode,
                        ExpiryDate = number.BookingExpiryDate.ToWSCFormat(),
                        ReservationDate = reservationDate,
                        StatusDesc = status.ToString(),
                        SubscriptionStatus = GetSubscriptionDataObj.SubscriptionStatus,
                        NumberStatus = GetSubscriptionDataObj.NumberStatus,
                        TagName = number.TagName,
                        PUKCode = number.BookingStatus == 1 ? /*ViewPUKcode(number.BookedNumber)*/"" : "",
                        BookingStatus = status,
                        SubscriptionStatusChangeDays = GetSubscriptionDataObj.SubscriptionStatusChangeDays,
                        Status = Numberstatus,
                        IsCustomerAllowedToChangeNumber = false,//IsCustomerAllowedToChangeNumber(number.BookedNumber, RegId),
                        VanityLevelId = number.VanityLevels.VanityID /*== (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : (int)number.VanityLevelId*/,
                        MNPRecentStatus = recentMNPStatus,
                        InTransferTo = inTransferTo,
                        OperatorId = operatorId,
                        Email = number.Email,
                        productcategory = product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value,
                        productCode = number.ProductCode,
                        IsMNP = number.IsMNP,
                        MNPOTPExpiryDate = MNPExpirydate
                        //TransferStatus = (int)LP.WSC.Co\re.Utilites.TransferStatus.noSubmitted
                    };
                    foreach (Booked_Numbers item in externalNumbers)
                    {
                        if (item.MNPReferenceId == number.ID)
                        {
                            bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Rejected;

                            if (number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.commit)
                            {
                                bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted;
                            }
                            if (number.BookingExpiryDate < DateTime.Now && number.BookingStatus != 1)
                            {
                                bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Expired;
                            }
                            if (number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 1)
                            {
                                bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.InProgress;
                            }
                            if (number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.Termination)
                            {
                                bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.Approved;
                            }
                        }
                    }
                    if (!number.IsMNP || !number.IsHidden)
                        response.Add(bookedNumber);
                }
                //}
                return response;
            }
        }

        public int GetRecentMNPStatus(int regId, out string mnpNumber, out int? operatorId)
        {
            using (WSCEntities context = new WSCEntities())
            {
                Booked_Numbers mnpRequest = context.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegId == regId && p.MNPReferenceId != null && (p.ReservationStatus == (int)ReservationType.MNPRejected || (p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1) || p.ReservationStatus == (int)ReservationType.MNPInitial));
                if (mnpRequest != null && mnpRequest.CancelReservationTime != null && mnpRequest.ReservationStatus == (int)ReservationType.MNPRejected && mnpRequest.CancelReservationTime.Value.AddDays(ShowRecentMNPStatusInDays) > DateTime.Now)
                {
                    mnpNumber = mnpRequest.BookedNumber;
                    operatorId = mnpRequest.OperatorId;
                    return (int)TransferStatus.Rejected;
                }
                else if (mnpRequest != null && mnpRequest.RedemptionTime != null && mnpRequest.RedemptionTime.Value.AddDays(ShowRecentMNPStatusInDays) > DateTime.Now && mnpRequest.ReservationStatus == (int)ReservationType.commit && mnpRequest.BookingStatus == 1)
                {
                    mnpNumber = mnpRequest.BookedNumber;
                    operatorId = mnpRequest.OperatorId;
                    return (int)TransferStatus.Approved;
                }
                else if (mnpRequest != null && mnpRequest.ReservationStatus == (int)ReservationType.MNPInitial && mnpRequest.BookingExpiryDate > DateTime.Now)
                {
                    mnpNumber = mnpRequest.BookedNumber;
                    operatorId = mnpRequest.OperatorId;
                    return (int)TransferStatus.InProgress;
                }
                else
                {
                    mnpNumber = null;
                    operatorId = null;
                    return (int)TransferStatus.noSubmitted;
                }
            }
        }

        public bool IsCustomerAllowedToChangeNumber(string MSISDN, int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                if (!IsCustomerAllowedFlag)
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive && x.ChannelID.ToUpper() == "DST" && x.ChangeNumberLog.Count == 0);
                    UserCreditCard UserCreditCard = db.UserCreditCard.OrderBy(x => x.CreationDate).FirstOrDefault(x => x.RegID == regId);
                    if (registration != null && UserCreditCard != null && UserCreditCard.CreationDate.Value.AddMinutes(30) >= DateTime.Now)
                    {

                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {

                    return IsCustomerAllowedFlag;
                }
            }
        }

        public List<int> UINumberStatus(List<int> StatusIds)
        {
            List<int> UIStatusIds = new List<int>();
            foreach (int StatusId in StatusIds)
            {
                if (StatusId == (int)eUINumberStatus.Initial)
                {
                    UIStatusIds.Add((int)ReservationType.initial);
                }
                if (StatusId == (int)eUINumberStatus.commit)
                {
                    UIStatusIds.Add((int)ReservationType.commit);
                }
                if (StatusId == (int)eUINumberStatus.cancel)
                {
                    UIStatusIds.Add((int)ReservationType.cancel);

                }
                if (StatusId == (int)eUINumberStatus.AUTO_CANCELED)
                {
                    UIStatusIds.Add((int)ReservationType.autoCancel);

                }
                if (StatusId == (int)eUINumberStatus.INITIAL_MNP)
                {
                    UIStatusIds.Add((int)ReservationType.initial);

                }
                if (StatusId == (int)eUINumberStatus.INITIAL_N_CHANGE)
                {
                    UIStatusIds.Add((int)ReservationType.InitialToChangeNumber);
                }
                if (StatusId == (int)eUINumberStatus.Commit_N_CHANGE)
                {
                    UIStatusIds.Add((int)ReservationType.commitToChangeNumber);
                }

            }
            return UIStatusIds;
        }
    }
}