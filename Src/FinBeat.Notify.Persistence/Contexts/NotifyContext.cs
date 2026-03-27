namespace FinBeat.Notify.Persistence.Contexts;

using EntityConfigurations;
using Interceptors;

public class NotifyContext(DbContextOptions<NotifyContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("notify");

        modelBuilder.ApplyConfiguration(EmailTemplateEntityConfigurationConfiguration.Instance);
        modelBuilder.ApplyConfiguration(EmailTemplateHistoryEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(SmsTemplateEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(SmsTemplateHistoryEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(PushTemplateEntityConfigurationConfiguration.Instance);
        modelBuilder.ApplyConfiguration(PushTemplateHistoryEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(EmailMessageEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(SmsMessageEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(PushMessageEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(TemplateVariableEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(MessageStatusEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(CallbackEntityConfiguration.Instance);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(EmailTemplateHistoryInterceptor.Instance);
        optionsBuilder.AddInterceptors(SmsTemplateHistoryInterceptor.Instance);
        optionsBuilder.AddInterceptors(PushTemplateHistoryInterceptor.Instance);
    }
}
