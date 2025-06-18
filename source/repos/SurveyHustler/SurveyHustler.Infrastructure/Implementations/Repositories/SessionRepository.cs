using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Application.Specifications;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<Session?> GetByIdWithSchoolAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await FindWithSpecificationPattern(new SessionByIdWithSchoolSpecification(id))
                .FirstOrDefaultAsync(cancellationToken);
            //return await _context.Sessions
            //    .Include(x => x.Schools)
            //    .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }
    }
}
