using SurveyHustler.Domain.Entities;

namespace SurveyHustler.Application.Specifications
{
    public class UsersWithWalletSpecification : BaseSpecification<ApplicationUser>
    {
        public UsersWithWalletSpecification()
        {
            AddInclude(x => x.Wallet);
        }
    }
}
