namespace SurveyHustler.Domain.Entities
{
    public class TelegramUser
    {
        public long Id { get; set; } //this is the telegram user Id
        public DateTimeOffset LinkedAt = DateTimeOffset.Now;
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
    }
}
