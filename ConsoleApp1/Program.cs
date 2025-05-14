using LP.WSC.DataAccess;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        public class CreditCardRegistration
        {
            public int ID { get; set; }
            public string ALIAS { get; set; }
        }
            
            
        static async Task Main(string[] args)
        {

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            // Define the file path on the Desktop
            string filePath = Path.Combine(desktopPath, "output.txt");
            Console.WriteLine($"log path: {filePath}.");
            Console.WriteLine("Enter the threshold value for ID:");
            if (int.TryParse(Console.ReadLine(), out int threshold))
            {
                using (var db = new PaymentEntities())
            {
                var query = "select ID,ALIAS from CreditCardRegistration_Backup_20240206";
                var creditCardRegistration = db.Database.SqlQuery<CreditCardRegistration>(query).ToList().Where(x=>x.ID> threshold).ToList();
                var totalRecords = creditCardRegistration.Count();

                //await CallApi(creditCardRegistration.FirstOrDefault(x=>x.ID== 36131).ID, creditCardRegistration.FirstOrDefault(x => x.ID == 36131).ALIAS);
                Console.WriteLine($"Total records: {totalRecords}.");
                var semaphore = new SemaphoreSlim(8); 
                var tasks = creditCardRegistration.Select(async (record, index) =>
                {
                    await semaphore.WaitAsync();  // Wait until there's space to run
                    try
                    {
                        var startTime = DateTime.Now.ToString("HH:mm:ss:fff");
                        Console.WriteLine($"Processing transaction number: {record.ID}, start: {startTime}, counter: {index + 1}");

                        // Call the API
                        //await Task.Run(() => CallApi(record.ID, record.ALIAS));
                        await CallApi(record.ID, record.ALIAS);
                    }
                    finally
                    {
                        semaphore.Release();  // Release the semaphore to allow another task to run
                    }
                });

                // Wait for all tasks to complete
                await Task.WhenAll(tasks);
                Logger.Shutdown();
                Console.WriteLine("Processing complete.");

            }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
        static async Task CallApi(int id, string tokenName)
        {
            // Get the path to the user's Desktop
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            // Define the file path on the Desktop
            string filePath = Path.Combine(desktopPath, "output.txt");
            //string filePath = "C:\\Users\\pam_lp_3\\source\\repos\\Selfcare\\ConsoleApp1\\output.txt";
            string url = "https://paymentservices.payfort.com/FortAPI/paymentApi";

            var jsonPayload = new UpdateTokenRequest
            {
                service_command = "UPDATE_TOKEN",
                access_code = "syawwhPoHmjazLQAOun1",
                merchant_identifier = "iSInTpkf",
                merchant_reference = GetNewShortGuid(),
                language = "en",
                token_name = tokenName,
                token_status = "INACTIVE"
            };
            jsonPayload.signature = sha256_hash(GetSignature(jsonPayload.access_code, jsonPayload.language, jsonPayload.merchant_identifier, jsonPayload.merchant_reference, jsonPayload.service_command, jsonPayload.token_name, jsonPayload.token_status));
            try
            {
                var postedData = JsonConvert.SerializeObject(jsonPayload, Newtonsoft.Json.Formatting.None, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                });
                using (HttpClient client = new HttpClient())
                {
                    //client.DefaultRequestHeaders.Add("Content-type", "application/json");
                    //client.DefaultRequestHeaders.Add("Accept", "application/json");

                    // Set security protocols
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                    ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

                    try
                    {
                        var content = new StringContent(postedData, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync(url, content);

                        response.EnsureSuccessStatusCode(); // Throws if the HTTP response is unsuccessful

                        string responseBody = await response.Content.ReadAsStringAsync();

                        var textToLog = $"TransactionID: {id}" + Environment.NewLine;
                        textToLog += $"Request: {postedData}" + Environment.NewLine;
                        textToLog += $"Response: {responseBody}" + Environment.NewLine;
                        textToLog += "------------------------------------------" + Environment.NewLine;

                        // Write to file asynchronously
                        //File.AppendAllText(filePath, textToLog);

                        Logger.Log(textToLog);
                        Console.WriteLine($"TransactionID {id} Success, date End {DateTime.Now:HH:mm:ss:fff}");
                    }
                    catch (Exception exp)
                    {
                        var textToLog = $"Failed for TransactionID: {id}" + Environment.NewLine;
                        textToLog += $"Request: {postedData}" + Environment.NewLine;
                        textToLog += $"Exception: {exp.Message} || {exp.InnerException?.Message}" + Environment.NewLine;
                        textToLog += "------------------------------------------" + Environment.NewLine;

                        //File.AppendAllText(filePath, textToLog);
                        Logger.Log(textToLog);

                        Console.WriteLine($"TransactionID {id} failed: {exp.Message}");
                    }
                }
                //var PostedData = "";
                //using (WebClient webClient = new WebClient())
                //{
                //    try
                //    {
                //        webClient.Headers["Content-type"] = "application/json";
                //        webClient.Headers["Accept"] = "application/json";
                //        webClient.Encoding = Encoding.UTF8;

                //        ServicePointManager.Expect100Continue = true;
                //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;



                //        ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
                //         PostedData = JsonConvert.SerializeObject(jsonPayload,
                //         Newtonsoft.Json.Formatting.None, new JsonSerializerSettings
                //         {
                //             NullValueHandling = NullValueHandling.Ignore,
                //         });
                //        var response = webClient.UploadString(url, "POST", PostedData);
                //        var texttolog = $"TransactionID: {id}" + Environment.NewLine;
                //        texttolog+=("request: " +PostedData + Environment.NewLine);
                //        texttolog += ("response: " + response + Environment.NewLine);
                //        texttolog += ("------------------------------------------" + Environment.NewLine);
                //        File.AppendAllText(filePath,texttolog + Environment.NewLine);
                //        //LogToExcel(id, tokenName, PostedData, response, batchid);
                //        Console.WriteLine("TransactionID " + id + $" Success, date End{DateTime.Now.ToString("HH:mm:ss:fff")}");
                //        //File.AppendAllText(filePath, $"success for {tokenName} TransactionID: {id}" + Environment.NewLine);
                //    }
                //    catch (Exception exp)
                //    {
                //        var texttolog = $"faild for TransactionID: {id}" + Environment.NewLine;
                //        texttolog += ("request: " + PostedData + Environment.NewLine);
                //        texttolog += (" exp:" + exp.Message + " || " + exp.InnerException?.Message);
                //        texttolog += ("------------------------------------------" + Environment.NewLine);
                //        File.AppendAllText(filePath, $"faild for {tokenName} TransactionID: {id}" + Environment.NewLine);
                //        //LogToExcel(id, tokenName, PostedData, "exp:" + exp.Message + " || " + exp.InnerException?.Message, batchid);
                //        //File.AppendAllText(filePath, "TransactionID=" + id + "exp:" + exp.Message + " || " + exp.InnerException.Message + Environment.NewLine);
                //        //Console.WriteLine("TransactionID=" + id + " exp:" + exp.Message + " || " + exp.InnerException.Message);
                //    }

                //}

            }
            catch (Exception ex)
            {
                //File.AppendAllText(filePath, "TransactionID=" + id + $" Error: {ex.Message}" + Environment.NewLine);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        static void LogToExcel(int transactionId, string cardAlias,string request,string response,int batchid)
        {
            Console.WriteLine($"excel datestart{DateTime.Now.ToString("HH: mm:ss: fff")}");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string filePath= "C:\\Users\\pam_lp_3\\source\\repos\\Selfcare\\ConsoleApp1\\ProcessedTransactions.xlsx";
            FileInfo file = new FileInfo(filePath);

            using (var package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault(x=>x.Name==$"Processed Transactions_{batchid}") ??
                                           package.Workbook.Worksheets.Add($"Processed Transactions_{batchid}");

                // Check if headers are already written
                if (worksheet.Dimension == null)
                {
                    worksheet.Cells[1, 1].Value = "Transaction ID";
                    worksheet.Cells[1, 2].Value = "Card Alias";
                    worksheet.Cells[1, 3].Value = "request";
                    worksheet.Cells[1, 4].Value = "response";
                }

                int nextRow = worksheet.Dimension?.Rows + 1 ?? 2;

                worksheet.Cells[nextRow, 1].Value = transactionId;
                worksheet.Cells[nextRow, 2].Value = cardAlias;
                worksheet.Cells[nextRow, 3].Value = request;
                worksheet.Cells[nextRow, 4].Value = response;

                package.Save();
            }
            Console.WriteLine($"excel dateEnd{DateTime.Now.ToString("HH: mm:ss: fff")}");
        }
        public static String sha256_hash(String value)
        {
            StringBuilder Sb = new StringBuilder();

            using (SHA256 hash = SHA256Managed.Create())
            {
                Encoding enc = Encoding.UTF8;
                Byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (Byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();

        }
        protected static string GetNewShortGuid()
        {
            string Millisecond = DateTime.Now.Millisecond.ToString();//max length : 4
            string Second = DateTime.Now.Second.ToString();//2
            string Minute = DateTime.Now.Minute.ToString();//2
            string Hour = DateTime.Now.Hour.ToString();//2
            string Day = DateTime.Now.Day.ToString();//2
            string Month = DateTime.Now.Month.ToString();//2
            string Year = DateTime.Now.Year.ToString();//4
            string guid = string.Format("{0}{1}{2}{3}{4}{5}{6}", Month, Minute, Second, Hour, Day, Millisecond, Year);
            string subGuid = Guid.NewGuid().ToString().Substring(0, 30 - guid.Length);
            return guid.ToString() + subGuid;
        }
        public class UpdateTokenRequest
        {
            public string access_code { get; set; }

            public string merchant_reference { get; set; }

            public string language { get; set; }

            public string merchant_identifier { get; set; }

            public string service_command { get; set; }

            public string token_name { get; set; }

            public string token_status { get; set; }

            public string signature { get; set; }

           

            public string ToJson()
            {
                return JsonConvert.SerializeObject(this,Newtonsoft.Json.Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore});
            }
        }
        public static string GetSignature(string access_code, string language, string merchant_identifier, string merchant_reference, string service_command, string token_name, string token_status)
        {

            string d = string.Format("{0}access_code={1}language={2}merchant_identifier={3}merchant_reference={4}service_command={5}token_name={6}token_status={7}{0}"
                               , "Mysecretsig1875!?", access_code, language, merchant_identifier, merchant_reference, service_command, token_name, token_status);
            return d;

        }
    }
}
