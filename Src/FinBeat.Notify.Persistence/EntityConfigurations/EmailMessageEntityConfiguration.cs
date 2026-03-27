using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Domain.Models.Entities.Email;

internal sealed class EmailMessageEntityConfiguration
    : IEntityTypeConfiguration<EmailMessageEntity>
{
    public static EmailMessageEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    
    public void Configure(EntityTypeBuilder<EmailMessageEntity> builder)
    {
        builder.ToTable("EmailMessages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Subject).IsRequired().HasMaxLength(200);
        builder.Property(x => x.From).IsRequired().HasMaxLength(100);
        builder.Property(x => x.To).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Message).IsRequired();
        builder.Property(x => x.IsBodyHtml).IsRequired();
    }
}
