using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
//using CallDeliveryAPIs;
//using CallDeliveryAPIs.CarryDataContracts;

namespace DeliverySTCService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "DeliveryCalls" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select DeliveryCalls.svc or DeliveryCalls.svc.cs at the Solution Explorer and start debugging.
    public class DeliverySTCCalls : IDeliverySTCCallback
    {
        //private BaseCourier careemInstance = CourierFactory.GetInstance(CourierFactory.CourierType.Careem);
        //private BaseCourier carryInstance = CourierFactory.GetInstance(CourierFactory.CourierType.Carry);
        //  private static int CarryNumberOfRetryToGetInformation = Convert.ToInt32(ConfigurationManager.AppSettings["CarryNumberOfRetryToGetInformation"].ToString());
        //  private static int CareemNumberOfRetryToGetInformation = Convert.ToInt32(ConfigurationManager.AppSettings["CareemNumberOfRetryToGetInformation"].ToString());
        //private List<BaseCourier> lstCouriers = CourierFactory._GetInstance();
        //private int ExpectedTime_TripEndedInMin = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTime_TripEndedInMin"] ?? "10");
        //private string[] CarryDummyDrivers = System.Configuration.ConfigurationManager.AppSettings["CarryDummyDrivers"].Split(',');

        //private string UPCOMING = DeliverBookingStatus.UPCOMING.ToString().ToLower();
        //private string DRIVER_ASSIGNED = DeliverBookingStatus.DRIVER_ASSIGNED.ToString().ToLower();
        //private string DRIVER_COMING = DeliverBookingStatus.DRIVER_COMING.ToString().ToLower();
        //private string DRIVER_HERE = DeliverBookingStatus.DRIVER_HERE.ToString().ToLower();
        //private string TRIP_STARTED = DeliverBookingStatus.TRIP_STARTED.ToString().ToLower();
        //private string TRIP_ENDED = DeliverBookingStatus.TRIP_ENDED.ToString().ToLower();
        //private string CANCELED = DeliverBookingStatus.CANCELED.ToString().ToLower();
        //private string REJECTED_DUE_TO_CAPACITY = DeliverBookingStatus.REJECTED_DUE_TO_CAPACITY.ToString().ToLower();
        //private string REJECTED_DUE_TO_BLACK_OUT = DeliverBookingStatus.REJECTED_DUE_TO_BLACK_OUT.ToString().ToLower();
        //private string REJECTED_DUE_TO_NO_DRIVERS = DeliverBookingStatus.REJECTED_DUE_TO_NO_DRIVERS.ToString().ToLower();

        //void UpdateSTCDeliveryRequest(string shipment_id, string status_code, string agent_first_name, string agent_last_name, string agent_mobile, string agent_national_id)
        //{
        //    //using (DeliveryService.SCDeliveryShipaCallBackServicecsClient client = new DeliveryService.SCDeliveryShipaCallBackServicecsClient())
        //    //{
        //    //    int ETA = -1;
        //    //    int.TryParse(eta, out ETA);
        //    //    client.UpdateDeliveryRequest(deliverybookingID, status, ETA.ToString(), Longitude, Latitude, CancellationReason, CancellationReasonID, CODAmountCollected);
        //    //}
        //}

        void IDeliverySTCCallback.UpdateSTCDeliveryRequest(string shipment_id, string status_code, string agent_first_name, string agent_last_name, string agent_mobile, string agent_national_id)
        {
            using (DeliverySTCCallBackService.SCDeliverySTCCallBackServicecsClient client = new DeliverySTCCallBackService.SCDeliverySTCCallBackServicecsClient())
            {
                int ETA = -1;
                int.TryParse("0", out ETA);
                client.UpdateDeliveryRequest(shipment_id, status_code, agent_first_name, agent_last_name, agent_mobile, agent_mobile);
            }
        }
    }
}
