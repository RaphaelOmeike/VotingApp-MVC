namespace SurveyHustler.Application.Features.Sessions.Get
{
    public sealed record SessionResponse(
        Guid id,
        string Name, 
        string? Description);
}
