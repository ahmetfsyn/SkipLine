using MediatR;
using Microsoft.AspNetCore.OData.Query;
using SkipLine.Services.Product.Application.Features.Products.Commands;
using SkipLine.Services.Product.Application.Features.Products.Dtos;
using SkipLine.Services.Product.Application.Features.Products.Queries;

namespace SkipLine.Services.Product.WebApi.Endpoints
{
    public static class ProductEndpoints
    {

        // todo : update ve delete endpointini ve handlerlarını implemente et.
        public static void MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/products")
                           .WithTags("Products");


            group.MapGet("/{id:guid}", async (

            Guid id,
             IMediator mediator,
                CancellationToken cancellationToken
            ) =>
            {
                var productDto = await mediator.Send(new GetProductByIdQuery(id), cancellationToken);

                return productDto is not null
                        ? Results.Ok(productDto)
                        : Results.NotFound();
            });


            group.MapPost("/", async (
             IMediator mediator,
CreateProductCommand command,
 CancellationToken cancellationToken
            ) =>
            {
                var productId = await mediator.Send(command, cancellationToken);

                return Results.Created($"/api/products/{productId}", productId);
            });

            // GET: /api/products
            group.MapGet("/", async (
                IMediator mediator,
                ODataQueryOptions<ProductDto> queryOptions, // Minimal API doğrudan OData parametrelerini yakalar
                CancellationToken cancellationToken) =>
            {
                // 1. Veritabanına henüz gitmeyen ham IQueryable
                var queryable = await mediator.Send(new GetProductsQuery(), cancellationToken);

                // 2. HTTP isteğindeki $filter, $orderby vb. sorguyu EF Core SQL'ine dönüştürür
                var filteredResult = queryOptions.ApplyTo(queryable);

                return Results.Ok(filteredResult);
            });
        }
    }
}