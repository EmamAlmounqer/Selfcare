namespace LP.CMS.UI
{
    public class CMSFloatRangeAttribute : System.ComponentModel.DataAnnotations.RangeAttribute
    {
        public CMSFloatRangeAttribute()
            : base(0, 9999999999.99)
        {
            base.ErrorMessageResourceName = "RangeFieldMessage";
            base.ErrorMessageResourceType = typeof(Resources.ValidationDictionary);
        }
    }

    public class CMSIntegerRangeAttribute : System.ComponentModel.DataAnnotations.RangeAttribute
    {
        public CMSIntegerRangeAttribute()
            : base(0, System.Int32.MaxValue)
        {
            base.ErrorMessageResourceName = "RangeFieldMessage";
            base.ErrorMessageResourceType = typeof(Resources.ValidationDictionary);
        }
    }

    public class CMSCustomRangeAttribute : System.ComponentModel.DataAnnotations.RangeAttribute
    {
        public CMSCustomRangeAttribute(int minimum, int maximum)
            : base(minimum, maximum)
        {
            base.ErrorMessageResourceType = typeof(Resources.ValidationDictionary);
            base.ErrorMessageResourceName = "RangeFieldMessage";
        }

        public CMSCustomRangeAttribute(double minimum, double maximum)
            : base(minimum, maximum)
        {
            base.ErrorMessageResourceName = "RangeFieldMessage";
            base.ErrorMessageResourceType = typeof(Resources.ValidationDictionary);
        }
    }

    //public class PositiveLongRangeAttribute : System.ComponentModel.DataAnnotations.RangeAttribute
    //{
    //    public PositiveLongRangeAttribute()
    //        : base(typeof(System.Int64), "0", "9223372036854775807")
    //    {
    //        base.ErrorMessageResourceName = "RangeFieldMessage";
    //        base.ErrorMessageResourceType = typeof(Resources.ValidationDictionary);
    //    }
    //}

    //public class PositiveIntegerRangeAttribute : System.ComponentModel.DataAnnotations.RangeAttribute
    //{
    //    public PositiveIntegerRangeAttribute()
    //        : base(0, System.Int32.MaxValue)
    //    {
    //        base.ErrorMessageResourceName = "RangeFieldMessage";
    //        base.ErrorMessageResourceType = typeof(Resources.ValidationDictionary);
    //    }
    //}
}