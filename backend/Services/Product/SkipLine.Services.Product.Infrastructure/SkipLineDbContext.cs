
using Microsoft.EntityFrameworkCore;

namespace SkipLine.Services.Product.Infrastructure
{
    public class SkipLineDbContext(DbContextOptions<SkipLineDbContext> options) : DbContext(options)
    {
        public DbSet<Domain.Products.Product> Products => Set<Domain.Products.Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SkipLineDbContext).Assembly);
        }
    }
}