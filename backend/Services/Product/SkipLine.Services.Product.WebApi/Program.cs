using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using SkipLine.Services.Product.Application;
using SkipLine.Services.Product.Infrastructure;
using SkipLine.Services.Product.WebApi;
using SkipLine.Services.Product.WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// 1. Serilog Konfigürasyonu
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// 2. Servis Kayıtları (DI)
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);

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

builder.Services.AddOpenApi();

var app = builder.Build();

// 3. HTTP Request Pipeline (Sıralama Önemlidir)

// Tüm pipeline'daki hataları yakalamak için EN ÜSTTE olmalı
app.UseExceptionHandler();

// Istek kayıtlarını düzgün loglamak için
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 🌟 EKLENDİ: Rate Limiter Middleware
app.UseRateLimiter();

// Health check uç noktası
app.MapHealthChecks("/healthz");

// Minimal API Endpoint'leri
app.MapProductEndpoints();

app.Run();