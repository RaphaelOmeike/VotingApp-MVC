using SurveyHustler.Domain.Common;
using SurveyHustler.Domain.Enums;

namespace SurveyHustler.Domain.Entities
{
    public class Condition : AuditableBaseEntity
    {
        //there should be a way i can make the name unique and usable across multiple surveys
        public string Name { get; set; } = null!;//default of everyone
        public string SchoolName = null!; //one school at a time
        public string PersonTypes = null!;

        public string? CollegeNames { get; set; }//multiple
        public string? DepartmentName { get; set; }//only one
        public string? CourseName { get; set; } //only one
        public string? Levels { get; set; }
        public string Genders { get; set; } = null!;
        public decimal Charge { get; set; } //not sure if needed yet
        public IReadOnlyList<Survey> Surveys { get; } = [];//serious domain validation

    }
}
