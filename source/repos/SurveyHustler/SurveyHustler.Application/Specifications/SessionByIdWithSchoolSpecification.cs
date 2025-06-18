using SurveyHustler.Domain.Entities;

namespace SurveyHustler.Application.Specifications
{
    public class SessionByIdWithSchoolSpecification : BaseSpecification<Session>
    {
        public SessionByIdWithSchoolSpecification(Guid sessionId) : base(x => x.Id == sessionId)
        {
            AddInclude(x => x.Schools);
        }
    }
}
