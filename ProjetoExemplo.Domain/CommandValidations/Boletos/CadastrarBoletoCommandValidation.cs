using FluentValidation;
using ProjetoExemplo.Domain.Commands;

namespace ProjetoExemplo.Domain.CommandValidations
{
    public class CadastrarBoletoCommandValidation : AbstractValidator<CadastrarBoletoCommand>
    {
        public CadastrarBoletoCommandValidation()
        {
            ValidarBancoExistente();
            ValidarBoletoExistente();

            ValidarId();
            ValidarBancoId();
            ValidarNomePagador();
            ValidarCpfCnpjPagador();
            ValidarNomeBeneficiario();
            ValidarCpfCnpjBeneficiario();
            ValidarValor();
            ValidarDataVencimento();
        }

        private void ValidarBancoExistente()
        {
            RuleFor(x => x.BancoCadastrado)
                .NotNull()
                .WithMessage("Não há banco cadastrado com a id do banco informada!");
        }

        private void ValidarBoletoExistente()
        {
            RuleFor(x => x.BoletoCadastrado)
                .Null()
                .WithMessage("Já existe um boleto cadastrado para a id informada!");
        }

        private void ValidarId()
        {
            RuleFor(x => x.BoletoNovo.Id)
                .GreaterThan(0)
                .WithMessage("Informe a id!");
        }

        private void ValidarBancoId()
        {
            RuleFor(x => x.BoletoNovo.BancoId)
                .GreaterThan(0)
                .WithMessage("Informe a id do banco!");
        }

        private void ValidarNomePagador()
        {
            RuleFor(x => IsValorValido(x.BoletoNovo.NomePagador))
                .Configure(x => x.PropertyName = "NomePagador")
                .Equal(true)
                .WithMessage("Informe o nome do pagador!");
        }

        private void ValidarCpfCnpjPagador()
        {
            RuleFor(x => IsValorValido(x.BoletoNovo.CpfCnpjPagador))
                .Configure(x => x.PropertyName = "CpfCnpjPagador")
                .Equal(true)
                .WithMessage("Informe o CPF ou CNPJ do pagador!");
        }

        private void ValidarNomeBeneficiario()
        {
            RuleFor(x => IsValorValido(x.BoletoNovo.NomeBeneficiario))
                .Configure(x => x.PropertyName = "NomeBeneficiario")
                .Equal(true)
                .WithMessage("Informe o nome do beneficiário!");
        }

        private void ValidarCpfCnpjBeneficiario()
        {
            RuleFor(x => IsValorValido(x.BoletoNovo.CpfCnpjBeneficiario))
                .Configure(x => x.PropertyName = "CpfCnpjBeneficiario")
                .Equal(true)
                .WithMessage("Informe o CPF ou CNPJ do beneficiário!");
        }

        private void ValidarValor()
        {
            RuleFor(x => x.BoletoNovo.Valor)
                .GreaterThan(0m)
                .WithMessage("Informe o valor do boleto!");
        }

        private void ValidarDataVencimento()
        {
            RuleFor(x => x.BoletoNovo.DataVencimento)
                .GreaterThan(DateTime.MinValue)
                .WithMessage("Informe a data de vencimento!");
        }

        private static bool IsValorValido(string? valorEntrada)
        {
            return !string.IsNullOrEmpty(valorEntrada?.Trim());
        }
    }
}