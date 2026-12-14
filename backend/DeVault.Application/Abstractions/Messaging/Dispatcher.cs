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

        // --- Wrappers that bridge runtime type -> compile-time generic type ---

        private abstract class CommandHandlerWrapper<TResponse>
        {
            public abstract Task<TResponse> HandleAsync(ICommand<TResponse> command, IServiceProvider sp, CancellationToken ct);
        }

        private sealed class CommandHandlerWrapperImpl<TCommand, TResponse> : CommandHandlerWrapper<TResponse>
            where TCommand : ICommand<TResponse>
        {
            public override Task<TResponse> HandleAsync(ICommand<TResponse> command, IServiceProvider sp, CancellationToken ct)
            {
                var handler = sp.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
                return handler.HandleAsync((TCommand)command, ct);
            }
        }

        private abstract class QueryHandlerWrapper<TResponse>
        {
            public abstract Task<TResponse> HandleAsync(IQuery<TResponse> query, IServiceProvider sp, CancellationToken ct);
        }

        private sealed class QueryHandlerWrapperImpl<TQuery, TResponse> : QueryHandlerWrapper<TResponse>
            where TQuery : IQuery<TResponse>
        {
            public override Task<TResponse> HandleAsync(IQuery<TResponse> query, IServiceProvider sp, CancellationToken ct)
            {
                var handler = sp.GetRequiredService<IQueryHandler<TQuery, TResponse>>();
                return handler.HandleAsync((TQuery)query, ct);
            }
        }
    }
}
