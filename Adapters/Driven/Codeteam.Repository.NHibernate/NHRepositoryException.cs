using Codeteam.Domain.Exceptions;

namespace Codeteam.Repository.NHibernate
{
    public class NHRepositoryException : RepositoryException
    {
        public NHRepositoryException(string message) : base(message)
        {
        }
    }
}
