namespace LP.WSC.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class AvailableEventsLookUp
    {
        public int ID { get; set; }

        public int promoId { get; set; }

        [StringLength(50)]
        public string plugincode { get; set; }

        [StringLength(50)]
        public string Type { get; set; }

        [StringLength(50)]
        public string EventName { get; set; }

        [StringLength(50)]
        public string MediaType { get; set; }

        public int? OrderId { get; set; }

        [StringLength(50)]
        public string PositiveAction { get; set; }

        [StringLength(50)]
        public string NegativeAction { get; set; }

        [StringLength(50)]
        public string PromoNature { get; set; }
    }
}
