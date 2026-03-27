using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Base;
using Domain.Models.Entities.Sms;

internal sealed class SmsTemplateEntityConfiguration : TemplateEntityConfigurationBase<SmsTemplateEntity>
{
    public static SmsTemplateEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();

    public override void Configure(EntityTypeBuilder<SmsTemplateEntity> builder)
    {
        builder.ToTable("SmsTemplates");
        base.Configure(builder);
        builder.Property(x => x.Text).IsRequired();
    }
}

internal sealed class SmsTemplateHistoryEntityConfiguration
    : TemplateHistoryEntityConfigurationBase<SmsTemplateHistoryEntity>
{
    public static SmsTemplateHistoryEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();

    public override void Configure(EntityTypeBuilder<SmsTemplateHistoryEntity> builder)
    {
        builder.ToTable("SmsTemplateHistory");
        base.Configure(builder);
    }
}
