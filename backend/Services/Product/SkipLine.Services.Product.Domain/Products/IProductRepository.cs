

using SkipLine.Services.Product.Domain.Products.ValueObjects;

namespace SkipLine.Services.Product.Domain.Products
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<Product?> GetByBarcodeAsync(Barcode barcode, CancellationToken cancellationToken = default);

        IQueryable<Product> GetAllAsNoTracking();

        Task AddAsync(Product product, CancellationToken cancellationToken = default);

        void Update(Product product);

        void Delete(Product product);

        // 5. İş Kuralları İçin Yardımcı Sorgular (İhtiyaca Göre)
        Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}