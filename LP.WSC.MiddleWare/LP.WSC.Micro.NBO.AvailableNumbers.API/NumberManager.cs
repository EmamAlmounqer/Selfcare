using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;


namespace LP.WSC.Micro.NBO.AvailableNumbers
{
    public class NumberManager
    {

        private string DefaultSearchPattern = ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];
        private string GetGoldAndSilverVanityLevelIDs = ConfigurationManager.AppSettings["GetGoldAndSilverVanityLevelIDs"];
       
        internal List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> GetAvailableNumbers(int pageSize, string vanityLevelIDs, int pageNumber = 0)
        {
            //Random rnd = new Random();
            bool skipFreeNumber = true;
            NobillCommunicator.NumberManagementCalls.Response numberCollection = new NobillCommunicator.NumberManagementCalls.Response();
            NobillCommunicator.NumberManagementCalls.Response GetGoldAndSilverNumbers = new NobillCommunicator.NumberManagementCalls.Response();
            List<int> GoldAndSilverVanityLevelIDs = GetGoldAndSilverVanityLevelIDs.ToIntegerList();
            int rand = pageSize;
            if (vanityLevelIDs.ToIntegerList().Any(p => !GoldAndSilverVanityLevelIDs.Contains(p)))
            {
                skipFreeNumber = false;
                //rand = rnd.Next(1, 4);
                //pageSize = pageSize - rand;
            }

            if (pageNumber == 0)
            {

                /*if(!skipFreeNumber)*/
                // numberCollection = NumberBookingAPIs.GetRandomNumbersWithVanity(DefaultSearchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize);
                LP.WSC.NobillCommunicator.NumberManagementCalls.VanityLevelRequest[] vanitylist = new VanityLevelRequest[4];


                if (vanityLevelIDs.ToIntegerList().ToArray().Count() > 1)
                {
                    List<VanityLevelRequest> VanityLevelRequest = new List<VanityLevelRequest>();
                    VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = 1, PageSize = pageSize - 3, VanityLevelID = 0 });
                    VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = 1, PageSize = 1, VanityLevelID = 4 });
                    VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = 1, PageSize = 1, VanityLevelID = 3 });
                    VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = 1, PageSize = 1, VanityLevelID = 2 });
                    VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = 1, PageSize = 1, VanityLevelID = 1 });
                   

                    numberCollection = NumberBookingAPIs.SearchNumbersWithVanityPages(null, VanityLevelRequest.ToArray());
                }
                else
                {
                    List<VanityLevelRequest> VanityLevelRequest = new List<VanityLevelRequest>();
                    VanityLevelRequest.Add(new VanityLevelRequest { PageIndex = pageSize, PageSize = pageSize, VanityLevelID = int.Parse(vanityLevelIDs) });
                    numberCollection = NumberBookingAPIs.SearchNumbersWithVanityPages(null, VanityLevelRequest.ToArray());
                }
            }
            else
            {
                numberCollection = NumberBookingAPIs.SearchNumbersWithVanity("9665*", vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
            }
            // numberCollection = NumberBookingAPIs.SearchNumbersWithVanity(MNCCode + searchPattern, vanityLevelIDs.ToIntegerList().ToArray(), pageSize, pageNumber);
            List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> AvailableNumberList = new List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers>();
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
        private List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers> AvailableNumbersList = new List<LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers>();
            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                string num = "0" + item.Value.Substring(3);
                AvailableNumbersList.Add(new LP.WSC.Micro.DataContract.NBO.AvailableNumbers.AvailableNumbers() { phoneNumber = num, VanityLevel = /*item.Category == (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free :*/ item.Category });
            }
            return AvailableNumbersList;
        }


    }
}