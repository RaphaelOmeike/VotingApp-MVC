using SurveyHustler.Domain.Common;
using SurveyHustler.Domain.Enums;

namespace SurveyHustler.Domain.Entities
{
    public class Course : AuditableBaseEntity
    {
        public string ShortCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Level MaxUGLevel { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public ICollection<Person> Persons { get; } = [];
        public ICollection<Undergrad> Undergrads { get; } = [];
        public ICollection<Postgrad> Postgrads { get; } = [];
    }
}
