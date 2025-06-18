using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class ConditionRepository : GenericRepository<Condition>, IConditionRepository
    {
        public ConditionRepository(ApplicationDbContext context) : base(context) { }
        public async Task<Condition?> GetAsync(Expression<Func<Condition, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Condition>()
                //.Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
