using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DeVault.Application.Abstractions.Messaging
{
    public sealed class Dispatcher(IServiceProvider serviceProvider) : IDispatcher
    {
        public Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            // Ask C# for the ACTUAL runtime type of the command (e.g. CreateNoteCommand)
            var wrapperType = typeof(CommandHandlerWrapperImpl<,>).MakeGenericType(command.GetType(), typeof(TResponse));

            // Create the strongly-typed wrapper
            var wrapper = (CommandHandlerWrapper<TResponse>)Activator.CreateInstance(wrapperType)!;

            // Inside the wrapper, TCommand is now known
            return wrapper.HandleAsync(command, serviceProvider, ct);
        }

        public Task<TResponse> QueryAsync<TResponse>(IQuery<TResponse> query, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var wrapperType = typeof(QueryHandlerWrapperImpl<,>).MakeGenericType(query.GetType(), typeof(TResponse));

            var wrapper = (QueryHandlerWrapper<TResponse>)Activator.CreateInstance(wrapperType)!;

            return wrapper.HandleAsync(query, serviceProvider, ct);
        }

        private static async Task ValidateAsync<TRequest>(TRequest request, IServiceProvider sp, CancellationToken ct)
        {
            var validators = sp.GetServices<IValidator<TRequest>>().ToList();
            if (validators.Count == 0) return;

            var context = new ValidationContext<TRequest>(request);
            var results = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct)));

            var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

            if (failures.Count > 0)
                throw new ValidationException(failures);
        }

        // --- Wrappers that bridge runtime type -> compile-time generic type ---

        private abstract class CommandHandlerWrapper<TResponse>
        {
            public abstract Task<TResponse> HandleAsync(ICommand<TResponse> command, IServiceProvider sp, CancellationToken ct);
        }

        private sealed class CommandHandlerWrapperImpl<TCommand, TResponse> : CommandHandlerWrapper<TResponse>
            where TCommand : ICommand<TResponse>
        {
            public override async Task<TResponse> HandleAsync(ICommand<TResponse> command, IServiceProvider sp, CancellationToken ct)
            {
                var typedCommand = (TCommand)command;
                await ValidateAsync(typedCommand, sp, ct);

                var handler = sp.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
                return await handler.HandleAsync(typedCommand, ct);
            }
        }

        private abstract class QueryHandlerWrapper<TResponse>
        {
            public abstract Task<TResponse> HandleAsync(IQuery<TResponse> query, IServiceProvider sp, CancellationToken ct);
        }

        private sealed class QueryHandlerWrapperImpl<TQuery, TResponse> : QueryHandlerWrapper<TResponse>
            where TQuery : IQuery<TResponse>
        {
            public override async Task<TResponse> HandleAsync(IQuery<TResponse> query, IServiceProvider sp, CancellationToken ct)
            {
                var typedQuery = (TQuery)query;
                await ValidateAsync(typedQuery, sp, ct);

                var handler = sp.GetRequiredService<IQueryHandler<TQuery, TResponse>>();
                return await handler.HandleAsync(typedQuery, ct);
            }
        }
    }
}
