using MediatR;
using ProjetoExemplo.Domain.CommandValidations;
using ProjetoExemplo.Domain.Core.Commands;
using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Domain.Commands
{
    public class CadastrarBancoCommand : Command, IRequest<BancoEntity>
    {
        public BancoEntity BancoCadastrado { get; private set; }
        public BancoEntity BancoNovo { get; private set; }

        public static CadastrarBancoCommand Factory(BancoEntity bancoCadastrado, BancoEntity bancoNovo)
        {
            return new()
            {
                BancoCadastrado = bancoCadastrado,
                BancoNovo = bancoNovo,
            };
        }

        public override bool IsValid()
        {
            ValidationResult = new CadastrarBancoCommandValidation().Validate(this);
            return ValidationResult.IsValid;
        }
    }
}