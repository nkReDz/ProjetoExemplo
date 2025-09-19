using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Domain.Interfaces.Repositories
{
    public interface IBancoRepository : IRepository<BancoEntity>
    {
        BancoEntity GetById(int id);
        BancoEntity ObterPorCodigo(int codigoBanco);
        BancoEntity ObterPorIdOuCodigo(int id, int codigoBanco);
    }
}