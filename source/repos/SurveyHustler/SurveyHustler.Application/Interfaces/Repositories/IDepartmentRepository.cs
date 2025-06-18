using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        Task<Department?> GetAsync(Expression<Func<Department, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
