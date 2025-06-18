using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface ISurveyRepository : IGenericRepository<Survey>
    {
        Task<Survey?> GetAsync(Expression<Func<Survey, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
