using Microsoft.EntityFrameworkCore;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.Contexts;

using EntityConfigurations;

internal sealed class EtlContext(DbContextOptions<EtlContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("notify");
        
        modelBuilder.ApplyConfiguration(EmailAttachEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(EmailMessageEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(EmailTemplateParametersEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(EmailStatusEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(SmsMessageEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(SmsTemplateParametersEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(SmsStatusEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(SmsTypeEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(PushMessageEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(PushTemplateParametersEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(PushStatusEntityConfiguration.Instance);

        modelBuilder.ApplyConfiguration(ExternalIdEntityConfiguration.Instance);
        modelBuilder.ApplyConfiguration(ChannelTypeEntityConfiguration.Instance);
    }
}
