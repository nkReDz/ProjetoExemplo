using ProjetoExemplo.Application.Dto;

namespace ProjetoExemplo.Application.Interfaces
{
    public interface IBancoAppService : IDisposable
    {
        BancoOutputDto Cadastrar(CadastrarBancoInputDto dto);
        List<BancoOutputDto> ConsultarTodos();
        BancoOutputDto ConsultarPorCodigo(ConsultarBancoPorCodigoInputDto dto);
    }
}