using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using RestSharp;

namespace UpdatePendingTransactionsStatuses
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Calling Service....");
            try
            {
                
                var client = new RestClient(string.Format("http://10.4.1.29/SCAPI.Digital/Paymentcallback/PaymentHotFix"));
                var request = new RestRequest(Method.POST);
                Task<IRestResponse> task = client.ExecuteTaskAsync(request);
                task.Wait();

                Console.WriteLine("Complete calling Service....");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.ToString());
            }
        }
    }
}
