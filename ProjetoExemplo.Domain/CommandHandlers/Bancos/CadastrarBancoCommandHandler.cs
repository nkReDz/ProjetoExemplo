using MediatR;
using ProjetoExemplo.Domain.Commands;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;
using ProjetoExemplo.Domain.Entities;
using ProjetoExemplo.Domain.Interfaces.UnitOfWork;

namespace ProjetoExemplo.Domain.CommandHandlers
{
    public class CadastrarBancoCommandHandler : CommandHandler, IRequestHandler<CadastrarBancoCommand, BancoEntity>
    {
        public CadastrarBancoCommandHandler(IUnitOfWork unitOfWork, IMediatorHandler bus,
        INotificationHandler<DomainNotification> notifications) : base(unitOfWork, bus, notifications) { }

        public Task<BancoEntity> Handle(CadastrarBancoCommand command, CancellationToken cancellationToken)
        {
            if (!IsCommandValid(command))
                return Task.FromResult((BancoEntity)null);

            _unitOfWork.BancoRepository.Add(command.BancoNovo);
            
            Commit();

            return Task.FromResult(command.BancoNovo);
        }
    }
}