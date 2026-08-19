using MediatR;
using Microsoft.AspNetCore.OData.Query;
using SkipLine.Services.Product.Application.Features.Products.Commands;
using SkipLine.Services.Product.Application.Features.Products.Dtos;
using SkipLine.Services.Product.Application.Features.Products.Queries;
using SkipLine.Services.Product.WebApi.Endpoints.Requests;

namespace SkipLine.Services.Product.WebApi.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
                       .WithTags("Products").RequireRateLimiting("fixed");

        // DELETE: /api/products/{id}
        group.MapDelete("/{id:guid}", async (
            Guid id,
            IMediator mediator,
            CancellationToken cancellationToken
        ) =>
        {
            await mediator.Send(new DeleteProductCommand(id), cancellationToken);

            return Results.NoContent();
        });

        // PUT: /api/products/{id}
        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateProductRequest request,
            IMediator mediator,
            CancellationToken cancellationToken
        ) =>
        {
            await mediator.Send(new UpdateProductCommand(id, request.Name, request.Price, request.Stock), cancellationToken);

            return Results.NoContent();
        });

        // GET: /api/products/{id}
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

        // POST: /api/products
        group.MapPost("/", async (
            CreateProductCommand command,
            IMediator mediator,
            CancellationToken cancellationToken
        ) =>
        {
            var productId = await mediator.Send(command, cancellationToken);

            return Results.Created($"/api/products/{productId}", productId);
        });

        // GET: /api/products (OData Destekli)
        group.MapGet("/", async (
            IMediator mediator,
            ODataQueryOptions<ProductDto> queryOptions,
            CancellationToken cancellationToken
        ) =>
        {
            var queryable = await mediator.Send(new GetProductsQuery(), cancellationToken);

            var filteredResult = queryOptions.ApplyTo(queryable);

            return Results.Ok(filteredResult);
        });
    }
}