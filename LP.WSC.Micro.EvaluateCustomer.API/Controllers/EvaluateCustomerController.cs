using System.Collections.Generic;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Micro.DataContract.EvaluateCustomer;
using RestSharp.Serialization.Json;
using System.IO;
using System.Web;
using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net;
using Newtonsoft.Json;
using System.Net.Sockets;
using System.Net.Security;
using System.Configuration;
using System.Text;

namespace LP.WSC.Micro.EvaluateCustomer.API.Controllers
{
    public class EvaluateCustomerController : ApiController
    {
        [HttpGet]
        //[BasicAuthentication]
        public async Task<ScoringResponse> Scoring(string CustomerID, int idType,/*decimal amount,int productType, string idExpiryDate,*/ string firstName, /*string secondName,*/ string familyName, int gender, string dateOfBirth, int nationality, int maritalStatus)
        {
            ScoringResponse returnParam = new ScoringResponse();
            returnParam.responseResult = new ResponseResult();
            try
            {
                EvaluateCustomerOperation evaluateCustomerOperation = new EvaluateCustomerOperation();
                returnParam = await evaluateCustomerOperation.Scoring(CustomerID, idType,/*amount, productType, idExpiryDate,*/ firstName,/* secondName,*/ familyName, gender, dateOfBirth, nationality, maritalStatus);
                //Logging.Log(CustomerID, returnParam,null);
            }
            catch (Exception ex)
            {
                returnParam.responseResult.ErrorMessage = ex.Message+" " + ex.InnerException??"" +" "+ ex.Data??"";
                //Logging.Log(CustomerID,null, ex);
            }

            return returnParam;
        }
    }

}