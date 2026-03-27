using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations.Base;

using Domain.Models.Entities.Base;

internal abstract class TemplateHistoryEntityConfigurationBase<T> : IEntityTypeConfiguration<T>
    where T : TemplateHistoryEntityBase
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Operation).IsRequired().HasMaxLength(10);
        builder.Property(x => x.HistoryCreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd();

        builder.HasIndex(x => x.TemplateId);
        builder.HasIndex(x => x.EntityId);
    }
}
