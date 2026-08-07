
using MediatR;
using SkipLine.Services.Product.Application.Features.Products.Dtos;

namespace SkipLine.Services.Product.Application.Features.Products.Queries
{
    public record GetProductByIdQuery(
        Guid Id
    ) : IRequest<ProductDto>;
}