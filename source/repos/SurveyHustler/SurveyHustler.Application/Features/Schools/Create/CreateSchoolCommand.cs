using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Schools.Create;

public record CreateSchoolCommand(
    string ShortCode,
    string Name,
    string? Description,
    string EmailDomain,
    Guid CurrentSessionId) : ICommand<Guid>;
