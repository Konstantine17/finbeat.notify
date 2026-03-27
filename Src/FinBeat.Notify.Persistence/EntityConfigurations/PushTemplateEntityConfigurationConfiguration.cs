using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Base;
using Domain.Models.Entities.Push;

internal sealed class PushTemplateEntityConfigurationConfiguration : TemplateEntityConfigurationBase<PushTemplateEntity>
{
    public static PushTemplateEntityConfigurationConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();

    public override void Configure(EntityTypeBuilder<PushTemplateEntity> builder)
    {
        builder.ToTable("PushTemplates");
        base.Configure(builder);
        builder.Property(x => x.Text).IsRequired();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
    }
}

internal sealed class PushTemplateHistoryEntityConfiguration
    : TemplateHistoryEntityConfigurationBase<PushTemplateHistoryEntity>
{
    public static PushTemplateHistoryEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public override void Configure(EntityTypeBuilder<PushTemplateHistoryEntity> builder)
    {
        builder.ToTable("PushTemplateHistory");
        base.Configure(builder);
    }
}
