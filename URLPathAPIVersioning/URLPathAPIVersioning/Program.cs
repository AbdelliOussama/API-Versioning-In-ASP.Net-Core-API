
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace URLPathAPIVersioning
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            // Add API Versioning
            builder.Services.AddApiVersioning(options =>
            {
                // Specify the default API version
                // Default version: 1.0
                options.DefaultApiVersion = new ApiVersion(1, 0);
                // If the client does not specify a version, use the default version
                options.AssumeDefaultVersionWhenUnspecified = true;
                // Optional: to include API versions in the response headers
                options.ReportApiVersions = true;
                // Read version info from URL segment
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            });
            // Add Swagger generation
            builder.Services.AddSwaggerGen(options =>
            {
                // Defines two Swagger documents, one for API version 1.0 and another for version 2.0.
                // Each document includes metadata like the title and version.
                // These documents will be accessible in Swagger UI,
                // allowing users to view and interact with the different versions of the API
                // Define a Swagger document for API version 1.0
                options.SwaggerDoc("1.0", new OpenApiInfo { Title = "My API", Version = "1.0" });
                // Define a Swagger document for API version 2.0
                options.SwaggerDoc("2.0", new OpenApiInfo { Title = "My API", Version = "2.0" });
                // Resolving Conflicts
                // This resolves conflicts when multiple actions match the same route and HTTP method
                // by selecting the first action encountered
                options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                // Doc Inclusion Predicate
                // Define a predicate function to determine which API Endpoints should be included
                // in the Swagger documentation based on the version
                options.DocInclusionPredicate((version, apiDesc) =>
                {
                    // Attempt to get the MethodInfo for the API Endpoint
                    if (!apiDesc.TryGetMethodInfo(out MethodInfo method))
                        return false; //If the MethodInfo for the API description cannot be retrieved, the endpoint is excluded.
                    // Extracts the versions specified by [ApiVersion] attributes at the method level.
                    // Ensures that method-level versioning is considered when deciding which endpoints to include in the Swagger documentation
                    var methodVersions = method.GetCustomAttributes(true)
                        .OfType<ApiVersionAttribute>()
                        .SelectMany(attr => attr.Versions);
                    // Extracts the versions specified by [ApiVersion] attributes at the controller level.
                    // Ensures that controller-level versioning is considered, allowing for endpoints that might be versioned at the controller level.
                    var controllerVersions = method.DeclaringType?
                        .GetCustomAttributes(true)
                        .OfType<ApiVersionAttribute>()
                        .SelectMany(attr => attr.Versions);
                    // Combining Versions
                    // Combines the versions extracted from both the method and controller levels to create a unified set of versions.
                    // Ensures that all relevant versions are considered, avoiding duplication by using Distinct()
                    var allVersions = methodVersions.Union(controllerVersions).Distinct();
                    // Checks if any of the combined versions match the version specified in the Swagger document
                    // This determines if the API Endpoint should be included in the current Swagger document based on the version.
                    return allVersions.Any(v => v.ToString() == version);
                });
            });
            var app = builder.Build();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // Enable middleware to serve generated Swagger as a JSON endpoint
                app.UseSwagger();
                // Enable middleware to serve Swagger UI
                app.UseSwaggerUI(options =>
                {
                    // Define the Swagger endpoints for each version
                    options.SwaggerEndpoint("/swagger/1.0/swagger.json", "My API V1");
                    options.SwaggerEndpoint("/swagger/2.0/swagger.json", "My API V2");
                });
            }
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
