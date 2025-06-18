namespace SurveyHustler.Domain.Primitives
{
    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }

        DateTimeOffset? DeletedOn { get; set; }
    }
}
