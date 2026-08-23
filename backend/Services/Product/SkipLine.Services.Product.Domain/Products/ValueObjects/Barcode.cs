
using SkipLine.Services.Product.Domain.Exceptions;

namespace SkipLine.Services.Product.Domain.Products.ValueObjects
{
    public record Barcode
    {
        public string Value { get; }

        private Barcode(string value) => Value = value;


        public static Barcode Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 8)
                throw new InvalidProductDataException("Geçersiz barkod formatı.");

            return new Barcode(value);
        }
    }
}