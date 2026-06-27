namespace Codeteam.Domain.Process.Base
{
    public interface DomainProcess
    {
        void Execute();
        bool ProcessResultValidate();
        void Rollback();
    }
}
