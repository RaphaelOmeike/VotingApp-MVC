namespace SurveyHustler.Application.Features.Schools.GetById;

public sealed record CollegeResponse(
    Guid CollegeId,
    string ShortCode,
    string Name);
