using FluentValidation;

namespace ProjetoExemplo.Application.Dto.Validators
{
    public class CadastrarBoletoInputDtoValidation : AbstractValidator<CadastrarBoletoInputDto>
    {
        public CadastrarBoletoInputDtoValidation()
        {
            ValidarId();
            ValidarBancoId();
            ValidarNomePagador();
            ValidarCpfCnpjPagador();
            ValidarNomeBeneficiario();
            ValidarCpfCnpjBeneficiario();
            ValidarValor();
            ValidarDataVencimento();
        }

        private void ValidarId()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Informe a id!");
        }

        private void ValidarBancoId()
        {
            RuleFor(x => x.BancoId)
                .GreaterThan(0)
                .WithMessage("Informe a id do banco!");
        }

        private void ValidarNomePagador()
        {
            RuleFor(x => IsValorValido(x.NomePagador))
                .Configure(x => x.PropertyName = "NomePagador")
                .Equal(true)
                .WithMessage("Informe o nome do pagador!");
        }

        private void ValidarCpfCnpjPagador()
        {
            RuleFor(x => IsValorValido(x.CpfCnpjPagador))
                .Configure(x => x.PropertyName = "CpfCnpjPagador")
                .Equal(true)
                .WithMessage("Informe o CPF ou CNPJ do pagador!");
        }

        private void ValidarNomeBeneficiario()
        {
            RuleFor(x => IsValorValido(x.NomeBeneficiario))
                .Configure(x => x.PropertyName = "NomeBeneficiario")
                .Equal(true)
                .WithMessage("Informe o nome do beneficiário!");
        }

        private void ValidarCpfCnpjBeneficiario()
        {
            RuleFor(x => IsValorValido(x.CpfCnpjBeneficiario))
                .Configure(x => x.PropertyName = "CpfCnpjBeneficiario")
                .Equal(true)
                .WithMessage("Informe o CPF ou CNPJ do beneficiário!");
        }

        private void ValidarValor()
        {
            RuleFor(x => x.Valor)
                .GreaterThan(0m)
                .WithMessage("Informe o valor do boleto!");
        }

        private void ValidarDataVencimento()
        {
            RuleFor(x => x.DataVencimento)
                .GreaterThan(DateTime.MinValue)
                .WithMessage("Informe a data de vencimento!");
        }

        private static bool IsValorValido(string? valorEntrada)
        {
            return !string.IsNullOrEmpty(valorEntrada?.Trim());
        }
    }
}