using ProjetoExemplo.Application.Dto;

namespace ProjetoExemplo.Application.Interfaces
{
    public interface IBoletoAppService : IDisposable
    {
        BoletoOutputDto Cadastrar(CadastrarBoletoInputDto dto);
        BoletoOutputDto ConsultarPorId(ConsultarBoletoPorIdInputDto dto);
    }
}