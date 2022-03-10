using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace LP.WSC.Documentation.Results
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class ChallengeResult : IHttpActionResult
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public ChallengeResult(string loginProvider, ApiController controller)
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
        {
            LoginProvider = loginProvider;
            Request = controller.Request;
        }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public string LoginProvider { get; set; }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public HttpRequestMessage Request { get; set; }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
        {
            Request.GetOwinContext().Authentication.Challenge(LoginProvider);

            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
            response.RequestMessage = Request;
            return Task.FromResult(response);
        }
    }
}
