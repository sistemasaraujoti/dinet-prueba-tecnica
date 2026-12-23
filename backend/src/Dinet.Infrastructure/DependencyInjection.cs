using Dinet.Application.Interfaces;
using Dinet.Infrastructure.Data;
using Dinet.Infrastructure.Repositories;
using Dinet.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Dinet.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDinetInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddSingleton<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));

            services.AddScoped<MovimientoRepository>();
            services.AddScoped<StockRepository>();
            services.AddScoped<CatalogoRepository>();

            services.AddScoped<IMovimientoCommandService, MovimientoCommandService>();
            services.AddScoped<IMovimientoQueryService, MovimientoQueryService>();

            return services;
        }
    }
}
