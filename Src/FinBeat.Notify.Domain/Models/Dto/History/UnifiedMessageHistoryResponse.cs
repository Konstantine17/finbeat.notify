using FinBeat.Notify.Events;

namespace FinBeat.Notify.Domain.Models.Dto.History;

/// <summary>
/// Unified message history response that can represent any message type (Email, SMS, Push)
/// </summary>
public sealed class UnifiedMessageHistoryResponse
{
    public Guid Id { get; set; }
    public string? Reference { get; set; }
    public string? ExternalClientId { get; set; }
    public Guid? ClientId { get; set; }
    public string Message { get; set; } = null!;
    public DateTimeOffset SendDate { get; set; }
    public string From { get; set; } = null!;
    public string To { get; set; } = null!;
    public MessageType MessageType { get; set; }
    
    // Email-specific properties
    public string? Subject { get; set; }
    public List<string>? Bcc { get; init; }
    public bool? IsBodyHtml { get; set; }
    public NotifyStatus? StatusId { get; set; }
}

/// <summary>
/// Message type enumeration
/// </summary>
public enum MessageType
{
    Email,
    Sms,
    Push
}

