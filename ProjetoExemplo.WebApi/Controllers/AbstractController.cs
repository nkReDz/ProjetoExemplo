using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;

namespace ProjetoExemplo.WebApi.Controllers
{
    [ApiController]
    public abstract class AbstractController : ControllerBase
    {
        private readonly DomainNotificationHandler _notifications;
        private readonly IMediatorHandler _mediator;

        protected AbstractController(
        INotificationHandler<DomainNotification> notifications, IMediatorHandler mediator)
        {
            _notifications = (DomainNotificationHandler)notifications;
            _mediator = mediator;
        }

        protected IEnumerable<DomainNotification> Notifications => _notifications.GetNotifications();

        protected bool IsValidOperation()
        {
            return !_notifications.HasNotifications();
        }

        protected new IActionResult Response(object result = null)
        {
            if (IsValidOperation())
                return Ok(new { success = true, data = result });

            return BadRequest(new { success = false, errors = _notifications.GetNotifications().Select(x => x.Value) });
        }

        protected void NotifyModelStateErrors()
        {
            var errors = ModelState.Values.SelectMany(x => x.Errors);
            foreach (var error in errors)
            {
                var errorMsg = error.Exception?.Message ?? error.ErrorMessage;
                NotifyError("", errorMsg);
            }
        }

        protected void AddIdentityErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
                NotifyError(result.ToString(), error.Description);
        }

        protected void NotifyError(string code, string message)
        {
            _mediator.RaiseEvent(new DomainNotification(code, message));
        }

        protected IActionResult ResponseError<T>(T dto)
        {
            NotifyModelStateErrors();

            return Response(dto);
        }
    }
}