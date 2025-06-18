using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IPostgradRepository : IGenericRepository<Postgrad>
    {
        Task<Postgrad?> GetAsync(Expression<Func<Postgrad, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
