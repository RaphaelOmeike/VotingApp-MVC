using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IUndergradRepository : IGenericRepository<Undergrad>
    {
        Task<Undergrad?> GetAsync(Expression<Func<Undergrad, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
