using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Schools.UpdateCurrentSession;

public sealed record UpdateCurrentSessionCommand(
    Guid SchoolId,
    Guid CurrentSessionId) : ICommand;
