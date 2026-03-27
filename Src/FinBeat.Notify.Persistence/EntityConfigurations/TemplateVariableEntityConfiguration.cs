using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Domain.Models.Entities;

internal sealed class TemplateVariableEntityConfiguration
    : IEntityTypeConfiguration<TemplateVariableEntity>
{
    public static TemplateVariableEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    
    public void Configure(EntityTypeBuilder<TemplateVariableEntity> builder)
    {
        builder.ToTable("TemplateVariables");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Value).IsRequired().HasMaxLength(500);
    }
}
