using ProjetoExemplo.Data.Contexts;
using ProjetoExemplo.Domain.Entities;
using ProjetoExemplo.Domain.Interfaces.Repositories;

namespace ProjetoExemplo.Data.Repositories
{
    public class BancoRepository : AbstractRepository<BancoEntity>, IBancoRepository
    {
        public BancoRepository(MainContext context) : base(context) { }

        public BancoEntity GetById(int id)
        {
            return Set.FirstOrDefault(x => x.Id == id);
        }

        public BancoEntity ObterPorCodigo(int codigoBanco)
        {
            return Set.FirstOrDefault(x => x.CodigoBanco == codigoBanco);
        }

        public BancoEntity ObterPorIdOuCodigo(int id, int codigoBanco)
        {
            return Set.FirstOrDefault(x => x.Id == id || x.CodigoBanco == codigoBanco);
        }
    }
}