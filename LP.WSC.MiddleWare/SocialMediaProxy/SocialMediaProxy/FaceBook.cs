using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using ASPSnippets.FaceBookAPI;
//using System.Web.Script.Serialization;
//using Microsoft.AspNet.Identity;
//using System.Configuration;
//using System.Net.Http;
//using System.Net.Http.Headers;
using Facebook;

namespace SocialMediaProxy
{
    public static class FaceBook
    {


        public static UserSocialProfile GetFaceBookUserData(string Token, string AppID, string SecretID, string fieldsParam = "email,name,id,gender,last_name,first_name")
        {
            try {
                var fb = new FacebookClient(Token);

                dynamic result = fb.Get("/me?fields=" + fieldsParam);

                UserSocialProfile profile = (new UserSocialProfile
                {
                    email = result.email,
                    userId = result.id,
                    name = result.name,
                    username = "",
                    firstName = result.first_name,
                    lastName = result.last_name,
                    imagePath = string.Format("https://graph.facebook.com/{0}/picture?width=500&height=500", result.id)
                });
                return profile;

            }
            catch(Exception)
            {
                return null;
            }
        }


    }

}