using SurveyHustler.Domain.Entities;
using System.Linq.Expressions;

namespace SurveyHustler.Application.Interfaces.Repositories
{
    public interface IUserRepository : IGenericRepository<ApplicationUser>
    {
        //Task<ApplicationUser?> GetAsync(Expression<Func<ApplicationUser, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
