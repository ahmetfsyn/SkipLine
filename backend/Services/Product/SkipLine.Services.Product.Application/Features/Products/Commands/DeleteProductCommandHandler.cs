using MediatR;
using Microsoft.Extensions.Logging;
using SkipLine.Services.Product.Domain.Exceptions;
using SkipLine.Services.Product.Domain.Products;

namespace SkipLine.Services.Product.Application.Features.Products.Commands;

public class DeleteProductCommandHandler(
    IProductRepository productRepository,
    ILogger<DeleteProductCommandHandler> logger
) : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("{ProductId} ID'li ürün siliniyor...", request.Id);

        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
        {
            logger.LogWarning("Silme işlemi başarısız. {ProductId} ID'li ürün bulunamadı.", request.Id);
            throw new ProductNotFoundException(request.Id);
        }

        // 1. Varlık DbContext üzerinde silindi olarak işaretlenir
        productRepository.Delete(product);

        logger.LogInformation("{ProductId} ID'li ürün başarıyla silindi.", request.Id);
    }
}