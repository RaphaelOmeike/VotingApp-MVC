using SurveyHustler.Domain.Common;
using SurveyHustler.Domain.Enums;

namespace SurveyHustler.Domain.Entities
{
    public class Person : AuditableBaseEntity
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Gender Gender { get; set; }
        public string PersonTypes { get; set; } = null!;
        public Guid CurrentSessionId { get; set; }
        public Session CurrentSession { get; set; } = null!;
        public Undergrad? Undergrad { get; set; }
        public Postgrad? Postgrad { get; set; }
        public Lecturer? Lecturer { get; set; }
        public ICollection<Survey> Surveys { get; } = [];

    }
}
