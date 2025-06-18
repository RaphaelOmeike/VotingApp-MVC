using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Application.Specifications;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class SchoolRepository : GenericRepository<School>, ISchoolRepository
    {
        public SchoolRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<School?> GetByIdWithCollegeAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await FindWithSpecificationPattern(new SchoolByIdWithCollegeSpecification(id))
                .FirstOrDefaultAsync(cancellationToken);
        }

    }
}
