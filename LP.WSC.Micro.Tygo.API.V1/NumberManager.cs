using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;


namespace LP.WSC.Micro.NBO.AvailableNumbers
{
    public class NumberManager
    {

        #region private members
        private readonly string DefaultSearchPattern = ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];
        private readonly string GetGoldAndSilverVanityLevelIDs = ConfigurationManager.AppSettings["GetGoldAndSilverVanityLevelIDs"];
        private readonly string NumPrefix = ConfigurationManager.AppSettings["NumPrefix"] ?? "0";
        private readonly string SearchNumbersWithVanityPrefix = ConfigurationManager.AppSettings["SearchNumbersWithVanityPrefix"] ?? "9665*";
        private readonly List<string> additionalVanityLevelsForAvaiableNumbers = ConfigurationManager.AppSettings["AdditionalVanityLevelsForAvaiableNumbers"]?.Split('|').ToList(); 
        #endregion

        internal List<LP.WSC.Micro.DataContact.Tygo.V1.AvailableNumbers> GetAvailableNumbers(int pageSize, string vanityLevelIDs, int pageNumber = 0)
        {
            bool skipFreeNumber = true;
            NobillCommunicator.NumberManagementCalls.Response numberCollection = new NobillCommunicator.NumberManagementCalls.Response();
            NobillCommunicator.NumberManagementCalls.Response GetGoldAndSilverNumbers = new NobillCommunicator.NumberManagementCalls.Response();
            List<int> GoldAndSilverVanityLevelIDs = GetGoldAndSilverVanityLevelIDs.ToIntegerList();

            List<int> ListOfVanityIDs = vanityLevelIDs.ToIntegerList();
            ListOfVanityIDs = ListOfVanityIDs.Distinct().ToList();
            int rand = pageSize;
            if (vanityLevelIDs.ToIntegerList().Any(p => !GoldAndSilverVanityLevelIDs.Contains(p)))
            {
                skipFreeNumber = false;
            }
            if (ListOfVanityIDs.Count > 1) { 

            if (pageNumber == 0) pageNumber = 1;

            int totalAdditionalRecords = 0; // total additional records to be added to the avaiable list, this need to be subsctracted of the original requested page size.
            List<VanityLevelRequest> VanityLevelRequest = new List<VanityLevelRequest>();

            if (additionalVanityLevelsForAvaiableNumbers != null)
            {
                foreach (string vanityLevelPage in additionalVanityLevelsForAvaiableNumbers)
                {
                    var arrVanityLevelPage = vanityLevelPage.Split(',');
                    if (arrVanityLevelPage.Length >= 2)
                    {

                        int vanitLevelID = 0;
                        int pageSizeForVanity = 0;
                        if (int.TryParse(arrVanityLevelPage[0], out vanitLevelID) && int.TryParse(arrVanityLevelPage[1], out pageSizeForVanity))
                        {
                            totalAdditionalRecords += pageSizeForVanity;
                            if (vanitLevelID != 0)
                                VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = pageNumber, PageSize = pageSizeForVanity, VanityLevelID = vanitLevelID });
                        }
                    }

                }
            }
            //add the free numbers as default behaviour of the api
            VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = pageNumber, PageSize = pageSize - totalAdditionalRecords, VanityLevelID = 0 });
            numberCollection = NumberBookingAPIs.SearchNumbersWithVanityPages(null, VanityLevelRequest.ToArray());
            }
            else
            {
                if (pageNumber == 0)
                {
                    numberCollection = NumberBookingAPIs.GetRandomNumbersWithVanity(DefaultSearchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize);
                }
                else
                {
                    numberCollection = NumberBookingAPIs.SearchNumbersWithVanity(SearchNumbersWithVanityPrefix, vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
                }
            }

            List<LP.WSC.Micro.DataContact.Tygo.V1.AvailableNumbers> AvailableNumberList = new List<LP.WSC.Micro.DataContact.Tygo.V1.AvailableNumbers>();
            if (numberCollection.Numbers == null)
                numberCollection.Numbers = new LP.WSC.NobillCommunicator.NumberManagementCalls.Number[0];
            if (GetGoldAndSilverNumbers.Numbers == null)
                GetGoldAndSilverNumbers.Numbers = new LP.WSC.NobillCommunicator.NumberManagementCalls.Number[0];

            if ((numberCollection != null || GetGoldAndSilverNumbers != null) && (numberCollection.Code == 0 || GetGoldAndSilverNumbers.Code == 0))
            {
                AvailableNumberList = convertToList(numberCollection.Numbers);
                AvailableNumberList.AddRange(convertToList(GetGoldAndSilverNumbers.Numbers));
            }
            return AvailableNumberList;
        }
        private List<LP.WSC.Micro.DataContact.Tygo.V1.AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<LP.WSC.Micro.DataContact.Tygo.V1.AvailableNumbers> AvailableNumbersList = new List<LP.WSC.Micro.DataContact.Tygo.V1.AvailableNumbers>();

            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                string num = NumPrefix + item.Value.Substring(3);
                AvailableNumbersList.Add(new LP.WSC.Micro.DataContact.Tygo.V1.AvailableNumbers() { PhoneNumber = num, VanityLevel = item.Category });
            }
            return AvailableNumbersList;
        }


    }
}