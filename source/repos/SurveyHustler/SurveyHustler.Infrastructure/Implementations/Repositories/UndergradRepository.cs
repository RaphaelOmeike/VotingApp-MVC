using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class UndergradRepository : GenericRepository<Undergrad>, IUndergradRepository
    {
        public UndergradRepository(ApplicationDbContext context) : base(context) { }
        public async Task<Undergrad?> GetAsync(Expression<Func<Undergrad, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Undergrad>()
                //.Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
