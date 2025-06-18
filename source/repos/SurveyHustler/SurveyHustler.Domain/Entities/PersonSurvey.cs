namespace SurveyHustler.Domain.Entities
{
    public class PersonSurvey
    {
        public Guid PersonId { get; set; }
        public Guid SurveyId { get; set; }
        public bool IsFilled { get; set; }
        public decimal AmountEarned { get; set; }
        public DateTimeOffset Date { get; set; } = DateTimeOffset.UtcNow;

    }
}
