using System.ComponentModel.DataAnnotations;

namespace LP.CMS.UI
{
    public class RequiredAttribute : System.ComponentModel.DataAnnotations.RequiredAttribute
    {
        private string _displayName;

        public RequiredAttribute()
        {
            ErrorMessageResourceName = "RequiredFieldMessage";
            ErrorMessageResourceType = typeof(Resources.ValidationDictionary);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            _displayName = validationContext.DisplayName;
            return base.IsValid(value, validationContext);
        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(Translate(ErrorMessageResourceName), name);
        }

        private string Translate(string key)
        {
            var value = Resources.ValidationDictionary.ResourceManager.GetString(key);
            if (value != null) return value;
            return null;
        }
    }
}