using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations.Base;

using Domain.Models.Entities.Base;

internal abstract class TemplateEntityConfigurationBase<T> : IEntityTypeConfiguration<T>
    where T : TemplateEntityBase
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.TemplateId).IsRequired().HasMaxLength(100);
        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd();

        builder.HasIndex(x => x.TemplateId).IsUnique();
        
        // soft delete filter
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);
    }
}
