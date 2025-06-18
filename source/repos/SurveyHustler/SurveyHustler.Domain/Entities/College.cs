using SurveyHustler.Domain.Common;
using SurveyHustler.Domain.Enums;

namespace SurveyHustler.Domain.Entities
{
    public class College : AuditableBaseEntity
    {
        public string ShortCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public Level MaxUGLevel { get; set; }
        public Guid SchoolId { get; set; }
        public School School { get; set; } = null!;
        public IReadOnlyList<Department> Departments { get; } = [];
    }
}
