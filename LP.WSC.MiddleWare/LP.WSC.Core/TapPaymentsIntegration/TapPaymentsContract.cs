using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.TapPaymentsIntegration
{
    public class TapGenerateTokenRequest
    {
        public Card card { get; set; }
        public string client_ip { get; set; }
    }

    public class Card
    {
        public long number { get; set; }
        public int exp_month { get; set; }
        public int exp_year { get; set; }
        public int cvc { get; set; }
        public string name { get; set; }
        public Address address { get; set; }
    }

    public class Address
    {
        public string country { get; set; }
        public string line1 { get; set; }
        public string city { get; set; }
        public string street { get; set; }
        public string avenue { get; set; }
    }


    public class TapGenerateTokenResponse
    {
        public string StatusDesc { get; set; }
        public string Company { get; set; }
        public string MobileType { get; set; }
        public double CurrentBalance { get; set; }
        public double MinimumAmount { get; set; }
        public double ServiceCharge { get; set; }
        public string ExpireDate { get; set; }
    }

}
