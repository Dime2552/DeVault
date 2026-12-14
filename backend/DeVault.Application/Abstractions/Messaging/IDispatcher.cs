using System;
using System.Collections.Generic;
using System.Text;

namespace DeVault.Application.Abstractions.Messaging
{
    public interface IDispatcher
    {
        Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken ct = default);
        Task<TResponse> QueryAsync<TResponse>(IQuery<TResponse> query, CancellationToken ct = default);
    }
}
