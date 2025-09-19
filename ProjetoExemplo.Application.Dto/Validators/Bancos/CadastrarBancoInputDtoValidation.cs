using FluentValidation;

namespace ProjetoExemplo.Application.Dto.Validators
{
    public class CadastrarBancoInputDtoValidation : AbstractValidator<CadastrarBancoInputDto>
    {
        public CadastrarBancoInputDtoValidation()
        {
            ValidarId();
            ValidarNomeBanco();
            ValidarCodigoBanco();
            ValidarPercentualJuros();
        }

        private void ValidarId()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Informe uma id válida!");
        }

        private void ValidarNomeBanco()
        {
            RuleFor(x => IsValorValido(x.NomeBanco))
                .Configure(x => x.PropertyName = "NomeBanco")
                .Equal(true)
                .WithMessage("Informe o nome do banco!");
        }

        private void ValidarCodigoBanco()
        {
            RuleFor(x => x.CodigoBanco)
                .GreaterThan(0)
                .WithMessage("Informe um código do banco válido!");
        }

        private void ValidarPercentualJuros()
        {
            RuleFor(x => x.PercentualJuros)
                .GreaterThan(0m)
                .WithMessage("Informe um percentual de juros válido!");
        }

        private static bool IsValorValido(string? valorEntrada)
        {
            return !string.IsNullOrEmpty(valorEntrada?.Trim());
        }
    }
}