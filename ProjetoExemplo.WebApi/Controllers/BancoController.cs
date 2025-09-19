using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoExemplo.Application.Dto;
using ProjetoExemplo.Application.Interfaces;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;

namespace ProjetoExemplo.WebApi.Controllers
{
    [Route("api/[controller]")]
    public class BancoController : AbstractController
    {
        private readonly IBancoAppService _bancoAppService;

        public BancoController(INotificationHandler<DomainNotification> notifications,
        IMediatorHandler mediator, IBancoAppService bancoAppService) : base(notifications, mediator)
        {
            _bancoAppService = bancoAppService;
        }

        [HttpGet("consultar-todos")]
        [ProducesResponseType(typeof(List<BancoOutputDto>), 200)]
        public IActionResult ConsultarTodos()
        {
            return Response(_bancoAppService.ConsultarTodos());
        }

        [HttpGet("consultar")]
        [ProducesResponseType(typeof(BancoOutputDto), 200)]
        public IActionResult ConsultarPorCodigo([FromQuery] ConsultarBancoPorCodigoInputDto dto)
        {
            if (!ModelState.IsValid)
                return ResponseError(dto);
                
            return Response(_bancoAppService.ConsultarPorCodigo(dto));
        }

        [HttpPost("cadastrar")]
        [ProducesResponseType(typeof(BancoOutputDto), 200)]
        public IActionResult Cadastrar([FromBody] CadastrarBancoInputDto dto)
        {
            if (!ModelState.IsValid)
                return ResponseError(dto);
                
            return Response(_bancoAppService.Cadastrar(dto));
        }
    }
}