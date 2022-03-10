using CallDeliveryAPIs.CarryDataContracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace CallDeliveryAPIs
{
    public class Careem : BaseCourier
    {
        private static string productsURL = ConfigurationManager.AppSettings["productsURL"];
        private static string BookingsURL = ConfigurationManager.AppSettings["BookingsURL"];
        private static string TripInformationURL = ConfigurationManager.AppSettings["TripInformationURL"];
        private static string BookingCancellationURL = ConfigurationManager.AppSettings["BookingCancellationURL"];
        private static string TrackURL = ConfigurationManager.AppSettings["TrackURL"];
        private static string TimeURL = ConfigurationManager.AppSettings["TimeURL"];
        private static string Authorization = ConfigurationManager.AppSettings["Authorization"];
        private static string[] DefaultProduct = ConfigurationManager.AppSettings["DefaultProduct"].Split(',');
        public override ProductsResponse GetAvaiableCars(double longitude, double latitude, int RegId)
        {
            ProductsResponse Response = new ProductsResponse();
            using (var client = new HttpClient())
            {
                var url = productsURL + "latitude=" + latitude + "&longitude=" + longitude;
                int logId = DeliveryServiceAddRequestLog(RegId, "products", url);
                Task<string> response = Task.Run(async () =>
                {
                    string msg = await GetRequest(Authorization, url);
                    return msg;
                });
                Response = Deserialize<ProductsResponse>(response.Result);
                DeliveryServiceAddResponseLog(logId, response.Result);

                if (DefaultProduct.Count()>0)
                {
                    int[] ProductIds = Array.ConvertAll(DefaultProduct, int.Parse);
                    // int ProductId = Convert.ToInt32(DefaultProduct);
                    if ( string.IsNullOrEmpty(Response.code) && Response.products.Where(p => ProductIds.Contains(p.product_id)).Count() >= 1)
                    {
                        Product defaultProduct = Response.products.FirstOrDefault(p => ProductIds.Contains(p.product_id));
                        Response.products = new List<Product>();
                        Response.products.Add(defaultProduct);
                        return Response;
                    }
                    Response.code = "PR-0003";
                }
                return Response;
            }
        }

        public override BookingsResponse Bookings(int product_id, double longitude, double latitude, string navigationInstruction, string mobileNumber, int regId, string email, string customerName,string PackageDescription,string PackageName,decimal AmountToCollect, int SaveDeliveryRequestId)
        {
            BookingsResponse Response = new BookingsResponse();
            using (var client = new HttpClient())
            {
                string postdata = new JavaScriptSerializer().Serialize(PreparePostData(regId, product_id, longitude, latitude, email, customerName, mobileNumber, navigationInstruction));
                string url = BookingsURL;
                int logId = DeliveryServiceAddRequestLog(regId, "Bookings", url + "- PostData" + postdata);
                Task<string> response = Task.Run(async () =>
                {
                    string msg = await POSTreq(postdata, Authorization, url);
                    return msg;
                });
                Response = Deserialize<BookingsResponse>(response.Result.ToString());
                DeliveryServiceAddResponseLog(logId, response.Result.ToString());
                return Response;
            }
        }

        public async Task<string> POSTreq(string data, string authorization, string bookingsURL)
        {
            Uri requestUri = new Uri(bookingsURL);
            var objClint = new System.Net.Http.HttpClient();
            objClint.DefaultRequestHeaders.Add("Authorization", authorization);
            System.Net.Http.HttpResponseMessage respon = await objClint.PostAsync(requestUri, new StringContent(data, System.Text.Encoding.UTF8, "application/json"));
            string responJsonText = await respon.Content.ReadAsStringAsync();
            return responJsonText;
        }

        public async Task<string> GetRequest(string authorization, string URL)
        {
            Uri geturi = new Uri(URL);
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", authorization);
            System.Net.Http.HttpResponseMessage responseGet = await client.GetAsync(geturi);
            string response = await responseGet.Content.ReadAsStringAsync();
            return response;
        }

        public async Task<string> DeleteRequest(string authorization, string URL)
        {
            Uri DeleteURL = new Uri(URL);
            System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", authorization);
            System.Net.Http.HttpResponseMessage Deleteresponse = await client.DeleteAsync(DeleteURL);
            string response = await Deleteresponse.Content.ReadAsStringAsync();
            return response;
        }

        public override ResponseResult BookingCancellation(string booking_id, int regId, string cancellationReason="")
        {
            ResponseResult Response = new ResponseResult();
            using (var client = new HttpClient())
            {
                var url = BookingCancellationURL + booking_id;
                int logId = DeliveryServiceAddRequestLog(regId, "BookingCancellation", url);
                Task<string> response = Task.Run(async () =>
                {
                    string msg = await DeleteRequest(Authorization, url);
                    return msg;
                });
                if (string.IsNullOrEmpty(response.Result))
                {
                    Response.code = string.Empty;
                    Response.message = "success";
                }
                else
                {
                    Response = Deserialize<ResponseResult>(response.Result);
                }
                DeliveryServiceAddResponseLog(logId, response.Result);
                return Response;
            }
        }

        public override TripInformationResponse GetTripInformation(string booking_id, int regId)
        {
            TripInformationResponse Response = new TripInformationResponse();
            using (var client = new HttpClient())
            {
                var url = TripInformationURL + booking_id;
                int logId = DeliveryServiceAddRequestLog(regId, "GetTripInformation", url);
                Task<string> response = Task.Run(async () =>
                {
                    string msg = await GetRequest(Authorization, url);
                    return msg;
                });
                Response = Deserialize<TripInformationResponse>(response.Result);
                DeliveryServiceAddResponseLog(logId, response.Result);
                return Response;
            }
        }

        public override TrackInformationResponse GetTrackInformation(string bookingId, int regId)
        {
            TrackInformationResponse Response = new TrackInformationResponse();
            using (var client = new HttpClient())
            {
                var url = string.Format(TrackURL, bookingId);
                int logId = DeliveryServiceAddRequestLog(regId, "GetTrackInformation", url);
                Task<string> response = Task.Run(async () =>
                {
                    string msg = await GetRequest(Authorization, url);
                    return msg;
                });
                Response = Deserialize<TrackInformationResponse>(response.Result);
                DeliveryServiceAddResponseLog(logId, response.Result);
                return Response;
            }
        }

        public override TimeResponse GetETAInformation(double start_latitude, double start_longitude, int product_id, int regId)
        {
          //  product_id = Convert.ToInt32(DefaultProduct);
            TimeResponse Response = new TimeResponse();
            using (var client = new HttpClient())
            {
                var url = TimeURL + "start_latitude=" + start_latitude.ToString() + "&start_longitude=" + start_longitude.ToString() + "&product_id=" + product_id.ToString();
                int logId = DeliveryServiceAddRequestLog(regId, "GetETAInformation", url);
                Task<string> response = Task.Run(async () =>
                {
                    string msg = await GetRequest(Authorization, url);
                    return msg;
                });
                Response = Deserialize<TimeResponse>(response.Result);
                DeliveryServiceAddResponseLog(logId, response.Result);
                return Response;
            }
        }

        public override activateOrderResult ActivateOrder(string bookingId, string IMSI, int regId, string DealerCode)
        {
            return new activateOrderResult();
        }

        private int DeliveryServiceAddRequestLog(int RegId, string MethodName, string Request)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                DeliveryServiceTransactionLog log = new DeliveryServiceTransactionLog
                {
                    MethodName = MethodName,
                    RegId = RegId,
                    Request = Request,
                    CreationDate = DateTime.Now
                };
                db.DeliveryServiceTransactionLog.Add(log);
                db.SaveChanges();
                return log.ID;
            }

        }

        private void DeliveryServiceAddResponseLog(int LogId, string response)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                DeliveryServiceTransactionLog log = db.DeliveryServiceTransactionLog.FirstOrDefault(p => p.ID == LogId);
                log.Response = response;
                db.SaveChanges();
            }
        }

        public static T Deserialize<T>(string json)
        {
            T obj = Activator.CreateInstance<T>();
            MemoryStream ms = new MemoryStream(Encoding.Unicode.GetBytes(json));
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(obj.GetType());
            obj = (T)serializer.ReadObject(ms);
            ms.Close();
            return obj;
        }

        private BookingsPostData PreparePostData(int regID, int productID, double longitude, double latitude, string email, string customerName, string mobileNumber, string driverNotes)
        {
            PickupDetails pickupDetails = new PickupDetails
            {
                latitude = latitude,
                longitude = longitude,
                nickname = string.Empty
            };
            DropoffDetails dropoffDetails = new DropoffDetails
            {
                latitude = latitude,
                longitude = longitude,
                nickname = string.Empty
            };
            CustomerDetails customerDetails = new CustomerDetails()
            {
                email = email,
                name = customerName,
                phone_number = mobileNumber,
                uuid = regID.ToString()
            };
            BookingsPostData objBookingsPostData = new BookingsPostData
            {
                booking_type = DeliverBookingType.NOW.ToString(),
                product_id = productID,
                driver_notes = driverNotes,
                pickup_time = 0,
                promo_code = string.Empty,
                pickup_details = pickupDetails,
                dropoff_details = dropoffDetails,
                surge_confirmation_id = string.Empty,
                customer_details = customerDetails
            };

            return objBookingsPostData;
        }
    }
    public enum DeliverBookingType
    {
        NOW,
        LATER
    }

    public enum DeliverBookingStatus
    {
        UPCOMING,
        DRIVER_ASSIGNED,
        DRIVER_COMING,
        DRIVER_HERE,
        TRIP_STARTED,
        TRIP_ENDED,
        CANCELED,
        REJECTED_DUE_TO_CAPACITY,
        REJECTED_DUE_TO_BLACK_OUT,
        REJECTED_DUE_TO_NO_DRIVERS
    }

    //public class LoggingHandler : DelegatingHandler
    //{
    //    internal static class Console
    //    {
    //        public static void WriteLine(string text = "\r\n")
    //        {
    //         //   System.IO.File.AppendAllText("c:\\HttpClientLog.txt", text);
    //        }
    //    }

    //    public LoggingHandler(HttpMessageHandler innerHandler)
    //        : base(innerHandler)
    //    {
    //    }

    //    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
    //    {

    //        Console.WriteLine("Request:");
    //        Console.WriteLine(request.ToString());
    //        if (request.Content != null)
    //        {
    //            Console.WriteLine(await request.Content.ReadAsStringAsync());
    //        }
    //        Console.WriteLine();

    //        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

    //        Console.WriteLine("Response:");
    //        Console.WriteLine(response.ToString());
    //        if (response.Content != null)
    //        {
    //            Console.WriteLine(await response.Content.ReadAsStringAsync());
    //        }
    //        Console.WriteLine();

    //        return response;
    //    }
    //}


}
