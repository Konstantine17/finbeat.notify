using EntityFramework.Exceptions.PostgreSQL;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FinBeat.Notify.Persistence.DependencyInjection;

using Contexts;
using Domain.Database.Repositories;
using Repositories;

public static class PersistenceLayerDependencyInjections
{
    public static IServiceCollection ConfigurePersistenceLayerServices(this IServiceCollection serviceCollection,
        IConfiguration configuration, IHostEnvironment environment)
    {
        serviceCollection.AddDbContext<NotifyContext>(
            options =>
            {
                options.UseNpgsql(
                        configuration.GetConnectionString("NotifyDb"),
                        npgsqlOptions =>
                        {
                            npgsqlOptions.EnableRetryOnFailure(
                                maxRetryCount: 5,                       
                                maxRetryDelay: TimeSpan.FromSeconds(10), 
                                errorCodesToAdd: null                   
                            )
                            .MigrationsAssembly("FinBeat.Notify.Persistence.Migrations");
                        })
                    .EnableThreadSafetyChecks(false)
                    .EnableDevelopmentOutput(environment)
                    .UseExceptionProcessor();

                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            },
            ServiceLifetime.Transient
        );

        serviceCollection.AddRepositoriesConfigurations();
        serviceCollection.AddFusionCache();
        return serviceCollection;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IServiceCollection AddRepositoriesConfigurations(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IEmailMessageRepository, EmailMessageRepository>();
        serviceCollection.AddScoped<IEmailTemplateRepository, EmailTemplateTemplateRepository>();
        serviceCollection.AddScoped<IEmailTemplateHistoryRepository, EmailTemplateHistoryRepository>();

        serviceCollection.AddScoped<ISmsMessageRepository, SmsMessageRepository>();
        serviceCollection.AddScoped<ISmsTemplateRepository, SmsTemplateRepository>();
        serviceCollection.AddScoped<ISmsTemplateHistoryRepository, SmsTemplateHistoryRepository>();

        serviceCollection.AddScoped<IPushMessageRepository, PushMessageRepository>();
        serviceCollection.AddScoped<IPushTemplateRepository, PushTemplateRepository>();
        serviceCollection.AddScoped<IPushTemplateHistoryRepository, PushTemplateHistoryRepository>();

        serviceCollection.AddScoped<ICallbackRepository, CallbackRepository>();
        serviceCollection.AddScoped<IMessageStatusRepository, MessageStatusRepository>();
        serviceCollection.AddScoped<ITemplateVariableRepository, TemplateVariableRepository>();
        return serviceCollection;
    }
}