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
    public class BoletoAppService : GenericAppService, IBoletoAppService
    {
        private readonly IMapper _mapper;

        public BoletoAppService(IUnitOfWork unitOfWork, IMediatorHandler bus,
        INotificationHandler<DomainNotification> notifications, IMapper mapper) : base(unitOfWork, bus, notifications)
        {
            _mapper = mapper;
        }

        public BoletoOutputDto Cadastrar(CadastrarBoletoInputDto dto)
        {
            var boletoNovo = _mapper.Map<BoletoEntity>(dto);
            var boletoCadastrado = UnitOfWork.BoletoRepository.GetById(dto.Id);
            var bancoCadastrado = UnitOfWork.BancoRepository.GetById(dto.BancoId);
            var command = CadastrarBoletoCommand.Factory(bancoCadastrado, boletoCadastrado, boletoNovo);

            var response = Bus.SendCommand<BoletoEntity>(command);

            return _mapper.Map<BoletoOutputDto>(response.Result);
        }

        public BoletoOutputDto ConsultarPorId(ConsultarBoletoPorIdInputDto dto)
        {
            var boleto = UnitOfWork.BoletoRepository.GetById(dto.Id);

            AtualizarInformacoesBoleto(boleto);
            
            var boletoOutput = _mapper.Map<BoletoOutputDto>(boleto);

            if (boletoOutput == null)
                AdicionarNotificacao(nameof(dto.Id),
                    $"Não foi encontrado um boleto para a id {dto.Id} informada!");

            return boletoOutput;
        }

        public void Dispose() => GC.SuppressFinalize(this);

        private void AtualizarInformacoesBoleto(BoletoEntity boleto)
        {
            if (boleto == null)
                return;

            boleto.Banco = UnitOfWork.BancoRepository.GetById(boleto.BancoId);
            boleto.Valor = Math.Round(CalcularValorJuros(boleto), 2);
        }

        private decimal CalcularValorJuros(BoletoEntity boleto)
        {
            if (boleto.DataVencimento >= DateTime.Today)
                return boleto.Valor;

            return boleto.Valor + (boleto.Valor * (boleto.Banco.PercentualJuros / 100));
        }
    }
}