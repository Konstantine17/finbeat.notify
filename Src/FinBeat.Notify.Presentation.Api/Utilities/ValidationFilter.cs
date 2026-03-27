using FluentValidation;

namespace FinBeat.Notify.Presentation.Api.Utilities;

public class ValidationFilter(
    IActivitySourceFactory activitySourceFactory,
    IServiceProvider serviceProvider
) : IEndpointFilter
{
    private readonly ActivitySource _activitySource = activitySourceFactory.Create(PresentationLayer.Name);
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        using var activity = _activitySource.StartActivity(nameof(ValidationFilter));

        activity?.SetTag("request.path", context.HttpContext.Request.Path);
        for (var index = 0; index < context.Arguments.Count; index++)
        {
            var argument = context.Arguments[index];
            if (argument is null) continue;

            activity?.SetTag($"argument.type[{index}]", argument.GetType().FullName);
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (serviceProvider.GetService(validatorType) is not IValidator validator)
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Validator not found for argument type");
                break;
            }

            var ctxType = typeof(ValidationContext<>).MakeGenericType(argument.GetType());
            var ctx = Activator.CreateInstance(ctxType, argument) as IValidationContext;
            var results = await validator.ValidateAsync(ctx, context.HttpContext.RequestAborted);
            if (!results.IsValid)
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Validation failed for argument");
                return Results.ValidationProblem(results.ToDictionary());
            }
        }

        activity?.SetStatus(ActivityStatusCode.Ok);
        return await next(context);
    }
}

public static class ValidationFilterExtensions
{
    public static RouteHandlerBuilder AddValidationFilter(this RouteHandlerBuilder builder)
        => builder.AddEndpointFilter<ValidationFilter>();
}
