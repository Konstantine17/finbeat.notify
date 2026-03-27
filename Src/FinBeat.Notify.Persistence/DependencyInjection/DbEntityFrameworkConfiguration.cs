using Microsoft.Extensions.Hosting;

namespace FinBeat.Notify.Persistence.DependencyInjection;

[ExcludeFromCodeCoverage]
public static class DbEntityFrameworkConfiguration
{
    public static DbContextOptionsBuilder EnableDevelopmentOutput(this DbContextOptionsBuilder builder,
        IHostEnvironment environment)
    {
        builder.EnableDetailedErrors(environment.IsDevelopment());
        builder.EnableSensitiveDataLogging(environment.IsDevelopment());
        builder.EnableServiceProviderCaching(environment.IsDevelopment());
        return builder;
    }
}
