using Swashbuckle.Swagger;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Description;

namespace LP.WSC.Core.General
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class APIResponseAttribute : SwaggerResponseAttribute
    {
        //public APIResponseAttribute(HttpStatusCode statusCode) : base(statusCode) { }
        //public APIResponseAttribute(int statusCode) : base(statusCode) { }
        //public APIResponseAttribute(HttpStatusCode statusCode, string description = null, Type type = null) : base(statusCode, description, type) { }
        public APIResponseAttribute(int statusCode, string description = null, Type type = null) : base(statusCode, description, type) { }
    }
    public class AddRequiredHeaderParameter : IOperationFilter
    {
        public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
        {
            if (operation.parameters == null)
                operation.parameters = new List<Parameter>();

            operation.parameters.Add(new Parameter
            {
                name = "Userip",
                @in = "header",
                type = "string",
                required = true
            });
            operation.parameters.Add(new Parameter
            {
                name = "Sessionid",
                @in = "header",
                type = "string",
                required = true
            });
            operation.parameters.Add(new Parameter
            {
                name = "Channelid",
                @in = "header",
                type = "string",
                required = true
            });
            operation.parameters.Add(new Parameter
            {
                name = "Virgin-Device-Id",
                @in = "header",
                type = "string",
                required = true
            });
            operation.parameters.Add(new Parameter
            {
                name = "Loginid",
                @in = "header",
                type = "string",
                required = true
            });
            operation.parameters.Add(new Parameter
            {
                name = "Sectokn",
                @in = "header",
                type = "string",
                required = true
            });

            operation.parameters.Add(new Parameter
            {
                name = "If-Modified-Since",
                @in = "header",
                type = "string",
                required = false
            });

            operation.parameters.Add(new Parameter
            {
                name = "Virgin-Is-Push-Notification-Blocked-By-User",
                @in = "header",
                type = "string",
                required = false
            });

            operation.parameters.Add(new Parameter
            {
                name = "Virgin-Brand",
                @in = "header",
                type = "string",
                required = false
            });

            operation.parameters.Add(new Parameter
            {
                name = "ProductCode",
                @in = "header",
                type = "string",
                required = false
            });

            operation.parameters.Add(new Parameter
            {
                name = "Virgin-Process",
                @in = "header",
                type = "string",
                required = false
            });

            if (operation.operationId== "GetUsageHistory_DownloadUsageSummary")
            {
               
               
                operation.produces.Clear();
                operation.produces.Add("application/octet-stream");
            }

          
            

        }
    }
    public class BaseSwaggerConfig : AddRequiredHeaderParameter
    {
        private static char[] urlSeperators = { '\\' };
        protected static string GetXmlCommentsPath()
        {
            return $@"{AppDomain.CurrentDomain.BaseDirectory}\bin\Documentation.xml";
        }
        protected static string GetMicroServiceName()
        {
            return AppDomain.CurrentDomain.BaseDirectory.Split(urlSeperators, StringSplitOptions.RemoveEmptyEntries).Last();
        }
        protected static string GetMicroServiceVersion()
        {
            return "v1";
        }
    }

}
