

namespace SkipLine.Services.Product.Domain.Products
{
    public class ProductNotFoundException : DomainException
    {
        public ProductNotFoundException(Guid productId)
          : base($"'{productId}' ID'li ürün bulunamadı.", 404)
        {
        }


    }

    public class InvalidProductDataException : DomainException
    {
        public InvalidProductDataException(string message)
            : base(message, 400)
        {
        }
    }


    public class InsufficientStockException : DomainException
    {
        public InsufficientStockException(string productName, int requestedAmount, int currentStock)
            : base($"'{productName}' ürünü için yetersiz stok! İstenen: {requestedAmount}, Mevcut stok: {currentStock}", 400)
        {
        }
    }
}