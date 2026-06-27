using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Codeteam.Domain.Process;
using Codeteam.Domain.Repositories;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Codeteam.Repository.EntityFramework.Repository;

public class GenericRepositoryEF<T> : IGenericRepository<T> where T : DomainObject
{
    private readonly DbContext _context;
    private readonly DbSet<T> _dbSet;
    private Guid _guid;

    public GenericRepositoryEF(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public Guid BeginTransaction()
    {
        _context.Database.BeginTransaction();
        _guid = Guid.NewGuid();
        return _guid;
    }

    public void CommitTransaction(Guid transactionId)
    {
        _context.Database.CurrentTransaction.Commit();
    }

    public void Commit()
    {
        throw new NotImplementedException();
    }

    public void RollbackTransaction(Guid transactionId)
    {
        throw new NotImplementedException();
    }

    public void Insert(T entity)
    {
        _dbSet.Add(entity);
    }

    public ValueTask InsertAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public void Update(T entity)
    {
        var oldEntity = _dbSet.Find(entity);
        _dbSet.Remove(oldEntity);
        _dbSet.Add(entity);
    }

    public Task<T> UpdateAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public bool Delete(T entity)
    {
        throw new NotImplementedException();
    }

    public Task<T> DeleteAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public T SelectFirst(Expression<Func<T, bool>> filter = null)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<T> Select(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int first = 0,
        int offset = 0)
    {
        throw new NotImplementedException();
    }

    public Task<T> SelectAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public T Select(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<T>> SelectAsync(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int first = 0,
        int offset = 0)
    {
        throw new NotImplementedException();
    }

    public IQueryable<T> Filter()
    {
        throw new NotImplementedException();
    }
}