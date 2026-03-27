namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Application.DependencyInjections;

using ETL.Domain.Services;
using Services.Email;
using Services.Sms;

public static class ETLApplicationLayerConfigurations
{
    public static IServiceCollection ConfigureEtlApplicationLayerServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IEmailMessageUnitOfWork, EmailMessageUnitOfWork>();
        services.AddScoped<ISmsMessageUnitOfWork, SmsMessageUnitOfWork>();
        return services;
    }
}
