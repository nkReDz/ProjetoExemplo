using FluentValidation;
using ProjetoExemplo.Domain.Commands;
using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Domain.CommandValidations
{
    public class CadastrarBancoCommandValidation : AbstractValidator<CadastrarBancoCommand>
    {
        public CadastrarBancoCommandValidation()
        {
            ValidarBancoExistente();

            ValidarId();
            ValidarNomeBanco();
            ValidarCodigoBanco();
            ValidarPercentualJuros();
        }

        private void ValidarId()
        {
            RuleFor(x => x.BancoNovo.Id)
                .GreaterThan(0)
                .WithMessage("Informe uma id válida!");
        }

        private void ValidarBancoExistente()
        {
            RuleFor(x => x.BancoCadastrado)
                .Null()
                .WithMessage(x => ObterMensagemPersonalizada(x.BancoCadastrado, x.BancoNovo));
        }

        private string ObterMensagemPersonalizada(BancoEntity bancoCadastrado, BancoEntity bancoNovo)
        {
            var isIdBancoCadastrado = bancoCadastrado.Id == bancoNovo.Id;
            var mensagem = isIdBancoCadastrado
                ? "Já existe um banco cadastrado para a id informada!"
                : "Já existe um banco cadastrado para o código do banco informado!";

            return mensagem;
        }

        private void ValidarNomeBanco()
        {
            RuleFor(x => IsValorValido(x.BancoNovo.NomeBanco))
                .Configure(x => x.PropertyName = "NomeBanco")
                .Equal(true)
                .WithMessage("Informe o nome do banco!");
        }

        private void ValidarCodigoBanco()
        {
            RuleFor(x => x.BancoNovo.CodigoBanco)
                .GreaterThan(0)
                .WithMessage("Informe um código do banco válido!");
        }

        private void ValidarPercentualJuros()
        {
            RuleFor(x => x.BancoNovo.PercentualJuros)
                .GreaterThan(0m)
                .WithMessage("Informe um percentual de juros válido!");
        }

        private static bool IsValorValido(string? valorEntrada)
        {
            return !string.IsNullOrEmpty(valorEntrada?.Trim());
        }
    }
}