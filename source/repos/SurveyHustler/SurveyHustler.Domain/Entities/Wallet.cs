using SurveyHustler.Domain.Common;

namespace SurveyHustler.Domain.Entities
{
    public class Wallet : AuditableBaseEntity
    {
        public decimal Balance { get; set; }
        public string PINHash { get; set; } = null!;
        public string Salt { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public bool AccountLimitReached => AccountDetails.Count > 2;
        public ApplicationUser User { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; } = [];
        public ICollection<AccountDetail> AccountDetails { get; } = [];
    }
}
