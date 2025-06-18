using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IWalletRepository : IGenericRepository<Wallet>
    {
        Task<Wallet?> GetAsync(Expression<Func<Wallet, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
