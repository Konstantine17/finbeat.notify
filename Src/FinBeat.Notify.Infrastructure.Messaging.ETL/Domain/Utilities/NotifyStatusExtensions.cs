namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Domain.Utilities;

using Events;

public static class NotifyStatusExtensions
{
    public static string GetNotifyStatusString(this NotifyStatus status) => status switch
    {
        NotifyStatus.New => "new",
        NotifyStatus.Pending => "pending",
        NotifyStatus.Sent => "sent",
        NotifyStatus.Delivered => "delivered",
        NotifyStatus.Failed => "failed",
        NotifyStatus.Cancelled => "cancelled",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };
}
