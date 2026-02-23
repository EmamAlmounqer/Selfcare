using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.Tygo.API.V1.Enums
{
    /// <summary>
    /// Enum representing ID Type codes for Tygo activation
    /// Maps TygoOrder.IDType integer values to CAS activation IDTypeCode string values
    /// </summary>
    public enum TygoIdTypeCode
    {
        /// <summary>
        /// Saudi national - IDType = 1
        /// </summary>
        Saudi = 1,

        /// <summary>
        /// Iqama holder - IDType = 2
        /// </summary>
        Iqama = 2
    }
    /// <summary>
    /// Extension methods for TygoIdTypeCode enum
    /// </summary>
    public static class TygoIdTypeCodeExtensions
    {
        /// <summary>
        /// Converts TygoIdTypeCode enum to its string code representation
        /// </summary>
        /// <param name="idType">The ID type enum value</param>
        /// <returns>"S" for Saudi (1), "I" for Iqama (2), or null if invalid</returns>
        public static string ToCode(this TygoIdTypeCode idType)
        {
            switch (idType)
            {
                case TygoIdTypeCode.Iqama:
                    return "I";
                case TygoIdTypeCode.Saudi:
                    return "S";
                default:
                    return null;
            }
        }

        /// <summary>
        /// Converts TygoOrder.IDType integer value to IDTypeCode string
        /// </summary>
        /// <param name="idType">The ID type integer value from TygoOrder</param>
        /// <returns>"S" for IDType 1, "I" for IDType 2, or null if invalid</returns>
        public static string ToIdTypeCode(this int? idType)
        {
            if (!idType.HasValue)
                return null;

            return ((TygoIdTypeCode)idType.Value).ToCode();
        }
    }
}