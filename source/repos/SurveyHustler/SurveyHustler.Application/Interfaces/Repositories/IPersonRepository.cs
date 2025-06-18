using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IPersonRepository : IGenericRepository<Person>
    {
        Task<Person?> GetAsync(Expression<Func<Person, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
