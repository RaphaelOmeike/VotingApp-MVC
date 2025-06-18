using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class PostgradRepository : GenericRepository<Postgrad>, IPostgradRepository
    {
        public PostgradRepository(ApplicationDbContext context) : base(context) { }
        public async Task<Postgrad?> GetAsync(Expression<Func<Postgrad, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Postgrad>()
                //.Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
