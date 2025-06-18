using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IConditionRepository : IGenericRepository<Condition>
    {
        Task<Condition?> GetAsync(Expression<Func<Condition, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
