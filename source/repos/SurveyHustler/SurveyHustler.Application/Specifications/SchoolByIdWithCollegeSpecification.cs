using SurveyHustler.Domain.Entities;

namespace SurveyHustler.Application.Specifications
{
    public class SchoolByIdWithCollegeSpecification : BaseSpecification<School>
    {
        public SchoolByIdWithCollegeSpecification(Guid schoolId) : base(x => x.Id == schoolId)
        {
            AddInclude(x => x.Colleges);
        }
    }
}
