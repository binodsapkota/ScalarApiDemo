using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add API versioning services
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true; // Reports the supported API versions in the HTTP response header
}).AddMvc().AddApiExplorer(options =>
{
    // Add the versioned API Explorer service to the container.
    // This will generate a separate OpenAPI document for each API version.
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
// Retrieve the API version description provider
var apiVersionDescriptionProvider = builder.Services.BuildServiceProvider().GetRequiredService<IApiVersionDescriptionProvider>();

// Add multiple OpenAPI documents based on the API versions found by the API Explorer
foreach (var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
{
    builder.Services.AddOpenApi(description.GroupName, options =>
    {
        // Use a document transformer to set the Info property
        options.AddDocumentTransformer((document, context, cancellationToken) =>
        {
            document.Info = new OpenApiInfo
            {
                Title = "Versioned Products API",
                Version = description.ApiVersion.ToString()
            };
            return Task.CompletedTask;
        });

        // Use a ShouldInclude filter to correctly group endpoints by version
        // The ShouldInclude predicate determines which API descriptions belong in which document
        options.ShouldInclude = (apiDescription) =>
        {
            // For each API description, check if it belongs to one of the version groups
            return apiVersionDescriptionProvider.ApiVersionDescriptions.Any(d => d.GroupName == apiDescription.GroupName);
        };
    });
}
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Expose the OpenAPI document endpoint
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();