using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;

namespace CodeCoffe.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();
        
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);

        // Add pipeline behaviors for MediatR (Logging, Validation, etc.)

        return services;
    }
}
