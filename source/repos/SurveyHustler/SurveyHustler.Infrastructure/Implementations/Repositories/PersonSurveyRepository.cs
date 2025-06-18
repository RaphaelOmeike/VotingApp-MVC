using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class PersonSurveyRepository : GenericRepository<PersonSurvey>, IPersonSurveyRepository
    {
        public PersonSurveyRepository(ApplicationDbContext context) : base(context) { }
        public async Task<PersonSurvey?> GetAsync(Expression<Func<PersonSurvey, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<PersonSurvey>()
                //.Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }
    }
}
