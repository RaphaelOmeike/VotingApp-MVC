using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course?> GetAsync(Expression<Func<Course, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
