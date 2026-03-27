using FinBeat.Notify.Events;

namespace FinBeat.Notify.Domain.Utilities;

public static class MessageTypeExtensions
{
    public static string GetMessageTypeString(this MessageType type)
    {
        return type switch
        {
            MessageType.Email => "email",
            MessageType.Sms => "sms",
            MessageType.PushNotification => "push",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
    
    public static MessageType MessageTypeFromString(this string type)
    {
        return type.ToLowerInvariant() switch
        {
            "email" => MessageType.Email,
            "sms" => MessageType.Sms,
            "push" => MessageType.PushNotification,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
}
