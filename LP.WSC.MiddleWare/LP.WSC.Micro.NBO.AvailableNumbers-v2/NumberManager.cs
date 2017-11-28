using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.NBO.AvailableNumbers
{
    public class NumberManager
    {
        
        private string DefaultSearchPattern = ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];
        private string GetGoldAndSilverVanityLevelIDs = ConfigurationManager.AppSettings["GetGoldAndSilverVanityLevelIDs"];
        internal List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> GetAvailableNumbers( int pageSize, string vanityLevelIDs, int pageNumber =1)
        {
            Random rnd = new Random();
            int rand = rnd.Next(1, 4);
            pageSize = pageSize - rand;
            NobillCommunicator.NumberManagementCalls.Response numberCollection = NumberBookingAPIs.GetRandomNumbersWithVanity(DefaultSearchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize);
            NobillCommunicator.NumberManagementCalls.Response GetGoldAndSilverNumbers = NumberBookingAPIs.GetRandomNumbersWithVanity(DefaultSearchPattern, GetGoldAndSilverVanityLevelIDs.ToIntegerList().ToArray(), rand);
            List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> AvailableNumberList = new List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers>();
            if (numberCollection.Code == 0 && GetGoldAndSilverNumbers.Code == 0)
            {
                AvailableNumberList = convertToList(numberCollection.Numbers);
                AvailableNumberList.AddRange(convertToList(GetGoldAndSilverNumbers.Numbers));
            }
            return AvailableNumberList;
        }
        private List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> AvailableNumbersList = new List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers>();
            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                string num = "0" + item.Value.Substring(3);
                AvailableNumbersList.Add(new LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers() { phoneNumber = num , VanityLevel = item.Category == (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : item.Category });
            }
            return AvailableNumbersList;
        }


    }
}