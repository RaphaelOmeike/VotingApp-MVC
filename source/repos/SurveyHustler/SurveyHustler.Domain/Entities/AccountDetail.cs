using SurveyHustler.Domain.Common;

namespace SurveyHustler.Domain.Entities
{
    public class AccountDetail : AuditableBaseEntity
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public Guid WalletId { get; set; }
        public Wallet Wallet { get; set; } = null!;
    }
}
