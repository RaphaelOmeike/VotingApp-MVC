using SurveyHustler.Application.Abstractions.Messaging;

namespace SurveyHustler.Application.Features.Sessions.Update;

public sealed record UpdateSessionCommand(
    Guid SessionId,
    string Name,
    string? Description) : ICommand;
