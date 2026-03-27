using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FinBeat.Notify.Presentation.Api.DependencyInjections;

using Endpoints;
using Endpoints.Templates;

public static class EndpointValidatorsDependencyInjection
{
    private record ToRegister(
        Type InterfaceType,
        Type ValidatorType
    );

    public static IServiceCollection AddValidatorsFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        var validatorTypes = assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(IValidator<>))
                .Select(interfaceType => new ToRegister(interfaceType, type))
            )
            .ToList();

        foreach (var vt in validatorTypes)
            services.TryAddScoped(vt.InterfaceType, vt.ValidatorType);

        return services;
    }
}
