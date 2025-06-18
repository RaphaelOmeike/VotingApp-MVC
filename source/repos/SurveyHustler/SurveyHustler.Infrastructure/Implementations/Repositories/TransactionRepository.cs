using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ApplicationDbContext context) : base(context) { }
        public async Task<Transaction?> GetAsync(Expression<Func<Transaction, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Transaction>()
                //.Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
