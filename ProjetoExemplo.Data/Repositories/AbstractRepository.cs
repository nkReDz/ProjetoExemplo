using Microsoft.EntityFrameworkCore;
using ProjetoExemplo.Data.Contexts;
using ProjetoExemplo.Domain.Core.Entities;
using ProjetoExemplo.Domain.Interfaces.Repositories;
using ProjetoExemplo.Util.Extensions;

namespace ProjetoExemplo.Data.Repositories
{
    public abstract class AbstractRepository<TEntity> : IRepository<TEntity> where TEntity : Entity
    {
        protected MainContext _context { get; set; }
        protected DbSet<TEntity> Set => _context.Set<TEntity>();

        public AbstractRepository(MainContext context)
        {
            _context = context;
        }

        public void Add(TEntity entity)
        {
            Set.Add(entity);
        }

        public void Delete(TEntity entity)
        {
            Set.Remove(entity);
        }

        public void Update(TEntity entity)
        {
            Set.Update(entity);
        }

        public void AddOrUpdate(TEntity entity)
        {
            Set.AddOrUpdate(entity);
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public IQueryable<TEntity> GetListAll()
        {
            return Set.AsQueryable();
        }
    }
}