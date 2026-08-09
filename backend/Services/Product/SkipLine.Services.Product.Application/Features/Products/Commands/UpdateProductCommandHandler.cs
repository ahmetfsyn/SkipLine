using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using SkipLine.Services.Product.Domain.Exceptions;
using SkipLine.Services.Product.Domain.Products;

namespace SkipLine.Services.Product.Application.Features.Products.Commands
{
    public class UpdateProductCommandHandler(
IProductRepository productRepository,
ILogger<UpdateProductCommandHandler> logger
    ) : IRequestHandler<UpdateProductCommand>
    {
        public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("{ProductId} ID'li ürün güncelleniyor...", request.Id);


            var product = await productRepository.GetByIdAsync(request.Id, cancellationToken);

            if (product is null)
            {
                throw new ProductNotFoundException(request.Id);
            }

            product.UpdateDetails(request.Name, request.Price, request.Stock);

            productRepository.Update(product);


            logger.LogInformation("Ürün başarıyla güncellendi. ID: {ProductId}, Yeni Fiyat: {Price}, Stok: {Stock}",
                        product.Id, product.Price, product.Stock);

        }
    }
}