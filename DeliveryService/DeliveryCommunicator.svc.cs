using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.PeerToPeer;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using CallDeliveryAPIs;
using CallDeliveryAPIs.CarryDataContracts;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
//using LP.WSC.DataAccess;

namespace DeliveryService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "DeliveryCalls" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select DeliveryCalls.svc or DeliveryCalls.svc.cs at the Solution Explorer and start debugging.
    public class DeliveryCalls : IDeliveryCommunicator
    {
        //private BaseCourier careemInstance = CourierFactory.GetInstance(CourierFactory.CourierType.Careem);
        //private BaseCourier carryInstance = CourierFactory.GetInstance(CourierFactory.CourierType.Carry);
        //  private static int CarryNumberOfRetryToGetInformation = Convert.ToInt32(ConfigurationManager.AppSettings["CarryNumberOfRetryToGetInformation"].ToString());
        //  private static int CareemNumberOfRetryToGetInformation = Convert.ToInt32(ConfigurationManager.AppSettings["CareemNumberOfRetryToGetInformation"].ToString());
        private List<BaseCourier> lstCouriers = CourierFactory._GetInstance();
        private int ExpectedTime_TripEndedInMin = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTime_TripEndedInMin"] ?? "10");
        private string[] CarryDummyDrivers = System.Configuration.ConfigurationManager.AppSettings["CarryDummyDrivers"].Split(',');
        private bool StcAllowedCOD = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["StcAllowedCOD"]);

        private string UPCOMING = DeliverBookingStatus.UPCOMING.ToString().ToLower();
        private string DRIVER_ASSIGNED = DeliverBookingStatus.DRIVER_ASSIGNED.ToString().ToLower();
        private string DRIVER_COMING = DeliverBookingStatus.DRIVER_COMING.ToString().ToLower();
        private string DRIVER_HERE = DeliverBookingStatus.DRIVER_HERE.ToString().ToLower();
        private string TRIP_STARTED = DeliverBookingStatus.TRIP_STARTED.ToString().ToLower();
        private string TRIP_ENDED = DeliverBookingStatus.TRIP_ENDED.ToString().ToLower();
        private string CANCELED = DeliverBookingStatus.CANCELED.ToString().ToLower();
        private string REJECTED_DUE_TO_CAPACITY = DeliverBookingStatus.REJECTED_DUE_TO_CAPACITY.ToString().ToLower();
        private string REJECTED_DUE_TO_BLACK_OUT = DeliverBookingStatus.REJECTED_DUE_TO_BLACK_OUT.ToString().ToLower();
        private string REJECTED_DUE_TO_NO_DRIVERS = DeliverBookingStatus.REJECTED_DUE_TO_NO_DRIVERS.ToString().ToLower();
        private static string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi"; 
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();



        public ProductsResponse GetAvaiableCars(double longitude, double latitude, int regId)
        {
            bool COD = false;
            ProductsResponse objProductsResponse = null;
            _Province province = new _Province();
            WSCEntities db = new WSCEntities();
            LP.WSC.DataAccess.DeliveryRequest DeliveryInformation = db.DeliveryRequest.Where(x => x.RegID == regId).OrderByDescending(y => y.RequestDateTime).FirstOrDefault();
            if (DeliveryInformation != null)
            {
                if (DeliveryInformation.AmountToCollect != null && DeliveryInformation.AmountToCollect != 0)
                    COD = true;
            }

            int ProvinceId = province.GetProvinceID(latitude.ToString(), longitude.ToString(), COD);
            if (ProvinceId == -1)
            {
                objProductsResponse = new ProductsResponse();
                objProductsResponse.code = "-7";
                return objProductsResponse;

            }
            var doublectcourier = lstCouriers.Where(x => x.Provinces.Contains(ProvinceId.ToString()) && x.IsEnabled == true);
            if (COD == false && StcAllowedCOD == false && doublectcourier.Count() > 1)
            {
                BaseCourier Shipa = lstCouriers.FirstOrDefault(x => x.ID == (int)CourierType.Carry);

                lstCouriers.Remove(Shipa);
            }
            //  lstCouriers.OrderBy(p => p.Priority).Where(p => p.IsEnabled && p.Provinces.Any(x => x == ProvinceId.ToString()) && (p.WorkingStartTime <= DateTime.Now.TimeOfDay && p.WorkingEndTime >= DateTime.Now.TimeOfDay)).ToList().ForEach(courier =>
            foreach (BaseCourier courier in lstCouriers.OrderBy(p => p.Priority).Where(p => p.IsEnabled && p.Provinces.Any(x => x == ProvinceId.ToString()) && (p.CourierWorkingTime.Any(x => x.WorkingStartTime <= DateTime.Now.TimeOfDay && x.WorkingEndTime >= DateTime.Now.TimeOfDay))).ToList())
            {
                try
                {
                    try
                    {
                        objProductsResponse = courier.GetAvaiableCars(longitude, latitude, regId);
                        if (objProductsResponse != null && string.IsNullOrEmpty(objProductsResponse.code))
                            return objProductsResponse;
                    }
                    catch
                    {
                        // reset the value to make the other instance 
                        objProductsResponse = null;
                    }
                    //objProductsResponse = carryInstance.GetAvaiableCars(longitude, latitude, regId);
                }
                catch (Exception ex)
                {
                    DeliveryServiceAddRequestLog(regId, "GetAvaiableCars", string.Empty, "Carry integration throw exception=" + ex.ToString());
                }
                if (objProductsResponse == null || !string.IsNullOrEmpty(objProductsResponse.code))
                {
                    objProductsResponse = courier.GetAvaiableCars(longitude, latitude, regId);
                }
            }
            return objProductsResponse;
        }
        public BookingsResponse Bookings(int product_id, double longitude, double latitude, string NavigationInstruction, string MobileNumber, int RegId, string email, string customerName, int operation, int bookingId, int SaveDeliveryRequestId, out TripInformationResponse TripInformation, string CustomerID, string PackageDescription, string PackageName, decimal AmountToCollect)
        {
            bool COD = false;
            bool IsDummyDrive = false;
            string DummyDriveOrderId = string.Empty;
            string DummyDriveName = string.Empty;
            string cancellationReason = "2";
            string AccountNumber = "", brand = "", subscriptionType="";
            BookingsResponse objBookingsResponse = null;
            ProductsResponse objGetAvaiableCarsResponse = null;
            TripInformation = new TripInformationResponse();
            _Province province = new _Province();
            if (MobileNumber != null)
                MobileNumber = MobileNumber.Replace("+", "").Replace(" ", "");

            WSCEntities WSCdb = new WSCEntities();
            LP.WSC.DataAccess.DeliveryRequest DeliveryInformation = WSCdb.DeliveryRequest.Where(x => x.RegID == RegId).OrderByDescending(y => y.RequestDateTime).FirstOrDefault();
            if (DeliveryInformation != null)
            {
                if (DeliveryInformation.AmountToCollect != null && DeliveryInformation.AmountToCollect != 0)
                    COD = true;
            }


            int ProvinceId = province.GetProvinceID(latitude.ToString(), longitude.ToString(), COD);
            if (ProvinceId != -1)
            {
                //var doublectcourier = lstCouriers.Where(x => x.Provinces.Contains(ProvinceId.ToString()) && x.IsEnabled == true);
                //if (StcAllowedCOD == false)
                //{
                //    if (COD == false && doublectcourier.Count() > 1)
                //    {
                //        BaseCourier Shipa = lstCouriers.FirstOrDefault(x => x.ID == (int)CourierType.Carry);

                //        lstCouriers.Remove(Shipa);
                //    }
                //    else
                //    {
                //        BaseCourier STC = lstCouriers.FirstOrDefault(x => x.ID == (int)CourierType.STC);

                //        lstCouriers.Remove(STC);
                //    }
                //}
                //else
                //{
                //    if (doublectcourier.Count() > 1)
                //    {
                //        BaseCourier Shipa = lstCouriers.FirstOrDefault(x => x.ID == (int)CourierType.Carry);

                //        lstCouriers.Remove(Shipa);
                //    }
                //}

                List<BaseCourier> Couriers = lstCouriers.OrderBy(p => p.Priority).Where(p => p.IsEnabled && p.Provinces.Any(x => x == ProvinceId.ToString()) && (p.CourierWorkingTime.Any(x => x.WorkingStartTime <= DateTime.Now.TimeOfDay && x.WorkingEndTime >= DateTime.Now.TimeOfDay))).ToList();
                foreach (BaseCourier courier in Couriers)
                //  lstCouriers.OrderBy(p => p.Priority).Where(p => p.IsEnabled && (p.WorkingStartTime <= DateTime.Now.TimeOfDay && p.WorkingEndTime >= DateTime.Now.TimeOfDay)).ToList().ForEach(courier =>
                {
                    if (!string.IsNullOrEmpty(TripInformation.status) && TripInformation.driver_details != null && !string.IsNullOrEmpty(TripInformation.driver_details.driver_name) && !IsDummyDrive)
                        break;
                    try
                    {
                        if (courier.NumberOfRetries > 0)
                        {
                            int productID = product_id;
                            int responsecode = 0;
                            if (!IsDummyDrive)
                                SaveDeliveryRequestId = SaveDeliveryRequest(bookingId, string.Empty, longitude, latitude, NavigationInstruction, MobileNumber, customerName, RegId, email, TripInformation, operation, 0, out responsecode, SaveDeliveryRequestId, "", null, (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Requested, CustomerID);
                            if (productID == 0)
                            {
                                objGetAvaiableCarsResponse = courier.GetAvaiableCars(longitude, latitude, RegId);
                                if (objGetAvaiableCarsResponse != null && string.IsNullOrEmpty(objGetAvaiableCarsResponse.code))
                                {
                                    productID = objGetAvaiableCarsResponse.products[0].product_id;

                                }
                                else
                                {
                                    if (objBookingsResponse == null)
                                        objBookingsResponse = new BookingsResponse();
                                    if (Couriers.IndexOf(courier) == Couriers.Count - 1)
                                    {
                                        if (!IsDummyDrive)
                                            SaveDeliveryRequestId = SaveDeliveryRequest(bookingId, objBookingsResponse.booking_id, longitude, latitude, NavigationInstruction, MobileNumber, customerName, RegId, email, TripInformation, operation, objBookingsResponse.Courier, out responsecode, SaveDeliveryRequestId, "NoAvaiableCars");
                                    }
                                }
                            }

                            objBookingsResponse = courier.Bookings(productID, longitude, latitude, NavigationInstruction, MobileNumber, RegId, email, customerName, PackageDescription, PackageName, AmountToCollect, SaveDeliveryRequestId);
                            objBookingsResponse.Courier = courier.ID;
                            if (objBookingsResponse != null && string.IsNullOrEmpty(objBookingsResponse.code) && !string.IsNullOrEmpty(objBookingsResponse.booking_id))
                            {
                                if (!IsDummyDrive)
                                    SaveDeliveryRequestId = SaveDeliveryRequest(bookingId, objBookingsResponse.booking_id, longitude, latitude, NavigationInstruction, MobileNumber, customerName, RegId, email, TripInformation, operation, objBookingsResponse.Courier, out responsecode, SaveDeliveryRequestId);

                                for (int i = 0; i < courier.NumberOfRetries; i++)
                                {
                                    try
                                    {
                                        TripInformation = courier.GetTripInformation(objBookingsResponse.booking_id, RegId);
                                        if (string.IsNullOrEmpty(TripInformation.status) || TripInformation.driver_details == null || string.IsNullOrEmpty(TripInformation.driver_details.driver_name))
                                            System.Threading.Thread.Sleep(500);
                                        else
                                        {
                                           
                                            SubscribtionData subscribtionDataDetails = null;

                                            NobillCustomerDetails.GetSubscribtionData(MobileNumber, out subscribtionDataDetails);
                                            if (subscribtionDataDetails != null)
                                            {
                                                AccountNumber = subscribtionDataDetails.account_number;
                                                subscriptionType = subscribtionDataDetails.subscriptiontype;
                                            }

                                            if (!string.IsNullOrWhiteSpace(AccountNumber))
                                            {
                                                if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                                    brand = NotificationBrandVirgin;

                                                if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                                    brand = NotificationBrandFriendi;
                                            }


                                            NotificationIntegration notification = new NotificationIntegration();
                                            notification.CallNotification("DriverAssigned", email, brand);
                                            SaveDeliveryRequestId = SaveDeliveryRequest(bookingId, objBookingsResponse.booking_id, longitude, latitude, NavigationInstruction, MobileNumber, customerName, RegId, email, TripInformation, operation, objBookingsResponse.Courier, out responsecode, SaveDeliveryRequestId, "", DateTime.Now, (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.DriverAssign);

                                            if (IsDummyDrive)
                                            {
                                                ResponseResult result = BookingCancellation(DummyDriveOrderId, RegId, "");
                                            }
                                            string CurrentDriverName = TripInformation.driver_details.driver_name.ToLower();
                                            if (CarryDummyDrivers.Any(p => p == CurrentDriverName))
                                            {
                                                DummyDriveName = TripInformation.driver_details.driver_name;
                                                DummyDriveOrderId = objBookingsResponse.booking_id;
                                                IsDummyDrive = true;
                                                using (DeliveryServiceEntities db = new DeliveryServiceEntities())
                                                {
                                                    CallDeliveryAPIs.DeliveryRequest Delivery = db.DeliveryRequest.FirstOrDefault(p => p.ID == SaveDeliveryRequestId);
                                                    if (Delivery != null)
                                                    {
                                                        Delivery.DummyDriverOrderId = DummyDriveOrderId;
                                                        Delivery.DummyDriverName = DummyDriveName;
                                                        db.SaveChanges();
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                //using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                                                //{
                                                //    client.AddNewDeliveryToCheck(objBookingsResponse.booking_id, RegId.ToString());
                                                //}
                                                IsDummyDrive = false;
                                            }
                                            break;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        DeliveryServiceAddRequestLog(RegId, "GetTrackingInformation", string.Empty, "integration throw exception=" + ex.ToString());
                                    }
                                    if (i == (courier.NumberOfRetries - 1))
                                    {
                                        // ResponseResult result= courier.BookingCancellation(objBookingsResponse.booking_id, RegId, cancellationReason);
                                        ResponseResult result = BookingCancellation(objBookingsResponse.booking_id, RegId, cancellationReason);
                                        if (string.IsNullOrEmpty(result.code))
                                        {
                                            UpdateDeliveryRequest(objBookingsResponse.booking_id, string.Empty, CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.AutoCanceled/*Driver information is missing*/);
                                        }
                                    }
                                }

                            }
                            else
                            {
                                if (objBookingsResponse == null)
                                    objBookingsResponse = new BookingsResponse();
                                if (Couriers.IndexOf(courier) == Couriers.Count - 1)
                                {
                                    if (!IsDummyDrive)
                                        SaveDeliveryRequestId = SaveDeliveryRequest(bookingId, objBookingsResponse.booking_id, longitude, latitude, NavigationInstruction, MobileNumber, customerName, RegId, email, TripInformation, operation, objBookingsResponse.Courier, out responsecode, SaveDeliveryRequestId, "NoAvaiableCars");
                                }
                            }

                            //else
                            //{
                            //    objGetAvaiableCarsResponse = courier.GetAvaiableCars(longitude, latitude, RegId);
                            //    product_id = objGetAvaiableCarsResponse.products.OrderBy(x => x.display_order).FirstOrDefault().product_id;
                            //    objBookingsResponse = courier.Bookings(product_id, longitude, latitude, NavigationInstruction, MobileNumber, RegId, email, customerName);
                            //    TripInformationObj = GetCourierTripInformation(objBookingsResponse.booking_id, RegId, courier);
                            //    objBookingsResponse.Courier = courier.ID;
                            //    TripInformation = TripInformationObj;
                            //    return objBookingsResponse;
                            //}
                            //}
                            //else
                            //{
                            //    objGetAvaiableCarsResponse = courier.GetAvaiableCars(longitude, latitude, RegId);
                            //    product_id = objGetAvaiableCarsResponse.products.OrderBy(x => x.display_order).FirstOrDefault().product_id;
                            //    objBookingsResponse = courier.Bookings(product_id, longitude, latitude, NavigationInstruction, MobileNumber, RegId, email, customerName);
                            //    TripInformationObj = GetCourierTripInformation(objBookingsResponse.booking_id, RegId, courier);
                            //    objBookingsResponse.Courier = (int)CourierType.Careem;
                            //    return objBookingsResponse;
                        }
                    }
                    catch (Exception ex)
                    {
                        int responsecode = 0;
                        if (Couriers.IndexOf(courier) == Couriers.Count - 1)
                        {
                            if (!IsDummyDrive)
                            {
                                SaveDeliveryRequestId = SaveDeliveryRequest(bookingId, objBookingsResponse.booking_id, longitude, latitude, NavigationInstruction, MobileNumber, customerName, RegId, email, TripInformation, operation, objBookingsResponse.Courier, out responsecode, SaveDeliveryRequestId, "exception occurred");
                            }
                        }
                        using (DeliveryServiceEntities db = new DeliveryServiceEntities())
                        {
                            var SaveDeliveryRequest = db.DeliveryRequest.FirstOrDefault(p => p.ID == SaveDeliveryRequestId);
                            SaveDeliveryRequest.Exception = ex.ToString();
                            db.SaveChanges();
                        }
                        DeliveryServiceAddRequestLog(RegId, "Bookings", string.Empty, "integration throw exception=" + ex.ToString());
                        if (!string.IsNullOrEmpty(objBookingsResponse.booking_id))
                        {
                            BookingCancellation(objBookingsResponse.booking_id, RegId, "exception occurred");
                        }
                        //objGetAvaiableCarsResponse = courier.GetAvaiableCars(longitude, latitude, RegId);
                        //product_id = objGetAvaiableCarsResponse.products.OrderBy(x => x.display_order).FirstOrDefault().product_id;
                        //objBookingsResponse = courier.Bookings(product_id, longitude, latitude, NavigationInstruction, MobileNumber, RegId, email, customerName);
                        //TripInformation = GetCourierTripInformation(objBookingsResponse.booking_id, RegId, courier);
                        //objBookingsResponse.Courier = courier.ID;
                        //return objBookingsResponse;
                    }
                    if (IsDummyDrive)
                        continue;
                    break;
                }
            }
            if (objBookingsResponse == null)
            {
                objBookingsResponse = new BookingsResponse() { code = "BK-0005" };
                int responsecode = 0;
                SaveDeliveryRequestId = SaveDeliveryRequest(bookingId, string.Empty, longitude, latitude, NavigationInstruction, MobileNumber, customerName, RegId, email, TripInformation, operation, 0, out responsecode, SaveDeliveryRequestId, "NotOperatingInThisArea");

            }
            return objBookingsResponse;
        }
        public TripInformationResponse GetTripInformation(string bookingId, int regId)
        {
            BaseCourier deliveryAPIs = CourierFactory.GetInstance(bookingId);
            return deliveryAPIs.GetTripInformation(bookingId, regId);
        }
        public TrackInformationResponse GetTrackInformation(string bookingId, int regId)
        {
            BaseCourier deliveryAPIs = CourierFactory.GetInstance(bookingId);
            return deliveryAPIs.GetTrackInformation(bookingId, regId);
        }
        public TimeResponse GetETAInformation(double start_latitude, double start_longitude, int product_id, int regId)
        {
            // get carry, if fail get careem
            bool COD = false;
            WSCEntities WSCdb = new WSCEntities();
            LP.WSC.DataAccess.DeliveryRequest DeliveryInformation = WSCdb.DeliveryRequest.Where(x => x.RegID == regId).OrderByDescending(y => y.RequestDateTime).FirstOrDefault();
            if (DeliveryInformation != null)
            {
                if (DeliveryInformation.AmountToCollect != null && DeliveryInformation.AmountToCollect != 0)
                    COD = true;
            }
            TimeResponse objTimeResponse = new TimeResponse();
            _Province province = new _Province();
            int ProvinceId = province.GetProvinceID(start_latitude.ToString(), start_longitude.ToString(), COD);
            if (ProvinceId != -1)
            {
                var doublectcourier = lstCouriers.Where(x => x.Provinces.Contains(ProvinceId.ToString()) && x.IsEnabled == true);
                if (COD == false && StcAllowedCOD == false && doublectcourier.Count() > 1)
                {

                    BaseCourier Shipa = lstCouriers.FirstOrDefault(x => x.ID == (int)CourierType.Carry);

                    lstCouriers.Remove(Shipa);
                }
                if (lstCouriers.Any(p => p.IsEnabled && p.Provinces.Any(x => x == ProvinceId.ToString()) && (p.CourierWorkingTime.Any(x => x.WorkingStartTime <= DateTime.Now.TimeOfDay && x.WorkingEndTime >= DateTime.Now.TimeOfDay))))
                {
                    foreach (BaseCourier courier in lstCouriers.OrderBy(p => p.Priority).Where(p => p.IsEnabled && p.Provinces.Any(x => x == ProvinceId.ToString()) && (p.CourierWorkingTime.Any(x => x.WorkingStartTime <= DateTime.Now.TimeOfDay && x.WorkingEndTime >= DateTime.Now.TimeOfDay))).ToList())
                    // lstCouriers.OrderBy(p => p.Priority).Where(p => p.IsEnabled && p.Provinces.Any(x => x == ProvinceId.ToString()) && (p.WorkingStartTime <= DateTime.Now.TimeOfDay && p.WorkingEndTime >= DateTime.Now.TimeOfDay)).ToList().ForEach(courier =>
                    {
                        try
                        {
                            objTimeResponse = courier.GetETAInformation(start_latitude, start_longitude, product_id, regId);
                            if (string.IsNullOrEmpty(objTimeResponse.code))
                                return objTimeResponse;
                        }
                        catch (Exception ex)
                        {
                            DeliveryServiceAddRequestLog(regId, "GetETAInformation", string.Empty, "Carry integration throw exception=" + ex.ToString());
                        }
                        if (objTimeResponse == null || string.IsNullOrEmpty(objTimeResponse.code))
                        {
                            ProductsResponse objProductsResponse = null;
                            objProductsResponse = courier.GetAvaiableCars(start_longitude, start_latitude, regId);

                            if (string.IsNullOrEmpty(objProductsResponse.code))
                            {
                                int productId = objProductsResponse.products.OrderBy(x => x.display_order).FirstOrDefault().product_id;
                                objTimeResponse = courier.GetETAInformation(start_latitude, start_longitude, productId, regId);
                            }
                        }
                    }
                }
                else
                {
                    objTimeResponse.code = "-5";
                    objTimeResponse.message = "Out of service time";
                }
            }
            else
            {
                objTimeResponse.code = "-7";
                objTimeResponse.message = "invalid location";
            }
            return objTimeResponse;
        }
        public ResponseResult BookingCancellation(string bookingId, int regId, string cancellationReason)
        {

            BaseCourier deliveryAPIs = CourierFactory.GetInstance(bookingId);

            //ResponseResult result = new ResponseResult { code = "8", message = "Success" };
            ResponseResult result = deliveryAPIs.BookingCancellation(bookingId, regId);
            if (string.IsNullOrEmpty(result.code))
            {
                UpdateDeliveryRequest(bookingId, cancellationReason);
            }
            return result;
        }

        private int DeliveryServiceAddRequestLog(int RegId, string MethodName, string Request, string response)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                CallDeliveryAPIs.DeliveryServiceTransactionLog log = new CallDeliveryAPIs.DeliveryServiceTransactionLog
                {
                    MethodName = MethodName,
                    RegId = RegId,
                    Request = Request,
                    CreationDate = DateTime.Now,
                    Response = response
                };
                db.DeliveryServiceTransactionLog.Add(log);
                db.SaveChanges();
                return log.ID;
            }

        }

        //private TripInformationResponse GetCourierTripInformation(string bookingId, int regId, BaseCourier courier)
        //{
        //    TripInformationResponse TripInformation = new TripInformationResponse();
        //    for (int i = 0; i < courier.NumberOfRetries; i++)
        //    {
        //        TripInformation = courier.GetTripInformation(bookingId, regId);
        //        if (string.IsNullOrEmpty(TripInformation.status) || TripInformation.driver_details == null || string.IsNullOrEmpty(TripInformation.driver_details.driver_name))
        //            System.Threading.Thread.Sleep(500);
        //        else
        //            break;
        //        if (i == (courier.NumberOfRetries - 1))
        //        {
        //            BookingCancellation(bookingId, regId, string.Empty/*Driver information is missing*/);
        //            //courier.BookingCancellation(bookingId, regId);
        //        }
        //    }
        //    return TripInformation;
        //}

        public activateOrderResult ActivateOrder(string bookingId, string IMSI, string DealerCode, int regId)
        {
            activateOrderResult result = new activateOrderResult();
            Carry objCarry = new Carry();
            result = objCarry.ActivateOrder(bookingId, IMSI, regId, DealerCode);
            return result;
        }

        public bool IsTripEnded(string bookingId, int regId)
        {
            TrackInformationResponse TrackInformationResponseobj = null;

            TrackInformationResponseobj = GetTrackInformation(bookingId, regId);
            CallDeliveryAPIs.DeliveryTrackingStatus DeliveryTracking = null;
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                CallDeliveryAPIs.DeliveryRequest deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.CareemBookingID == bookingId && p.RegID == regId);
                if (deliveryRequest != null)
                    DeliveryTracking = db.DeliveryTrackingStatus.OrderByDescending(p => p.LastUpdateDate).FirstOrDefault(p => p.CourierBookingID == bookingId);//&& (p.Status.ToLower() == TRIP_ENDED || p.Status.ToLower() == TRIP_STARTED || p.Status.ToLower() == TRIP_STARTED));

                if (DeliveryTracking == null && deliveryRequest != null)
                {
                    bool isTripEnded = false;
                    if (TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == CANCELED || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_CAPACITY || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_BLACK_OUT || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_NO_DRIVERS))
                    {
                        isTripEnded = true;
                    }
                    if (TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == DRIVER_HERE || TrackInformationResponseobj.status.ToLower() == TRIP_STARTED) && DeliveryTracking.TripEndedDate.HasValue && DeliveryTracking.TripEndedDate.Value.AddMinutes(ExpectedTime_TripEndedInMin) < DateTime.Now)
                    {
                        isTripEnded = true;
                    }
                    if (TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == TRIP_ENDED))
                    {
                        isTripEnded = true;
                    }
                    DeliveryTracking = new CallDeliveryAPIs.DeliveryTrackingStatus() { CourierBookingID = bookingId, IsTripEnded = isTripEnded, LastUpdateDate = DateTime.Now, Status = TrackInformationResponseobj.status, ETA = TrackInformationResponseobj.eta.ToString(), Latitude = TrackInformationResponseobj.driver_location_details.latitude.ToString(), Longitude = TrackInformationResponseobj.driver_location_details.longitude.ToString(), RegId = regId, DeliveryRequestId = deliveryRequest.ID };
                    db.DeliveryTrackingStatus.Add(DeliveryTracking);
                    db.SaveChanges();
                }
            }
            if (TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == CANCELED || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_CAPACITY || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_BLACK_OUT || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_NO_DRIVERS))

            {

                return true;
            }
            else if (DeliveryTracking != null && TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == DRIVER_HERE || TrackInformationResponseobj.status.ToLower() == TRIP_STARTED) && DeliveryTracking.TripEndedDate.HasValue && DeliveryTracking.TripEndedDate.Value.AddMinutes(ExpectedTime_TripEndedInMin) < DateTime.Now)
            {

                return true;
            }
            else if (DeliveryTracking != null && TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == TRIP_ENDED))
            {

                return true;
            }
            return false;
        }

        public bool IsTripCompleted(string bookingId, int regId)
        {
            TrackInformationResponse TrackInformationResponseobj = null;

            TrackInformationResponseobj = GetTrackInformation(bookingId, regId);
            CallDeliveryAPIs.DeliveryRequestTracking DeliveryTracking = null;
            //using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            //{
            //    //DeliveryRequest deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.CareemBookingID == bookingId && p.RegID == regId);
            //    //if (deliveryRequest != null)
            //    //    DeliveryTracking = db.DeliveryRequestTracking.OrderByDescending(p => p.DateTime).FirstOrDefault(p => p.DeliveryRequestID == deliveryRequest.ID);//&& (p.Status.ToLower() == TRIP_ENDED || p.Status.ToLower() == TRIP_STARTED || p.Status.ToLower() == TRIP_STARTED));
            //}
            //if (TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == CANCELED || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_CAPACITY || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_BLACK_OUT || TrackInformationResponseobj.status.ToLower() == REJECTED_DUE_TO_NO_DRIVERS))
            //{
            //    return true;
            //}
            //else if (DeliveryTracking != null && TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == DRIVER_HERE || TrackInformationResponseobj.status.ToLower() == TRIP_STARTED) && deliveryRequest.TripEndedDate.HasValue && DeliveryTracking.TripEndedDate.Value.AddMinutes(ExpectedTime_TripEndedInMin) < DateTime.Now)
            //{
            //    return true;
            //}
            if (/*DeliveryTracking != null &&*/ TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == TRIP_ENDED))
            {
                return true;
            }
            return false;
        }

        public int SaveDeliveryRequest(int bookedNumberId, string booking_id, double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int regId, string email, TripInformationResponse TripInformationResponseobj, int operation, int courier, out int ResponseCode, int id = 0, string canceltionReason = "", DateTime? DriverAssignDateTime = null, int? deliveryStatus = null, string CustomerID = "")
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                if (TripInformationResponseobj == null)
                {
                    TripInformationResponseobj = new TripInformationResponse();
                }
                CallDeliveryAPIs.DeliveryRequest SaveDeliveryRequest;
                if (id != 0)
                    SaveDeliveryRequest = db.DeliveryRequest.FirstOrDefault(p => p.ID == id);
                else
                {
                    SaveDeliveryRequest = db.DeliveryRequest.FirstOrDefault(p => p.RegID == regId && p.CareemBookingID == booking_id);
                }
                ResponseCode = 0;
                CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus requestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery;
                if (string.IsNullOrEmpty(booking_id) && (canceltionReason == "NoAvaiableCars" || canceltionReason == "exception occurred"))
                {
                    requestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial;
                    if (TripInformationResponseobj.driver_details == null || TripInformationResponseobj.vehicle_details == null)
                    {
                        TripInformationResponseobj.driver_details = new DriverDetails();
                        TripInformationResponseobj.vehicle_details = new VehicleDetails();
                    }
                }
                else if (string.IsNullOrEmpty(booking_id))
                {
                    requestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery;
                    if (TripInformationResponseobj.driver_details == null || TripInformationResponseobj.vehicle_details == null)
                    {

                        TripInformationResponseobj.driver_details = new DriverDetails();
                        TripInformationResponseobj.vehicle_details = new VehicleDetails();
                    }
                }
                else if (TripInformationResponseobj.driver_details == null || TripInformationResponseobj.vehicle_details == null || TripInformationResponseobj.driver_details.driver_name == null)
                {
                    TripInformationResponseobj.driver_details = new DriverDetails();
                    TripInformationResponseobj.vehicle_details = new VehicleDetails();
                    requestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery;
                }
                else
                {
                    requestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed;
                }


                if (SaveDeliveryRequest == null)
                {
                    SaveDeliveryRequest = new CallDeliveryAPIs.DeliveryRequest()
                    {
                        Latitude = latitude.ToString(),
                        Longitude = longitude.ToString(),
                        RegID = regId,
                        NumberBookingID = bookedNumberId,
                        MobileNumber = mobileNumber,
                        NavigationInstructions = navigationInstruction ?? string.Empty,
                        CustomerName = customerName,
                        CareemBookingID = booking_id,
                        DriverName = TripInformationResponseobj.driver_details.driver_name ?? "unknown driver_name",
                        DriverPhoneNumber = TripInformationResponseobj.driver_details.driver_number ?? "unknown driver_number",
                        DriverImageURL = TripInformationResponseobj.driver_details.driver_picture ?? "unknown driver_picture",
                        VehiclePlateNumber = TripInformationResponseobj.vehicle_details.license_plate ?? "unknown license_plate",
                        VehicleModel = TripInformationResponseobj.vehicle_details.model ?? "unknown model",
                        VehicleMake = TripInformationResponseobj.vehicle_details.make ?? "unknown make",
                        VehicleColor = TripInformationResponseobj.vehicle_details.color ?? "unknown color",
                        OperationType = operation,
                        RequestDateTime = DateTime.Now,
                        CourierID = courier,
                        RequestStatus = (int)requestStatus,
                    };

                    db.DeliveryRequest.Add(SaveDeliveryRequest);
                }
                else
                {
                    SaveDeliveryRequest.Latitude = latitude.ToString();
                    SaveDeliveryRequest.Longitude = longitude.ToString();
                    SaveDeliveryRequest.RegID = regId;
                    SaveDeliveryRequest.NumberBookingID = bookedNumberId;
                    SaveDeliveryRequest.MobileNumber = mobileNumber;
                    SaveDeliveryRequest.NavigationInstructions = navigationInstruction ?? string.Empty;
                    SaveDeliveryRequest.CustomerName = customerName;
                    SaveDeliveryRequest.CareemBookingID = booking_id ?? string.Empty;
                    SaveDeliveryRequest.DriverName = TripInformationResponseobj.driver_details.driver_name ?? "unknown driver_name";
                    SaveDeliveryRequest.DriverPhoneNumber = TripInformationResponseobj.driver_details.driver_number ?? "unknown driver_number";
                    SaveDeliveryRequest.DriverImageURL = TripInformationResponseobj.driver_details.driver_picture ?? "unknown driver_picture";
                    SaveDeliveryRequest.VehiclePlateNumber = TripInformationResponseobj.vehicle_details.license_plate ?? "unknown license_plate";
                    SaveDeliveryRequest.VehicleModel = TripInformationResponseobj.vehicle_details.model ?? "unknown model";
                    SaveDeliveryRequest.VehicleMake = TripInformationResponseobj.vehicle_details.make ?? "unknown make";
                    SaveDeliveryRequest.VehicleColor = TripInformationResponseobj.vehicle_details.color ?? "unknown color";
                    SaveDeliveryRequest.OperationType = operation;
                    SaveDeliveryRequest.CourierID = courier;
                    SaveDeliveryRequest.RequestStatus = (int)requestStatus;
                    SaveDeliveryRequest.RequestDateTime = DateTime.Now;
                }
                if (!string.IsNullOrEmpty(canceltionReason))
                {
                    SaveDeliveryRequest.CustomerCancelationReason = canceltionReason;
                    SaveDeliveryRequest.DeliveryClosingReason = (int)ClosingReason.TerminatedBySystem;
                    SaveDeliveryRequest.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                    SaveDeliveryRequest.ClosedDateTime = DateTime.Now;
                }
                // if (requestStatus ==DeliveryRequestStatus.Confirmed)// to remove the error from courier have high priority
                //{
                //    SaveDeliveryRequest.CustomerCancelationReason = "";
                //}
                if (SaveDeliveryRequest.DriverAssignDateTime == null && DriverAssignDateTime != null)
                {
                    SaveDeliveryRequest.DriverAssignDateTime = DriverAssignDateTime;
                }
                if (!string.IsNullOrEmpty(CustomerID))
                {
                    SaveDeliveryRequest.CustomerID = CustomerID;
                }
                if (deliveryStatus != null)
                {
                    SaveDeliveryRequest.DeliveryStatusId = deliveryStatus;
                }
                db.SaveChanges();
                return SaveDeliveryRequest.ID;
            }
        }

        public void UpdateDeliveryRequest(string deliverybookingID, string reason, CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus RequestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Canceled)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                var deliveryrequest = db.DeliveryRequest.FirstOrDefault(x => x.CareemBookingID == deliverybookingID);
                if (deliveryrequest != null)
                {
                    deliveryrequest.CustomerCancelationTime = DateTime.Now;
                    deliveryrequest.CustomerCancelationReason = reason;
                    deliveryrequest.RequestStatus = (int)RequestStatus;
                    deliveryrequest.DeliveryClosingReason = (int)ClosingReason.CanceledByCustomer;
                    deliveryrequest.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                    deliveryrequest.ClosedDateTime = DateTime.Now;
                    db.SaveChanges();
                }

            }
        }

    }
}
