using MediatR;
using ProjetoExemplo.Domain.Commands;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;
using ProjetoExemplo.Domain.Entities;
using ProjetoExemplo.Domain.Interfaces.UnitOfWork;

namespace ProjetoExemplo.Domain.CommandHandlers
{
    public class CadastrarBoletoCommandHandler : CommandHandler, IRequestHandler<CadastrarBoletoCommand, BoletoEntity>
    {
        public CadastrarBoletoCommandHandler(IUnitOfWork unitOfWork, IMediatorHandler bus,
        INotificationHandler<DomainNotification> notifications) : base(unitOfWork, bus, notifications) { }

        public Task<BoletoEntity> Handle(CadastrarBoletoCommand command, CancellationToken cancellationToken)
        {
            if (!IsCommandValid(command))
                return Task.FromResult((BoletoEntity)null);

            _unitOfWork.BoletoRepository.Add(command.BoletoNovo);

            Commit();

            return Task.FromResult(command.BoletoNovo);
        }
    }
}