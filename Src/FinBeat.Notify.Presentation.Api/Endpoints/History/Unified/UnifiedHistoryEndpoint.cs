using System.Security.Claims;
using FinBeat.Notify.Domain.Models.Dto.History;
using FinBeat.Notify.Domain.Models.Intermediate.Requests;
using FinBeat.Notify.Domain.Utilities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using Utilities.Db.Abstractions.Models;
using Utilities.Db.Common.Models;

namespace FinBeat.Notify.Presentation.Api.Endpoints.History.Unified;

using Utilities;

internal static partial class UnifiedHistoryEndpoint
{
    public static IEndpointRouteBuilder MapUnifiedHistoryEndpoint(this IEndpointRouteBuilder builder)
    {
        builder.MapGet(string.Empty, GetUnifiedHistoryHandler)
            .WithName("GetUnifiedMessageHistory")
            .WithSummary("Get unified message history with optional MessageType filter")
            .WithDescription("Retrieves message history across all message types (Email, SMS, Push) with optional filtering by MessageType")
            .WithTags("Message History")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError)
            .AddValidationFilter();

        return builder;
    }

    private static async Task<Results<Ok<EntityBatch<UnifiedMessageHistoryResponse>>, ProblemHttpResult>> GetUnifiedHistoryHandler(
        [FromServices] IMediator mediator,
        [FromServices] IActivitySourceFactory activitySourceFactory,
        [AsParameters] PaginationUnifiedMessageQuery paginationQuery,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var activitySource = activitySourceFactory.Create(PresentationLayer.Name);
            using var activity = activitySource.StartActivity(ActivityKind.Client);
            activity?.SetTag("user", Guid.Empty.ToString());

            var pagination = new Pagination(
                paginationQuery.PageSize ?? 10,
                paginationQuery.Page ?? 1,
                paginationQuery.IncludeCount ?? false
            );

            // Determine which message types to query
            var messageType = paginationQuery.MessageType;

            var allMessages = new List<UnifiedMessageHistoryResponse>();

            // Query Email messages if needed
            if (string.IsNullOrWhiteSpace(messageType) || messageType.Equals("Email", StringComparison.OrdinalIgnoreCase))
            {
                var emailQueryExpr = MessageHistoryQueryBuilder.BuildEmailQuery(paginationQuery);

                var emailResult = await mediator.Send(
                    new HistoryEmailRequest(emailQueryExpr, new Pagination(int.MaxValue, 1, pagination.IncludeCount)),
                    cancellationToken
                );

                allMessages.AddRange(emailResult.Records.Select(Mapper.MapToUnifiedResponse));
            }
            else if (string.IsNullOrWhiteSpace(messageType) || messageType.Equals("Sms", StringComparison.OrdinalIgnoreCase))
            {
                var smsQueryExpr = MessageHistoryQueryBuilder.BuildSmsQuery(paginationQuery);

                var smsResult = await mediator.Send(
                    new HistorySmsRequest(smsQueryExpr, new Pagination(int.MaxValue, 1, pagination.IncludeCount)),
                    cancellationToken
                );

                allMessages.AddRange(smsResult.Records.Select(Mapper.MapToUnifiedResponse));
            }
            else if (string.IsNullOrWhiteSpace(messageType) || messageType.Equals("Push", StringComparison.OrdinalIgnoreCase))
            {
                var pushQueryExpr = MessageHistoryQueryBuilder.BuildPushQuery(paginationQuery);

                var pushResult = await mediator.Send(
                    new HistoryPushRequest(pushQueryExpr, new Pagination(int.MaxValue, 1, pagination.IncludeCount)),
                    cancellationToken
                );

                allMessages.AddRange(pushResult.Records.Select(Mapper.MapToUnifiedResponse));
            }

            // Sort by SendDate descending and apply pagination
            var sortedMessages = allMessages
                .OrderByDescending(m => m.SendDate)
                .ToList();

            var skipCount = (pagination.PageNumber - 1) * pagination.PageSize;
            var paginatedMessages = sortedMessages
                .Skip(skipCount)
                .Take(pagination.PageSize)
                .ToList();

            var result = new EntityBatch<UnifiedMessageHistoryResponse>(
                paginatedMessages,
                pagination.IncludeCount ? sortedMessages.Count : 0
            );

            return TypedResults.Ok(result);
        }
        catch (Exception ex)
        {
            return TypedResults.Problem(ex.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    [Mapper, ExcludeFromCodeCoverage]
    internal static partial class Mapper
    {
        [MapValue(nameof(UnifiedMessageHistoryResponse.MessageType), Use = nameof(Email))]
        public static partial UnifiedMessageHistoryResponse MapToUnifiedResponse(EmailHistoryResponse emailResponse);

        [MapValue(nameof(UnifiedMessageHistoryResponse.MessageType), Use = nameof(Sms))]
        [MapperIgnoreTarget(nameof(UnifiedMessageHistoryResponse.Bcc))]
        [MapperIgnoreTarget(nameof(UnifiedMessageHistoryResponse.Subject))]
        [MapperIgnoreTarget(nameof(UnifiedMessageHistoryResponse.IsBodyHtml))]
        public static partial UnifiedMessageHistoryResponse MapToUnifiedResponse(SmsHistoryResponse smsResponse);

        [MapValue(nameof(UnifiedMessageHistoryResponse.MessageType), Use = nameof(Push))]
        [MapperIgnoreTarget(nameof(UnifiedMessageHistoryResponse.Bcc))]
        [MapperIgnoreTarget(nameof(UnifiedMessageHistoryResponse.Subject))]
        [MapperIgnoreTarget(nameof(UnifiedMessageHistoryResponse.IsBodyHtml))]
        public static partial UnifiedMessageHistoryResponse MapToUnifiedResponse(PushHistoryResponse pushResponse);
        
        private static MessageType Email() => MessageType.Email;
        private static MessageType Sms() => MessageType.Sms;
        private static MessageType Push() => MessageType.Push;
    }
}
