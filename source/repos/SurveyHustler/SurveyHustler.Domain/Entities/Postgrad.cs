using SurveyHustler.Domain.Common;
using SurveyHustler.Domain.Enums;

namespace SurveyHustler.Domain.Entities
{
    public class Postgrad : AuditableBaseEntity
    {
        public Program Program { get; set; }
        public Guid PersonId { get; set; }
        public Person Person { get; set; } = null!;
        public Guid CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public Guid SchoolId { get; set; }
        public School School { get; set; } = null!;
    }
}
