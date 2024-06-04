using LP.WSC.Micro.DataContract.EvaluateCustomer;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Configuration;
using System.Linq;
using Vertica.Data.VerticaClient;

namespace LP.WSC.Micro.EvaluateCustomer.API
{
    public class EvaluateCustomerOperation
    {
        private string _SEMAApiAddress = ConfigurationManager.AppSettings["SEMAApiUrl"];
        private string SemaScoreSchema = ConfigurationManager.AppSettings["SemaScoreSchema"];
        private int ScoringThreshold = int.Parse(ConfigurationManager.AppSettings["ScoringThreshold"] ?? "3");
        private int SemaScoringThreshold = int.Parse(ConfigurationManager.AppSettings["SemaScoringThreshold"] ?? "499");
        private int ExpiredAfterDays = int.Parse(ConfigurationManager.AppSettings["ExpiredAfterDays"] ?? "180");
        public ScoringResponse Scoring(string CustomerID)
        {
            ScoringResponse scoringResponse = new ScoringResponse();
            var responseResult = new ResponseResult();
            var Customer = new Customer_Rating();
            using (CreditScoringEntities db = new CreditScoringEntities())
            {
                Customer = db.Customer_Rating.Where(x => x.CustIDNo == CustomerID).OrderByDescending(x => x.Timestamp).FirstOrDefault();
            }
            if (Customer != null && Customer.ScoreValue >= ScoringThreshold && Customer.Timestamp.AddDays(ExpiredAfterDays) >= DateTime.Now)
            {
                scoringResponse.score = Customer.ScoreValue;
                scoringResponse.source = Customer.ScoreSource;

                responseResult.ErrorMessage = string.Empty;
                responseResult.Code = 1;
                responseResult.IsSuccess = true;
                scoringResponse.responseResult = responseResult;
            }
            else if (Customer != null && Customer.SimaScore !=null && Customer.SimaScore<SemaScoringThreshold && Customer.Timestamp.AddDays(ExpiredAfterDays)>=DateTime.Now)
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
                    responseResult.ErrorMessage = string.Empty;
                    responseResult.Code = 1;
                    responseResult.IsSuccess = true;
                }
                else
                {
                    RestClient client = new RestClient(_SEMAApiAddress);
                    RestRequest request = new RestRequest(Method.GET);
                    request.AddObject(CustomerID);
                    IRestResponse ScoringResponse = client.Execute(request);

                    if (ScoringResponse.IsSuccessful)
                    {
                        scoringResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<ScoringResponse>(ScoringResponse.Content);
                        Customer = new Customer_Rating();
                        Customer.ScoreSource = "SEMA";
                        Customer.ScoreValue = MapSemaScore(scoringResponse.score);
                        Customer.CustIDNo = CustomerID;
                        Customer.SimaScore = scoringResponse.score;
                        StoreCustomerRating(Customer);
                        responseResult.ErrorMessage = string.Empty;
                        responseResult.Code = 1;
                        responseResult.IsSuccess = true;
                    }
                    else
                    {
                        responseResult.ErrorMessage = "NoSemaApiResult";
                        responseResult.Code = -1;
                        responseResult.IsSuccess = false;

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