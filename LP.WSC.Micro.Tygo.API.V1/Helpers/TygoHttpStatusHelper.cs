using System.Net;

namespace LP.WSC.Micro.Tygo.API.V1.Helpers
{
    public static class TygoHttpStatusHelper
    {
        public static HttpStatusCode GetStatusForError(int apiStatusCode, int? responseCode)
        {
            if (apiStatusCode != 0)
            {
                if (apiStatusCode == 400) return HttpStatusCode.BadRequest;
                if (apiStatusCode == 404) return HttpStatusCode.NotFound;
                if (apiStatusCode == 401) return HttpStatusCode.Unauthorized;
                if (apiStatusCode >= 400 && apiStatusCode < 600)
                    return (HttpStatusCode)apiStatusCode;
                return HttpStatusCode.InternalServerError;
            }
            if (responseCode == -29) return HttpStatusCode.InternalServerError; // LpGeneralerror
            if (responseCode == -52) return HttpStatusCode.NotFound;           // LpNoDataFound
            return HttpStatusCode.InternalServerError;
        }
    }
}
