namespace LP.WSC.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class UsersAppRatingTransaction
    {
        public int ID { get; set; }

        public int RegID { get; set; }

        [Required]
        [StringLength(50)]
        public string Transaction { get; set; }

        public int Counter { get; set; }

        [Column(TypeName = "date")]
        public DateTime DateTime { get; set; }
    }
}
