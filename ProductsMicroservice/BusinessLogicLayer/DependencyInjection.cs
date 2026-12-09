using BusinessLogicLayer.Mappers;
using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLogicLayer;

public static class DependencyInjection
{
    /// <summary>
    /// Registra en el contenedor IoC los servicios, AutoMapper y los validadores.
    /// </summary>
    public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
    {
        services.AddScoped<IProductsService, ProductsService>();

        // AutoMapper: busca todos los perfiles en este proyecto
        services.AddAutoMapper(typeof(ProductMappingProfile).Assembly);

        // FluentValidation: registra todos los validadores de este proyecto
        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();

        return services;
    }
}
