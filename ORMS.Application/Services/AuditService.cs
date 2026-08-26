using ORMS.Application.Interfaces;
using ORMS.Application.Session;
using ORMS.Domain.Interfaces;

namespace ORMS.Application.Services
{
    public class AuditService : IAuditService
    {
        private readonly IAuditRepository _auditRepository;

        public AuditService(IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }

        public void Log(string description)
        {
            _auditRepository.Log(description, CurrentSession.UserID);
        }
    }
}