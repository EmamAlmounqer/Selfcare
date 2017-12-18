using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.TaxInvoiceSystemIntegration
{


    public class CustomerRequest
    {
        public string Name { get; set; }
        public string MSISDN { get; set; }
        public string Email { get; set; }
        public string TRN { get; set; }
        public string Address { get; set; }
        public string CRMCustomerID { get; set; }
        public int AccountNo { get; set; }
        public string CompanyName { get; set; }
    }


    public class CustomerInvoiceRequest
    {
        public string Number { get; set; }
        public decimal NetAmount { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal VATAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public int Quantity { get; set; }
        public string InvoiceDate { get; set; }
        public string Description { get; set; }
        public string DocumentID { get; set; }
        public Recipient Recipient { get; set; }
        public int SystemCode { get; set; }
    }

    public class Recipient
    {
        public string Name { get; set; }
        public string MSISDN { get; set; }
        public string Email { get; set; }
        public string TRN { get; set; }
        public string Address { get; set; }
        public string CRMCustomerID { get; set; }
        public string CompanyName { get; set; }
        public int AccountNo { get; set; }
    }



    public class CustomerInvoiceResponse
    {
        public string Number { get; set; }
    }

}
