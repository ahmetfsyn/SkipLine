using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SkipLine.Services.Product.Application.Common.Interfaces;
using SkipLine.Services.Product.Domain.Products;
using SkipLine.Services.Product.Infrastructure.Persistence;
using SkipLine.Services.Product.Infrastructure.Persistence.Repositories;

namespace SkipLine.Services.Product.Infrastructure;

public static class InfrastructureRegistrar
{

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration config
    )
    {
        var connectionString = config.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("DefaultConnection' bulunamadı.");

        services.AddDbContext<SkipLineDbContext>(opt => opt.UseNpgsql(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();


        return services;

    }
}
