using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.ITgmaDMSIntegration
{

    public class ITgmaDMSCustomerDocumentsRequest
    {
        public string Base64 { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public string Extention { get; set; }
        public List<string> Tags { get; set; }
    }

    public class ITgmaDMSCustomerDocumentsResponse
    {
        public string DocumentId { get; set; }
    }

}
