using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Base;
using Domain.Models.Entities.Email;

internal sealed class EmailTemplateEntityConfigurationConfiguration
    : TemplateEntityConfigurationBase<EmailTemplateEntity>
{
    public static EmailTemplateEntityConfigurationConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public override void Configure(EntityTypeBuilder<EmailTemplateEntity> builder)
    {
        builder.ToTable("EmailTemplates");
        base.Configure(builder);
        builder.Property(x => x.Subject).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Text).IsRequired();
        builder.Property(x => x.IsHtml).IsRequired();
    }
}

internal sealed class EmailTemplateHistoryEntityConfiguration
    : TemplateHistoryEntityConfigurationBase<EmailTemplateHistoryEntity>
{
    public static EmailTemplateHistoryEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public override void Configure(EntityTypeBuilder<EmailTemplateHistoryEntity> builder)
    {
        builder.ToTable("EmailTemplateHistory");
        base.Configure(builder);
    }
}
