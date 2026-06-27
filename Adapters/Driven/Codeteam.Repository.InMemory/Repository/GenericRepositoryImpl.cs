using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Codeteam.Domain.Process;
using Codeteam.Domain.Repositories;

namespace Codeteam.Repository.InMemory.Repository
{
    public class GenericRepositoryImpl<T> : IGenericRepository<T> where T : DomainObject
    {
        protected readonly IList<T> repository = new List<T>();

        public void BeginTransaction()
        {
            throw new NotImplementedException();
        }

        public void Commit()
        {
            throw new NotImplementedException();
        }

        public void CommitTransaction()
        {
            throw new NotImplementedException();
        }

        public void CommitTransaction(Guid transactionId)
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

        public IQueryable<T> Filter()
        {
            throw new NotImplementedException();
        }

        public void Insert(T entity)
        {
            repository.Add(entity);
        }

        public ValueTask InsertAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public void RollbackTransaction(Guid transactionId)
        {
            throw new NotImplementedException();
        }

        public Task<T> Select(Guid id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<T> Select(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int first = 0, int offset = 0)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<T>> SelectAsync(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int first = 0, int offset = 0)
        {
            IQueryable<T> query = repository.AsQueryable();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (offset > 0)
            {
                query = query.Skip(offset);
            }
            if (first > 0)
            {
                query = query.Take(first);
            }

            if (orderBy != null)
            {
                return await Task.Run(()=> orderBy(query).ToList());
            }
            else
            {
                return await Task.Run(()=> query.ToList());
            }
        }

        public Task<T> SelectAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public T SelectFirst(Expression<Func<T, bool>> filter = null)
        {
            var select = SelectAsync(filter);
            return select.Result.FirstOrDefault();
        }

        public void Update(T entity)
        {
            throw new NotImplementedException();
        }

        public Task<T> UpdateAsync(T entity)
        {
            throw new NotImplementedException();
        }

        Guid IGenericRepository<T>.BeginTransaction()
        {
            throw new NotImplementedException();
        }

        T IGenericRepository<T>.Select(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
