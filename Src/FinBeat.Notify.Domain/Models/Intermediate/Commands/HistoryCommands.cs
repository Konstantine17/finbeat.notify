namespace FinBeat.Notify.Domain.Models.Intermediate.Commands;

using Events;


public sealed record AddEmailMessageToHistoryCommand(EmailMessageEvent Event, string? ExternalClientId) : ICommand;
public sealed record AddPushMessageToHistoryCommand(PushMessageEvent Event, string? ExternalClientId) : ICommand;
public sealed record AddSmsMessageToHistoryCommand(SmsMessageEvent Event, string? ExternalClientId) : ICommand;
