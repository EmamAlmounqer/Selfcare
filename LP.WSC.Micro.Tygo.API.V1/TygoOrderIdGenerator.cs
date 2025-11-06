using System;
using System.Text;

namespace LP.WSC.Micro.Tygo.API.V1
{
    /// <summary>
    /// Generates unique order identifiers for Tygo integration
    /// Provides consistent, trackable, and collision-resistant IDs
    /// </summary>
    public static class TygoOrderIdGenerator
    {
        #region Constants

        private const string VIRGIN_ORDER_PREFIX = "VRG";
        private const string VIRGIN_CHECKOUT_PREFIX = "VCO";
        private const string TYGO_ORDER_PREFIX = "TYG";
        
        // Character sets for ID generation
        private const string ALPHANUMERIC_CHARS = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        
        #endregion

        #region Public Methods

        /// <summary>
        /// Generates a unique VirginOrderId (ProviderOrderId for Tygo)
        /// Format: VRG-YYYYMMDD-HHMMSS-XXXXX
        /// Example: VRG-20241024-143022-A7B9C
        /// </summary>
        /// <returns>Unique VirginOrderId</returns>
        public static string GenerateVirginOrderId()
        {
            var now = DateTime.Now;
            var dateStr = now.ToString("yyyyMMdd");
            var timeStr = now.ToString("HHmmss");
            var randomSuffix = GenerateRandomAlphanumeric(5);
            
            return $"{VIRGIN_ORDER_PREFIX}-{dateStr}-{timeStr}-{randomSuffix}";
        }

        /// <summary>
        /// Generates a unique VirginCheckoutId (ProviderCheckoutId for Tygo)
        /// Format: VCO-YYYYMMDD-HHMMSS-XXXXX
        /// Example: VCO-20241024-143022-K3M8P
        /// </summary>
        /// <returns>Unique VirginCheckoutId</returns>
        public static string GenerateVirginCheckoutId()
        {
            var now = DateTime.Now;
            var dateStr = now.ToString("yyyyMMdd");
            var timeStr = now.ToString("HHmmss");
            var randomSuffix = GenerateRandomAlphanumeric(5);
            
            return $"{VIRGIN_CHECKOUT_PREFIX}-{dateStr}-{timeStr}-{randomSuffix}";
        }

        /// <summary>
        /// Generates a unique TygoOrderId for internal tracking
        /// Format: TYG-YYYYMMDD-HHMMSS-XXXXX
        /// Example: TYG-20241024-143022-Q2W7E
        /// </summary>
        /// <returns>Unique TygoOrderId</returns>
        public static string GenerateTygoOrderId()
        {
            var now = DateTime.Now;
            var dateStr = now.ToString("yyyyMMdd");
            var timeStr = now.ToString("HHmmss");
            var randomSuffix = GenerateRandomAlphanumeric(5);
            
            return $"{TYGO_ORDER_PREFIX}-{dateStr}-{timeStr}-{randomSuffix}";
        }

        /// <summary>
        /// Generates all three order IDs at once to ensure consistency
        /// Useful when creating a new TygoOrders record
        /// </summary>
        /// <returns>TygoOrderIds object with all three IDs</returns>
        public static TygoOrderIds GenerateAllOrderIds()
        {
            // Add small delay to ensure unique timestamps
            var baseTime = DateTime.Now;
            
            return new TygoOrderIds
            {
                VirginOrderId = GenerateVirginOrderIdWithTime(baseTime),
                VirginCheckoutId = GenerateVirginCheckoutIdWithTime(baseTime.AddMilliseconds(1))
            };
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Generates VirginOrderId with specific timestamp
        /// </summary>
        private static string GenerateVirginOrderIdWithTime(DateTime timestamp)
        {
            var dateStr = timestamp.ToString("yyyyMMdd");
            var timeStr = timestamp.ToString("HHmmss");
            var randomSuffix = GenerateRandomAlphanumeric(5);
            
            return $"{VIRGIN_ORDER_PREFIX}-{dateStr}-{timeStr}-{randomSuffix}";
        }

        /// <summary>
        /// Generates VirginCheckoutId with specific timestamp
        /// </summary>
        private static string GenerateVirginCheckoutIdWithTime(DateTime timestamp)
        {
            var dateStr = timestamp.ToString("yyyyMMdd");
            var timeStr = timestamp.ToString("HHmmss");
            var randomSuffix = GenerateRandomAlphanumeric(5);
            
            return $"{VIRGIN_CHECKOUT_PREFIX}-{dateStr}-{timeStr}-{randomSuffix}";
        }

        /// <summary>
        /// Generates TygoOrderId with specific timestamp
        /// </summary>
        private static string GenerateTygoOrderIdWithTime(DateTime timestamp)
        {
            var dateStr = timestamp.ToString("yyyyMMdd");
            var timeStr = timestamp.ToString("HHmmss");
            var randomSuffix = GenerateRandomAlphanumeric(5);
            
            return $"{TYGO_ORDER_PREFIX}-{dateStr}-{timeStr}-{randomSuffix}";
        }

        /// <summary>
        /// Generates random alphanumeric string of specified length
        /// </summary>
        private static string GenerateRandomAlphanumeric(int length)
        {
            var random = new Random();
            var result = new StringBuilder(length);
            
            for (int i = 0; i < length; i++)
            {
                result.Append(ALPHANUMERIC_CHARS[random.Next(ALPHANUMERIC_CHARS.Length)]);
            }
            
            return result.ToString();
        }

        #endregion
    }

    /// <summary>
    /// Container class for all generated order IDs
    /// </summary>
    public class TygoOrderIds
    {
        public string VirginOrderId { get; set; }
        public string VirginCheckoutId { get; set; }
        public string TygoOrderId { get; set; }
    }
}
