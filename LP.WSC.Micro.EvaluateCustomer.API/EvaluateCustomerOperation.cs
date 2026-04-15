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
        private bool HiddenMode = bool.Parse(ConfigurationManager.AppSettings["HiddenMode"] ?? "false");
        public async Task<ScoringResponse> Scoring(string CustomerID, int idType, string firstName, string familyName, string dateOfBirth, int gender, int nationality, int maritalStatus)
        {
            ScoringResponse scoringResponse = new ScoringResponse();
            var Customer = new Customer_Rating();
            //scoringResponse.Scoring = new Scoring();
            //scoringResponse.Scoring.score = 5;
            //scoringResponse.Scoring.SimaScore = 0;
            //scoringResponse.Scoring.source = "DWH";
            //return scoringResponse;
            using (CreditScoringEntities db = new CreditScoringEntities())
            {
                Customer = db.Customer_Rating.Where(x => x.CustIDNo == CustomerID).OrderByDescending(x => x.Timestamp).FirstOrDefault();

                if (Customer != null && Customer.ValidUntill >= DateTime.Now)
                {

                    //ScoreSource scoreSource = db.ScoreSources.FirstOrDefault(x => x.Id == Customer.SourceId);
                    scoringResponse.Scoring = new Scoring();
                    scoringResponse.Scoring.score = Customer.MappedValue;
                    scoringResponse.Scoring.SimaScore = Customer.SourceScoreValue;
                    //scoringResponse.Scoring.source = scoreSource.Id != 1 ? "DWH" : scoreSource.Name;
                    scoringResponse.Scoring.source = "DWH";
                    return scoringResponse;

                }
                else
                {
                    scoringResponse.Scoring = new Scoring();
                    scoringResponse.Scoring.score = 5;
                    scoringResponse.Scoring.SimaScore = 0;
                    scoringResponse.Scoring.source = "DWH";
                    return scoringResponse;
                }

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
                    }
                }
                reader.Close();
                DWHConnection.Close();
                if (DwhScore > 0 && (DwhScore >= ScoringThreshold|| HiddenMode))
                {
                    ScoreSource scoreSource = db.ScoreSources.FirstOrDefault(x => x.Id == 2);
                    Customer = new Customer_Rating();
                    Customer.SourceId = scoreSource.Id;
                    Customer.MappedValue = DwhScore;
                    Customer.CustIDNo = CustomerID;
                    Customer.SourceScoreValue = 0;
                    var Date = DateTime.UtcNow;
                    Customer.Timestamp = Date;
                    Customer.ValidUntill = Date.AddDays(DwhScore>= ScoringThreshold ? scoreSource.PositiveScoreValidityInDays:scoreSource.NegativeScoreValidityInDays);
                    db.Customer_Rating.Add(Customer);
                    db.SaveChanges();
                    scoringResponse.Scoring = new Scoring();
                    scoringResponse.Scoring.score = DwhScore;
                    scoringResponse.Scoring.source = "DWH";
                    scoringResponse.Scoring.SimaScore = 0;
                    return scoringResponse;
                }

                #endregion

                if (!HiddenMode)
                {
                    #region Semah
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
                            scoreRequest.identityInfo.idType = idType;
                            scoreRequest.identityInfo.idNumber = CustomerID;
                            scoreRequest.demographicInfo = new DemographicInfo();
                            
                            string[] formats = { "MM-dd-yyyy", "yyyy-MM-dd", "dd/MM/yyyy", "dd-MM-yyyy","yyyy/MM/dd", "yyyy/dd/MM" }; // Potential formats
                            DateTime parsedDate;
                            string formattedDate = "";
                            if (DateTime.TryParseExact(dateOfBirth, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                            {
                                formattedDate = parsedDate.ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                formattedDate = dateOfBirth;
                            }
                            scoreRequest.demographicInfo.dateOfBirth = formattedDate;

                            scoreRequest.demographicInfo.idExpiryDate = "";
                            scoreRequest.demographicInfo.isHijriDateOfBirth = /*dtDateOfBirth.Year < 1900 ? true : */false;
                            scoreRequest.demographicInfo.isHijriIDExpiryDate = false;
                            scoreRequest.demographicInfo.firstName = firstName;
                            scoreRequest.demographicInfo.secondName = "";
                            scoreRequest.demographicInfo.familyName = familyName;
                            scoreRequest.demographicInfo.gender = gender;
                            scoreRequest.demographicInfo.nationality = MapingNationalities(nationality);
                            scoreRequest.demographicInfo.maritalStatus = maritalStatus;
                            scoreRequest.accept = true;
                            string key = GenerateRandomRefNum.GenerateKey();
                            scoreRequest.referenceNumber = key;
                            var ScoringRequest = new RestRequest(SEMAApiScoreUrl, Method.POST);
                            ScoringRequest.AddHeader("Authorization", $"Bearer {loginResponse.data.token}");

                            if ((!string.IsNullOrEmpty(firstName) && !firstName.All(c => c >= 'A' && c <= 'z')) || (!string.IsNullOrEmpty(familyName) && !familyName.All(c => c >= 'A' && c <= 'z')))
                            {
                                ScoringRequest.AddHeader("language", "ar");
                            }
                            else
                            {
                                ScoringRequest.AddHeader("language", "en");
                            }
                            ScoringRequest.AddJsonBody(scoreRequest);
                            IRestResponse ScoreRestResponse = client.Execute(ScoringRequest);
                            if (ScoreRestResponse.IsSuccessful)
                            {
                                var SuccessSemaScoreResponse = JsonConvert.DeserializeObject<ApiResponse>(ScoreRestResponse.Content);
                                if (SuccessSemaScoreResponse.IsSuccess)
                                {
                                    ScoreSource scoreSource = db.ScoreSources.FirstOrDefault(x => x.Name.ToLower() == "semah");

                                    Customer = new Customer_Rating();
                                    Customer.SourceId = scoreSource.Id;
                                    Customer.MappedValue = MapSemaScore(SuccessSemaScoreResponse.Data.Score.FirstOrDefault().score);
                                    Customer.CustIDNo = CustomerID;
                                    Customer.SourceScoreValue = SuccessSemaScoreResponse.Data.Score.FirstOrDefault().score;
                                    var Date = DateTime.UtcNow;
                                    Customer.Timestamp = Date;
                                    Customer.ValidUntill = Date.AddDays(Customer.MappedValue >= ScoringThreshold ? scoreSource.PositiveScoreValidityInDays : scoreSource.NegativeScoreValidityInDays);
                                    db.Customer_Rating.Add(Customer);
                                    db.SaveChanges();
                                    scoringResponse.Scoring = new Scoring();
                                    scoringResponse.Scoring.score = Customer.MappedValue;
                                    scoringResponse.Scoring.source = scoreSource.Name;
                                    scoringResponse.Scoring.SimaScore = Customer.SourceScoreValue;
                                }
                                else
                                {

                                    scoringResponse.responseResult.ErrorMessage = SuccessSemaScoreResponse.Message;
                                    scoringResponse.responseResult.Code = -7;
                                    scoringResponse.responseResult.IsSuccess = false;
                                    return scoringResponse;
                                }
                            }
                            else
                            {
                                if (ScoreRestResponse.StatusCode == HttpStatusCode.BadRequest)
                                {
                                    var errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(ScoreRestResponse.Content);
                                    scoringResponse.responseResult.ErrorMessage = Newtonsoft.Json.JsonConvert.SerializeObject(errorResponse.errors);
                                    scoringResponse.responseResult.Code = -3;
                                    scoringResponse.responseResult.IsSuccess = false;
                                    return scoringResponse;
                                }
                                else
                                {


                                    var errorResponse = JsonConvert.DeserializeObject<BadRequest>(ScoreRestResponse.Content);
                                    scoringResponse.responseResult.ErrorMessage = "data :" + errorResponse.data + " message: " + errorResponse.message;
                                    scoringResponse.responseResult.Code = -2;
                                    scoringResponse.responseResult.IsSuccess = false;
                                    return scoringResponse;

                                }

                            }


                        }
                        else
                        {
                            scoringResponse.responseResult.ErrorMessage = "Unsuccess Semah login";
                            scoringResponse.responseResult.Code = -4;
                            scoringResponse.responseResult.IsSuccess = false;
                            return scoringResponse;

                        }
                    }
                    else
                    {
                        scoringResponse.responseResult.ErrorMessage = restResponse.ErrorMessage + "" + restResponse.ErrorException ?? "";
                        scoringResponse.responseResult.Code = -5;
                        scoringResponse.responseResult.IsSuccess = false;
                        return scoringResponse;
                    }
                    #endregion
                }

                else
                {

                    scoringResponse.Scoring = new Scoring();
                    scoringResponse.Scoring.score = 0;
                    scoringResponse.Scoring.source = "DWH";
                    scoringResponse.Scoring.SimaScore = 0;
                    scoringResponse.responseResult.ErrorMessage = "No Score Present";
                    scoringResponse.responseResult.Code = 2000;
                    return scoringResponse;
                }


            }
            return scoringResponse;
        }
        private int MapSemaScore(int SemaScore)
        {
            var SemaScoreArr = SemaScoreSchema.Split(',');
            var result = SemaScoreArr
                         .Select(x => x.Split('_'))
                         .Select(parts => (int.Parse(parts[0]), parts[1]))
                         .ToList();
            var ranges = result
                        .Select(range =>
                        {
                            var bounds = range.Item2.Split('-').Select(int.Parse).ToArray();
                            return new { score = range.Item1, LowerBound = bounds[0], UpperBound = bounds.Length > 1 ? bounds[1] : bounds[0] };
                        }).ToList();
            var item = ranges
                .FirstOrDefault(bounds => bounds.LowerBound <= SemaScore && SemaScore <= bounds.UpperBound);

            if (item == null)
            {
                ranges = ranges.OrderByDescending(r => r.UpperBound).ToList();
                item= ranges.LastOrDefault(r => r.UpperBound > SemaScore)?? ranges.First();
            }
            return item.score;
        }
        private int MapingNationalities(int NationalityID)
        {
            using (CreditScoringEntities db = new CreditScoringEntities())
            {
                try
                {
                    var Nationalities = db.Nationalities.FirstOrDefault(x => x.Id == NationalityID);
                    var linkedValue = db.SemahNationalities.FirstOrDefault(x => x.MapingNationalitiesName.ToLower() == Nationalities.Name.ToLower())
                        ?? db.SemahNationalities.FirstOrDefault(x => x.MapingNationalitiesName.ToLower() == "other");
                    return linkedValue.ID;
                }
                catch
                {
                   return db.SemahNationalities.FirstOrDefault(x => x.MapingNationalitiesName.ToLower() == "other").ID;
                }
            }
        }
    }
}