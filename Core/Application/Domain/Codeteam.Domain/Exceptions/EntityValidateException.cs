namespace Codeteam.Domain.Exceptions
{
    internal class EntityValidateException : DomainException
    {
        public EntityValidateException(string message) : base(message)
        {
        }
    }
}
