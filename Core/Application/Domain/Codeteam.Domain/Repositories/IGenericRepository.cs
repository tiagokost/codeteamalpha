using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Codeteam.Domain.Process;

namespace Codeteam.Domain.Repositories
{
    public interface IGenericRepository<T>  where T: DomainObject 
    {
        Guid BeginTransaction();
        void CommitTransaction(Guid transactionId);
        void Commit();
        void RollbackTransaction(Guid transactionId);

        void Insert(T entity);
        ValueTask InsertAsync(T entity);
        void Update(T entity);
        Task<T> UpdateAsync(T entity);
        bool Delete(T entity);
        Task<T> DeleteAsync(T entity);
        T SelectFirst(Expression<Func<T, bool>> filter = null);
        IEnumerable<T> Select(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int first = 0, int offset = 0);
        Task<T> SelectAsync(Guid id);
        T Select(Guid id);
        Task<IEnumerable<T>> SelectAsync(
            Expression<Func<T, bool>> filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
            string includeProperties = "",
            int first = 0, int offset = 0);

        IQueryable<T> Filter();
    }
}
