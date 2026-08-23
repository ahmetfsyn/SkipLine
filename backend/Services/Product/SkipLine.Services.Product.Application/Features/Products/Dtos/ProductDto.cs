namespace SkipLine.Services.Product.Application.Features.Products.Dtos;

public record ProductDto(
Guid Id,
string Name,
int Stock,
decimal Price,
string Barcode,
DateTime CreatedAt
);