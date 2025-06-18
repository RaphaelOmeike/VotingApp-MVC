using SurveyHustler.Application.Features.Schools.GetById;

namespace SurveyHustler.Application.Features.Schools.GetById;

public sealed record SchoolResponse(
    Guid SchoolId,
    string ShortCode,
    string Name,
    IReadOnlyCollection<CollegeResponse> Colleges);
