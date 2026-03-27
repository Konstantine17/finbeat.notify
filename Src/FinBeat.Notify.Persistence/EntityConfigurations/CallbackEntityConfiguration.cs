using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinBeat.Notify.Persistence.EntityConfigurations;

using Domain.Models.Entities;

internal sealed class CallbackEntityConfiguration : IEntityTypeConfiguration<CallbackEntity>
{
    public static CallbackEntityConfiguration Instance { get; } = new();
    public void Configure(EntityTypeBuilder<CallbackEntity> builder)
    {
        builder.ToTable("WebhookCallbacks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        // Index for quick lookup by client ID
        builder.HasIndex(x => x.ClientId).IsUnique();
    }
}
