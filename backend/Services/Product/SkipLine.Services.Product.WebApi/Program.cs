using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using SkipLine.Services.Product.Application;
using SkipLine.Services.Product.Infrastructure;
using SkipLine.Services.Product.WebApi;
using SkipLine.Services.Product.WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);



// Serilog config ayarları
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration) // appsettings.json'dan okur
    .Enrich.FromLogContext()
    .WriteTo.Console() // Konsola renklendirilmiş log basar
    .CreateLogger();

// 2. .NET host'una Serilog'u varsayılan logger olarak tanıt
builder.Host.UseSerilog();


builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddODataQueryFilter();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
    });
});


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapHealthChecks("/healthz");

app.UseExceptionHandler();

app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapProductEndpoints();
app.Run();
