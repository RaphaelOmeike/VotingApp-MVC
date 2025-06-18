using SurveyHustler.Domain.Common;

namespace SurveyHustler.Domain.Entities
{
    public class School : AuditableBaseEntity
    {
        public string ShortCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string EmailDomain { get; set; } = string.Empty;
        public Guid CurrentSessionId { get; set; }
        public Session CurrentSession { get; set; } = null!;
        public ICollection<College> Colleges { get; } = []; //no navigation to dependent? wicked me
        public ICollection<Undergrad> Undergrads { get; } = [];
        public ICollection<Postgrad> Postgrad { get; } = [];
        public ICollection<Lecturer> Lecturers { get; } = [];

        private School(string shortCode, string name, string? description, string emailDomain, Guid currentSessionId)
        {
            ShortCode = shortCode;
            Name = name;
            Description = description;
            EmailDomain = emailDomain;
            CurrentSessionId = currentSessionId;
        }

        private School()
        {}

        public static School Create(
            string shortCode, 
            string name, 
            string? description,
            string emailDomain,
            Guid currentSessionId)
        {
            return new School(shortCode, name, description, emailDomain, currentSessionId);
        }

        public void UpdateCurrentSession(Guid currentSessionId)
        {
            CurrentSessionId = currentSessionId;
        }
    }
}
