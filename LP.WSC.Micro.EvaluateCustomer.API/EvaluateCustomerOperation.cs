using LP.WSC.Micro.DataContract.EvaluateCustomer;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Serialization.Json;
using System;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Vertica.Data.VerticaClient;

namespace LP.WSC.Micro.EvaluateCustomer.API
{
    public class EvaluateCustomerOperation
    {
        private string _SEMAApiAddress = ConfigurationManager.AppSettings["SEMAApiUrl"];
        private string SEMAApiLoginUrl = ConfigurationManager.AppSettings["SEMAApiLoginUrl"];
        private string SEMAApiScoreUrl = ConfigurationManager.AppSettings["SEMAApiScoreUrl"];
        private string SemaUserName = ConfigurationManager.AppSettings["SemaUserName"];
        private string SemaPass = ConfigurationManager.AppSettings["SemaPass"];
        private string SemaScoreSchema = ConfigurationManager.AppSettings["SemaScoreSchema"];
        private int ScoringThreshold = int.Parse(ConfigurationManager.AppSettings["ScoringThreshold"] ?? "3");
        private int SemaScoringThreshold = int.Parse(ConfigurationManager.AppSettings["SemaScoringThreshold"] ?? "499");
        private int ExpiredAfterDays = int.Parse(ConfigurationManager.AppSettings["ExpiredAfterDays"] ?? "180");
        public async Task<ScoringResponse> Scoring(string CustomerID, int? idType, string firstName,string familyName,  string dateOfBirth, int? gender, int? nationality, int? maritalStatus)
        {
            ScoringResponse scoringResponse = new ScoringResponse();
            var responseResult = new ResponseResult();
            var Customer = new Customer_Rating();
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) =>
            //{
            //    Console.WriteLine("Certificate received: " + certificate.Subject);
            //    Logging.Log(CustomerID, (sender as HttpWebRequest)?.ServicePoint, null);
            //    return true; // Accept the certificate for demonstration purposes
            //};
            using (CreditScoringEntities db = new CreditScoringEntities())
            {
                Customer = db.Customer_Rating.Where(x => x.CustIDNo == CustomerID).OrderByDescending(x => x.Timestamp).FirstOrDefault();
            }
            if (Customer != null && Customer.ScoreValue >= ScoringThreshold && Customer.Timestamp.AddDays(ExpiredAfterDays) < DateTime.Now)
            {
                scoringResponse.score = Customer.ScoreValue;
                scoringResponse.SimaScore = Customer.SimaScore ?? 0;
                scoringResponse.source = Customer.ScoreSource;

                responseResult.ErrorMessage = string.Empty;
                responseResult.Code = 1;
                responseResult.IsSuccess = true;
                scoringResponse.responseResult = responseResult;
            }
            else if (Customer != null && ((Customer.SimaScore != null && Customer.SimaScore < SemaScoringThreshold)|| Customer.ScoreValue < ScoringThreshold) && Customer.Timestamp.AddDays(ExpiredAfterDays) < DateTime.Now)
            {
                scoringResponse.score = Customer.ScoreValue;
                scoringResponse.SimaScore = Customer.SimaScore ?? 0;
                scoringResponse.source = Customer.ScoreSource;

                responseResult.ErrorMessage = string.Empty;
                responseResult.Code = 1;
                responseResult.IsSuccess = true;
                scoringResponse.responseResult = responseResult;
            }
            else
            {
                var DwhScore = 0;
                #region DWH
                VerticaConnection DWHConnection = new VerticaConnection();
                DWHConnection.ConnectionString = ConfigurationManager.AppSettings["DWH_ConnectionString"];

                DWHConnection.Open();

                VerticaCommand command = DWHConnection.CreateCommand();

                command.CommandText = "SELECT COALESCE(VPPR_SCORE) as VPPR_SCORE FROM ksa_prod.cust_vppr_score WHERE IdNumber = @CustomerID;";
                command.Parameters.Add(new VerticaParameter("CustomerID", VerticaType.VarChar));
                command.Parameters["CustomerID"].Value = CustomerID;
                VerticaDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        DwhScore = int.Parse(reader[0].ToString());
                        //accountStatementData.EndingBalance = decimal.Parse(reader[2].ToString());
                    }
                }
                reader.Close();
                DWHConnection.Close();
                
                if (DwhScore > 0 && DwhScore >= ScoringThreshold)
                {
                    Customer = new Customer_Rating();
                    Customer.ScoreSource = "DWH";
                    Customer.ScoreValue = DwhScore;
                    Customer.CustIDNo = CustomerID;
                    Customer.SimaScore = null;
                    StoreCustomerRating(Customer);
                    scoringResponse.score = DwhScore;
                    scoringResponse.source = Customer.ScoreSource;
                    scoringResponse.SimaScore = Customer.SimaScore ?? 0;
                    responseResult.ErrorMessage = string.Empty;
                    responseResult.Code = 1;
                    responseResult.IsSuccess = true;
                }
                #endregion
                #region Semah
                else
                {
                    if (gender != null && maritalStatus != null && nationality != null && idType!=null && !string.IsNullOrEmpty(firstName)&& !string.IsNullOrEmpty(familyName)&& !string.IsNullOrEmpty(dateOfBirth))
                    {
                        var client = new RestClient(_SEMAApiAddress);
                        var loginRequest = new RestRequest(SEMAApiLoginUrl, Method.POST);
                        loginRequest.AddJsonBody(new
                        {
                            username = SemaUserName,
                            password = SemaPass
                        });

                        IRestResponse restResponse = client.Execute(loginRequest);

                        if (restResponse.IsSuccessful)
                        {

                            var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(restResponse.Content);
                            if (loginResponse.isSuccess)
                            {
                                ScoreRequest scoreRequest = new ScoreRequest();
                                scoreRequest.identityInfo = new IdentityInfo();
                                scoreRequest.applicationDetails = new ApplicationDetails();
                                scoreRequest.applicationDetails.amount = null;
                                scoreRequest.applicationDetails.productType = 17;//17 Mobile Phone product
                                scoreRequest.identityInfo.idType = idType??0;
                                scoreRequest.identityInfo.idNumber = CustomerID;
                                scoreRequest.demographicInfo = new DemographicInfo();
                                scoreRequest.demographicInfo.dateOfBirth = dateOfBirth;
                                DateTime dtDateOfBirth = DateTime.ParseExact(dateOfBirth, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                //DateTime dtIdExpiryDate = DateTime.ParseExact(idExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                scoreRequest.demographicInfo.idExpiryDate = "";
                                scoreRequest.demographicInfo.isHijriDateOfBirth = dtDateOfBirth.Year < 1900 ? true : false;
                                scoreRequest.demographicInfo.isHijriIDExpiryDate = false;
                                scoreRequest.demographicInfo.firstName = firstName;
                                scoreRequest.demographicInfo.secondName = "";
                                scoreRequest.demographicInfo.familyName = familyName;
                                scoreRequest.demographicInfo.gender = gender ?? 0;
                                scoreRequest.demographicInfo.nationality = nationality ?? 0;
                                scoreRequest.demographicInfo.maritalStatus = maritalStatus ?? 0;
                                scoreRequest.accept = true;
                                scoreRequest.referenceNumber = Guid.NewGuid().ToString("N");
                                var ScoringRequest = new RestRequest(SEMAApiScoreUrl, Method.POST);
                                ScoringRequest.AddHeader("Authorization", $"Bearer {loginResponse.data.token}");
                                ScoringRequest.AddJsonBody(scoreRequest);
                                IRestResponse ScoreRestResponse = client.Execute(ScoringRequest);
                                if (ScoreRestResponse.IsSuccessful)
                                {
                                    var SuccessSemaScoreResponse = JsonConvert.DeserializeObject<SuccessSemaScoreResponse>(ScoreRestResponse.Content);
                                    Customer = new Customer_Rating();
                                    Customer.ScoreSource = "SEMA";
                                    Customer.ScoreValue = MapSemaScore(int.Parse(SuccessSemaScoreResponse.data.scoreView.FirstOrDefault().score));
                                    Customer.CustIDNo = CustomerID;
                                    Customer.SimaScore = int.Parse(SuccessSemaScoreResponse.data.scoreView.FirstOrDefault().score);
                                    StoreCustomerRating(Customer);
                                    scoringResponse.score = Customer.ScoreValue;
                                    scoringResponse.source = Customer.ScoreSource;
                                    scoringResponse.SimaScore = Customer.SimaScore ?? 0;
                                    responseResult.ErrorMessage = string.Empty;
                                    responseResult.Code = 1;
                                    responseResult.IsSuccess = true;
                                }
                                else
                                {
                                    if (ScoreRestResponse.StatusCode == HttpStatusCode.BadRequest)
                                    {
                                        var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(ScoreRestResponse.Content);
                                        responseResult.ErrorMessage = Newtonsoft.Json.JsonConvert.SerializeObject(errorResponse.errors);
                                        responseResult.Code = -3;
                                        responseResult.IsSuccess = false;
                                    }
                                    else
                                    {


                                        var errorResponse = JsonConvert.DeserializeObject<BadRequest>(ScoreRestResponse.Content);
                                        responseResult.ErrorMessage = "data :" + errorResponse.data + " message: " + errorResponse.message;
                                        responseResult.Code = -2;
                                        responseResult.IsSuccess = false;

                                    }
                                    
                                }


                            }
                            else
                            {
                                responseResult.ErrorMessage = "Unsuccess Semah login";
                                responseResult.Code = -4;
                                responseResult.IsSuccess = false;

                            }
                        }
                        else
                        {
                            responseResult.ErrorMessage = restResponse.ErrorMessage + "" + restResponse.ErrorException ?? "";
                            responseResult.Code = -5;
                            responseResult.IsSuccess = false;
                        }
                    }
                    else
                    {
                        responseResult.ErrorMessage =  "Missing Fields for calling Semah";
                        responseResult.Code = -6;
                        responseResult.IsSuccess = false;
                    }
                }
                #endregion

            }
            scoringResponse.responseResult = responseResult;
            return scoringResponse;
        }
      
        private void StoreCustomerRating(Customer_Rating customer_Rating)
        {
            customer_Rating.Timestamp = DateTime.Now;
            using (CreditScoringEntities db = new CreditScoringEntities())
            {
                db.Customer_Rating.Add(customer_Rating);
                db.SaveChanges();
            }
        }
        private int MapSemaScore(int SemaScore)
        {
            var SemaScoreArr = SemaScoreSchema.Split(',');
            var result = SemaScoreArr
                         .Select(x => x.Split('_'))
                         .Select(parts => (int.Parse(parts[0]), parts[1]))
                         .ToList();
            var item = result
                        .Select(range =>
                        {
                            var bounds = range.Item2.Split('-').Select(int.Parse).ToArray();
                            return new { score = range.Item1, LowerBound = bounds[0], UpperBound = bounds.Length > 1 ? bounds[1] : bounds[0] };
                        })
                        .FirstOrDefault(bounds => bounds.LowerBound <= SemaScore && SemaScore <= bounds.UpperBound);
            return item.score;
        }
    }
}