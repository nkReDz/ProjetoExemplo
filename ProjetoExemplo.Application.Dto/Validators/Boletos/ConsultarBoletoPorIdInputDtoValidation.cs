using FluentValidation;

namespace ProjetoExemplo.Application.Dto.Validators
{
    public class ConsultarBoletoPorIdInputDtoValidation : AbstractValidator<ConsultarBoletoPorIdInputDto>
    {
        public ConsultarBoletoPorIdInputDtoValidation()
        {
            ValidarId();
        }

        private void ValidarId()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Informe a id!");
        }
    }
}