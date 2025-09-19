using MediatR;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Commands;
using ProjetoExemplo.Domain.Core.Notifications;
using ProjetoExemplo.Domain.Interfaces.UnitOfWork;

namespace ProjetoExemplo.Domain.CommandHandlers
{
    public class CommandHandler
    {
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly IMediatorHandler _bus;
        protected readonly DomainNotificationHandler _notifications;

        public CommandHandler(IUnitOfWork unitOfWork,
        IMediatorHandler bus, INotificationHandler<DomainNotification> notifications)
        {
            _bus = bus;
            _unitOfWork = unitOfWork;
            _notifications = (DomainNotificationHandler)notifications;
        }

        public bool Commit()
        {
            if (_notifications.HasNotifications())
                return false;

            if (_unitOfWork.Commit())
                return true;

            _unitOfWork.Rollback();
            _unitOfWork.Dispose();
            _bus.RaiseEvent(new DomainNotification("Commit", "Ocorreu uma falha ao salvar os dados!"));
            
            return false;
        }

        protected void NotifyValidationErrors(Command message)
        {
            foreach (var error in message.ValidationResult.Errors)
                _bus.RaiseEvent(new DomainNotification(message.MessageType, error.ErrorMessage));
        }

        protected bool IsCommandValid(Command command)
        {
            var isValid = command.IsValid();

            if (!isValid)
                NotifyValidationErrors(command);

            return isValid;
        }
    }
}