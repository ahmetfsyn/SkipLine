using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SkipLine.Services.Product.Infrastructure.Persistence.Configs
{
    public class ProductConfiguration : IEntityTypeConfiguration<Domain.Products.Product>
    {
        public void Configure(EntityTypeBuilder<Domain.Products.Product> builder)
        {
            builder.ToTable("Products");

            // Primary Key
            builder.HasKey(p => p.Id);

            // Name Kolonu
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            // Price Kolonu (PostgreSQL numeric/decimal hassasiyeti)
            builder.Property(p => p.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            // Stock Kolonu
            builder.Property(p => p.Stock)
                .IsRequired();

            // Performans İçin İndeks (Ürün ismine göre aramalarda)
            builder.HasIndex(p => p.Name)
                .IsUnique();
        }
    }
}