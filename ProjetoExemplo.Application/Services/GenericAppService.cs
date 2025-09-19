using MediatR;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;
using ProjetoExemplo.Domain.Interfaces.UnitOfWork;

namespace ProjetoExemplo.Application.Services
{
    public class GenericAppService
    {
        internal IUnitOfWork UnitOfWork { get; set; }
        internal IMediatorHandler Bus { get; set; }
        internal DomainNotificationHandler Notifications { get; set; }

        public GenericAppService(IUnitOfWork unitOfWork,
        IMediatorHandler bus, INotificationHandler<DomainNotification> notifications)
        {
            Bus = bus;
            UnitOfWork = unitOfWork;
            Notifications = (DomainNotificationHandler)notifications;
        }

        protected bool IsValidOperation()
        {
            return !Notifications.HasNotifications();
        }

        protected Task AdicionarNotificacao(string chave, string mensagem)
        {
            return Notifications.Handle(new DomainNotification(chave, mensagem), CancellationToken.None);
        }
    }
}