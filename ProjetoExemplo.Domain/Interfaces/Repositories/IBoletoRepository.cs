using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Domain.Interfaces.Repositories
{
    public interface IBoletoRepository : IRepository<BoletoEntity>
    {
        BoletoEntity GetById(int id);
    }
}