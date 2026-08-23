

using Microsoft.EntityFrameworkCore;
using SkipLine.Services.Product.Domain.Products;
using SkipLine.Services.Product.Domain.Products.ValueObjects;

namespace SkipLine.Services.Product.Infrastructure.Persistence.Repositories
{
    public class ProductRepository(
SkipLineDbContext context
    ) : IProductRepository
    {
        public async Task AddAsync(Domain.Products.Product product, CancellationToken cancellationToken = default)
        {

            context.Products.Add(product);
            await context.SaveChangesAsync(cancellationToken);
        }

        public void Delete(Domain.Products.Product product)
        {

            context.Products.Remove(product);
            context.SaveChanges();

        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {

            return await context.Products.AnyAsync(x => x.Name == name, cancellationToken: cancellationToken);

        }

        public IQueryable<Domain.Products.Product> GetAllAsNoTracking()
        {

            return context.Products.AsQueryable().AsNoTracking();

        }

        public async Task<Domain.Products.Product?> GetByBarcodeAsync(Barcode barcode, CancellationToken cancellationToken = default)
        {
            return await context.Products.FirstOrDefaultAsync(x => x.Barcode == barcode, cancellationToken: cancellationToken);
        }

        public async Task<Domain.Products.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {


            return await context.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);
        }

        public void Update(Domain.Products.Product product)
        {

            context.Products.Update(product);
            context.SaveChanges();
        }
    }
}