using System.Reflection;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Placement;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Application.Users.TwoFactor;
using AiDocumentManager.Application.Users;
using AiDocumentManager.Application.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentManager.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationServiceCollectionExtensions).Assembly;

        services.AddScoped<AccessGuard>();
        services.AddScoped<PlacementGuard>();
        services.AddScoped<FolderPathResolver>();
        services.AddScoped<TwoFactorRequirement>();
        AddValidators(services, assembly);
        AddHandlers(services, assembly, typeof(ICommandHandler<,>), typeof(ValidatingCommandHandler<,>));
        AddHandlers(services, assembly, typeof(IQueryHandler<,>), typeof(ValidatingQueryHandler<,>));

        return services;
    }

    private static void AddValidators(IServiceCollection services, Assembly assembly)
    {
        foreach (var (implementation, contract) in FindImplementations(assembly, typeof(IValidator<>)))
        {
            services.AddScoped(contract, implementation);
        }
    }

    private static void AddHandlers(
        IServiceCollection services,
        Assembly assembly,
        Type handlerContract,
        Type validatingDecorator)
    {
        foreach (var (implementation, contract) in FindImplementations(assembly, handlerContract))
        {
            var decoratorType = validatingDecorator.MakeGenericType(contract.GenericTypeArguments);

            services.AddScoped(implementation);
            services.AddScoped(
                contract,
                provider => ActivatorUtilities.CreateInstance(
                    provider,
                    decoratorType,
                    provider.GetRequiredService(implementation)));
        }
    }

    private static IEnumerable<(Type Implementation, Type Contract)> FindImplementations(
        Assembly assembly,
        Type openContract)
    {
        return assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == openContract)
                .Select(contract => (type, contract)));
    }
}
