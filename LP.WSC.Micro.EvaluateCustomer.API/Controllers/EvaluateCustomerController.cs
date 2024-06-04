using System.Collections.Generic;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Micro.DataContract.EvaluateCustomer;
using RestSharp.Serialization.Json;
using System.IO;
using System.Web;
using System;

namespace LP.WSC.Micro.EvaluateCustomer.API.Controllers
{
    public class EvaluateCustomerController : ApiController
    {
        [HttpGet]
        [BasicAuthentication]
        public ScoringResponse Scoring(string CustomerID)
        {
            ScoringResponse returnParam = new ScoringResponse();
            returnParam.responseResult = new ResponseResult();

            try
            {
                EvaluateCustomerOperation evaluateCustomerOperation = new EvaluateCustomerOperation();

                returnParam = evaluateCustomerOperation.Scoring(CustomerID);
                Logging.Log(CustomerID, returnParam,null);
            }
            catch (Exception ex)
            {
                Logging.Log(CustomerID,null, ex);
            }

            return returnParam;
        }
    }

}
