using System;
using System.Collections.Generic;
using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using ASPSnippets.GoogleAPI;
using System.Web.Script.Serialization;
//using System.Configuration;
using System.IdentityModel.Tokens;
using System.Security.Cryptography.X509Certificates;
using System.IdentityModel.Selectors;
using System.Security.Claims;
//using Microsoft.IdentityModel.Claims;

namespace SocialMediaProxy
{
    public static class Google
    {
        public static bool IsReusable { get { return false; } }
        //static public string CLIENT_ID = "19428034160-pfsqqjkfk5uld4no5rvbr10e1rsmhc09.apps.googleusercontent.com";

        // Values returned in the response

        public static UserSocialProfile GetGoogleUserInfo(string Token, string AppID, string SecretID)
        {
            //You should add the below configurations
            //  <add key="GoogleClientID" value="" />
            //  <add key="GoogleSecretID" value="" />
            GoogleConnect.ClientId = AppID;// "19428034160-pfsqqjkfk5uld4no5rvbr10e1rsmhc09.apps.googleusercontent.com";// ConfigurationManager.AppSettings["GoogleClientID"];
            GoogleConnect.ClientSecret = SecretID;// "zDX12awnP1fRXxzwr3kpe-Ot";//ConfigurationManager.AppSettings["GoogleSecretID"];
            string json = GoogleConnect.Fetch("me", Token);

            GoogleProfile profile = new JavaScriptSerializer().Deserialize<GoogleProfile>(json);
            UserSocialProfile Userprofile = (new UserSocialProfile
            {
                email = profile.Emails.Count > 0 ? profile.Emails[0].Value : string.Empty,
                userId = profile.Id,
                name = profile.DisplayName,
                username = profile.DisplayName,
                firstName = profile.givenName,
                lastName = profile.familyName,
                imagePath = profile.Image.Url
            });
            return Userprofile;
        }

        public static UserSocialProfile GetGoogleUserInfo(string TokenID, string clientID)
        {
            try
            {
                string CLIENT_ID = clientID;
                access_token_status ats = new access_token_status();
                id_token_status its = new id_token_status();


                JwtSecurityToken token = new JwtSecurityToken(TokenID);
                JwtSecurityTokenHandler jsth = new JwtSecurityTokenHandler();

                Certificate CertificateObj = new Certificate();
                Byte[][] certBytes = CertificateObj.getCertBytes();
                Dictionary<String, X509Certificate2> certificates = new Dictionary<String, X509Certificate2>();

                for (int i = 0; i < certBytes.Length; i++)
                {
                    X509Certificate2 certificate = new X509Certificate2(certBytes[i]);
                    certificates.Add(certificate.Thumbprint, certificate);
                }
                {
                    // Set up token validation
                    TokenValidationParameters tvp = new TokenValidationParameters()
                    {
                        ValidateActor = false, // check the profile ID

                        ValidateAudience = (CLIENT_ID != "YOUR_VALID_CLIENT_ID"), // check the client ID
                        ValidAudience = CLIENT_ID,

                        ValidateIssuer = true, // check token came from Google
                        ValidIssuers = new List<string> { "accounts.google.com", "https://accounts.google.com" },

                        ValidateIssuerSigningKey = true,
                        RequireSignedTokens = true,
                        CertificateValidator = X509CertificateValidator.None,
                        IssuerSigningKeyResolver = (s, securityToken, identifier, parameters) =>
                        {
                            return identifier.Select(x =>
                            {
                                // TODO: Consider returning null here if you have case sensitive JWTs.
                                /*if (!certificates.ContainsKey(x.Id))
                                {
                                    return new X509SecurityKey(certificates[x.Id]);
                                }*/
                                if (certificates.ContainsKey(x.Id.ToUpper()))
                                {
                                    return new X509SecurityKey(certificates[x.Id.ToUpper()]);
                                }
                                return null;
                            }).First(x => x != null);
                        },
                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        ClockSkew = TimeSpan.FromHours(13)
                    };

                    try
                    {
                        // Validate using the provider
                        SecurityToken validatedToken;
                        ClaimsPrincipal cp = jsth.ValidateToken(TokenID, tvp, out validatedToken);
                        if (cp != null)
                        {
                            its.valid = true;
                            its.message = "Valid ID Token.";
                        }
                    }
                    catch (Exception e)
                    {
                        // Multiple certificates are tested.
                        if (its.valid != true)
                        {
                            its.message = "Invalid ID Token.";
                        }
                        if (e.Message.IndexOf("The token is expired") > 0)
                        {
                            // TODO: Check current time in the exception for clock skew.
                        }
                    }
                }
                if (!its.valid)
                    return null;
                Claim[] claims = token.Claims.ToArray<Claim>();
                UserSocialProfile profile = new UserSocialProfile();
                for (int i = 0; i < claims.Length; i++)
                {
                    if (claims[i].Type.Equals("sub"))
                    {
                        profile.userId = claims[i].Value;
                    }
                    else if (claims[i].Type.Equals("email"))
                    {
                        profile.email = claims[i].Value;
                    }
                    else if (claims[i].Type.Equals("given_name"))
                    {
                        profile.firstName = claims[i].Value;
                    }
                    else if (claims[i].Type.Equals("family_name"))
                    {
                        profile.lastName = claims[i].Value;
                    }
                    else if (claims[i].Type.Equals("picture"))
                    {
                        profile.imagePath = claims[i].Value;
                    }
                    else if (claims[i].Type.Equals("name"))
                    {
                        profile.name = claims[i].Value;
                    }
                }
                return profile;
            }

            catch (Exception ex )
            {
                //  if (ex.Message.Contains("Unable to decode"))
                return null;
            }

        }



        internal class id_token_status
        {
            public Boolean valid = false;
            public String gplus_id = null;
            public String message = "";
        }

        /// <summary>
        /// Stores the result data for the access token verification.
        /// </summary>
        internal class access_token_status
        {
            public Boolean valid = false;
            public String gplus_id = null;
            public String message = "";
        }

        /// <summary>
        /// Stores the result data for both token status responses.
        /// </summary>
        internal class token_status_wrapper
        {
            public id_token_status id_token_status = null;
            public access_token_status access_token_status = null;
        }
        internal class GoogleProfile
        {
            public string Id { get; set; }
            public string DisplayName { get; set; }
            public Image Image { get; set; }
            public List<Email> Emails { get; set; }
            public string Gender { get; set; }
            public string ObjectType { get; set; }

            public string familyName { set; get; }
            public string givenName { set; get; }


        }

        internal class Email
        {
            public string Value { get; set; }
            public string Type { get; set; }
        }

        internal class Image
        {
            public string Url { get; set; }
        }

    }
}