using ProjetoExemplo.Data.Contexts;
using ProjetoExemplo.Data.Repositories;
using ProjetoExemplo.Domain.Interfaces.Repositories;
using ProjetoExemplo.Domain.Interfaces.UnitOfWork;

namespace ProjetoExemplo.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MainContext _context;

        private IBancoRepository _bancoRepository;
        private IBoletoRepository _boletoRepository;

        public UnitOfWork(MainContext context)
        {
            _context = context;
        }

        public IBancoRepository BancoRepository
        {
            get
            {
                _bancoRepository ??= new BancoRepository(_context);

                return _bancoRepository;
            }
        }

        public IBoletoRepository BoletoRepository
        {
            get
            {
                _boletoRepository ??= new BoletoRepository(_context);

                return _boletoRepository;
            }
        }

        public bool Commit()
            => _context.SaveChanges() > 0;

        public void Dispose()
            => _context.Dispose();

        public void Rollback()
            => _context.ChangeTracker
                .Entries()
                .ToList()
                .ForEach(x => x.Reload());
    }
}