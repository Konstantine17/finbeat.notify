using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Domain.Models.Entities.Push;

internal sealed class PushMessageEntityConfiguration
    : IEntityTypeConfiguration<PushMessageEntity>
{
    public static PushMessageEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    
    public void Configure(EntityTypeBuilder<PushMessageEntity> builder)
    {
        builder.ToTable("PushMessages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.From).IsRequired().HasMaxLength(100);
        builder.Property(x => x.To).IsRequired().HasMaxLength(525);
        builder.Property(x => x.Message).IsRequired();
    }
}
