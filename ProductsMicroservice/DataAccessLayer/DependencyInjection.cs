using DataAccessLayer.Context;
using DataAccessLayer.Repositories;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer;

public static class DependencyInjection
{
    /// <summary>
    /// Registra en el contenedor IoC el contexto de base de datos (MySQL) y los repositorios.
    /// </summary>
    public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        // Cadena de conexión: puede venir de appsettings.json o de una variable de entorno
        string connectionString = configuration.GetConnectionString("MySqlConnection")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'MySqlConnection'.");

        // Se indica la versión de MySQL de forma fija para no necesitar conexión al arrancar
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 36)));
        });

        services.AddScoped<IProductsRepository, ProductsRepository>();

        return services;
    }
}
