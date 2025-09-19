using MediatR;
using ProjetoExemplo.Domain.CommandValidations;
using ProjetoExemplo.Domain.Core.Commands;
using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Domain.Commands
{
    public class CadastrarBoletoCommand : Command, IRequest<BoletoEntity>
    {
        public BancoEntity BancoCadastrado { get; private set; }
        public BoletoEntity BoletoCadastrado { get; private set; }
        public BoletoEntity BoletoNovo { get; private set; }

        public static CadastrarBoletoCommand Factory(
        BancoEntity bancoCadastrado, BoletoEntity boletoCadastrado, BoletoEntity boletoNovo)
        {
            return new()
            {
                BancoCadastrado = bancoCadastrado,
                BoletoCadastrado = boletoCadastrado,
                BoletoNovo = boletoNovo,
            };
        }

        public override bool IsValid()
        {
            ValidationResult = new CadastrarBoletoCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}