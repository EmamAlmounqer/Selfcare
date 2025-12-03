using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.Tygo.API.V1.Enums
{
    /// <summary>
    /// Enum representing ID Type codes for Tygo activation
    /// Maps Booked_Numbers.IDType integer values to CAS activation IDTypeCode string values
    /// </summary>
    public enum TygoIdTypeCode
    {
        /// <summary>
        /// Iqama holder - IDType = 1
        /// </summary>
        Iqama = 1,

        /// <summary>
        /// Saudi national - IDType = 2
        /// </summary>
        Saudi = 2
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
        /// <returns>"I" for Iqama (1), "S" for Saudi (2), or null if invalid</returns>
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
        /// Converts Booked_Numbers.IDType integer value to IDTypeCode string
        /// </summary>
        /// <param name="idType">The ID type integer value from Booked_Numbers</param>
        /// <returns>"I" for IDType 1, "S" for IDType 2, or null if invalid</returns>
        public static string ToIdTypeCode(this int? idType)
        {
            if (!idType.HasValue)
                return null;

            return ((TygoIdTypeCode)idType.Value).ToCode();
        }
    }
}