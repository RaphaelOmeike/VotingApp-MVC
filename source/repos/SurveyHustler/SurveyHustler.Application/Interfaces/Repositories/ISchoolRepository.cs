using SurveyHustler.Domain.Entities;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface ISchoolRepository : IGenericRepository<School>
    {
        Task<School?> GetByIdWithCollegeAsync(Guid id, CancellationToken cancellationToken);
    }
}
