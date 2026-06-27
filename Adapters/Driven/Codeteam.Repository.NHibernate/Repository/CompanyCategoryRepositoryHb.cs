using System;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;
using NHibernate;

namespace Codeteam.Repository.NHibernate.Repository
{
    public class CompanyCategoryRepositoryHb : GenericRepositoryHb<CompanyCategory>, CompanyCategoryRepository
    {
        public CompanyCategoryRepositoryHb(ISession session) : base(session)
        {
        }

        public CompanyCategory SelectCategory(string name)
        {
            return this._session.Get<CompanyCategory>(name);
        }

        public CompanyCategory Select(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
