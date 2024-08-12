using LP.WSC.Micro.DataContract.EvaluateCustomer;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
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
        public async Task<ScoringResponse> Scoring(string CustomerID)
        {
            ScoringResponse scoringResponse = new ScoringResponse();
            var responseResult = new ResponseResult();
            var Customer = new Customer_Rating();
            using (CreditScoringEntities db = new CreditScoringEntities())
            {
                Customer = db.Customer_Rating.Where(x => x.CustIDNo == CustomerID).OrderByDescending(x => x.Timestamp).FirstOrDefault();
            }
            if (Customer != null && Customer.ScoreValue >= ScoringThreshold && Customer.Timestamp.AddDays(ExpiredAfterDays) >= DateTime.Now && 1==3)
            {
                scoringResponse.score = Customer.ScoreValue;
                scoringResponse.source = Customer.ScoreSource;

                responseResult.ErrorMessage = string.Empty;
                responseResult.Code = 1;
                responseResult.IsSuccess = true;
                scoringResponse.responseResult = responseResult;
            }
            else if (Customer != null && Customer.SimaScore !=null && Customer.SimaScore<SemaScoringThreshold && Customer.Timestamp.AddDays(ExpiredAfterDays)>=DateTime.Now && 1 == 3)
            {
                scoringResponse.score = Customer.ScoreValue;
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
                #endregion
                if (DwhScore > 0 && DwhScore >= ScoringThreshold && 1 == 3)
                {
                    Customer = new Customer_Rating();
                    Customer.ScoreSource = "DWH";
                    Customer.ScoreValue = DwhScore;
                    Customer.CustIDNo = CustomerID;
                    Customer.SimaScore = null;
                    StoreCustomerRating(Customer);
                    scoringResponse.score = DwhScore;
                    scoringResponse.source = Customer.ScoreSource;
                    responseResult.ErrorMessage = string.Empty;
                    responseResult.Code = 1;
                    responseResult.IsSuccess = true;
                }
                else
                { 
                    using (var httpClient = new HttpClient())
                    {
                        var loginData = new
                        {
                            username = SemaUserName,
                            password = SemaPass
                        };
                        var content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(loginData), Encoding.UTF8, "application/json");

                        var response = await httpClient.PostAsync(_SEMAApiAddress + SEMAApiLoginUrl, content);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            var loginResponse = JsonConvert.DeserializeObject<LoginResponse>(responseBody);
                            if (loginResponse.isSuccess)
                            {
                                ScoreRequest scoreRequest = new ScoreRequest();
                                scoreRequest.identityInfo = new IdentityInfo();
                                scoreRequest.identityInfo.idType = 0;
                                scoreRequest.identityInfo.idNumber = CustomerID;
                                scoreRequest.demographicInfo = new DemographicInfo();
                                scoreRequest.demographicInfo.dateOfBirth = "18/10/1415";
                                scoreRequest.demographicInfo.firstName = "bzHXtISmMgRsqoQzuQCHYCxHALUcEvWFZmjUpjKpbcekcwRSqo";
                                scoreRequest.demographicInfo.familyName = "WFgZLhOcnddcGDUVDyOqSSJQeZzxxEmWcuiPILLEYvaoznXdSg";
                                scoreRequest.accept = true;
                                scoreRequest.referenceNumber = "JJW9FK4c80UOpZmrdUjeN25MPbHFfWR";
                                content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(scoreRequest), Encoding.UTF8, "application/json");
                                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginResponse.data.token);
                                var ScoreResponse = await httpClient.PostAsync(_SEMAApiAddress + SEMAApiScoreUrl, content);
                                if (ScoreResponse.IsSuccessStatusCode)
                                {
                                    string ScoreresponseBody = await response.Content.ReadAsStringAsync();
                                    var SuccessSemaScoreResponse = JsonConvert.DeserializeObject<SuccessSemaScoreResponse>(ScoreresponseBody);
                                    Customer = new Customer_Rating();
                                    Customer.ScoreSource = "SEMA";
                                    Customer.ScoreValue = MapSemaScore(int.Parse(SuccessSemaScoreResponse.data.scoreView.FirstOrDefault().score));
                                    Customer.CustIDNo = CustomerID;
                                    Customer.SimaScore = int.Parse(SuccessSemaScoreResponse.data.scoreView.FirstOrDefault().score);
                                    StoreCustomerRating(Customer);
                                    scoringResponse.score = Customer.SimaScore ?? 0;
                                    scoringResponse.source = Customer.ScoreSource;
                                    responseResult.ErrorMessage = string.Empty;
                                    responseResult.Code = 1;
                                    responseResult.IsSuccess = true;
                                }
                                else
                                {
                                    string ScoreresponseBody = await ScoreResponse.Content.ReadAsStringAsync();
                                    var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(ScoreresponseBody);
                                    responseResult.ErrorMessage = Newtonsoft.Json.JsonConvert.SerializeObject(errorResponse.errors);
                                    responseResult.Code = -1;
                                    responseResult.IsSuccess = false;
                                }


                            }
                            else
                            {
                                responseResult.ErrorMessage = "NoSemaApiResult";
                                responseResult.Code = -1;
                                responseResult.IsSuccess = false;

                            }
                        }

                    }
                    
                    
                }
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
                            return new {score= range.Item1, LowerBound = bounds[0], UpperBound = bounds.Length > 1 ? bounds[1] : bounds[0] };
                        })
                        .FirstOrDefault(bounds => bounds.LowerBound <= SemaScore && SemaScore <= bounds.UpperBound);
            return item.score;
        }
    }
}