using ImageReaderApi.Configurations;
using Microsoft.OpenApi.Models;
using ImageReaderApi.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add CORS policy for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()    // ✅ For development only
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ✅ Swagger configuration
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Image Reader API",
        Version = "v1",
        Description = "Extracts text from uploaded images using Azure Computer Vision."
    });

    options.AddServer(new OpenApiServer
    {
        Url = "https://localhost:5062"
    });
});

// ✅ Bind AzureVision settings
builder.Services.Configure<AzureVisionSettings>(
    builder.Configuration.GetSection("AzureVision"));

// ✅ Register OCR service
builder.Services.AddScoped<IImageAnalysisService, ImageAnalysisService>();

var app = builder.Build();

// ✅ Enable CORS before routing
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Image Reader API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();