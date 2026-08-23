

using MediatR;

namespace SkipLine.Services.Product.Application.Features.Products.Commands;

public record CreateProductCommand(
string Name,
int Stock,
decimal Price,
string Barcode
) : IRequest<Guid>;