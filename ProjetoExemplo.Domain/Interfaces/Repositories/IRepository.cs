using ProjetoExemplo.Domain.Core.Entities;

namespace ProjetoExemplo.Domain.Interfaces.Repositories
{
    public interface IRepository<TEntity> : IDisposable where TEntity : Entity
    {
        void Add(TEntity entity);
        void Delete(TEntity entity);
        void Update(TEntity entity);
        void AddOrUpdate(TEntity entity);
        void SaveChanges();
        IQueryable<TEntity> GetListAll();
    }
}