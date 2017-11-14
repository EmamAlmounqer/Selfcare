using LP.WSC.Micro.DataContact.NBO.GetNumbers;
using LP.WSC.NobillCommunicator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.NBO.GetNumbers
{
    public class NumberManager
    {
        private static string MaximumNumberToDisplay = ConfigurationManager.AppSettings.Get("MAXIMUM_AVAILABLE_NUMBERS_TO_DISPLAY");
        private string DefaultSearchPattern = ConfigurationManager.AppSettings.Get("DEFAULT_SEARCH_PATTERN");
        private static string Response_Code = ConfigurationManager.AppSettings.Get("NOBILL_Response_Code");
        private static string STAR = ConfigurationManager.AppSettings.Get("STAR");
        private static string PATTERN_SYMBOL = ConfigurationManager.AppSettings.Get("PATTERN_SYMBOL");
        private static string First3DigitsForClosestNumber = ConfigurationManager.AppSettings.Get("First3DigitsForClosestNumber") ?? "*";
        internal List<AvailableNumbers> GetAvailableNumbers(int pageNumber, int pageSize)
        {
            NobillCommunicator.NumberManagementCalls.Response numberCollection = NumberBookingAPIs.GetRandomNumbers(DefaultSearchPattern, Convert.ToInt32(MaximumNumberToDisplay));
            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
            if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
            {
                foreach (NobillCommunicator.NumberManagementCalls.Number item in numberCollection.Numbers)
                {
                    AvailableNumberList.Add(new AvailableNumbers() { phoneNumber = item.Value });
                }
            }
            return AvailableNumberList;
        }
        internal SearchNumbersWithVanityLevelResponse SearchNumber(string searchPattern, string MNCCode, int pageNumber = 1, int pageSize = 10, bool containClosetNumbers = false)
        {
            bool IsRecommendedNumber = false;
            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
            Random rnd = new Random();
            NobillCommunicator.NumberManagementCalls.Response numberCollection = null;
            SearchNumbersWithVanityLevelResponse SearchResult = new SearchNumbersWithVanityLevelResponse();
            AvailableNumbers Lucky = new AvailableNumbers();
            if (!searchPattern.Contains(PATTERN_SYMBOL))
            {
                if (searchPattern.Length < 6)
                {
                    searchPattern = STAR + searchPattern + STAR;
                }
                numberCollection = NumberBookingAPIs.SearchNumber(MNCCode + searchPattern, pageSize, pageNumber);
            }
            else
            {
                searchPattern = searchPattern.Replace(PATTERN_SYMBOL, ".");
                numberCollection = NumberBookingAPIs.SearchNumber(MNCCode + searchPattern, pageSize, pageNumber);
            }
            if (searchPattern.Length >= 3 && numberCollection.Numbers == null)
            {
                numberCollection = GetClosestNumber(searchPattern, MNCCode, pageNumber, pageSize, out IsRecommendedNumber);
            }
            if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
            {
                if (searchPattern.Replace(".", "").Replace(STAR, "").Length == 6 && !IsRecommendedNumber)
                {
                    SearchResult.AvailableNumber.MSISDN = convertToList(numberCollection.Numbers).Select(z => z.phoneNumber).FirstOrDefault();
                    SearchResult.AvailableNumber.VanityLevel = rnd.Next(1, 4);
                }
                else
                {
                    foreach(var number in  convertToList(numberCollection.Numbers).Select(z => z.phoneNumber).ToList())
                    {
                        SearchResult.AvailableNumbers.Add(new AvailableNumbersWithVanityLevel { MSISDN = number, VanityLevel = rnd.Next(1, 4) });
                    }
                }
            }
            if(IsRecommendedNumber&& numberCollection.Numbers != null)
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
                AvailableNumbersList.Add(new AvailableNumbers() { phoneNumber = num });
            }
            return AvailableNumbersList;
        }
        private NobillCommunicator.NumberManagementCalls.Response GetClosestNumber(string searchPattern, string MNCCode, int pageNumber, int pageSize, out bool ClosestNumber)
        {
            searchPattern = searchPattern.Replace("*", string.Empty);
            NobillCommunicator.NumberManagementCalls.Response numberCollection = null;
            string Last3Digits = searchPattern.Substring(searchPattern.Length - 3);
            if (Last3Digits.Distinct().Count() == 1)
            {
                searchPattern = Last3Digits.Remove(Last3Digits.Length - 1, 1);
                searchPattern = First3DigitsForClosestNumber + searchPattern + STAR;
                numberCollection = NumberBookingAPIs.SearchNumber(MNCCode + searchPattern, pageSize, pageNumber);
                if (numberCollection!=null && numberCollection.Numbers != null)
                {
                    ClosestNumber = true;
                    return numberCollection;
                }
                else
                {
                    searchPattern = Last3Digits.Remove(1, 1).Insert(1, ".");
                    searchPattern = First3DigitsForClosestNumber + searchPattern + STAR;
                    numberCollection = NumberBookingAPIs.SearchNumber(MNCCode + searchPattern, pageSize, pageNumber);
                    ClosestNumber = true;
                    return numberCollection;
                }
            }
            else
            {
                searchPattern = STAR + Last3Digits;
                numberCollection = NumberBookingAPIs.SearchNumber(MNCCode + searchPattern, pageSize, pageNumber);
                ClosestNumber = true;
                return numberCollection;
            }
        }
    }
}
