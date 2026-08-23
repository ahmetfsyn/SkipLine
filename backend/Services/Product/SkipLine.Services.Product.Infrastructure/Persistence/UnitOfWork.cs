
using SkipLine.Services.Product.Application.Common.Interfaces;

namespace SkipLine.Services.Product.Infrastructure.Persistence
{
    public class UnitOfWork(SkipLineDbContext context) : IUnitOfWork
    {
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {

            return await context.SaveChangesAsync(cancellationToken);
        }
    }
}