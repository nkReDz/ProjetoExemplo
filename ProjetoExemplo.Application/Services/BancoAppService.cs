using AutoMapper;
using MediatR;
using ProjetoExemplo.Application.Dto;
using ProjetoExemplo.Application.Interfaces;
using ProjetoExemplo.Domain.Commands;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;
using ProjetoExemplo.Domain.Entities;
using ProjetoExemplo.Domain.Interfaces.UnitOfWork;

namespace ProjetoExemplo.Application.Services
{
    public class BancoAppService : GenericAppService, IBancoAppService
    {
        private readonly IMapper _mapper;

        public BancoAppService(IUnitOfWork unitOfWork, IMediatorHandler bus,
        INotificationHandler<DomainNotification> notifications, IMapper mapper) : base(unitOfWork, bus, notifications)
        {
            _mapper = mapper;
        }

        public BancoOutputDto Cadastrar(CadastrarBancoInputDto dto)
        {
            var bancoNovo = _mapper.Map<BancoEntity>(dto);
            var bancoCadastrado = UnitOfWork.BancoRepository.ObterPorIdOuCodigo(dto.Id, dto.CodigoBanco);
            var command = CadastrarBancoCommand.Factory(bancoCadastrado, bancoNovo);

            var response = Bus.SendCommand<BancoEntity>(command);

            return _mapper.Map<BancoOutputDto>(response.Result);
        }

        public List<BancoOutputDto> ConsultarTodos()
        {
            var listaBanco = UnitOfWork.BancoRepository.GetListAll().OrderBy(x => x.Id).ToList();
            var listaBancoOutput = _mapper.Map<List<BancoOutputDto>>(listaBanco);

            return listaBancoOutput;
        }

        public BancoOutputDto ConsultarPorCodigo(ConsultarBancoPorCodigoInputDto dto)
        {
            var banco = UnitOfWork.BancoRepository.ObterPorCodigo(dto.CodigoBanco);
            var bancoOutput = _mapper.Map<BancoOutputDto>(banco);

            if (bancoOutput == null)
                AdicionarNotificacao(nameof(dto.CodigoBanco),
                    $"Não foi encontrado um banco para o código {dto.CodigoBanco} informado!");

            return bancoOutput;
        }

        public void Dispose() => GC.SuppressFinalize(this);
    }
}