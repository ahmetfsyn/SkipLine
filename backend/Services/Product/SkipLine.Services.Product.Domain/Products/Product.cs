using SkipLine.Services.Product.Domain.Exceptions;
using SkipLine.Services.Product.Domain.Products.ValueObjects;

namespace SkipLine.Services.Product.Domain.Products;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public int Stock { get; private set; }
    public decimal Price { get; private set; }
    public Barcode Barcode { get; private set; } = default!;

    // 1. EF Core veritabanından veri okurken bu parametresiz constructor'ı kullanır.
    private Product() { }

    // 2. Yapıcı metodu private yaparak dışarıdan "new Product(...)" kullanımını engelliyoruz.
    private Product(string name, int stock, decimal price, Barcode barcode)
    {
        SetName(name);
        SetPrice(price);
        SetStock(stock);
        SetBarcode(barcode);
    }

    // 3. Static Factory Method: Yeni ürün oluşturmanın tek geçerli yolu
    public static Product Create(string name, int stock, decimal price, Barcode barcode)
    {
        return new Product(name, stock, price, barcode);
    }

    public void UpdateBarcode(Barcode newBarcode)
    {
        SetBarcode(newBarcode);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddStock(int amount)
    {
        if (amount <= 0)
            throw new InvalidProductDataException("Eklenecek stok miktarı 0'dan büyük olmalıdır.");

        Stock += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void DecreaseStock(int amount)
    {
        if (amount <= 0)
            throw new InvalidProductDataException("Düşülecek stok miktarı 0'dan büyük olmalıdır.");

        if (Stock < amount)
            throw new InsufficientStockException(Name, amount, Stock);

        Stock -= amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateName(string name)
    {
        SetName(name);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, decimal price, int stock)
    {
        SetName(name);
        SetPrice(price);
        SetStock(stock);

        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePrice(decimal newPrice)
    {
        SetPrice(newPrice);
        UpdatedAt = DateTime.UtcNow;
    }

    // --- Doğrulama ve Atama Yardımcı Metotları ---

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidProductDataException("Ürün adı boş olamaz.");

        Name = name;
    }

    private void SetPrice(decimal price)
    {
        if (price < 0)
            throw new InvalidProductDataException("Ürün fiyatı negatif olamaz.");

        Price = price;
    }

    private void SetStock(int stock)
    {
        if (stock < 0)
            throw new InvalidProductDataException("Stok miktarı negatif olamaz.");

        Stock = stock;
    }

    private void SetBarcode(Barcode barcode)
    {
        Barcode = barcode ?? throw new InvalidProductDataException("Barkod bilgisi boş olamaz");
    }
}