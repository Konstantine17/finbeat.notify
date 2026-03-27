using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Domain.Models.Entities.Sms;

internal sealed class SmsMessageEntityConfiguration
    : IEntityTypeConfiguration<SmsMessageEntity>
{
    public static SmsMessageEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    
    public void Configure(EntityTypeBuilder<SmsMessageEntity> builder)
    {
        builder.ToTable("SmsMessages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.From).IsRequired().HasMaxLength(100);
        builder.Property(x => x.To).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Message).IsRequired();
    }
}
