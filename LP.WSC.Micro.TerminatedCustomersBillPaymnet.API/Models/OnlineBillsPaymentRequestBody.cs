using LP.WSC.Micro.DataContract.TerminatedCustomersBillPaymnet;
using Newtonsoft.Json;

namespace LP.WSC.Micro.TerminatedCustomersBillPayment.API.Models
{
    /// <summary>
    /// Body for Tap / card terminated bill payment: token alias plus an array of line items (<see cref="BillPaymentData"/>).
    /// </summary>
    public class OnlineBillsPaymentRequestBody
    {
        [JsonProperty("alias")]
        public string Alias { get; set; }

        /// <summary>One or more bill lines (<c>Amount</c>, <c>Number</c>, optional <c>InvoiceNo</c>).</summary>
        [JsonProperty("BillPaymentData")]
        public BillPaymentData[] BillPaymentData { get; set; }
    }
}
