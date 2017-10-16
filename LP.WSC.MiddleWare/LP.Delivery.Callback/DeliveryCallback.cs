using LP.WSC.DataAccess;
using System;
using System.Linq;

namespace LP.Delivery.Callback
{
    public class DeliveryCallback
    {
        public bool StartTrackingOrder(string OrderId)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                LP.WSC.Core.Logs.Logs.CourierErrorLogs("StartTrackingOrder", "OrderId=" + OrderId+", datetime="+DateTime.Now.ToString());
                using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                {
                    DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.ID).FirstOrDefault(p => p.CareemBookingID == OrderId);
                    if (delivery != null)
                    {
                        result = client.AddNewDeliveryToCheck(delivery.CareemBookingID, delivery.RegID.ToString());
                    }
                }
            }
            return result;
        }
    }
}
