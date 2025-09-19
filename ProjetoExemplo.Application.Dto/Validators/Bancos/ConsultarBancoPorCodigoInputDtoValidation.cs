using FluentValidation;

namespace ProjetoExemplo.Application.Dto.Validators
{
    public class ConsultarBancoPorCodigoInputDtoValidation : AbstractValidator<ConsultarBancoPorCodigoInputDto>
    {
        public ConsultarBancoPorCodigoInputDtoValidation()
        {
            ValidarCodigoBanco();
        }

        private void ValidarCodigoBanco()
        {
            RuleFor(x => x.CodigoBanco)
                .GreaterThan(0)
                .WithMessage("Informe o código do banco!");
        }
    }
}