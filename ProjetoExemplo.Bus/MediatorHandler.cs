using MediatR;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Commands;
using ProjetoExemplo.Domain.Core.Events;

namespace ProjetoExemplo.Bus
{
    public class MediatorHandler : IMediatorHandler
    {
        private readonly IMediator _mediator;

        public MediatorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task SendCommand<T>(T command) where T : Command
        {
            return _mediator.Send(command);
        }

        public Task<T> SendCommand<T>(IRequest<T> command)
        {
            return _mediator.Send(command);
        }

        public Task RaiseEvent<T>(T @event) where T : Event
        {
            return _mediator.Publish(@event);
        }
    }
}