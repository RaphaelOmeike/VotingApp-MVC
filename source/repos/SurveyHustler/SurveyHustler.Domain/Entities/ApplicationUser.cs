using Microsoft.AspNetCore.Identity;
using SurveyHustler.Domain.Primitives;

namespace SurveyHustler.Domain.Entities
{
    public class ApplicationUser : IdentityUser, ISoftDeletable
    {
        public bool IsDeleted { get; set; } = default;
        public Wallet? Wallet { get; set; } = null!;
        public TelegramUser? TelegramUser { get; set; }
        public DateTimeOffset? DeletedOn { get; set; }

        //thinking of soft delete just for user
    }
}
