using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.DataContact.Tygo.V1.Validators
{
    /// <summary>
    /// Custom validation attribute to ensure the field accepts only string data type.
    /// Rejects non-string types (integer, boolean, object, etc.)
    /// </summary>
    public class StringTypeOnlyAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            // Null values are handled by Required attribute
            if (value == null) return true;

            // Only accept string type
            if (value.GetType() != typeof(string))
            {
                ErrorMessage = $"Name must be a string data type, not {value.GetType().Name}";
                return false;
            }

            return true;
        }
    }
}