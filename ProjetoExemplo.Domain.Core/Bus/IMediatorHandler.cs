using MediatR;
using ProjetoExemplo.Domain.Core.Commands;
using ProjetoExemplo.Domain.Core.Events;

namespace ProjetoExemplo.Domain.Core.Bus
{
    public interface IMediatorHandler
    {
        Task SendCommand<T>(T command) where T : Command;
        Task<T> SendCommand<T>(IRequest<T> command);
        Task RaiseEvent<T>(T @event) where T : Event;
    }
}