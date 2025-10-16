namespace LP.Core.Utilities.CheckEligibility
{
    /// <summary>
    /// Provides methods to identify the type of ID (Saudi or Iqama) based on the ID number.
    /// </summary>
    public static class IdentifyIqamaOrSaudiId
    {
        private const string SaudiIdPrefix = "1";  // "S" for SaudiId
        private const string IqamaIdPrefix = "2";  // "I" for IqamaId

        /// <summary>
        /// Identifies the ID type from the given ID number.
        /// Returns "S" for Saudi ID, "I" for Iqama ID, or the original ID type if no match is found.
        /// </summary>
        /// <param name="idNumber">The ID number to check.</param>
        /// <param name="originalIdType">The original ID type to return if no match is found.</param>
        /// <returns>The identified ID type ("S", "I", or originalIdType).</returns>
        public static string IdentifyIdTypeFromIdNumber(string idNumber, string originalIdType)
        {
            if (idNumber.StartsWith(SaudiIdPrefix))
            {
                return "S";
            }
            else if (idNumber.StartsWith(IqamaIdPrefix))
            {
                return "I";
            }
            return originalIdType;
        }
    }
}
