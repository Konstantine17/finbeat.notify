using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Models.Entities.Push;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Persistence.EntityConfigurations;

using Domain.Models.Entities;
using Domain.Models.Entities.Email;
using Domain.Models.Entities.Sms;

internal sealed class EmailAttachEntityConfiguration : IEntityTypeConfiguration<EmailAttachEntity>
{
    public static EmailAttachEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<EmailAttachEntity> builder)
    {
        builder.ToTable("EmailAttach");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NotifyId).HasColumnName("NotifyEmailId");
    }
}

internal sealed class EmailMessageEntityConfiguration : IEntityTypeConfiguration<EmailEntity>
{
    public static EmailMessageEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<EmailEntity> builder)
    {
        builder.ToTable("Email");
        builder.HasKey(x => x.Id);
    }
}

internal sealed class EmailTemplateParametersEntityConfiguration : IEntityTypeConfiguration<EmailTemplateParametersEntity>
{
    public static EmailTemplateParametersEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<EmailTemplateParametersEntity> builder)
    {
        builder.ToTable("EmailTemplateParameters");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Variable).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Value).IsRequired().HasMaxLength(1024);
    }
}

internal sealed class EmailStatusEntityConfiguration : IEntityTypeConfiguration<EmailStatusEntity>
{
    public static EmailStatusEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<EmailStatusEntity> builder)
    {
        builder.ToTable("EmailStatus");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Dt).IsRequired();
        builder.Property(x => x.NotifyId).IsRequired().HasColumnName("NotifyEmailId");
    }
}

internal sealed class SmsMessageEntityConfiguration : IEntityTypeConfiguration<SmsEntity>
{
    public static SmsMessageEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<SmsEntity> builder)
    {
        builder.ToTable("Sms");
        builder.HasKey(x => x.Id);
    }
}

internal sealed class SmsTemplateParametersEntityConfiguration : IEntityTypeConfiguration<SmsTemplateParametersEntity>
{
    public static SmsTemplateParametersEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<SmsTemplateParametersEntity> builder)
    {
        builder.ToTable("SmsTemplateParameters");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Variable).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Value).IsRequired().HasMaxLength(1024);
    }
}

internal sealed class SmsStatusEntityConfiguration : IEntityTypeConfiguration<SmsStatusEntity>
{
    public static SmsStatusEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<SmsStatusEntity> builder)
    {
        builder.ToTable("SmsStatus");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Dt).IsRequired();
        builder.Property(x => x.NotifyId).IsRequired().HasColumnName("NotifySmsId");
    }
}

internal sealed class PushMessageEntityConfiguration : IEntityTypeConfiguration<PushEntity>
{
    public static PushMessageEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<PushEntity> builder)
    {
        builder.ToTable("Push");
        builder.HasKey(x => x.Id);
    }
}

internal sealed class PushTemplateParametersEntityConfiguration : IEntityTypeConfiguration<PushTemplateParametersEntity>
{
    public static PushTemplateParametersEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<PushTemplateParametersEntity> builder)
    {
        builder.ToTable("PushTemplateParameters");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Variable).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Value).IsRequired().HasMaxLength(1024);
    }
}

internal sealed class PushStatusEntityConfiguration : IEntityTypeConfiguration<PushStatusEntity>
{
    public static PushStatusEntityConfiguration Instance
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get;
    } = new();

    public void Configure(EntityTypeBuilder<PushStatusEntity> builder)
    {
        builder.ToTable("PushStatus");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(256);
        builder.Property(x => x.Dt).IsRequired();
        builder.Property(x => x.NotifyId).IsRequired().HasColumnName("NotifyId");
    }
}

public sealed class ExternalIdEntityConfiguration : IEntityTypeConfiguration<ExternalIdEntity>
{
    public static ExternalIdEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<ExternalIdEntity> builder)
    {
        builder.ToTable("ExternalIds");
        builder.HasKey(x => new { ExtId = x.ExternalId, x.Type });

        builder.Property(x => x.InternalId).HasColumnName("IntId");
        builder.Property(x => x.ExternalId).IsRequired().HasMaxLength(256).HasColumnName("ExtId");
        builder.Property(x => x.Type).IsRequired().HasMaxLength(256);

        builder.HasIndex(x => new { ExtId = x.ExternalId, IntId = x.InternalId}).IsUnique();
        builder.HasIndex(x => x.ExternalId).IsUnique();
    }
}

public sealed class SmsTypeEntityConfiguration : IEntityTypeConfiguration<SmsTypeEntity>
{
    public static SmsTypeEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<SmsTypeEntity> builder)
    {
        builder.ToTable("SmsTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Sender).IsRequired().HasMaxLength(255);
    }
}

public sealed class ChannelTypeEntityConfiguration : IEntityTypeConfiguration<ChannelTypeEntity>
{
    public static ChannelTypeEntityConfiguration Instance { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; } = new();
    public void Configure(EntityTypeBuilder<ChannelTypeEntity> builder)
    {
        builder.ToTable("ChannelTypes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.DispatcherId).IsRequired().HasMaxLength(255);
        builder.Property(x => x.CommunicationChannel).IsRequired().HasMaxLength(255);
    }
}
