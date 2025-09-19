using ProjetoExemplo.Data.Contexts;
using ProjetoExemplo.Domain.Entities;
using ProjetoExemplo.Domain.Interfaces.Repositories;

namespace ProjetoExemplo.Data.Repositories
{
    public class BoletoRepository : AbstractRepository<BoletoEntity>, IBoletoRepository
    {
        public BoletoRepository(MainContext context) : base(context) { }

        public BoletoEntity GetById(int id)
        {
            return Set.FirstOrDefault(x => x.Id == id);
        }
    }
}