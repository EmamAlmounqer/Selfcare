using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;


namespace LP.WSC.Micro.Tygo.API.V1.Controllers
{
    public class TygoController : ApiController
    {
        // GET: Tygo
        [HttpGet]
        [Route("Test")]
        public void Test()
        {
            using (WSCEntities db = new WSCEntities())
            {
               db.Booked_Numbers.FirstOrDefault().ty
            }

        }
    }
}