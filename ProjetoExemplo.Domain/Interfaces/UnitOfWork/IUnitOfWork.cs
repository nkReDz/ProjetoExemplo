using ProjetoExemplo.Domain.Interfaces.Repositories;

namespace ProjetoExemplo.Domain.Interfaces.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IBancoRepository BancoRepository { get; }
        IBoletoRepository BoletoRepository { get; }

        bool Commit();
        void Rollback();
    }
}