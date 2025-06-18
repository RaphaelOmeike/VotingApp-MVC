using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface ICollegeRepository : IGenericRepository<College>
    {
        Task<College?> GetAsync(Expression<Func<College, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
