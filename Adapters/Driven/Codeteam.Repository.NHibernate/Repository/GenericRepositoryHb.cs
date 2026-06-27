using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Codeteam.Domain.Process;
using Codeteam.Domain.Repositories;
using NHibernate;

namespace Codeteam.Repository.NHibernate.Repository
{
    public class GenericRepositoryHb<T> : IGenericRepository<T> where T : DomainObject
    {
        protected ISession _session;
        protected Dictionary<Guid, ITransaction> transactions = new Dictionary<Guid, ITransaction>();
        public Guid BeginTransaction()
        {
            var id = Guid.NewGuid();

            this.transactions.Add(id, _session.BeginTransaction());
            return id;
        }

        public void CommitTransaction(Guid transactionId)
        {
            this._session.Flush();
            this.transactions[transactionId]?.Commit();
            this.transactions.Remove(transactionId);
        }

        public GenericRepositoryHb(ISession session)
        {
            this._session = session;
        }
        public bool Delete(T entity)
        {
            _session.Delete(entity);
            return true;
        }

        public Task<T> DeleteAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public void Insert(T entity)
        {
            _session.Save(entity);
        }

        public ValueTask InsertAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<T>> SelectAsync(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int first = 0, int offset = 0)
        {
            return Task.Run(() => Select(filter));
        }

        public IEnumerable<T> Select(Expression<Func<T, bool>> filter = null)
        {
            if (filter == null) return _session.Query<T>().ToArray();
            return _session.Query<T>().Where(filter).ToArray();
        }

        public T SelectFirst(Expression<Func<T, bool>> filter = null)
        {
            if (filter != null)
                return _session.Query<T>().FirstOrDefault(filter);
            else
                return _session.Query<T>().FirstOrDefault();
        }

        public void Update(T entity)
        {
            _session.Update(entity);
        }

        public Task<T> UpdateAsync(T entity)
        {
            return new Task<T>(() =>
            {
                _session.Update(entity);
                return entity;
            });
        }

        public Task<T> Select(Guid id)
        {
            return Task.Run(() => _session.Get<T>(id));
        }

        public IEnumerable<T> Select(Expression<Func<T, bool>> filter = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string includeProperties = "", int first = 0, int offset = 0)
        {
            if (filter == null) return _session.Query<T>();
            return _session.Query<T>().Where(filter);
        }

        public void Commit()
        {
            _session.Flush();
        }

        public void RollbackTransaction(Guid transactionId)
        {
            var transaction = transactions[transactionId];
            if (transaction != null)
                transactions[transactionId].Rollback();
        }

        public Task<T> SelectAsync(Guid id)
        {
            return Task.Run(() => _session.Get<T>(id));
        }

        T IGenericRepository<T>.Select(Guid id)
        {
            return _session.Get<T>(id);
        }

        public virtual IQueryable<T> Filter()
        {
            return _session.Query<T>();
        }
    }
}
