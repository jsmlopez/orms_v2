namespace ORMS.Application.Interfaces
{
    public interface IAuditService
    {
        void Log(string message);
    }
}