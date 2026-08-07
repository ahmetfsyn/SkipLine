using Mapster;
using MediatR;
using SkipLine.Services.Product.Application.Features.Products.Dtos;
using SkipLine.Services.Product.Domain.Products;

namespace SkipLine.Services.Product.Application.Features.Products.Queries
{
    public class GetProductsQueryHandler(
        IProductRepository productRepository
    ) : IRequestHandler<GetProductsQuery, IQueryable<ProductDto>>
    {
        public Task<IQueryable<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {

            var productsQuery = productRepository.GetAllAsNoTracking();

            var dtoQuery = productsQuery.ProjectToType<ProductDto>();

            return Task.FromResult(dtoQuery);
        }
    }
}