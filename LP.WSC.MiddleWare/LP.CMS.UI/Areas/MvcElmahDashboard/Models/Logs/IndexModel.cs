using System;

namespace LP.CMS.UI.Areas.MvcElmahDashboard.Models.Logs
{
    public class IndexModel
    {
        public string[] Applications { get; set; }

        public string[] Hosts { get; set; }

        public string[] Types { get; set; }

        public string[] StatusCodes { get; set; }

        public string[] Sources { get; set; }

        public string[] Users { get; set; }
    }
}