

using SkipLine.Services.Product.Domain.Products.ValueObjects;

namespace SkipLine.Services.Product.Domain.Exceptions
{

    public class DuplicateProductNameException : DomainException
    {
        public DuplicateProductNameException(string productName) : base(
            $"'{productName}' adlı ürün zaten var.", 409)
        {
        }
    }

    public class ProductNotFoundException : DomainException
    {
        public ProductNotFoundException(Guid productId)
          : base($"'{productId}' ID'li ürün bulunamadı.", 404)
        {
        }

        public ProductNotFoundException(Barcode barcode) : base($"'{barcode.Value}' barkodlu ürün bulunamadı.", 404)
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