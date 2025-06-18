using SurveyHustler.Domain.Common;

namespace SurveyHustler.Domain.Entities
{
    public class Lecturer : AuditableBaseEntity
    {
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public Guid PersonId { get; set; }
        public Person Person { get; set; } = null!;
        public Guid SchoolId { get; set; }
        public School School { get; set; } = null!;
    }
}
