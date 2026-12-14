using DeVault.Application.Abstractions.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DeVault.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;
            services.AddScoped<IDispatcher, Dispatcher>();
            services.AddValidatorsFromAssembly(assembly);
            RegisterHandlers(services, assembly);
            return services;
        }

        private static void RegisterHandlers(IServiceCollection services, Assembly assembly)
        {
            var handlerDefenitions = new[]
            {
                typeof(ICommandHandler<,>),
                typeof(IQueryHandler<,>)
            };

            var concreteTypes = assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false });

            foreach (var implementationType in concreteTypes)
            {
                var matchingInterfaces = implementationType.GetInterfaces()
                    .Where(i => i.IsGenericType && handlerDefenitions.Contains(i.GetGenericTypeDefinition()));

                foreach (var interfaceType in matchingInterfaces)
                {
                    services.AddScoped(interfaceType, implementationType);
                }
            }
        }
    }
}
