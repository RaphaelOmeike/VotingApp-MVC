using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(ApplicationDbContext context) : base(context) { }
        public async Task<Department?> GetAsync(Expression<Func<Department, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<Department>()
                //.Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
