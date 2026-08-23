

using Mapster;
using MediatR;
using Microsoft.Extensions.Logging;
using SkipLine.Services.Product.Application.Features.Products.Dtos;
using SkipLine.Services.Product.Domain.Exceptions;
using SkipLine.Services.Product.Domain.Products;
using SkipLine.Services.Product.Domain.Products.ValueObjects;

namespace SkipLine.Services.Product.Application.Features.Products.Queries
{
    public class GetProductByBarcodeQueryHandler(
IProductRepository productRepository, ILogger logger
    ) : IRequestHandler<GetProductByBarcodeQuery, ProductDto>
    {
        public async Task<ProductDto> Handle(GetProductByBarcodeQuery request, CancellationToken cancellationToken)
        {


            var barcode = Barcode.Create(request.Barcode);

            var product = await productRepository.GetByBarcodeAsync(barcode, cancellationToken);

            if (product is null)
            {
                logger.LogWarning("Barkodlu ürün bulunamadı: {Barcode}", request.Barcode);
                throw new ProductNotFoundException(barcode);
            }


            return product.Adapt<ProductDto>();

        }
    }
}