using EntityFramework.Exceptions.SqlServer;
using Microsoft.EntityFrameworkCore;
using FinBeat.Notify.Persistence.DependencyInjection;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.DependencyInjection;

using Contexts;
using Domain.Database;
using Repositories;

[ExcludeFromCodeCoverage]
internal static class EtlPersistenceLayerSqlServerDependencyInjections
{
    public static IServiceCollection ConfigureEtlPersistenceLayerSqlServerServices(this IServiceCollection serviceCollection,
        IConfiguration configuration, IHostEnvironment environment)
    {
        // Register DbContext
        serviceCollection.AddDbContext<EtlContext>(
            options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("EtlSqlServer"))
                    .EnableThreadSafetyChecks(false)
                    .EnableDevelopmentOutput(environment)
                    .UseExceptionProcessor()
                    ;
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            },
            ServiceLifetime.Transient
        );

        // Register Repositories
        serviceCollection.AddScoped<IEventRepository, EventRepository>();
        serviceCollection.AddScoped<IEmailRepository, EmailRepository>();
        serviceCollection.AddScoped<ISmsRepository, SmsRepository>();
        serviceCollection.AddScoped<IPushRepository, PushRepository>();
        
        serviceCollection.AddSingleton(TimeProvider.System);
        return serviceCollection;
    }
}
