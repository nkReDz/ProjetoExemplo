using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoExemplo.Application.Dto;
using ProjetoExemplo.Application.Interfaces;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;

namespace ProjetoExemplo.WebApi.Controllers
{
    [Route("api/[controller]")]
    public class BoletoController : AbstractController
    {
        private readonly IBoletoAppService _boletoAppService;

        public BoletoController(INotificationHandler<DomainNotification> notifications,
        IMediatorHandler mediator, IBoletoAppService boletoAppService) : base(notifications, mediator)
        {
            _boletoAppService = boletoAppService;
        }

        [HttpGet("consultar")]
        [ProducesResponseType(typeof(BoletoOutputDto), 200)]
        public IActionResult ConsultarPorId([FromQuery] ConsultarBoletoPorIdInputDto dto)
        {
            if (!ModelState.IsValid)
                return ResponseError(dto);

            return Response(_boletoAppService.ConsultarPorId(dto));
        }

        [HttpPost("cadastrar")]
        [ProducesResponseType(typeof(BoletoOutputDto), 200)]
        public IActionResult Cadastrar([FromBody] CadastrarBoletoInputDto dto)
        {
            if (!ModelState.IsValid)
                return ResponseError(dto);

            return Response(_boletoAppService.Cadastrar(dto));
        }
    }
}