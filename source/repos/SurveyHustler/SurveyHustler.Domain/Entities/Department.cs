using SurveyHustler.Domain.Common;
using SurveyHustler.Domain.Enums;

namespace SurveyHustler.Domain.Entities
{
    public class Department : AuditableBaseEntity
    {
        public string ShortCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Level MaxUGLevel { get; set; }
        public Guid CollegeId { get; set; }
        public College College { get; set; } = null!;
        public ICollection<Course> Courses { get; } = [];
        public ICollection<Lecturer> Lecturers { get; } = [];

    }
}
