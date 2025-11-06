using System.Web.Http;
using WebActivatorEx;
using Swashbuckle.Application;
using Swashbuckle.Swagger;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Description;
using System;
using System.IO;

// Order = 1 ensures Tygo SwaggerConfig runs BEFORE Core's SwaggerConfig (which has no order = runs at default)
// Lower numbers execute first, allowing Tygo to register first and Core will fail silently on duplicate route
[assembly: PreApplicationStartMethod(typeof(LP.WSC.Micro.Tygo.API.V1.SwaggerConfig), "Register", Order = 1)]

namespace LP.WSC.Micro.Tygo.API.V1
{
    /// <summary>
    /// Professional Swagger configuration for Tygo API V1
    /// Provides comprehensive API documentation with interactive testing capabilities
    /// </summary>
    public class SwaggerConfig
    {
        public static void Register()
        {
            // With Order = 1, this runs BEFORE Core's SwaggerConfig
            // Register Tygo's Swagger configuration first
            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                {
                    // API Information - Tygo-specific
                    c.SingleApiVersion(GetMicroServiceVersion(), "Tygo API")
                        .Description("**[📥 Download/Export JSON](../docs/v1)**\n\n" +
                                    "Tygo marketplace API for Virgin Mobile Saudi Arabia. Manage mobile plans, reserve phone numbers, and process orders.\n\n" +
                                    "**Authentication:** All endpoints require `sc-app-key` header. `device-Id` is required except for `/api/Plans`.");

                    c.PrettyPrint();

                    // Add Tygo-specific headers only (not Core's standard headers)
                    c.OperationFilter(() => new AddTygoAuthHeadersFilter());

                    // Include XML comments
                    var xmlPath = GetXmlCommentsPath();
                    if (File.Exists(xmlPath))
                    {
                        c.IncludeXmlComments(xmlPath);
                    }

                    c.GroupActionsBy(apiDesc => apiDesc.ActionDescriptor.ControllerDescriptor.ControllerName);
                })
                .EnableSwaggerUi(c =>
                {
                    c.DocumentTitle("Tygo API V1 - Interactive Documentation");
                    c.EnableApiKeySupport("sc-app-key", "header");
                    c.DocExpansion(DocExpansion.List);
                    c.SupportedSubmitMethods("GET", "POST", "PUT", "PATCH", "DELETE");
                });
        }

        /// <summary>
        /// Gets the path to XML comments file for Swagger documentation
        /// </summary>
        private static string GetXmlCommentsPath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "Documentation.xml");
        }

        /// <summary>
        /// Gets the microservice version (always "v1" for Tygo API V1)
        /// </summary>
        private static string GetMicroServiceVersion()
        {
            return "v1";
        }

        /// <summary>
        /// Custom operation filter to add Tygo-specific authentication headers
        /// Adds sc-app-key and device-Id headers to all operations
        /// </summary>
        private class AddTygoAuthHeadersFilter : IOperationFilter
        {
            public void Apply(Operation operation, SchemaRegistry schemaRegistry, ApiDescription apiDescription)
            {
                if (operation.parameters == null)
                    operation.parameters = new List<Parameter>();

                // Check if this is the GetPlans endpoint (device-Id is optional)
                bool isGetPlansEndpoint = apiDescription.RelativePath.Contains("/Plans") ||
                                         apiDescription.ActionDescriptor.ActionName == "GetPlans";

                // Add sc-app-key header (required for all endpoints)
                if (!operation.parameters.Any(p => p.name == "sc-app-key"))
                {
                    operation.parameters.Add(new Parameter
                    {
                        name = "sc-app-key",
                        @in = "header",
                        type = "string",
                        required = true,
                        description = "API authentication key provided by APIGEE. Required for all Tygo API endpoints."
                    });
                }

                // Add device-Id header (required except for Plans endpoint)
                if (!operation.parameters.Any(p => p.name == "device-Id"))
                {
                    operation.parameters.Add(new Parameter
                    {
                        name = "device-Id",
                        @in = "header",
                        type = "string",
                        required = !isGetPlansEndpoint,
                        description = isGetPlansEndpoint
                            ? "Device identifier. Optional for Plans endpoint."
                            : "Device identifier. Required for all endpoints except Plans."
                    });
                }
            }
        }
    }
}

