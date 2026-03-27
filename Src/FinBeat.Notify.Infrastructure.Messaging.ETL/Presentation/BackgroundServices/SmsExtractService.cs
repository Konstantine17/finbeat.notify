using System.Collections.Concurrent;
using System.Diagnostics;
using FinBeat.Notify.Domain.Database.Repositories;
using FinBeat.Notify.Domain.Models.Entities;
using Microsoft.Extensions.Options;
using Utilities.Diagnostics;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation.BackgroundServices;

using Domain.Services;
using Events;

internal record MessageToUpdate(SmsMessageEvent Message, NotifyStatus Status, string? ErrorMessage = null);

internal sealed class SmsExtractService(
    IActivitySourceFactory activitySourceFactory,
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    IOptions<EtlConfiguration> etlConfigOptions
) : BackgroundService
{
    private readonly ActivitySource _activitySource = activitySourceFactory.Create(PresentationLayer.Name);
    private readonly EtlConfiguration _etlConfig = etlConfigOptions.Value;
    private readonly string _msgType = Enum.GetName(MessageType.Sms)!;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = scopeFactory.CreateScope();
            var producer = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var messageService = scope.ServiceProvider.GetRequiredService<ISmsMessageUnitOfWork>();
            var statusRepository = scope.ServiceProvider.GetRequiredService<IMessageStatusRepository>();

            var messages = await messageService.GetQueueAsync(
                _etlConfig.SmsBatchSize ?? 100,
                _etlConfig.SmsChannelId,
                stoppingToken
            );
            if (messages.Length == 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(_etlConfig.SmsIntervalInSeconds ?? 10), timeProvider, stoppingToken);
                continue;
            }

            //await Parallel.ForEachAsync(messages, stoppingToken, async (message, token) =>
            foreach (var message in messages)
            {
                if (message == null) continue;
                var token = stoppingToken;
                using var activity = _activitySource.StartActivity(nameof(SmsExtractService), ActivityKind.Consumer);
                activity?.SetTag("message.id", message.Id);
                activity?.SetTag("message.reference", message.Reference);
                message.Activity = activity?.Context;
                message.Variables.TryGetValue("etl:clientId", out var clientId);
                try
                {
                    await AddStatusAsync(message, clientId, NotifyStatus.Pending, cancellationToken: token);
                    await messageService.SetMessagePendingAsync(message.Reference!, token);
                    await messageService.AddEventIdAsync(message, token);
                    await producer.PublishAsync(message); // will throw if there are no known consumers
                }
                catch (Exception ex)
                {
                    await AddStatusAsync(message, clientId, NotifyStatus.Failed, ex.Message, cancellationToken: token);
                    await messageService.SetMessageFailedAsync(message.Reference!, ex.Message, token);
                }
            }
            //});

            continue;

            ValueTask<MessageStatusEntity> AddStatusAsync(
                SmsMessageEvent emailMessage,
                string? clientId,
                NotifyStatus status,
                string? errorMessage = null,
                CancellationToken cancellationToken = default
            ) => statusRepository.InsertValueAsync(new MessageStatusEntity
            {
                MessageId = emailMessage.Id,
                ClientId = emailMessage.ClientId,
                Reference = emailMessage.Reference,
                ExternalClientId = clientId,
                MessageType = _msgType,
                Status = status,
                ErrorMessage = errorMessage,
                CreatedAt = DateTimeOffset.UtcNow
            }, cancellationToken);
        }
    }
}
