using Mapster;
using MediatR;
using SkipLine.Services.Product.Application.Features.Products.Dtos;
using SkipLine.Services.Product.Domain.Exceptions;
using SkipLine.Services.Product.Domain.Products;

namespace SkipLine.Services.Product.Application.Features.Products.Queries
{
    public class GetProductByIdQueryHandler(
        IProductRepository productRepository) : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {

            var product = await productRepository.GetByIdAsync(request.Id, cancellationToken) ?? throw new ProductNotFoundException(request.Id);


            return product.Adapt<ProductDto>();
        }
    }
}