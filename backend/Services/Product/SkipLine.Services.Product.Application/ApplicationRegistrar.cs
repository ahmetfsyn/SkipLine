namespace SkipLine.Services.Product.Application;

using System.Reflection;
using FluentValidation;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using SkipLine.Services.Product.Application.Behaviors;

public static class ApplicationRegistrar
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {

        var assembly = typeof(ApplicationRegistrar).Assembly;

        var config = TypeAdapterConfig.GlobalSettings;

        // 2. Bu assembly içindeki tüm IRegister (Mapping) kurallarını tara
        config.Scan(assembly);

        // 1. Projedeki tüm AbstractValidator sınıflarını otomatik bulur ve kaydeder
        services.AddValidatorsFromAssembly(assembly);

        services.AddMediatR(cfg =>
         {
             cfg.RegisterServicesFromAssembly(assembly);

             // İstekler Handler'a gitmeden önce ValidationBehavior'dan geçer
             cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
         });


        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();
        return services;
    }
}
