using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.DMSIntegration
{
    public class DMSContract
    {
        public string Base64 { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
    }


    public class DocumentDetails : DMSBaseResponse
    {
        public Guid DocumentId { get; set; }
    }


    public class DMSDocumentModel
    {
        public string Base64 { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public string[] Tags { get; set; }
    }

    public class DMSBaseResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}
