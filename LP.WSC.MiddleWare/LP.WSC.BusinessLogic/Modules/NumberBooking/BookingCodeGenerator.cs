/********************************************************************************
FILE NAME   : BookingCodeGenerator.cs
DESCRIPTION : This file has a public method to convert a 7 digit integer
              to a unique, alphanumeric, 8-character length Encrypted number.

MODIFICATION LOG :
Ver No	Date		     Author	                        Modification
~~~~~~  ~~~~~~~~~~~~~    ~~~~~~                         ~~~~~~~~~~~~
1.0		Oct 14, 2008     Tanmoy, TechMahindra	        Created
*********************************************************************************/

using System;
using System.Text;

namespace LP.WSC.BusinessLogic.Modules.NumberBooking
{
    public static class BookingCodeGenerator
    {
        #region PRIVATE GLOBAL VARIABLES

        /*___________________________________________________________________________________*/
        /***** These values are application critical...don't change values once deployed *****/
        /*___________________________________________________________________________________*/
        private const int NUMBER_OF_DIGITS = 7;

        // 20/1/2009 Offshore - Starts
        private const int BASE = 31;

        // 20/1/2009 Offshore - Ends
        private const int NUMBER_OF_MODULI = 5;

        private static int[] WEIGHTS_1 = { 13, 11, 7, 5, 3 };
        private static int[] WEIGHTS_2 = { 3, 5, 7, 11, 13 };
        private static int[] WEIGHTS_3 = { 17, 5, 7, 11, 13 };

        // 20/1/2009 Offshore - Starts
        private const string MAPPING_TABLE = "FJRLEYCU5AV8934DW7KMHNSXZG6PQ2TT";

        // 20/1/2009 Offshore - Ends
        /*___________________________________________________________________________________*/

        #endregion PRIVATE GLOBAL VARIABLES

        #region PUBLIC METHODS

        /// <summary>
        /// Generates unique 8-digit alphanumeric booking code for any phone number of length 7 digits.
        /// </summary>
        /// <param name="phoneNumber">Last 7 digits of the FRiENDi mobile number to be booked.</param>
        /// <returns>8-digit alphanumeric booking code.</returns>
        public static string GetBookingCode(string phoneNumber)
        {
            if (phoneNumber.Length != NUMBER_OF_DIGITS)
                throw new ApplicationException();

            string reversedNumber = GetReversedNumber(phoneNumber);
            int[] moduli = GetModuliForBase31Number(reversedNumber);
            string[] checkDigits = GetCheckDigits(moduli);

            // construct the individual digits of the booking code
            StringBuilder sbBookingCode = new StringBuilder();
            sbBookingCode.Append(MAPPING_TABLE[moduli[0]]);
            sbBookingCode.Append(checkDigits[0]);
            sbBookingCode.Append(MAPPING_TABLE[moduli[1]]);
            sbBookingCode.Append(MAPPING_TABLE[moduli[4]]);
            sbBookingCode.Append(checkDigits[1]);
            sbBookingCode.Append(MAPPING_TABLE[moduli[2]]);
            sbBookingCode.Append(checkDigits[2]);
            sbBookingCode.Append(MAPPING_TABLE[moduli[3]]);
            sbBookingCode.Append(checkDigits[3]);
            sbBookingCode.Append(checkDigits[4]);
            return sbBookingCode.ToString();
        }

        #endregion PUBLIC METHODS

        #region PRIVATE METHODS

        /// <summary>
        /// Returns the reverse digit-ed form of the given number.
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        private static string GetReversedNumber(string phoneNumber)
        {
            // Convert the number to its corresponding digitToAlphaTable representation in reverse order.
            StringBuilder sbReversedNumber = new StringBuilder();
            for (int i = phoneNumber.Length - 1; i >= 0; i--)
            {
                sbReversedNumber.Append(phoneNumber[i]);
            }

            return sbReversedNumber.ToString();
        }

        /// <summary>
        /// Returns the moduli values after converting the base-10 number to a base-36 number.
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        private static int[] GetModuliForBase31Number(string number)
        {
            int[] moduli = new int[NUMBER_OF_MODULI];
            int quotient = Convert.ToInt32(number);
            int remainder = 0;
            int count = 0;

            do
            {
                remainder = quotient % BASE;
                quotient = quotient / BASE;

                moduli[count] = remainder;
                count++;
            }
            while (quotient >= BASE);

            moduli[count] = quotient;

            return moduli;
        }

        /// <summary>
        /// Returns the 3 check-digits for the booking code to be generated.
        /// </summary>
        /// <param name="moduli"></param>
        /// <returns></returns>
        private static string[] GetCheckDigits(int[] moduli)
        {
            string[] checkDigits = new string[5];
            //int checkDigit = 0;

            int c = 0;
            string x, y, z, s, m;
            int day = DateTime.Now.Day, month = DateTime.Now.Month, second = DateTime.Now.Second, minute = DateTime.Now.Minute;
            // Create Check Digit 1
            int checkSum1 = 0;
            for (int i = 0; i < moduli.Length; i++)
            {
                checkSum1 += moduli[i] * WEIGHTS_1[i];
            }
            //checkDigit = checkSum1 % BASE;
            c = checkSum1 % BASE;

            x = MAPPING_TABLE[(c - (c % 4) + (month % 4))].ToString();

            y = MAPPING_TABLE[(month - (month % 4) + (c % 4))].ToString();

            z = MAPPING_TABLE[((day - 1) ^ c)].ToString();

            s = MAPPING_TABLE[(second % 9)].ToString();
            m = MAPPING_TABLE[(minute % 9)].ToString();

            checkDigits[0] = x;
            checkDigits[1] = y;
            checkDigits[2] = z;
            checkDigits[3] = s;
            checkDigits[4] = m;

            return checkDigits;
        }

        #endregion PRIVATE METHODS
    }
}