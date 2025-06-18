using SurveyHustler.Domain.Common;
using SurveyHustler.Domain.Enums;

namespace SurveyHustler.Domain.Entities
{
    public class Transaction : AuditableBaseEntity
    {
        //work on this
        //public string TransactionReference { get; set; } = null!;
        public string? Message { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public Guid WalletId { get; set; }
        public Wallet Wallet { get; set; } = null!;
    }
}
