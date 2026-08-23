using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkipLine.Services.Product.Domain.Products.ValueObjects;

namespace SkipLine.Services.Product.Infrastructure.Persistence.Configs;

public class ProductConfiguration : IEntityTypeConfiguration<Domain.Products.Product>
{
    public void Configure(EntityTypeBuilder<Domain.Products.Product> builder)
    {
        // Tablo adı PostgreSQL standartlarına uygun (snake_case)
        builder.ToTable("products");

        // Primary Key & BaseEntity Alanları
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("updated_at");

        // Name Kolonu
        builder.Property(p => p.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(200);

        // Price Kolonu (PostgreSQL numeric)
        builder.Property(p => p.Price)
            .HasColumnName("price")
            .IsRequired()
            .HasColumnType("numeric(18,2)");

        // Stock Kolonu
        builder.Property(p => p.Stock)
            .HasColumnName("stock")
            .IsRequired();

        // Barcode Value Object Conversion
        builder.Property(p => p.Barcode)
            .HasConversion(
                barcode => barcode.Value,
                value => Barcode.Create(value))
            .HasColumnName("barcode")
            .HasMaxLength(50)
            .IsRequired();

        // PostgreSQL İndeksleri
        builder.HasIndex(p => p.Barcode)
            .IsUnique()
            .HasDatabaseName("ix_products_barcode");

        builder.HasIndex(p => p.Name)
            .HasDatabaseName("ix_products_name");
    }
}