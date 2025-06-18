namespace SurveyHustler.Application.Features.Sessions.GetById;

public sealed record SessionResponse(
    Guid SessionId,
    string Name, 
    string? Description, 
    IReadOnlyCollection<SchoolResponse> Schools);
