using SurveyHustler.Domain.Entities;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<Session?> GetByIdWithSchoolAsync(Guid id, CancellationToken cancellationToken);
    }
}
