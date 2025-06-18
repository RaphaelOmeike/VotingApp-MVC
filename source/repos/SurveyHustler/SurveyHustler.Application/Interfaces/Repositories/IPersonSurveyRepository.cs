using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IPersonSurveyRepository : IGenericRepository<PersonSurvey>
    {
        Task<PersonSurvey?> GetAsync(Expression<Func<PersonSurvey, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
