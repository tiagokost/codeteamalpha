namespace Codeteam.Domain.Ports
{
    public interface Port
    {
    
        Port Initialize();
        object GetContainer();
    }
}
