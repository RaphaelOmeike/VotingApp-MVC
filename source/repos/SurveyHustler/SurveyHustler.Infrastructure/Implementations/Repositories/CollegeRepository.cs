using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class CollegeRepository : GenericRepository<College>, ICollegeRepository
    {
        public CollegeRepository(ApplicationDbContext context) :base(context) { }
        public async Task<College?> GetAsync(Expression<Func<College, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<College>()
                //.Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
