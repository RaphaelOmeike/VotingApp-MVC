namespace SurveyHustler.Domain.Common
{
    public abstract class AuditableBaseEntity
    {
        //level//persontype   /shortcode course//dept//college   //if special gender  --condition naming format
        public Guid Id { get; private init; } = Guid.NewGuid();
        public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

        //public bool IsDeleted { get; set; } = default;//probably to put it here
        //learning to implement soft delete
        public DateTimeOffset LastModified { get; private set; } = DateTimeOffset.UtcNow;
        public void UpdateLastModified()
        {
            LastModified = DateTimeOffset.UtcNow;
        }
    }
}
