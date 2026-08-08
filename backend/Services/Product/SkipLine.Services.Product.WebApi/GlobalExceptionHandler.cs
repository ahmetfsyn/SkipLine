using System.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SkipLine.Services.Product.Domain;

// Domain katmanındaki custom exception'ların bulunduğu namespace
using SkipLine.Services.Product.Domain.Exceptions;

namespace SkipLine.Services.Product.WebApi;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger, // ✅ Generic ILogger<T> olarak düzeltildi
    IHostEnvironment env
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        logger.LogError(
            exception,
            "İstek işlenirken bir hata oluştu! TraceId: {TraceId} | Path: {Path} | Hata: {Message}",
            traceId,
            httpContext.Request.Path,
            exception.Message);

        var (statusCode, title, detail, errors) = MapException(exception, env);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = traceId;

        if (errors is not null)
        {
            problemDetails.Extensions["errors"] = errors;
        }

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string Detail, object? Errors) MapException(Exception exception, IHostEnvironment env)
    {
        return exception switch
        {
            // 🎯 1. Özel Domain Exception'ları (Örnek: DuplicateProductNameException)
            DuplicateProductNameException ex => (
                StatusCodes.Status409Conflict,
                "Çakışma Hatası",
                ex.Message,
                null
            ),

            // 🎯 2. Eğer tüm Domain Exception'ların tek bir 'DomainException' sınıfından türiyorsa:
            DomainException ex => (
                StatusCodes.Status400BadRequest,
                "Domain Kural İhlali",
                ex.Message,
                null
            ),

            // 3. FluentValidation Hataları (400 Bad Request)
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                "Doğrulama Hatası",
                "Gönderilen veriler doğrulama kurallarına uymuyor.",
                validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    )
            ),

            // 4. Kaynak Bulunamadı Hataları (404 Not Found)
            KeyNotFoundException ex => (
                StatusCodes.Status404NotFound,
                "Kaynak Bulunamadı",
                ex.Message,
                null
            ),

            // 5. Geçersiz Argüman Hataları (400 Bad Request)
            ArgumentException ex => (
                StatusCodes.Status400BadRequest,
                "Geçersiz Parametre",
                ex.Message,
                null
            ),

            // 6. Yakalanmayan Beklenmeyen Sistem Hataları (500 Internal Server Error)
            _ => (
                StatusCodes.Status500InternalServerError,
                "Sunucu Hatası",
                env.IsDevelopment() ? exception.ToString() : "İşleminiz sırasında beklenmeyen bir sunucu hatası oluştu.",
                null
            )
        };
    }
}