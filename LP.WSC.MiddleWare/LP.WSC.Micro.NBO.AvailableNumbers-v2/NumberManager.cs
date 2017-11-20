using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using System.Collections.Generic;
using System.Configuration;


namespace LP.WSC.Micro.NBO.AvailableNumbers
{
    public class NumberManager
    {
        
        private string DefaultSearchPattern = ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];

        internal List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> GetAvailableNumbers( int pageSize, string vanityLevelIDs, int pageNumber =1)
        {
            NobillCommunicator.NumberManagementCalls.Response numberCollection = NumberBookingAPIs.GetRandomNumbersWithVanity(DefaultSearchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize);
            List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> AvailableNumberList = new List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers>();
                if (numberCollection.Code == 0)
                {
                    AvailableNumberList = convertToList(numberCollection.Numbers);
                }
            return AvailableNumberList;
        }
        private List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> AvailableNumbersList = new List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers>();
            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                string num = "0" + item.Value.Substring(3);
                AvailableNumbersList.Add(new LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers() { phoneNumber = num ,VanityLevel=item.Category});
            }
            return AvailableNumbersList;
        }


    }
}