using Microsoft.EntityFrameworkCore;
using SurveyHustler.Application.Interfaces.Repositories;
using SurveyHustler.Application.Specifications;
using SurveyHustler.Domain.Entities;
using SurveyHustler.Infrastructure.Persistence.Contexts;
using System.Linq;
using System.Linq.Expressions;

namespace SurveyHustler.Infrastructure.Implementations.Repositories
{
    public class UserRepository : GenericRepository<ApplicationUser>, IUserRepository
    {
        //use specification if you want something special
        public UserRepository(ApplicationDbContext context) : base(context) { }

        public async Task<ApplicationUser?> GetWithWalletAsync(Expression<Func<ApplicationUser, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _context.Set<ApplicationUser>()
                .Include(x => x.Wallet)
                .FirstOrDefaultAsync(predicate, cancellationToken);
        }

        //public void Remove(ApplicationUser user)
        //{
        //    var entityEntry = _context.Users.Update(user);
        //    entityEntry.Property(nameof(ApplicationUser.IsDeleted)).CurrentValue = true;
        //}

    }
}
