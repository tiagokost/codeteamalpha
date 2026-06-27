using System;
using Codeteam.Domain.Entities;
using Codeteam.Domain.Repositories;
using NHibernate;

namespace Codeteam.Repository.NHibernate.Repository
{
    public class CompanyAssociationTypeRepositoryHb : GenericRepositoryHb<CompanyAssociationType>, CompanyAssociationTypeRepository
    {
        public CompanyAssociationTypeRepositoryHb(ISession session) : base(session)
        {
        }

        public CompanyAssociationType SelectType(string typeName)
        {
            return this._session.Get<CompanyAssociationType>(typeName);
        }

        public CompanyAssociationType Select(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
