using LP.WSC.Micro.DataContact.NBO.GetNumbersV2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.GetNumbers
{
    public class _GetNumbers : IGetNumbers
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetNumbers";

        private Service<ISCNBOGetNumbers> service;
        public _GetNumbers()
        {
            service = new Service<ISCNBOGetNumbers>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

   

        public SearchNumbersResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, bool containClosetNumbers = false)
        {
            SearchNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.SearchNumber(searchPattern, MNCCode, pageSize, pageNumber, containClosetNumbers);
            });
            return returnData;


        }
  
    }
}