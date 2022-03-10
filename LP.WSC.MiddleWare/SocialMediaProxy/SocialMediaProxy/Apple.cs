using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
//using ASPSnippets.GoogleAPI;
using System.Web.Script.Serialization;
using System.Configuration;
using System.IdentityModel.Tokens;
//using System.Security.Cryptography.X509Certificates;
//using System.IdentityModel.Selectors;
//using System.Security.Claims;
using System.Security.Cryptography;
using System.Collections.Specialized;
//using Jose;
//using Microsoft.IdentityModel.Claims;

namespace SocialMediaProxy
{
    public static class Apple
    {
        public static bool IsReusable { get { return false; } }
        //static public string CLIENT_ID = "19428034160-pfsqqjkfk5uld4no5rvbr10e1rsmhc09.apps.googleusercontent.com";

        // Values returned in the response

        public static UserSocialProfile GetUserInfo(string TokenID, string applicationid, string PrivateKey)
        {
            try
            {
                var jwt = GetAccessToken(applicationid, PrivateKey);

                var client = new System.Net.WebClient();
                client.Encoding = Encoding.UTF8;
                var uri = "https://appleid.apple.com/auth/token";
                var content = new NameValueCollection();

                content["client_id"] = applicationid;
                content["client_secret"] = jwt;
                content["code"] = TokenID;
                content["grant_type"] = "authorization_code";

                string response = null;

                response = Encoding.UTF8.GetString(client.UploadValues(uri, "POST", content));

                JavaScriptSerializer ser = new JavaScriptSerializer();
                var result = ser.Deserialize<dynamic>(response);

                var stream = result["id_token"];
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(stream);
                var tokenS = handler.ReadToken(result["id_token"]) as JwtSecurityToken;

                UserSocialProfile profile = new UserSocialProfile();
                profile.userId = tokenS.Claims.FirstOrDefault(claim => claim.Type == "sub")?.Value;
                profile.email = tokenS.Claims.FirstOrDefault(claim => claim.Type == "email")?.Value;

                return profile;
            }

            catch (Exception ex)
            {
                return null;
            }

        }

        public static string GetAccessToken(string applicationid, string PrivateKey)
        {

            var headers = new Dictionary<string, object>()
            {
                { "kid", ConfigurationManager.AppSettings["Apple_kid"] ??  "53QZA35UJB"  }
                //{ "algorithm", tenant.key_algorithm }
            };

            var times = GetExpiryAndIssueDate();
            var claimset = new
            {
                sub = applicationid,
                nbf = times[0],
                exp = times[1],
                iat = times[0],
                iss = ConfigurationManager.AppSettings["Apple_iss"] ?? "HPRWCRK38J",
                aud = "https://appleid.apple.com"

            };

            var key = CngKey.Import(Convert.FromBase64String(PrivateKey),
                        CngKeyBlobFormat.Pkcs8PrivateBlob);

            return Jose.JWT.Encode(claimset, key, Jose.JwsAlgorithm.ES256, extraHeaders: headers);//headerEncoded + "." + claimsetEncoded + "." + signatureEncoded;


        }

        private static int[] GetExpiryAndIssueDate()
        {
            var utc0 = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            var issueTime = DateTime.UtcNow;

            var iat = (int)issueTime.Subtract(utc0).TotalSeconds;
            var exp = (int)issueTime.AddMinutes(5).Subtract(utc0).TotalSeconds;

            return new[] { iat, exp };
        }

    }
}