using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.EvaluateCustomer;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using Vertica.Data.VerticaClient;

namespace LP.WSC.Micro.EvaluateCustomer.API
{
    public class EvaluateCustomerOperation : OperationBase
    {
        private string _SEMAApibaseAddress = System.Configuration.ConfigurationManager.AppSettings["SEMAApiUrl"];
        private string _userName = System.Configuration.ConfigurationManager.AppSettings["SEMAApiUserName"];
        private string _password = System.Configuration.ConfigurationManager.AppSettings["SEMAApiPassword"];
        private int ScoringThreshold = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ScoringThreshold"]);
        public ScoringResponse Scoring(string CustomerID)
        {
            var scoringResponse = new ScoringResponse();
            var count = 0;
            if (count>0 && count >= ScoringThreshold)
            {

            }
            else
            {
                VerticaConnection DWHConnection = new VerticaConnection();
                DWHConnection.ConnectionString = ConfigurationManager.AppSettings["DWH_ConnectionString"];

                DWHConnection.Open();

                VerticaCommand command = DWHConnection.CreateCommand();

                command.CommandText = "SELECT top 10 * FROM DWH";
                //command.Parameters.Add(new VerticaParameter("CustomerID", VerticaType.VarChar));
                //command.Parameters["CustomerID"].Value = CustomerID;
                VerticaDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        //accountStatementData.EndingBalance = decimal.Parse(reader[2].ToString());
                    }
                }

                reader.Close();

                DWHConnection.Close();

                reader.Close();

                DWHConnection.Close();
                RestClient client = new RestClient(_SEMAApibaseAddress);
                client.Authenticator = new HttpBasicAuthenticator(_userName, _password);
                RestRequest request = new RestRequest("", Method.GET);
                request.AddObject(CustomerID);
                IRestResponse ScoringResponse = client.Execute(request);

                if (ScoringResponse.IsSuccessful)
                {
                    scoringResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<ScoringResponse>(ScoringResponse.Content);
                }
                else
                {
                    scoringResponse = new ScoringResponse();
                }
            }
            return scoringResponse;
        }
    }
}