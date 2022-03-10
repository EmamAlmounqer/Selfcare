using CallDeliveryAPIs.CarryDataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallDeliveryAPIs
{
    public abstract class BaseCourier
    {
        public int ID { get; set; }
        public TimeSpan WorkingStartTime { get; set; }
        public TimeSpan WorkingEndTime { get; set; }
        public List<CourierWorkingTime> CourierWorkingTime { get; set; }
        public List<string> Provinces { get; set; }
        public int Priority { get; set; }
        public bool IsEnabled { get; set; }
        public int NumberOfRetries { get; set; }
        public abstract ProductsResponse GetAvaiableCars(double longitude, double latitude, int regId);
        public abstract BookingsResponse Bookings(int product_id, double longitude, double latitude, string NavigationInstruction, string MobileNumber, int RegId, string email, string customerName, string PackageDescription, string PackageName, decimal AmountToCollect,int SaveDeliveryRequestId);
        public abstract TripInformationResponse GetTripInformation(string bookingId, int regId);
        public abstract TrackInformationResponse GetTrackInformation(string bookingId, int regId);
        public abstract TimeResponse GetETAInformation(double start_latitude, double start_longitude, int product_id, int regId);
        public abstract ResponseResult BookingCancellation(string bookingId, int regId, string cancellationReason = "1");
        public abstract activateOrderResult ActivateOrder(string bookingId, string IMSI, int regId, string DealerCode);

    }
    public static class CourierFactory
    {
        public static BaseCourier GetInstance()
        {
            // return new Careem();
            return new Carry();
        }

        public static BaseCourier GetInstance(Courier item, DeliveryServiceEntities db)
        {
            BaseCourier objBaseCourier;
            List<string> provincelst = new List<string>();
            if (item.ID == (int)CourierType.Careem)
            {
                item.Province.ToList().ForEach(p =>
                {
                    provincelst.Add(p.Id.ToString());
                });
                objBaseCourier = new Careem() { ID = item.ID, Priority = item.Prioirty, Provinces = provincelst, WorkingEndTime = item.WorkingEndTime, WorkingStartTime = item.WorkingStartTime, IsEnabled = item.IsEnabled, NumberOfRetries = item.NumberOfRetries, CourierWorkingTime = item.CourierWorkingTime.ToList() };
            }
            else if (item.ID == (int)CourierType.Carry)
            {
                item.Province.ToList().ForEach(p =>
                {
                    provincelst.Add(p.Id.ToString());
                });
                objBaseCourier = new Carry() { ID = item.ID, Priority = item.Prioirty, Provinces = provincelst, WorkingEndTime = item.WorkingEndTime, WorkingStartTime = item.WorkingStartTime, IsEnabled = item.IsEnabled, NumberOfRetries = item.NumberOfRetries, CourierWorkingTime = item.CourierWorkingTime.ToList() };
            }
            else
            {
                item.Province.ToList().ForEach(p =>
                {
                    provincelst.Add(p.Id.ToString());
                });
                objBaseCourier = new STC() { ID = item.ID, Priority = item.Prioirty, Provinces = provincelst, WorkingEndTime = item.WorkingEndTime, WorkingStartTime = item.WorkingStartTime, IsEnabled = item.IsEnabled, NumberOfRetries = item.NumberOfRetries, CourierWorkingTime = item.CourierWorkingTime.ToList() };
            }
            return objBaseCourier;
        }

        public static List<BaseCourier> _GetInstance()
        {
            List<BaseCourier> lstCouriers = new List<BaseCourier>();
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                foreach (Courier item in db.Courier.ToList())
                {
                    lstCouriers.Add(GetInstance(item, db));
                }
            }
            return lstCouriers;
        }

        public static BaseCourier GetInstance(CourierType courier)
        {
            if (courier == CourierType.Careem)
            {
                return new Careem();
            }
            else if (courier == CourierType.Carry)
            {
                return new Carry();
            }
            else
            {
                return new STC();
            }
        }
        public static BaseCourier GetInstance(string bookingId)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                DeliveryRequest deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.CareemBookingID == bookingId);
                if (deliveryRequest != null)
                {
                    if (deliveryRequest.CourierID == (int)CourierType.Careem)
                    {
                        return new Careem();
                    }
                    else if(deliveryRequest.CourierID == (int)CourierType.STC)
                    {
                        return new STC();
                    }
                    
                }
                return new Carry();

            }
        }
        public enum CourierType
        {
            Carry = 1,
            Careem = 2,
            STC=3

        }


    }
}
