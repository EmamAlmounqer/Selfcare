namespace LP.CMS.UI
{
    public class DisplayNameAttribute : System.ComponentModel.DisplayNameAttribute
    {
        private readonly string resourceName;

        public DisplayNameAttribute(string resourceName)
            : base()
        {
            this.resourceName = resourceName;
        }

        public override string DisplayName
        {
            get
            {
                try
                {
                    string localize = Resources.FieldsDictionary.ResourceManager.GetString(this.resourceName);
                    if (string.IsNullOrEmpty(localize)) localize = this.resourceName;
                    return localize;
                }
                catch { return DisplayName; }
            }
        }
    }
}