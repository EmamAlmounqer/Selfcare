using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContact.NBO.GetNumbersV2;
using LP.WSC.NobillCommunicator;
using System.Text.RegularExpressions;
using System.Configuration;
namespace LP.WSC.Micro.NBO.GetNumbers.API
{
    public class NumberManager
    {
        private static string MaximumNumberToDisplay = ConfigurationManager.AppSettings.Get("MAXIMUM_AVAILABLE_NUMBERS_TO_DISPLAY");
        private string DefaultSearchPattern = ConfigurationManager.AppSettings.Get("DEFAULT_SEARCH_PATTERN");
        private static string Response_Code = ConfigurationManager.AppSettings.Get("NOBILL_Response_Code");
        private static string STAR = ConfigurationManager.AppSettings.Get("STAR");
        private static string PATTERN_SYMBOL = ConfigurationManager.AppSettings.Get("PATTERN_SYMBOL");
        private static string First3DigitsForClosestNumber = ConfigurationManager.AppSettings.Get("First3DigitsForClosestNumber") ?? "*";
        //private static string vanityLevelIDs = ConfigurationManager.AppSettings.Get("LstVanityIds") ?? "1,2,3,4";

        internal SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, string vanityLevelIDs, int pageNumber = 1, int pageSize = 10, bool containClosetNumbers = false)
        {
            bool IsRecommendedNumber = false;
            NobillCommunicator.NumberManagementCalls.Response numberCollection = null;
            SearchNumbersWithVanityLevelResponse SearchResult = new SearchNumbersWithVanityLevelResponse();
            if (string.IsNullOrEmpty(vanityLevelIDs) || vanityLevelIDs.StartsWith(",") || !(Regex.Match(vanityLevelIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(vanityLevelIDs.Trim(), @"([0-9]){1}$").Success))
            {
                return SearchResult;
            }
            AvailableNumbers Lucky = new AvailableNumbers();
            if (!searchPattern.Contains(PATTERN_SYMBOL))
            {
                //if (searchPattern.Length < 6)
                //{
                searchPattern = STAR + searchPattern + STAR;
                //}
                numberCollection = NumberBookingAPIs.SearchNumbersWithVanity(MNCCode + searchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
            }
            else
            {
                searchPattern = searchPattern.Replace(PATTERN_SYMBOL, ".");
                numberCollection = NumberBookingAPIs.SearchNumbersWithVanity(MNCCode + searchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
            }
            if (searchPattern.Length >= 3 && numberCollection.Numbers == null)
            {
                numberCollection = GetClosestNumber(searchPattern, MNCCode, pageNumber, pageSize, vanityLevelIDs, out IsRecommendedNumber);
            }
            if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
            {
                if (searchPattern.Replace(".", "").Replace(STAR, "").Length == 6 && !IsRecommendedNumber)
                {
                    var number = convertToList(numberCollection.Numbers).FirstOrDefault();
                    SearchResult.AvailableNumber = new AvailableNumbersWithVanityLevel
                    {
                        MSISDN = number.phoneNumber,
                        VanityLevel = number.VanityLevel
                    };
                }
                else
                {
                    foreach (var list in convertToList(numberCollection.Numbers).ToList())
                    {
                        SearchResult.ListResult.Add(new AvailableNumbersWithVanityLevel { MSISDN = list.phoneNumber, VanityLevel = list.VanityLevel });
                    }
                }
            }
            if (IsRecommendedNumber && numberCollection.Numbers != null)
                SearchResult.IsRecommendedNumber = IsRecommendedNumber;
            return SearchResult;
        }
        private List<AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                AvailableNumbers AvailableNumber = new AvailableNumbers();

                string num = "0" + item.Value.Substring(3);
                AvailableNumbersList.Add(new AvailableNumbers() { phoneNumber = num, VanityLevel = item.Category /*== (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : item.Category*/ });
            }
            return AvailableNumbersList;
        }
        private NobillCommunicator.NumberManagementCalls.Response GetClosestNumber(string searchPattern, string MNCCode, int pageNumber, int pageSize, string vanityLevelIDs, out bool ClosestNumber)
        {
            searchPattern = searchPattern.Replace("*", string.Empty);
            string Last3Digits = string.Empty;
            NobillCommunicator.NumberManagementCalls.Response numberCollection = null;
            if (searchPattern.Count() >= 3)
                Last3Digits = searchPattern.Substring(searchPattern.Length - 3);
            else
                Last3Digits = searchPattern;
            if (Last3Digits.Distinct().Count() == 1)
            {
                searchPattern = Last3Digits.Remove(Last3Digits.Length - 1, 1);
                searchPattern = First3DigitsForClosestNumber + searchPattern + STAR;
                numberCollection = NumberBookingAPIs.SearchNumbersWithVanity(MNCCode + searchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
                if (numberCollection != null && numberCollection.Numbers != null)
                {
                    ClosestNumber = true;
                    return numberCollection;
                }
                else
                {
                    searchPattern = Last3Digits.Remove(1, 1).Insert(1, ".");
                    searchPattern = First3DigitsForClosestNumber + searchPattern + STAR;
                    numberCollection = NumberBookingAPIs.SearchNumbersWithVanity(MNCCode + searchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
                    ClosestNumber = true;
                    return numberCollection;
                }
            }
            else
            {
                searchPattern = STAR + Last3Digits;
                numberCollection = NumberBookingAPIs.SearchNumbersWithVanity(MNCCode + searchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
                ClosestNumber = true;
                return numberCollection;
            }
        }
    }
}