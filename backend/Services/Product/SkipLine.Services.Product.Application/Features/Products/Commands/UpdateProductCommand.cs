

using MediatR;

namespace SkipLine.Services.Product.Application.Features.Products.Commands
{
    public record UpdateProductCommand(
        Guid Id,
        string Name,
        decimal Price,
        int Stock
    ) : IRequest;
}