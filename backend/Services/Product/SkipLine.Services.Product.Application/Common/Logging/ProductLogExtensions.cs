
using Microsoft.Extensions.Logging;

namespace SkipLine.Services.Product.Application.Common.Logging
{
    public static partial class ProductLogExtensions
    {
        [LoggerMessage(
            Level = LogLevel.Information,
            Message = "Yeni ürün ekleme isteği geldi: {ProductName}")]
        public static partial void LogProductCreationRequest(this ILogger logger, string productName);
    }
}