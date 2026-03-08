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
using System.ComponentModel;
using System.Diagnostics;
using RestSharp;
using System.Linq;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.EvaluateCustomer.API.Controllers
{
    public class EvaluateCustomerController : ApiController
    {


        [HttpGet]
        [BasicAuthentication]
        public async Task<ScoringResponse> Scoring(string CustomerID, int idType, string firstName, string familyName, string dateOfBirth, int gender, int nationality, int maritalStatus)
        {
            ScoringResponse returnParam = new ScoringResponse();
            returnParam.responseResult = new ResponseResult();
            try
            {
                EvaluateCustomerOperation evaluateCustomerOperation = new EvaluateCustomerOperation();
                returnParam = await evaluateCustomerOperation.Scoring(CustomerID, idType,/*amount, productType, idExpiryDate,*/ firstName,/* secondName,*/ familyName, dateOfBirth, gender, nationality, maritalStatus);
                //Logging.Log(CustomerID, returnParam, null);
            }
            catch (Exception ex)
            {
                returnParam.responseResult.ErrorMessage = ex.Message + " " + ex.InnerException ?? "" + " " + ex.Data ?? "";
                returnParam.responseResult.Code = 500;
                returnParam.responseResult.IsSuccess = false;

                Logging.Log(CustomerID, null, ex);
            }

            return returnParam;
        }
        //[HttpPost]
        //[BasicAuthentication]
        //public bool test()
        //{
        //    string _SEMAApiAddress = ConfigurationManager.AppSettings["SEMAApiUrl"];
        //    string SEMAApiLoginUrl = ConfigurationManager.AppSettings["SEMAApiLoginUrl"];
        //    var client = new RestClient(_SEMAApiAddress);
        //    var loginRequest = new RestRequest(SEMAApiLoginUrl, Method.POST);
        //    string SemaUserName = ConfigurationManager.AppSettings["SemaUserName"];
        //    string SemaPass = ConfigurationManager.AppSettings["SemaPass"];
        //    loginRequest.AddJsonBody(new
        //    {
        //        username = SemaUserName,
        //        password = SemaPass
        //    });

        //    IRestResponse restResponse = client.Execute(loginRequest);
        //    var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(restResponse.Content);
        //    var ScoringRequest = new RestRequest("/api/v1/lookup/lookup/nationalities", Method.GET);
        //    ScoringRequest.AddHeader("Authorization", $"Bearer {loginResponse.data.token}");

        //    IRestResponse ScoreRestResponse = client.Execute(ScoringRequest);
        //    var SuccessSemaScoreResponse = JsonConvert.DeserializeObject<CountryApiResponse>(ScoreRestResponse.Content);
        //    using (CreditScoringEntities db = new CreditScoringEntities())
        //    {
        //        var nationalities = SuccessSemaScoreResponse.Data.Countries.Select(country => new SemahNationality
        //        {
        //            ID=country.Couid,
        //            NameEN = country.CouNameEN,
        //            NameAR = country.CouNameAR,
        //            couCode = country.CouCode,
        //            dialCode = country.DialCode
        //        }).ToList();
        //        foreach (var national in nationalities)
        //        {
        //            db.SemahNationalities.Add(national);
        //        }
        //        db.SaveChanges();
        //    }

        //    return true;
        //}

    }

}