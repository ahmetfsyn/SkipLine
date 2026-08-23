
using MediatR;
using Microsoft.Extensions.Logging;
using SkipLine.Services.Product.Application.Common.Logging;
using SkipLine.Services.Product.Domain.Exceptions;
using SkipLine.Services.Product.Domain.Products;
using SkipLine.Services.Product.Domain.Products.ValueObjects;


// Namespace cakıstıgı için alias tanımladık ProductEntity.Create() static methodunu kullanabilmek için.
using ProductEntity = SkipLine.Services.Product.Domain.Products.Product;

namespace SkipLine.Services.Product.Application.Features.Products.Commands;

public class CreateProductCommandHandler(
IProductRepository productRepository,
ILogger<CreateProductCommandHandler> logger
) : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        logger.LogProductCreationRequest(request.Name);

        // 1. Domain kuralı kontrolü (Örn: Aynı isimde ürün var mı?)
        var exists = await productRepository.ExistsByNameAsync(request.Name, cancellationToken);
        if (exists)
        {
            throw new DuplicateProductNameException(request.Name);
        }


        var barcode = Barcode.Create(request.Barcode);
        // 2. Domain nesnesini oluşturma (Rich Domain Model / Factory Method)
        var product = ProductEntity.Create(
            request.Name,
            request.Stock,
            request.Price,
            barcode
        );

        // 3. Veritabanı ekleme sözleşmesini çağırma
        await productRepository.AddAsync(product, cancellationToken);

        return product.Id;
    }
}