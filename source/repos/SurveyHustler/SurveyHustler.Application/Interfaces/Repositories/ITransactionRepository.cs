using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface ITransactionRepository : IGenericRepository<Transaction>
    {
        Task<Transaction?> GetAsync(Expression<Func<Transaction, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
