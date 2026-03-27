using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Domain.Models.Entities;

internal sealed class MessageStatusEntityConfiguration : IEntityTypeConfiguration<MessageStatusEntity>
{
    public static MessageStatusEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<MessageStatusEntity> builder)
    {
        builder.ToTable("MessageStatuses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.MessageType).IsRequired().HasMaxLength(100);
        builder.Property(x => x.MessageId).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .ValueGeneratedOnAdd();
    }
}
